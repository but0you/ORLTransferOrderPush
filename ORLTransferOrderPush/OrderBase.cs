using ORLTransferOrderPush.Dao;
using ORLTransferOrderPush.Entity;
using ORLTransferOrderPush.MessageContracts;
using ORLTransferOrderPush.Util;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace ORLTransferOrderPush
{
    public class OrderBase
    {
        public static readonly DateTime StartTime = TimeZoneInfo.ConvertTimeFromUtc(new DateTime(1970, 1, 1), TimeZoneInfo.Local);

        //public static string OrderUrl = "https://oriflame.sit.sf-express.com:45474/apiHub/inbound/orderData";//订单接入接口_测试
        //public static string Onhand_InventoryUrl = "https://oriflame.sit.sf-express.com:45474/apiHub/inbound/onhandInventory";//在库库存接入接口_测试
        //public static string Intransit_InventoryUrl = "https://oriflame.sit.sf-express.com:45474/apiHub/inbound/intransitInventory";//在途库存接入接口_测试

        public static string OrderUrl = "https://oriflame.sf-express.com/apiHub/inbound/orderData";//订单接入接口_正式
        public static string Onhand_InventoryUrl = "https://oriflame.sf-express.com/apiHub/inbound/onhandInventory";//在库库存接入接口_正式
        public static string Intransit_InventoryUrl = "https://oriflame.sf-express.com/apiHub/inbound/intransitInventory";//在途库存接入接口_正式

        public static string partnerID = "Sw4ZBZnAKG";//顾客编码
        public static string checkWord = "dee88a55fff7c593173ccccaf5eaf507";//校验码
        public static OrderAccessor accessor = new OrderAccessor();
        
        /// <summary>
        /// 订单出库数据接口
        /// </summary>
        /// <returns></returns>
        public static string OrderDataReceive()
        {
            string result = string.Empty;
            string isOK = string.Empty;
            string UUID = System.Guid.NewGuid().ToString("N");
            long timestamp = ConvertToTimestamp(DateTime.Now);

            try
            {
                //OrderDetails数据信息来源
                IEnumerable<OrderDetails> ORLOrderDetailsResult = accessor.GetORLOrderDetails();
                if (ORLOrderDetailsResult != null && ORLOrderDetailsResult.Any())
                {
                    //取全量数据循环 每次仅100条数据进行推送
                    if (ORLOrderDetailsResult.Count() > 100)
                    {
                        int batchSize = 100;
                        //获取总批次
                        int totalBatches = (int)Math.Ceiling((double)ORLOrderDetailsResult.Count() / batchSize);
                        for (int i = 0; i < totalBatches; i++)
                        {
                            OrderData orderData = new OrderData();
                            List<OrderDetails> data_list = new List<OrderDetails>();
                            List<SkuList> sku_list = new List<SkuList>();
                            //List<AddORLOrderPushState> orderStatePushData = new List<AddORLOrderPushState>();
                            List<ORLOrderOutboundDataPush> orderPushData = new List<ORLOrderOutboundDataPush>();
                            List<ORLOrderSkuDataPush> skuPushData = new List<ORLOrderSkuDataPush>();

                            orderData.data_list = new List<OrderDetails>();

                            var batchData = ORLOrderDetailsResult.Skip(i * batchSize).Take(batchSize);
                            // 获取每一批次的数据
                            foreach (var value in batchData)
                            {
                                //获取行数
                                int row = 1;
                                if (i > 0)
                                {
                                    row = i * batchSize + 1;
                                }
                                orderData.version_date_time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");//数据日期
                                orderData.total_data_count = ORLOrderDetailsResult.Count();//订单传输总数
                                orderData.start_row = row;//开始行
                                orderData.current_data_count = batchSize;//当前传输订单数量.

                                string Order_date = string.Empty;//订单日期
                                string Outbound_date = string.Empty;//出库日期
                                if (!string.IsNullOrEmpty(value.order_date))
                                {
                                    Order_date = Convert.ToDateTime(value.order_date).ToString("yyyy-MM-dd HH:mm:ss");
                                }
                                if (!string.IsNullOrEmpty(value.outbound_date))
                                {
                                    Outbound_date = Convert.ToDateTime(value.outbound_date).ToString("yyyy-MM-dd HH:mm:ss");
                                }
                                //OrdersSKU数据信息来源
                                IEnumerable<SkuList> ORLOrderSKUResult = accessor.GetORLOrderSKU(value.order_id);
                                if (ORLOrderSKUResult != null && ORLOrderSKUResult.Any())
                                {
                                    sku_list = new List<SkuList>();

                                    foreach (var sku in ORLOrderSKUResult)
                                    {
                                        sku_list.Add(new SkuList()
                                        {
                                            order_line_id = sku.order_line_id,
                                            sku_code = sku.sku_code,
                                            plan_outbound_qty = sku.plan_outbound_qty,
                                            actual_outbound_qty = sku.actual_outbound_qty
                                        });

                                        //将推送成功的sku数据进行存储
                                        skuPushData.Add(new ORLOrderSkuDataPush()
                                        {
                                            id = 0,
                                            order_id = value.order_id,
                                            order_line_id = sku.order_line_id,
                                            sku_code = sku.sku_code,
                                            plan_outbound_qty = sku.plan_outbound_qty,
                                            actual_outbound_qty = sku.actual_outbound_qty,
                                            createDate = DateTime.Now,
                                            status = "Y",
                                            pushDate = DateTime.Now
                                        });
                                    }
                                }

                                if (sku_list != null && sku_list.Any())
                                {
                                    orderData.data_list.Add(new OrderDetails()
                                    {
                                        order_id = value.order_id,
                                        order_type = value.order_type,
                                        location_code = value.location_code,
                                        customer_addr = value.customer_addr,
                                        province = value.province,
                                        city = value.city,
                                        region = value.region,
                                        address = value.address,
                                        channel_code = value.channel_code,
                                        order_date = Order_date,
                                        outbound_date = Outbound_date,
                                        sku_list = sku_list
                                    });

                                    //将推送成功数据进行存储
                                    orderPushData.Add(new ORLOrderOutboundDataPush
                                    {
                                        id = 0,
                                        order_id = value.order_id,
                                        order_type = value.order_type,
                                        location_code = value.location_code,
                                        customer_addr = value.customer_addr,
                                        province = value.province,
                                        city = value.city,
                                        region = value.region,
                                        address = value.address,
                                        channel_code = value.channel_code,
                                        order_date = value.order_date,
                                        outbound_date = value.outbound_date,
                                        createDate = DateTime.Now,
                                        status = "Y",
                                        pushDate = DateTime.Now
                                    });

                                    //orderStatePushData.Add(new AddORLOrderPushState()
                                    //{
                                    //    api_name = "订单出库数据接口",
                                    //    //deliveryorder_ID = value.Id,
                                    //    push_Status = "已推送",
                                    //    push_Date = DateTime.Now,
                                    //    creator = "ORLapi",
                                    //    createTime = DateTime.Now
                                    //});
                                }
                            }

                            if (orderData.data_list.Count() > 0)
                            {
                                string R = JsonHelper.SerializeObject(orderData);
                                R = R.Replace("+", "");
                                R = R.Replace("&", "");
                                R = R.Replace("·", "");
                                R = R.Replace("!", "");
                                string DigitalSignature = string.Empty;
                                string UncodedText = string.Empty;//未编码文本
                                string EncodedText = string.Empty;//已编码文本

                                //注意:生成数字签名的时候如果含有+号,则会返回签名无效,
                                //所以需要设置循环直到生成的数字签名不含有+号才能进行数据推送
                                do
                                {
                                    timestamp = ConvertToTimestamp(DateTime.Now);
                                    //将业务报文+时间戳+校验码组合成需加密的字符串(注意顺序)
                                    UncodedText = R + timestamp + checkWord;
                                    //因业务报文中可能包含加号、空格等特殊字符，需要urlEnCode处理
                                    EncodedText = WebUtility.UrlEncode(UncodedText);
                                    EncodedText = EncodedText.Replace("(", "%28").Replace(")", "%29");
                                    using (MD5 md5 = MD5.Create())
                                    {
                                        //MD5加密
                                        byte[] bytes = md5.ComputeHash(Encoding.UTF8.GetBytes(EncodedText));
                                        //通过 BASE64 生成数字签名
                                        DigitalSignature = Convert.ToBase64String(bytes);
                                    }

                                } while (DigitalSignature.Contains("+"));

                                Dictionary<string, string> ORLOrderRequestSF = new Dictionary<string, string>(6);
                                ORLOrderRequestSF.Add("partnerID", partnerID);
                                ORLOrderRequestSF.Add("timestamp", Convert.ToString(timestamp));
                                ORLOrderRequestSF.Add("serviceCode", "FZYC");
                                ORLOrderRequestSF.Add("requestID", UUID);
                                ORLOrderRequestSF.Add("msgData", R);
                                ORLOrderRequestSF.Add("msgDigest", DigitalSignature);
                                result = HttpUtil.Post(OrderUrl, ORLOrderRequestSF);

                                var SFReceiptObj = JsonHelper.DeserializeJsonToObject<AuthRequest>(result);
                                var SFReceiptObjSublayer = JsonHelper.DeserializeJsonToObject<apiResultData>(SFReceiptObj.apiResultData);

                                if (SFReceiptObj.apiResultCode == "A0001" && SFReceiptObjSublayer.ok == true)
                                {
                                    //DataTable orderPushDT = EnumerableExtension.ToDataTable(orderStatePushData);
                                    //var response = new OrderAccessor().AddORLOrderPushState(orderPushDT);

                                    DataTable orderPushData_DT = EnumerableExtension.ToDataTable(orderPushData);
                                    var responseOrder = new OrderAccessor().AddORLOrderPushData(orderPushData_DT);

                                    DataTable skuPushData_DT = EnumerableExtension.ToDataTable(skuPushData);
                                    var responseSku = new OrderAccessor().AddORLOrderSkuPushData(skuPushData_DT);
                                    
                                }

                                #region 请求日志记录

                                LogInfo log = new LogInfo();
                                log.CustomerOrderNumber = "数据批量推送";
                                log.requestTime = DateTime.Now;
                                log.responseTime = DateTime.Now.AddSeconds(2);
                                log.requestName = "OrderDataReceive" + "_" + "订单出库数据接口";
                                log.requestJsonMessage = R;
                                log.requestUncodedText = UncodedText;
                                log.requestEncodedText = EncodedText;
                                log.requestDigitalSignature = DigitalSignature;
                                log.SQLStoredProcedureName = "Proc_GetORLOrderDetails(RunBowOMS)";
                                if (SFReceiptObj.apiResultCode == "A0001" && SFReceiptObjSublayer.ok == true)
                                {
                                    log.responseMessage = SFReceiptObjSublayer.message;
                                    log.IsAbnormal = "请求成功";
                                }
                                else
                                {
                                    log.responseMessage = SFReceiptObj.apiErrorMsg;
                                    log.IsAbnormal = "请求异常";
                                }
                                FoundStandardLogToTxt(log);

                                #endregion
                            }
                        }
                    }
                    else
                    {
                        OrderData orderData = new OrderData();
                        List<OrderDetails> data_list = new List<OrderDetails>();
                        List<SkuList> sku_list = new List<SkuList>();
                        //List<AddORLOrderPushState> orderStatePushData = new List<AddORLOrderPushState>();
                        List<ORLOrderOutboundDataPush> orderPushData = new List<ORLOrderOutboundDataPush>();
                        List<ORLOrderSkuDataPush> skuPushData = new List<ORLOrderSkuDataPush>();

                        orderData.data_list = new List<OrderDetails>();

                        orderData.version_date_time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");//数据日期
                        orderData.total_data_count = ORLOrderDetailsResult.Count();//订单传输总数
                        orderData.start_row = 1;//开始行
                        orderData.current_data_count = ORLOrderDetailsResult.Count();//当前传输订单数量.


                        foreach (var value in ORLOrderDetailsResult)
                        {
                            string Order_date = string.Empty;
                            string Outbound_date = string.Empty;
                            if (!string.IsNullOrEmpty(value.order_date))
                            {
                                Order_date = Convert.ToDateTime(value.order_date).ToString("yyyy-MM-dd HH:mm:ss");
                            }
                            if (!string.IsNullOrEmpty(value.outbound_date))
                            {
                                Outbound_date = Convert.ToDateTime(value.outbound_date).ToString("yyyy-MM-dd HH:mm:ss");
                            }
                            //OrdersSKU数据信息来源
                            IEnumerable<SkuList> ORLOrderSKUResult = accessor.GetORLOrderSKU(value.order_id);
                            if (ORLOrderSKUResult != null && ORLOrderSKUResult.Any())
                            {
                                sku_list = new List<SkuList>();
                                foreach (var sku in ORLOrderSKUResult)
                                {
                                    sku_list.Add(new SkuList()
                                    {
                                        order_line_id = sku.order_line_id,
                                        sku_code = sku.sku_code,
                                        plan_outbound_qty = sku.plan_outbound_qty,
                                        actual_outbound_qty = sku.actual_outbound_qty
                                    });

                                    //将推送成功的sku数据进行存储
                                    skuPushData.Add(new ORLOrderSkuDataPush()
                                    {
                                        id = 0,
                                        order_id = value.order_id,
                                        order_line_id = sku.order_line_id,
                                        sku_code = sku.sku_code,
                                        plan_outbound_qty = sku.plan_outbound_qty,
                                        actual_outbound_qty = sku.actual_outbound_qty,
                                        createDate = DateTime.Now,
                                        status = "Y",
                                        pushDate = DateTime.Now
                                    });
                                }
                            }

                            if (sku_list != null && sku_list.Any())
                            {
                                orderData.data_list.Add(new OrderDetails()
                                {
                                    order_id = value.order_id,
                                    order_type = value.order_type,
                                    location_code = value.location_code,
                                    customer_addr = value.customer_addr,
                                    province = value.province,
                                    city = value.city,
                                    region = value.region,
                                    address = value.address,
                                    channel_code = value.channel_code,
                                    order_date = Order_date,
                                    outbound_date = Outbound_date,
                                    sku_list = sku_list
                                });

                                //将推送成功数据进行存储
                                orderPushData.Add(new ORLOrderOutboundDataPush
                                {
                                    id = 0,
                                    order_id = value.order_id,
                                    order_type = value.order_type,
                                    location_code = value.location_code,
                                    customer_addr = value.customer_addr,
                                    province = value.province,
                                    city = value.city,
                                    region = value.region,
                                    address = value.address,
                                    channel_code = value.channel_code,
                                    order_date = value.order_date,
                                    outbound_date = value.outbound_date,
                                    createDate = DateTime.Now,
                                    status = "Y",
                                    pushDate = DateTime.Now
                                });

                                //orderStatePushData.Add(new AddORLOrderPushState()
                                //{
                                //    api_name = "订单出库数据接口",
                                //    //deliveryorder_ID = value.Id,
                                //    push_Status = "已推送",
                                //    push_Date = DateTime.Now,
                                //    creator = "ORLapi",
                                //    createTime = DateTime.Now
                                //});
                            }
                        }

                        if (orderData.data_list.Count() > 0)
                        {
                            string R = JsonHelper.SerializeObject(orderData);
                            R = R.Replace("+", "");

                            string DigitalSignature = string.Empty;//数字签名
                            string UncodedText = string.Empty;//未编码文本
                            string EncodedText = string.Empty;//已编码文本

                            //注意:生成数字签名的时候如果含有+号,则会返回签名无效,
                            //所以需要设置循环直到生成的数字签名不含有+号才能进行数据推送
                            do
                            {
                                timestamp = ConvertToTimestamp(DateTime.Now); ;
                                //将业务报文+时间戳+校验码组合成需加密的字符串(注意顺序)
                                UncodedText = R + timestamp + checkWord;
                                //因业务报文中可能包含加号、空格等特殊字符，需要urlEnCode处理
                                EncodedText = WebUtility.UrlEncode(UncodedText);
                                EncodedText = EncodedText.Replace("(", "%28").Replace(")", "%29");
                                using (MD5 md5 = MD5.Create())
                                {
                                    byte[] bytes = md5.ComputeHash(Encoding.UTF8.GetBytes(EncodedText));

                                    //通过 BASE64 生成数字签名
                                    DigitalSignature = Convert.ToBase64String(bytes);
                                }

                            } while (DigitalSignature.Contains("+"));


                            Dictionary<string, string> ORLOrderRequestSF = new Dictionary<string, string>(6);
                            ORLOrderRequestSF.Add("partnerID", partnerID);
                            ORLOrderRequestSF.Add("timestamp", Convert.ToString(timestamp));
                            ORLOrderRequestSF.Add("serviceCode", "FZYC");
                            ORLOrderRequestSF.Add("requestID", UUID);
                            ORLOrderRequestSF.Add("msgData", R);
                            ORLOrderRequestSF.Add("msgDigest", DigitalSignature);
                            result = HttpUtil.Post(OrderUrl, ORLOrderRequestSF);

                            var SFReceiptObj = JsonHelper.DeserializeJsonToObject<AuthRequest>(result);
                            var SFReceiptObjSublayer = JsonHelper.DeserializeJsonToObject<apiResultData>(SFReceiptObj.apiResultData);

                            if (SFReceiptObj.apiResultCode == "A0001" && SFReceiptObjSublayer.ok == true)
                            {
                                //DataTable orderPushDT = EnumerableExtension.ToDataTable(orderStatePushData);
                                //var response = new OrderAccessor().AddORLOrderPushState(orderPushDT);

                                DataTable orderPushData_DT = EnumerableExtension.ToDataTable(orderPushData);
                                var responseOrder = new OrderAccessor().AddORLOrderPushData(orderPushData_DT);

                                DataTable skuPushData_DT = EnumerableExtension.ToDataTable(skuPushData);
                                var responseSku = new OrderAccessor().AddORLOrderSkuPushData(skuPushData_DT);

                            }

                            #region 请求日志记录

                            LogInfo log = new LogInfo();
                            log.CustomerOrderNumber = "数据批量推送";
                            log.requestTime = DateTime.Now;
                            log.responseTime = DateTime.Now.AddSeconds(2);
                            log.requestName = "OrderDataReceive" + "_" + "订单出库数据接口";
                            log.requestJsonMessage = R;
                            log.requestUncodedText = UncodedText;
                            log.requestEncodedText = EncodedText;
                            log.requestDigitalSignature = DigitalSignature;
                            log.SQLStoredProcedureName = "Proc_GetORLOrderDetails(RunBowOMS)";
                            if (SFReceiptObj.apiResultCode == "A0001" && SFReceiptObjSublayer.ok == true)
                            {
                                log.responseMessage = SFReceiptObjSublayer.message;
                                log.IsAbnormal = "请求成功";
                            }
                            else
                            {
                                log.responseMessage = SFReceiptObj.apiErrorMsg;
                                log.IsAbnormal = "请求异常";
                            }
                            FoundStandardLogToTxt(log);

                            #endregion
                        }
                    }
                }
            }
            catch (Exception e)
            {
                #region 请求日志记录

                LogInfo log = new LogInfo();
                log.CustomerOrderNumber = "数据批量推送";
                log.requestTime = DateTime.Now;
                log.responseTime = DateTime.Now.AddSeconds(2);
                log.requestName = "OrderDataReceive" + "_" + "订单出库数据接口";
                log.requestJsonMessage = e.Message;
                log.requestUncodedText = "";
                log.requestEncodedText = "";
                log.requestDigitalSignature = "";
                log.responseMessage = "";
                log.SQLStoredProcedureName = "Proc_GetORLOrderDetails(RunBowOMS)";
                log.IsAbnormal = "数据异常";
                FoundStandardLogToTxt(log);

                #endregion
            }

            return result;
        }

        /// <summary>
        /// 在库库存接入接口
        /// </summary>
        /// <returns></returns>
        public static string OnhandInventoryReceive()
        {
            string result = string.Empty;
            string isOK = string.Empty;
            long timestamp = ConvertToTimestamp(DateTime.Now);

            try
            {
                //OnhandInventoryDetails 数据信息来源
                IEnumerable<OMS_OnhandInventory> ORLOnhandInventoryDetailsResult = accessor.GetORLOnhandInventoryDetails();
                if (ORLOnhandInventoryDetailsResult != null && ORLOnhandInventoryDetailsResult.Any())
                {
                    if (ORLOnhandInventoryDetailsResult.Count() > 100)
                    {
                        int batchSize = 100;
                        //获取总批次
                        int totalBatches = (int)Math.Ceiling((double)ORLOnhandInventoryDetailsResult.Count() / batchSize);
                        for (int i = 0; i < totalBatches; i++)
                        {
                            string UUID = System.Guid.NewGuid().ToString("N");

                            OnhandInventory OnhandInventoryData = new OnhandInventory();
                            List<OnhandInventoryDetails> data_list = new List<OnhandInventoryDetails>();
                            //List<AddORLOrderPushState> orderPushData = new List<AddORLOrderPushState>();

                            List<ORLOnhandInventoryDataPush> OnhandInventoryPushData = new List<ORLOnhandInventoryDataPush>();
                            OnhandInventoryData.data_list = new List<OnhandInventoryDetails>();

                            var batchData = ORLOnhandInventoryDetailsResult.Skip(i * batchSize).Take(batchSize);
                            foreach (var value in batchData)
                            {
                                //获取行数
                                int row = 1;
                                if (i > 0)
                                {
                                    row = i * 100 + 1;
                                }
                                OnhandInventoryData.version_date_time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");//数据日期
                                OnhandInventoryData.total_data_count = ORLOnhandInventoryDetailsResult.Count();//订单传输总数
                                OnhandInventoryData.start_row = row;//开始行
                                OnhandInventoryData.current_data_count = 100;//当前传输订单数量.

                                string Expire_date = string.Empty;//有效期
                                if (!string.IsNullOrEmpty(value.expire_date))
                                {
                                    Expire_date = Convert.ToDateTime(value.expire_date).ToString("yyyy-MM-dd");
                                }
                                OnhandInventoryData.data_list.Add(new OnhandInventoryDetails()
                                {
                                    sku_code = value.sku_code,
                                    expire_date = Expire_date,
                                    location_code = value.location_code,
                                    sku_batch = value.sku_batch,
                                    inventory_status = value.inventory_status,
                                    inventory_qty = value.inventory_qty,
                                    level = value.level
                                });

                                //将推送成功数据进行存储
                                OnhandInventoryPushData.Add(new ORLOnhandInventoryDataPush
                                {
                                    id = 0,
                                    sku_code = value.sku_code,
                                    expire_date = Convert.ToDateTime(value.expire_date),
                                    location_code = value.location_code,
                                    sku_batch = value.sku_batch,
                                    inventory_status = int.Parse(value.inventory_status),
                                    inventory_qty = value.inventory_qty,
                                    level = value.level,
                                    createDate = DateTime.Now,
                                    status = "Y",
                                    pushDate = DateTime.Now
                                });

                                //orderPushData.Add(new AddORLOrderPushState()
                                //{
                                //    api_name = "在库库存接入接口",
                                //    inventory_ID = value.Id,
                                //    push_Status = "已推送",
                                //    push_Date = DateTime.Now,
                                //    creator = "ORLapi",
                                //    createTime = DateTime.Now
                                //});
                            }

                            string R = JsonHelper.SerializeObject(OnhandInventoryData);
                            R = R.Replace("+", "");

                            string DigitalSignature = string.Empty;//数字签名
                            string UncodedText = string.Empty;//未编码文本
                            string EncodedText = string.Empty;//已编码文本

                            //注意:生成数字签名的时候如果含有+号,则会返回签名无效,
                            //所以需要设置循环直到生成的数字签名不含有+号才能进行数据推送
                            do
                            {
                                timestamp = ConvertToTimestamp(DateTime.Now); ;
                                //将业务报文+时间戳+校验码组合成需加密的字符串(注意顺序)
                                UncodedText = R + timestamp + checkWord;
                                //因业务报文中可能包含加号、空格等特殊字符，需要urlEnCode处理
                                EncodedText = WebUtility.UrlEncode(UncodedText);
                                EncodedText = EncodedText.Replace("(", "%28").Replace(")", "%29");
                                using (MD5 md5 = MD5.Create())
                                {
                                    byte[] bytes = md5.ComputeHash(Encoding.UTF8.GetBytes(EncodedText));

                                    //通过 BASE64 生成数字签名
                                    DigitalSignature = Convert.ToBase64String(bytes);
                                }

                            } while (DigitalSignature.Contains("+"));

                            Dictionary<string, string> ORLOIRequestSF = new Dictionary<string, string>(6);
                            ORLOIRequestSF.Add("partnerID", partnerID);
                            ORLOIRequestSF.Add("timestamp", Convert.ToString(timestamp));
                            ORLOIRequestSF.Add("serviceCode", "FZYC");
                            ORLOIRequestSF.Add("requestID", UUID);
                            ORLOIRequestSF.Add("msgData", R);
                            ORLOIRequestSF.Add("msgDigest", DigitalSignature);
                            result = HttpUtil.Post(Onhand_InventoryUrl, ORLOIRequestSF);

                            var SFReceiptObj = JsonHelper.DeserializeJsonToObject<AuthRequest>(result);
                            var SFReceiptObjSublayer = JsonHelper.DeserializeJsonToObject<apiResultData>(SFReceiptObj.apiResultData);

                            if (SFReceiptObj.apiResultCode == "A0001" && SFReceiptObjSublayer.ok == true)
                            {
                                //DataTable orderPushDT = EnumerableExtension.ToDataTable(orderPushData);
                                //var response = new OrderAccessor().AddORLOrderPushState(orderPushDT);
                                DataTable onhandInventoryPushDT = EnumerableExtension.ToDataTable(OnhandInventoryPushData);
                                var responseOI = new OrderAccessor().AddORLOnhandInventoryPushData(onhandInventoryPushDT);

                            }

                            #region 请求日志记录

                            LogInfo log = new LogInfo();
                            log.CustomerOrderNumber = "数据批量推送";
                            log.requestTime = DateTime.Now;
                            log.responseTime = DateTime.Now.AddSeconds(2);
                            log.requestName = "OnhandInventoryReceive" + "_" + "在库库存接入接口";
                            log.requestJsonMessage = R;
                            log.requestUncodedText = UncodedText;
                            log.requestEncodedText = EncodedText;
                            log.requestDigitalSignature = DigitalSignature;
                            log.SQLStoredProcedureName = "Proc_GetORLOnhandInventoryDetails(RunBowOMS)";
                            if (SFReceiptObj.apiResultCode == "A0001" && SFReceiptObjSublayer.ok == true)
                            {
                                log.responseMessage = SFReceiptObjSublayer.message;
                                log.IsAbnormal = "请求成功";
                            }
                            else
                            {
                                log.responseMessage = SFReceiptObj.apiErrorMsg;
                                log.IsAbnormal = "请求异常";
                            }
                            FoundStandardLogToTxt(log);

                            #endregion
                        }
                    }
                    else
                    {
                        string UUID = System.Guid.NewGuid().ToString("N");

                        OnhandInventory OnhandInventoryData = new OnhandInventory();
                        List<OnhandInventoryDetails> data_list = new List<OnhandInventoryDetails>();
                        //List<AddORLOrderPushState> orderPushData = new List<AddORLOrderPushState>();
                        List<ORLOnhandInventoryDataPush> OnhandInventoryPushData = new List<ORLOnhandInventoryDataPush>();
                        OnhandInventoryData.data_list = new List<OnhandInventoryDetails>();

                        OnhandInventoryData.version_date_time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");//数据日期
                        OnhandInventoryData.total_data_count = ORLOnhandInventoryDetailsResult.Count();//订单传输总数
                        OnhandInventoryData.start_row = 1;//开始行
                        OnhandInventoryData.current_data_count = ORLOnhandInventoryDetailsResult.Count();//当前传输订单数量.

                        foreach (var value in ORLOnhandInventoryDetailsResult)
                        {
                            string Expire_date = string.Empty;//有效期
                            if (!string.IsNullOrEmpty(value.expire_date))
                            {
                                Expire_date = Convert.ToDateTime(value.expire_date).ToString("yyyy-MM-dd");
                            }
                            OnhandInventoryData.data_list.Add(new OnhandInventoryDetails()
                            {
                                sku_code = value.sku_code,
                                expire_date = Expire_date,
                                location_code = value.location_code,
                                sku_batch = value.sku_batch,
                                inventory_status = value.inventory_status,
                                inventory_qty = value.inventory_qty,
                                level = value.level
                            });

                            //将推送成功数据进行存储
                            OnhandInventoryPushData.Add(new ORLOnhandInventoryDataPush
                            {
                                id = 0,
                                sku_code = value.sku_code,
                                expire_date = Convert.ToDateTime(value.expire_date),
                                location_code = value.location_code,
                                sku_batch = value.sku_batch,
                                inventory_status = int.Parse(value.inventory_status),
                                inventory_qty = value.inventory_qty,
                                level = value.level,
                                createDate = DateTime.Now,
                                status = "Y",
                                pushDate = DateTime.Now
                            });

                            //orderPushData.Add(new AddORLOrderPushState()
                            //{
                            //    api_name = "在库库存接入接口",
                            //    inventory_ID = value.Id,
                            //    push_Status = "已推送",
                            //    push_Date = DateTime.Now,
                            //    creator = "ORLapi",
                            //    createTime = DateTime.Now
                            //});
                        }

                        string R = JsonHelper.SerializeObject(OnhandInventoryData);
                        R = R.Replace("+", "");

                        string DigitalSignature = string.Empty;//数字签名
                        string UncodedText = string.Empty;//未编码文本
                        string EncodedText = string.Empty;//已编码文本

                        //注意:生成数字签名的时候如果含有+号,则会返回签名无效,
                        //所以需要设置循环直到生成的数字签名不含有+号才能进行数据推送
                        do
                        {
                            timestamp = ConvertToTimestamp(DateTime.Now); ;
                            //将业务报文+时间戳+校验码组合成需加密的字符串(注意顺序)
                            UncodedText = R + timestamp + checkWord;
                            //因业务报文中可能包含加号、空格等特殊字符，需要urlEnCode处理
                            EncodedText = WebUtility.UrlEncode(UncodedText);
                            EncodedText = EncodedText.Replace("(", "%28").Replace(")", "%29");
                            using (MD5 md5 = MD5.Create())
                            {
                                byte[] bytes = md5.ComputeHash(Encoding.UTF8.GetBytes(EncodedText));

                                //通过 BASE64 生成数字签名
                                DigitalSignature = Convert.ToBase64String(bytes);
                            }

                        } while (DigitalSignature.Contains("+"));

                        Dictionary<string, string> ORLOIRequestSF = new Dictionary<string, string>(6);
                        ORLOIRequestSF.Add("partnerID", partnerID);
                        ORLOIRequestSF.Add("timestamp", Convert.ToString(timestamp));
                        ORLOIRequestSF.Add("serviceCode", "FZYC");
                        ORLOIRequestSF.Add("requestID", UUID);
                        ORLOIRequestSF.Add("msgData", R);
                        ORLOIRequestSF.Add("msgDigest", DigitalSignature);
                        result = HttpUtil.Post(Onhand_InventoryUrl, ORLOIRequestSF);

                        var SFReceiptObj = JsonHelper.DeserializeJsonToObject<AuthRequest>(result);
                        var SFReceiptObjSublayer = JsonHelper.DeserializeJsonToObject<apiResultData>(SFReceiptObj.apiResultData);
                        
                        if (SFReceiptObj.apiResultCode == "A0001" && SFReceiptObjSublayer.ok == true)
                        {
                            //DataTable orderPushDT = EnumerableExtension.ToDataTable(orderPushData);
                            //var response = new OrderAccessor().AddORLOrderPushState(orderPushDT);

                            DataTable onhandInventoryPushDT = EnumerableExtension.ToDataTable(OnhandInventoryPushData);
                            var responseOI = new OrderAccessor().AddORLOnhandInventoryPushData(onhandInventoryPushDT);
                        }
                        #region 请求日志记录

                        LogInfo log = new LogInfo();
                        log.CustomerOrderNumber = "数据批量推送";
                        log.requestTime = DateTime.Now;
                        log.responseTime = DateTime.Now.AddSeconds(2);
                        log.requestName = "OnhandInventoryReceive" + "_" + "在库库存接入接口";
                        log.requestJsonMessage = R;
                        log.requestUncodedText = UncodedText;
                        log.requestEncodedText = EncodedText;
                        log.requestDigitalSignature = DigitalSignature;
                        log.SQLStoredProcedureName = "Proc_GetORLOnhandInventoryDetails(RunBowOMS)";
                        if (SFReceiptObj.apiResultCode == "A0001" && SFReceiptObjSublayer.ok == true)
                        {
                            log.responseMessage = SFReceiptObjSublayer.message;
                            log.IsAbnormal = "请求成功";
                        }
                        else
                        {
                            log.responseMessage = SFReceiptObj.apiErrorMsg;
                            log.IsAbnormal = "请求异常";
                        }
                        FoundStandardLogToTxt(log);

                        #endregion
                    }
                }
            }
            catch (Exception e)
            {
                #region 请求日志记录

                LogInfo log = new LogInfo();
                log.CustomerOrderNumber = "数据批量推送";
                log.requestTime = DateTime.Now;
                log.responseTime = DateTime.Now.AddSeconds(2);
                log.requestName = "OnhandInventoryReceive" + "_" + "在库库存接入接口";
                log.requestJsonMessage = e.Message;
                log.requestUncodedText = "";
                log.requestEncodedText = "";
                log.requestDigitalSignature = "";
                log.responseMessage = "";
                log.SQLStoredProcedureName = "Proc_GetORLOnhandInventoryDetails(RunBowOMS)";
                log.IsAbnormal = "数据异常";
                FoundStandardLogToTxt(log);

                #endregion
            }

            return result;
        }

        /// <summary>
        /// 在途库存接入接口
        /// </summary>
        /// <returns></returns>
        public static string IntransitInventoryReceive()
        {
            string result = string.Empty;
            string isOK = string.Empty;
            string UUID = System.Guid.NewGuid().ToString("N");
            long timestamp = ConvertToTimestamp(DateTime.Now);

            try
            {
                //IntransitInventoryDetails 数据信息来源
                IEnumerable<OMS_IntransitInventory> ORLIntransitInventoryDetailsResult = accessor.GetIntransitInventoryDetails();
                if (ORLIntransitInventoryDetailsResult != null && ORLIntransitInventoryDetailsResult.Any())
                {
                    if (ORLIntransitInventoryDetailsResult.Count() > 100)
                    {
                        int batchSize = 100;
                        //获取总批次
                        int totalBatches = (int)Math.Ceiling((double)ORLIntransitInventoryDetailsResult.Count() / batchSize);
                        for (int i = 0; i < totalBatches; i++)
                        {
                            IntransitInventory IntransitInventoryData = new IntransitInventory();
                            List<IntransitInventoryDetails> data_list = new List<IntransitInventoryDetails>();
                            //List<AddORLOrderPushState> orderPushData = new List<AddORLOrderPushState>();

                            List<ORLIntransitInventoryDataPush> IntransitInventoryPushData = new List<ORLIntransitInventoryDataPush>();
                            IntransitInventoryData.data_list = new List<IntransitInventoryDetails>();

                            var batchData = ORLIntransitInventoryDetailsResult.Skip(i * batchSize).Take(batchSize);

                            foreach (var value in batchData)
                            {
                                //获取行数
                                int row = 1;
                                if (i > 0)
                                {
                                    row = i * 100 + 1;
                                }
                                IntransitInventoryData.version_date_time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");//数据日期
                                IntransitInventoryData.total_data_count = ORLIntransitInventoryDetailsResult.Count();//订单传输总数
                                IntransitInventoryData.start_row = 1;//开始行
                                IntransitInventoryData.current_data_count = 100;//当前传输订单数量.

                                string Expire_date = string.Empty;//有效期
                                string Estimated_date = string.Empty;//预计到货日期
                                if (!string.IsNullOrEmpty(value.expire_date))
                                {
                                    Expire_date = Convert.ToDateTime(value.expire_date).ToString("yyyy-MM-dd");
                                }
                                if (!string.IsNullOrEmpty(value.estimated_date))
                                {
                                    Estimated_date = Convert.ToDateTime(value.estimated_date).ToString("yyyy-MM-dd");
                                }
                                IntransitInventoryData.data_list.Add(new IntransitInventoryDetails()
                                {
                                    sku_code = value.sku_code,
                                    expire_date = Expire_date,
                                    destination_location_code = value.destination_location_code,
                                    sku_batch = value.sku_batch,
                                    inventory_status = value.inventory_status,
                                    inventory_qty = value.inventory_qty,
                                    estimated_date = Estimated_date
                                });

                                //将推送成功数据进行存储
                                IntransitInventoryPushData.Add(new ORLIntransitInventoryDataPush
                                {
                                    id = 0,
                                    sku_code = value.sku_code,
                                    expire_date = Convert.ToDateTime(value.expire_date),
                                    destination_location_code = value.destination_location_code,
                                    sku_batch = value.sku_batch,
                                    inventory_status = int.Parse(value.inventory_status),
                                    inventory_qty = value.inventory_qty,
                                    estimated_date = Convert.ToDateTime(value.estimated_date),
                                    createDate = DateTime.Now,
                                    status = "Y",
                                    pushDate = DateTime.Now
                                });

                                //orderPushData.Add(new AddORLOrderPushState()
                                //{
                                //    api_name = "在途库存接入接口",
                                //    inventory_ID = value.inventoryID,
                                //    entryorder_intransit_ID = value.entryorder_intransitID,
                                //    push_Status = "已推送",
                                //    push_Date = DateTime.Now,
                                //    creator = "ORLapi",
                                //    createTime = DateTime.Now
                                //});
                            }

                            string R = JsonHelper.SerializeObject(IntransitInventoryData);
                            R = R.Replace("+", "");

                            string DigitalSignature = string.Empty;//数字签名
                            string UncodedText = string.Empty;//未编码文本
                            string EncodedText = string.Empty;//已编码文本

                            //注意:生成数字签名的时候如果含有+号,则会返回签名无效,
                            //所以需要设置循环直到生成的数字签名不含有+号才能进行数据推送
                            do
                            {
                                timestamp = ConvertToTimestamp(DateTime.Now); ;
                                //将业务报文+时间戳+校验码组合成需加密的字符串(注意顺序)
                                UncodedText = R + timestamp + checkWord;
                                //因业务报文中可能包含加号、空格等特殊字符，需要urlEnCode处理
                                EncodedText = WebUtility.UrlEncode(UncodedText);
                                EncodedText = EncodedText.Replace("(", "%28").Replace(")", "%29");
                                using (MD5 md5 = MD5.Create())
                                {
                                    byte[] bytes = md5.ComputeHash(Encoding.UTF8.GetBytes(EncodedText));

                                    //通过 BASE64 生成数字签名
                                    DigitalSignature = Convert.ToBase64String(bytes);
                                }

                            } while (DigitalSignature.Contains("+"));

                            Dictionary<string, string> ORLIIRequestSF = new Dictionary<string, string>(6);
                            ORLIIRequestSF.Add("partnerID", partnerID);
                            ORLIIRequestSF.Add("timestamp", Convert.ToString(timestamp));
                            ORLIIRequestSF.Add("serviceCode", "FZYC");
                            ORLIIRequestSF.Add("requestID", UUID);
                            ORLIIRequestSF.Add("msgData", R);
                            ORLIIRequestSF.Add("msgDigest", DigitalSignature);
                            result = HttpUtil.Post(Intransit_InventoryUrl, ORLIIRequestSF);

                            var SFReceiptObj = JsonHelper.DeserializeJsonToObject<AuthRequest>(result);
                            var SFReceiptObjSublayer = JsonHelper.DeserializeJsonToObject<apiResultData>(SFReceiptObj.apiResultData);

                            if (SFReceiptObj.apiResultCode == "A0001" && SFReceiptObjSublayer.ok == true)
                            {
                                //DataTable orderPushDT = EnumerableExtension.ToDataTable(orderPushData);
                                //var response = new OrderAccessor().AddORLOrderPushState(orderPushDT);

                                DataTable intransitInventoryPushDT = EnumerableExtension.ToDataTable(IntransitInventoryPushData);
                                var responseII = new OrderAccessor().AddORLIntransitInventoryPushData(intransitInventoryPushDT);
                            }

                            #region 请求日志记录

                            LogInfo log = new LogInfo();
                            log.CustomerOrderNumber = "数据批量推送";
                            log.requestTime = DateTime.Now;
                            log.responseTime = DateTime.Now.AddSeconds(2);
                            log.requestName = "IntransitInventoryReceive" + "_" + "在途库存接入接口";
                            log.requestJsonMessage = R;
                            log.requestUncodedText = UncodedText;
                            log.requestEncodedText = EncodedText;
                            log.requestDigitalSignature = DigitalSignature;
                            log.SQLStoredProcedureName = "Proc_GetIntransitInventoryDetails(RunBowOMS)";
                            if (SFReceiptObj.apiResultCode == "A0001" && SFReceiptObjSublayer.ok == true)
                            {
                                log.responseMessage = SFReceiptObjSublayer.message;
                                log.IsAbnormal = "请求成功";
                            }
                            else
                            {
                                log.responseMessage = SFReceiptObj.apiErrorMsg;
                                log.IsAbnormal = "请求异常";
                            }
                            FoundStandardLogToTxt(log);

                            #endregion
                        }
                    }
                    else
                    {
                        IntransitInventory IntransitInventoryData = new IntransitInventory();
                        List<IntransitInventoryDetails> data_list = new List<IntransitInventoryDetails>();
                        //List<AddORLOrderPushState> orderPushData = new List<AddORLOrderPushState>();
                        List<ORLIntransitInventoryDataPush> IntransitInventoryPushData = new List<ORLIntransitInventoryDataPush>();

                        IntransitInventoryData.data_list = new List<IntransitInventoryDetails>();

                        IntransitInventoryData.version_date_time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");//数据日期
                        IntransitInventoryData.total_data_count = ORLIntransitInventoryDetailsResult.Count();//订单传输总数
                        IntransitInventoryData.start_row = 1;//开始行
                        IntransitInventoryData.current_data_count = ORLIntransitInventoryDetailsResult.Count();//当前传输订单数量.

                        foreach (var value in ORLIntransitInventoryDetailsResult)
                        {

                            string Expire_date = string.Empty;//有效期
                            string Estimated_date = string.Empty;//预计到货日期
                            if (!string.IsNullOrEmpty(value.expire_date))
                            {
                                Expire_date = Convert.ToDateTime(value.expire_date).ToString("yyyy-MM-dd");
                            }
                            if (!string.IsNullOrEmpty(value.estimated_date))
                            {
                                Estimated_date = Convert.ToDateTime(value.estimated_date).ToString("yyyy-MM-dd");
                            }
                            IntransitInventoryData.data_list.Add(new IntransitInventoryDetails()
                            {
                                sku_code = value.sku_code,
                                expire_date = Expire_date,
                                destination_location_code = value.destination_location_code,
                                sku_batch = value.sku_batch,
                                inventory_status = value.inventory_status,
                                inventory_qty = value.inventory_qty,
                                estimated_date = Estimated_date
                            });

                            //将推送成功数据进行存储
                            IntransitInventoryPushData.Add(new ORLIntransitInventoryDataPush
                            {
                                id = 0,
                                sku_code = value.sku_code,
                                expire_date = Convert.ToDateTime(value.expire_date),
                                destination_location_code = value.destination_location_code,
                                sku_batch = value.sku_batch,
                                inventory_status = int.Parse(value.inventory_status),
                                inventory_qty = value.inventory_qty,
                                estimated_date = Convert.ToDateTime(value.estimated_date),
                                createDate = DateTime.Now,
                                status = "Y",
                                pushDate = DateTime.Now
                            });

                            //orderPushData.Add(new AddORLOrderPushState()
                            //{
                            //    api_name = "在途库存接入接口",
                            //    inventory_ID = value.inventoryID,
                            //    entryorder_intransit_ID = value.entryorder_intransitID,
                            //    push_Status = "已推送",
                            //    push_Date = DateTime.Now,
                            //    creator = "ORLapi",
                            //    createTime = DateTime.Now
                            //});
                        }

                        string R = JsonHelper.SerializeObject(IntransitInventoryData);
                        R = R.Replace("+", "");

                        string DigitalSignature = string.Empty;//数字签名
                        string UncodedText = string.Empty;//未编码文本
                        string EncodedText = string.Empty;//已编码文本

                        //注意:生成数字签名的时候如果含有+号,则会返回签名无效,
                        //所以需要设置循环直到生成的数字签名不含有+号才能进行数据推送
                        do
                        {
                            timestamp = ConvertToTimestamp(DateTime.Now); ;
                            //将业务报文+时间戳+校验码组合成需加密的字符串(注意顺序)
                            UncodedText = R + timestamp + checkWord;
                            //因业务报文中可能包含加号、空格等特殊字符，需要urlEnCode处理
                            EncodedText = WebUtility.UrlEncode(UncodedText);
                            EncodedText = EncodedText.Replace("(", "%28").Replace(")", "%29");
                            using (MD5 md5 = MD5.Create())
                            {
                                byte[] bytes = md5.ComputeHash(Encoding.UTF8.GetBytes(EncodedText));

                                //通过 BASE64 生成数字签名
                                DigitalSignature = Convert.ToBase64String(bytes);
                            }

                        } while (DigitalSignature.Contains("+"));

                        Dictionary<string, string> ORLIIRequestSF = new Dictionary<string, string>(6);
                        ORLIIRequestSF.Add("partnerID", partnerID);
                        ORLIIRequestSF.Add("timestamp", Convert.ToString(timestamp));
                        ORLIIRequestSF.Add("serviceCode", "FZYC");
                        ORLIIRequestSF.Add("requestID", UUID);
                        ORLIIRequestSF.Add("msgData", R);
                        ORLIIRequestSF.Add("msgDigest", DigitalSignature);
                        result = HttpUtil.Post(Intransit_InventoryUrl, ORLIIRequestSF);

                        var SFReceiptObj = JsonHelper.DeserializeJsonToObject<AuthRequest>(result);
                        var SFReceiptObjSublayer = JsonHelper.DeserializeJsonToObject<apiResultData>(SFReceiptObj.apiResultData);

                        if (SFReceiptObj.apiResultCode == "A0001" && SFReceiptObjSublayer.ok == true)
                        {
                            //DataTable orderPushDT = EnumerableExtension.ToDataTable(orderPushData);
                            //var response = new OrderAccessor().AddORLOrderPushState(orderPushDT);

                            DataTable intransitInventoryPushDT = EnumerableExtension.ToDataTable(IntransitInventoryPushData);
                            var responseII = new OrderAccessor().AddORLIntransitInventoryPushData(intransitInventoryPushDT);
                        }

                        #region 请求日志记录

                        LogInfo log = new LogInfo();
                        log.CustomerOrderNumber = "数据批量推送";
                        log.requestTime = DateTime.Now;
                        log.responseTime = DateTime.Now.AddSeconds(2);
                        log.requestName = "IntransitInventoryReceive" + "_" + "在途库存接入接口";
                        log.requestJsonMessage = R;
                        log.requestUncodedText = UncodedText;
                        log.requestEncodedText = EncodedText;
                        log.requestDigitalSignature = DigitalSignature;
                        log.SQLStoredProcedureName = "Proc_GetIntransitInventoryDetails(RunBowOMS)";
                        if (SFReceiptObj.apiResultCode == "A0001" && SFReceiptObjSublayer.ok == true)
                        {
                            log.responseMessage = SFReceiptObjSublayer.message;
                            log.IsAbnormal = "请求成功";
                        }
                        else
                        {
                            log.responseMessage = SFReceiptObj.apiErrorMsg;
                            log.IsAbnormal = "请求异常";
                        }
                        FoundStandardLogToTxt(log);

                        #endregion
                    }
                }
            }
            catch (Exception e)
            {
                #region 请求日志记录

                LogInfo log = new LogInfo();
                log.CustomerOrderNumber = "数据批量推送";
                log.requestTime = DateTime.Now;
                log.responseTime = DateTime.Now.AddSeconds(2);
                log.requestName = "IntransitInventoryReceive" + "_" + "在途库存接入接口";
                log.requestJsonMessage = e.Message;
                log.requestUncodedText = "";
                log.requestEncodedText = "";
                log.requestDigitalSignature = "";
                log.responseMessage = "";
                log.SQLStoredProcedureName = "Proc_GetIntransitInventoryDetails(RunBowOMS)";
                log.IsAbnormal = "数据异常";
                FoundStandardLogToTxt(log);

                #endregion
            }

            return result;
        }

        #region 时间戳转换为时间

        public static DateTime StampToDateTime(string timeStamp)
        {
            DateTime dateTimeStart = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
            long lTime = long.Parse(timeStamp + "0000");//时间戳13位则+四个0
            TimeSpan toNow = new TimeSpan(lTime);
            return dateTimeStart.Add(toNow);
        }

        #endregion

        public static long ConvertToTimestamp(DateTime dateTime)
        {
            return (long)(dateTime - StartTime).TotalSeconds;
        }

        #region 新建通用接口记录请求及响应日志
        public static void FoundStandardLogToTxt(LogInfo loginfo)
        {
            string FileName = "";//文件名称
            string FilePathName = "";//文件夹路径
            string logtxt = "";//日志报文
            try
            {
                string LogFilePath = ConfigurationManager.AppSettings["LogFilePath"];

                if (!Directory.Exists(LogFilePath))
                {
                    //创建文件夹目录
                    Directory.CreateDirectory(LogFilePath);
                }

                FilePathName = LogFilePath + @"\" + loginfo.requestName + "_log";
                FileName = FilePathName + "\\" + DateTime.Now.ToString("yyyyMMdd") + "_" + loginfo.CustomerOrderNumber + ".txt";

                if (!Directory.Exists(FilePathName))
                {
                    Directory.CreateDirectory(FilePathName);
                }

                logtxt += "------请求时间: " + loginfo.requestTime.ToString() + " 响应时间: " + loginfo.responseTime.ToString() + " 请求接口名称: " + loginfo.requestName + "------\r\n";
                logtxt += "请求Json内容: " + loginfo.requestJsonMessage + "\r\n";
                logtxt += "请求未编码文本内容: " + loginfo.requestUncodedText + "\r\n";
                logtxt += "请求已编码文本内容: " + loginfo.requestEncodedText + "\r\n";
                logtxt += "请求数字签名: " + loginfo.requestDigitalSignature + "\r\n";
                logtxt += "响应内容: " + loginfo.responseMessage + "\r\n";
                logtxt += "是否返回成功: " + loginfo.IsAbnormal + "\r\n";
                if (!string.IsNullOrEmpty(loginfo.SQLStoredProcedureName))
                {
                    logtxt += "执行的Sq1存过名称如下: " + loginfo.SQLStoredProcedureName + "\r\n";
                }

                if (!File.Exists(FileName))
                {
                    FileStream fs = new FileStream(FileName, FileMode.Create, FileAccess.Write);
                    StreamWriter streamWriter = new StreamWriter(fs);
                    streamWriter.BaseStream.Seek(0, SeekOrigin.End);
                    streamWriter.WriteLine(logtxt);
                    streamWriter.WriteLine("-----------------------------------------------------------------------------------------\r\n");
                    streamWriter.Flush();
                    streamWriter.Close();
                    fs.Close();
                }
                else
                {
                    FileStream fs = new FileStream(FileName, FileMode.Append, FileAccess.Write);
                    StreamWriter streamWriter = new StreamWriter(fs);
                    streamWriter.BaseStream.Seek(0, SeekOrigin.End);
                    streamWriter.WriteLine(logtxt);
                    streamWriter.WriteLine("-----------------------------------------------------------------------------------------\r\n");
                    streamWriter.Flush();
                    streamWriter.Close();
                    fs.Close();
                }


            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        /// <summary>
        /// 在库库存接入接口 补传
        /// </summary>
        /// <returns></returns>
        public static string OnhandInventoryReceiveReUpload()
        {
            string result = string.Empty;
            string isOK = string.Empty;
            long timestamp = ConvertToTimestamp(DateTime.Now);

            try
            {
                //OnhandInventoryDetails 数据信息来源
                IEnumerable<OMS_OnhandInventory> ORLOnhandInventoryDetailsResult = accessor.GetORLOnhandInventoryDetailsReUpload();
                if (ORLOnhandInventoryDetailsResult != null && ORLOnhandInventoryDetailsResult.Any())
                {
                    if (ORLOnhandInventoryDetailsResult.Count() > 100)
                    {
                        int batchSize = 100;
                        //获取总批次
                        int totalBatches = (int)Math.Ceiling((double)ORLOnhandInventoryDetailsResult.Count() / batchSize);
                        for (int i = 0; i < totalBatches; i++)
                        {
                            string UUID = System.Guid.NewGuid().ToString("N");

                            OnhandInventory OnhandInventoryData = new OnhandInventory();
                            List<OnhandInventoryDetails> data_list = new List<OnhandInventoryDetails>();
                            //List<AddORLOrderPushState> orderPushData = new List<AddORLOrderPushState>();

                            List<ORLOnhandInventoryDataPush> OnhandInventoryPushData = new List<ORLOnhandInventoryDataPush>();
                            OnhandInventoryData.data_list = new List<OnhandInventoryDetails>();

                            var batchData = ORLOnhandInventoryDetailsResult.Skip(i * batchSize).Take(batchSize);
                            foreach (var value in batchData)
                            {
                                //获取行数
                                int row = 1;
                                if (i > 0)
                                {
                                    row = i * 100 + 1;
                                }
                                OnhandInventoryData.version_date_time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");//数据日期
                                OnhandInventoryData.total_data_count = ORLOnhandInventoryDetailsResult.Count();//订单传输总数
                                OnhandInventoryData.start_row = row;//开始行
                                OnhandInventoryData.current_data_count = 100;//当前传输订单数量.

                                string Expire_date = string.Empty;//有效期
                                if (!string.IsNullOrEmpty(value.expire_date))
                                {
                                    Expire_date = Convert.ToDateTime(value.expire_date).ToString("yyyy-MM-dd");
                                }
                                OnhandInventoryData.data_list.Add(new OnhandInventoryDetails()
                                {
                                    sku_code = value.sku_code,
                                    expire_date = Expire_date,
                                    location_code = value.location_code,
                                    sku_batch = value.sku_batch,
                                    inventory_status = value.inventory_status,
                                    inventory_qty = value.inventory_qty,
                                    level = value.level
                                });

                                //将推送成功数据进行存储
                                OnhandInventoryPushData.Add(new ORLOnhandInventoryDataPush
                                {
                                    id = 0,
                                    sku_code = value.sku_code,
                                    expire_date = Convert.ToDateTime(value.expire_date),
                                    location_code = value.location_code,
                                    sku_batch = value.sku_batch,
                                    inventory_status = int.Parse(value.inventory_status),
                                    inventory_qty = value.inventory_qty,
                                    level = value.level,
                                    createDate = DateTime.Now,
                                    status = "Y",
                                    pushDate = DateTime.Now
                                });

                                //orderPushData.Add(new AddORLOrderPushState()
                                //{
                                //    api_name = "在库库存接入接口",
                                //    inventory_ID = value.Id,
                                //    push_Status = "已推送",
                                //    push_Date = DateTime.Now,
                                //    creator = "ORLapi",
                                //    createTime = DateTime.Now
                                //});
                            }

                            string R = JsonHelper.SerializeObject(OnhandInventoryData);
                            R = R.Replace("+", "");

                            string DigitalSignature = string.Empty;//数字签名
                            string UncodedText = string.Empty;//未编码文本
                            string EncodedText = string.Empty;//已编码文本

                            //注意:生成数字签名的时候如果含有+号,则会返回签名无效,
                            //所以需要设置循环直到生成的数字签名不含有+号才能进行数据推送
                            do
                            {
                                timestamp = ConvertToTimestamp(DateTime.Now);
                                //将业务报文+时间戳+校验码组合成需加密的字符串(注意顺序)
                                UncodedText = R + timestamp + checkWord;
                                //因业务报文中可能包含加号、空格等特殊字符，需要urlEnCode处理
                                EncodedText = WebUtility.UrlEncode(UncodedText);
                                EncodedText = EncodedText.Replace("(", "%28").Replace(")", "%29");
                                using (MD5 md5 = MD5.Create())
                                {
                                    byte[] bytes = md5.ComputeHash(Encoding.UTF8.GetBytes(EncodedText));

                                    //通过 BASE64 生成数字签名
                                    DigitalSignature = Convert.ToBase64String(bytes);
                                }

                            } while (DigitalSignature.Contains("+"));

                            Dictionary<string, string> ORLOIRequestSF = new Dictionary<string, string>(6);
                            ORLOIRequestSF.Add("partnerID", partnerID);
                            ORLOIRequestSF.Add("timestamp", Convert.ToString(timestamp));
                            ORLOIRequestSF.Add("serviceCode", "FZYC");
                            ORLOIRequestSF.Add("requestID", UUID);
                            ORLOIRequestSF.Add("msgData", R);
                            ORLOIRequestSF.Add("msgDigest", DigitalSignature);
                            result = HttpUtil.Post(Onhand_InventoryUrl, ORLOIRequestSF);

                            var SFReceiptObj = JsonHelper.DeserializeJsonToObject<AuthRequest>(result);
                            var SFReceiptObjSublayer = JsonHelper.DeserializeJsonToObject<apiResultData>(SFReceiptObj.apiResultData);

                            if (SFReceiptObj.apiResultCode == "A0001" && SFReceiptObjSublayer.ok == true)
                            {
                                //DataTable orderPushDT = EnumerableExtension.ToDataTable(orderPushData);
                                //var response = new OrderAccessor().AddORLOrderPushState(orderPushDT);
                                DataTable onhandInventoryPushDT = EnumerableExtension.ToDataTable(OnhandInventoryPushData);
                                var responseOI = new OrderAccessor().AddORLOnhandInventoryPushData(onhandInventoryPushDT);

                            }

                            #region 请求日志记录

                            LogInfo log = new LogInfo();
                            log.CustomerOrderNumber = "数据批量推送";
                            log.requestTime = DateTime.Now;
                            log.responseTime = DateTime.Now.AddSeconds(2);
                            log.requestName = "OnhandInventoryReceive" + "_" + "在库库存接入接口";
                            log.requestJsonMessage = R;
                            log.requestUncodedText = UncodedText;
                            log.requestEncodedText = EncodedText;
                            log.requestDigitalSignature = DigitalSignature;
                            log.SQLStoredProcedureName = "Proc_GetORLOnhandInventoryDetailsReUpload(RunBowOMS)";
                            if (SFReceiptObj.apiResultCode == "A0001" && SFReceiptObjSublayer.ok == true)
                            {
                                log.responseMessage = SFReceiptObjSublayer.message;
                                log.IsAbnormal = "请求成功";
                            }
                            else
                            {
                                log.responseMessage = SFReceiptObj.apiErrorMsg;
                                log.IsAbnormal = "请求异常";
                            }
                            FoundStandardLogToTxt(log);

                            #endregion
                        }
                    }
                    else
                    {
                        string UUID = System.Guid.NewGuid().ToString("N");

                        OnhandInventory OnhandInventoryData = new OnhandInventory();
                        List<OnhandInventoryDetails> data_list = new List<OnhandInventoryDetails>();
                        //List<AddORLOrderPushState> orderPushData = new List<AddORLOrderPushState>();
                        List<ORLOnhandInventoryDataPush> OnhandInventoryPushData = new List<ORLOnhandInventoryDataPush>();
                        OnhandInventoryData.data_list = new List<OnhandInventoryDetails>();

                        OnhandInventoryData.version_date_time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");//数据日期
                        OnhandInventoryData.total_data_count = ORLOnhandInventoryDetailsResult.Count();//订单传输总数
                        OnhandInventoryData.start_row = 1;//开始行
                        OnhandInventoryData.current_data_count = ORLOnhandInventoryDetailsResult.Count();//当前传输订单数量.

                        foreach (var value in ORLOnhandInventoryDetailsResult)
                        {
                            string Expire_date = string.Empty;//有效期
                            if (!string.IsNullOrEmpty(value.expire_date))
                            {
                                Expire_date = Convert.ToDateTime(value.expire_date).ToString("yyyy-MM-dd");
                            }
                            OnhandInventoryData.data_list.Add(new OnhandInventoryDetails()
                            {
                                sku_code = value.sku_code,
                                expire_date = Expire_date,
                                location_code = value.location_code,
                                sku_batch = value.sku_batch,
                                inventory_status = value.inventory_status,
                                inventory_qty = value.inventory_qty,
                                level = value.level
                            });

                            //将推送成功数据进行存储
                            OnhandInventoryPushData.Add(new ORLOnhandInventoryDataPush
                            {
                                id = 0,
                                sku_code = value.sku_code,
                                expire_date = Convert.ToDateTime(value.expire_date),
                                location_code = value.location_code,
                                sku_batch = value.sku_batch,
                                inventory_status = int.Parse(value.inventory_status),
                                inventory_qty = value.inventory_qty,
                                level = value.level,
                                createDate = DateTime.Now,
                                status = "Y",
                                pushDate = DateTime.Now
                            });

                            //orderPushData.Add(new AddORLOrderPushState()
                            //{
                            //    api_name = "在库库存接入接口",
                            //    inventory_ID = value.Id,
                            //    push_Status = "已推送",
                            //    push_Date = DateTime.Now,
                            //    creator = "ORLapi",
                            //    createTime = DateTime.Now
                            //});
                        }

                        string R = JsonHelper.SerializeObject(OnhandInventoryData);
                        R = R.Replace("+", "");

                        string DigitalSignature = string.Empty;//数字签名
                        string UncodedText = string.Empty;//未编码文本
                        string EncodedText = string.Empty;//已编码文本

                        //注意:生成数字签名的时候如果含有+号,则会返回签名无效,
                        //所以需要设置循环直到生成的数字签名不含有+号才能进行数据推送
                        do
                        {
                            timestamp = ConvertToTimestamp(DateTime.Now); ;
                            //将业务报文+时间戳+校验码组合成需加密的字符串(注意顺序)
                            UncodedText = R + timestamp + checkWord;
                            //因业务报文中可能包含加号、空格等特殊字符，需要urlEnCode处理
                            EncodedText = WebUtility.UrlEncode(UncodedText);
                            EncodedText = EncodedText.Replace("(", "%28").Replace(")", "%29");
                            using (MD5 md5 = MD5.Create())
                            {
                                byte[] bytes = md5.ComputeHash(Encoding.UTF8.GetBytes(EncodedText));

                                //通过 BASE64 生成数字签名
                                DigitalSignature = Convert.ToBase64String(bytes);
                            }

                        } while (DigitalSignature.Contains("+"));

                        Dictionary<string, string> ORLOIRequestSF = new Dictionary<string, string>(6);
                        ORLOIRequestSF.Add("partnerID", partnerID);
                        ORLOIRequestSF.Add("timestamp", Convert.ToString(timestamp));
                        ORLOIRequestSF.Add("serviceCode", "FZYC");
                        ORLOIRequestSF.Add("requestID", UUID);
                        ORLOIRequestSF.Add("msgData", R);
                        ORLOIRequestSF.Add("msgDigest", DigitalSignature);
                        result = HttpUtil.Post(Onhand_InventoryUrl, ORLOIRequestSF);

                        var SFReceiptObj = JsonHelper.DeserializeJsonToObject<AuthRequest>(result);
                        var SFReceiptObjSublayer = JsonHelper.DeserializeJsonToObject<apiResultData>(SFReceiptObj.apiResultData);

                        if (SFReceiptObj.apiResultCode == "A0001" && SFReceiptObjSublayer.ok == true)
                        {
                            //DataTable orderPushDT = EnumerableExtension.ToDataTable(orderPushData);
                            //var response = new OrderAccessor().AddORLOrderPushState(orderPushDT);

                            DataTable onhandInventoryPushDT = EnumerableExtension.ToDataTable(OnhandInventoryPushData);
                            var responseOI = new OrderAccessor().AddORLOnhandInventoryPushData(onhandInventoryPushDT);
                        }
                        #region 请求日志记录

                        LogInfo log = new LogInfo();
                        log.CustomerOrderNumber = "数据批量推送";
                        log.requestTime = DateTime.Now;
                        log.responseTime = DateTime.Now.AddSeconds(2);
                        log.requestName = "OnhandInventoryReceive" + "_" + "在库库存接入接口";
                        log.requestJsonMessage = R;
                        log.requestUncodedText = UncodedText;
                        log.requestEncodedText = EncodedText;
                        log.requestDigitalSignature = DigitalSignature;
                        log.SQLStoredProcedureName = "Proc_GetORLOnhandInventoryDetailsReUpload(RunBowOMS)";
                        if (SFReceiptObj.apiResultCode == "A0001" && SFReceiptObjSublayer.ok == true)
                        {
                            log.responseMessage = SFReceiptObjSublayer.message;
                            log.IsAbnormal = "请求成功";
                        }
                        else
                        {
                            log.responseMessage = SFReceiptObj.apiErrorMsg;
                            log.IsAbnormal = "请求异常";
                        }
                        FoundStandardLogToTxt(log);

                        #endregion
                    }
                }
            }
            catch (Exception e)
            {
                #region 请求日志记录

                LogInfo log = new LogInfo();
                log.CustomerOrderNumber = "数据批量推送";
                log.requestTime = DateTime.Now;
                log.responseTime = DateTime.Now.AddSeconds(2);
                log.requestName = "OnhandInventoryReceive" + "_" + "在库库存接入接口";
                log.requestJsonMessage = e.Message;
                log.requestUncodedText = "";
                log.requestEncodedText = "";
                log.requestDigitalSignature = "";
                log.responseMessage = "";
                log.SQLStoredProcedureName = "Proc_GetORLOnhandInventoryDetailsReUpload(RunBowOMS)";
                log.IsAbnormal = "数据异常";
                FoundStandardLogToTxt(log);

                #endregion
            }

            return result;
        }
    }
}

using ORLTransferOrderPush.Entity;
using ORLTransferOrderPush.Util;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ORLTransferOrderPush.Dao
{
    public class OrderAccessor
    {
        /// <summary>
        /// 获取 ORL 订单的详情信息
        /// </summary>
        /// <returns></returns>
        public IEnumerable<OrderDetails> GetORLOrderDetails()
        {
            try
            {
                SqlParameter[] paras = new SqlParameter[] { };
                DataTable dt = DBHelper.GetTable("Proc_GetORLOrderDetails", paras, CommandType.StoredProcedure);
                return dt.ConvertToEntityCollection<OrderDetails>();
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// 获取 ORL 订单SKU信息
        /// </summary>
        /// <returns></returns>
        public IEnumerable<SkuList> GetORLOrderSKU(string order_id)
        {
            try
            {
                SqlParameter[] paras = new SqlParameter[] {
                       new SqlParameter("@Order_id", order_id)
                };
                DataTable dt = DBHelper.GetTable("Proc_GetORLOrderSKU", paras, CommandType.StoredProcedure);
                return dt.ConvertToEntityCollection<SkuList>();
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// 获取 ORL OnhandInventory 信息
        /// </summary>
        /// <returns></returns>
        public IEnumerable<OMS_OnhandInventory> GetORLOnhandInventoryDetails()
        {
            try
            {
                SqlParameter[] paras = new SqlParameter[] { };
                DataTable dt = DBHelper.GetTable("Proc_GetORLOnhandInventoryDetails", paras, CommandType.StoredProcedure);
                return dt.ConvertToEntityCollection<OMS_OnhandInventory>();
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// 获取 ORL IntransitInventoryDetails 信息
        /// </summary>
        /// <returns></returns>
        public IEnumerable<OMS_IntransitInventory> GetIntransitInventoryDetails()
        {
            try
            {
                SqlParameter[] paras = new SqlParameter[] { };
                DataTable dt = DBHelper.GetTable("Proc_GetIntransitInventoryDetails", paras, CommandType.StoredProcedure);
                return dt.ConvertToEntityCollection<OMS_IntransitInventory>();
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// RunBowOMS 数据接口推送记录
        /// </summary>
        public IEnumerable<AddORLOrderPushState> AddORLOrderPushState(DataTable orderPushDT)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ConfigHelper.GetConnectionString("ORLOMS")))
                {
                    SqlCommand cmd = new SqlCommand("Proc_AddORLOrderPushState", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlParameter par = new SqlParameter("@orderPushDT", SqlDbType.Structured);
                    par.TypeName = "UDT_ORL_OrderPushState";
                    par.Value = orderPushDT;
                    cmd.Parameters.Add(par);
                    conn.Open();
                    DataTable dt = new DataTable();
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    sda.Fill(dt);
                    conn.Close();
                    return dt.ConvertToEntityCollection<AddORLOrderPushState>();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        /// <summary>
        /// RunBowOMS 订单数据接口推送记录
        /// </summary>
        public IEnumerable<ORLOrderOutboundDataPush> AddORLOrderPushData(DataTable orderPushDT)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ConfigHelper.GetConnectionString("ORLOMS")))
                {
                    SqlCommand cmd = new SqlCommand("Proc_AddORLOrderPushData", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlParameter par = new SqlParameter("@orderPushDT", SqlDbType.Structured);
                    par.TypeName = "UDT_ORL_OrderPushData";
                    par.Value = orderPushDT;
                    cmd.Parameters.Add(par);
                    conn.Open();
                    DataTable dt = new DataTable();
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    sda.Fill(dt);
                    conn.Close();
                    return dt.ConvertToEntityCollection<ORLOrderOutboundDataPush>();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        /// <summary>
        /// RunBowOMS 订单sku数据接口推送记录
        /// </summary>
        public IEnumerable<ORLOrderSkuDataPush> AddORLOrderSkuPushData(DataTable skuPushDT)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ConfigHelper.GetConnectionString("ORLOMS")))
                {
                    SqlCommand cmd = new SqlCommand("Proc_AddORLOrderSkuPushData", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlParameter par = new SqlParameter("@skuPushDT", SqlDbType.Structured);
                    par.TypeName = "UDT_ORL_OrderSkuPushData";
                    par.Value = skuPushDT;
                    cmd.Parameters.Add(par);
                    conn.Open();
                    DataTable dt = new DataTable();
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    sda.Fill(dt);
                    conn.Close();
                    return dt.ConvertToEntityCollection<ORLOrderSkuDataPush>();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        /// <summary>
        /// RunBowOMS 在库库存数据接口推送记录
        /// </summary>
        public IEnumerable<ORLOnhandInventoryDataPush> AddORLOnhandInventoryPushData(DataTable OIPushDT)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ConfigHelper.GetConnectionString("ORLOMS")))
                {
                    SqlCommand cmd = new SqlCommand("Proc_AddORLOnhandInventoryPushData", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlParameter par = new SqlParameter("@onhandInventoryPushDT", SqlDbType.Structured);
                    par.TypeName = "UDT_ORL_OnhandInventoryPushData";
                    par.Value = OIPushDT;
                    cmd.Parameters.Add(par);
                    conn.Open();
                    DataTable dt = new DataTable();
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    sda.Fill(dt);
                    conn.Close();
                    return dt.ConvertToEntityCollection<ORLOnhandInventoryDataPush>();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        /// <summary>
        /// RunBowOMS 在途库存数据接口推送记录
        /// </summary>
        public IEnumerable<ORLIntransitInventoryDataPush> AddORLIntransitInventoryPushData(DataTable IIPushDT)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ConfigHelper.GetConnectionString("ORLOMS")))
                {
                    SqlCommand cmd = new SqlCommand("Proc_AddORLIntransitInventoryPushData", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlParameter par = new SqlParameter("@intransitInventoryPushDT", SqlDbType.Structured);
                    par.TypeName = "UDT_ORL_IntransitInventoryPushData";
                    par.Value = IIPushDT;
                    cmd.Parameters.Add(par);
                    conn.Open();
                    DataTable dt = new DataTable();
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    sda.Fill(dt);
                    conn.Close();
                    return dt.ConvertToEntityCollection<ORLIntransitInventoryDataPush>();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        /// <summary>
        /// 获取 ORL OnhandInventory 信息 补传
        /// </summary>
        /// <returns></returns>
        public IEnumerable<OMS_OnhandInventory> GetORLOnhandInventoryDetailsReUpload()
        {
            try
            {
                SqlParameter[] paras = new SqlParameter[] { };
                DataTable dt = DBHelper.GetTable("Proc_GetORLOnhandInventoryDetailsReUpload", paras, CommandType.StoredProcedure);
                return dt.ConvertToEntityCollection<OMS_OnhandInventory>();
            }
            catch
            {
                return null;
            }
        }
    }
}

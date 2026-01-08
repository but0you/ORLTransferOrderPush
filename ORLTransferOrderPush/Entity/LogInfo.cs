using ORLTransferOrderPush.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ORLTransferOrderPush.Entity
{
    public class LogInfo
    {
        //请求客户运单号
        [EntityPropertyExtension("CustomerOrderNumber", "CustomerOrderNumber")]
        public string CustomerOrderNumber { get; set; }
        //请求时间
        [EntityPropertyExtension("requestTime", "requestTime")]
        public DateTime? requestTime { get; set; }

        //响应时间
        [EntityPropertyExtension("responseTime", "responseTime")]
        public DateTime? responseTime { get; set; }

        //接口名称
        [EntityPropertyExtension("requestName", "requestName")]
        public string requestName { get; set; }

        //请求内容Json
        [EntityPropertyExtension("requestJsonMessage", "requestJsonMessage")]
        public string requestJsonMessage { get; set; }

        //请求内容未编码文本
        [EntityPropertyExtension("requestUncodedText", "requestUncodedText")]
        public string requestUncodedText { get; set; }

        //请求内容已编码文本
        [EntityPropertyExtension("requestEncodedText", "requestEncodedText")]
        public string requestEncodedText { get; set; }

        //生成数字签名
        [EntityPropertyExtension("requestDigitalSignature", "requestDigitalSignature")]
        public string requestDigitalSignature { get; set; }

        //响应内容
        [EntityPropertyExtension("responseMessage", "responseMessage")]
        public string responseMessage { get; set; }

        //是否异常
        [EntityPropertyExtension("IsAbnormal", "IsAbnormal")]
        public string IsAbnormal { get; set; }

        //存过名称
        [EntityPropertyExtension("SQLStoredProcedureName", "SQLStoredProcedureName")]
        public string SQLStoredProcedureName { get; set; }
    }
}

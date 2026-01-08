using ORLTransferOrderPush.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ORLTransferOrderPush.Entity
{
    public class ORLOrderOutboundDataPush
    {
        [EntityPropertyExtension("id", "id")]
        public long id { get; set; }

        [EntityPropertyExtension("order_id", "order_id")]
        public string order_id { get; set; }

        [EntityPropertyExtension("order_type", "order_type")]
        public string order_type { get; set; }

        [EntityPropertyExtension("location_code", "location_code")]
        public string location_code { get; set; }

        [EntityPropertyExtension("customer_addr", "customer_addr")]
        public string customer_addr { get; set; }

        [EntityPropertyExtension("province", "province")]
        public string province { get; set; }

        [EntityPropertyExtension("city", "city")]
        public string city { get; set; }

        [EntityPropertyExtension("region", "region")]
        public string region { get; set; }

        [EntityPropertyExtension("address", "address")]
        public string address { get; set; }

        [EntityPropertyExtension("channel_code", "channel_code")]
        public string channel_code { get; set; }

        [EntityPropertyExtension("order_date", "order_date")]
        public string order_date { get; set; }

        [EntityPropertyExtension("outbound_date", "outbound_date")]
        public string outbound_date { get; set; }

        [EntityPropertyExtension("createDate", "createDate")]
        public DateTime? createDate { get; set; }

        [EntityPropertyExtension("updateDate", "updateDate")]
        public DateTime? updateDate { get; set; }

        //Y 已推送 N 未推送
        [EntityPropertyExtension("status", "status")]
        public string status { get; set; }

        [EntityPropertyExtension("pushDate", "pushDate")]
        public DateTime? pushDate { get; set; }
        
    }
}

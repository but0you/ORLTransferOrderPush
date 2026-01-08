using ORLTransferOrderPush.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ORLTransferOrderPush.Entity
{
    public class OrderData
    {
        [EntityPropertyExtension("version_date_time", "version_date_time")]
        public string version_date_time { get; set; }

        [EntityPropertyExtension("total_data_count", "total_data_count")]
        public long total_data_count { get; set; }

        [EntityPropertyExtension("start_row", "start_row")]
        public long start_row { get; set; }

        [EntityPropertyExtension("current_data_count", "current_data_count")]
        public long current_data_count { get; set; }

        [EntityPropertyExtension("data_list", "data_list")]
        public List<OrderDetails> data_list { get; set; }
    }

    public class OrderDetails
    {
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

        [EntityPropertyExtension("sku_list", "sku_list")]
        public List<SkuList> sku_list { get; set; }
    }

    public class SkuList
    {
        [EntityPropertyExtension("order_line_id", "order_line_id")]
        public string order_line_id { get; set; }

        [EntityPropertyExtension("sku_code", "sku_code")]
        public string sku_code { get; set; }

        [EntityPropertyExtension("plan_outbound_qty", "plan_outbound_qty")]
        public double plan_outbound_qty { get; set; }

        [EntityPropertyExtension("actual_outbound_qty", "actual_outbound_qty")]
        public double actual_outbound_qty { get; set; }
    }
    
}

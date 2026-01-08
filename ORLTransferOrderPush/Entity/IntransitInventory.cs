using ORLTransferOrderPush.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ORLTransferOrderPush.Entity
{
    public class IntransitInventory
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
        public List<IntransitInventoryDetails> data_list { get; set; }
    }

    public class IntransitInventoryDetails
    {
        [EntityPropertyExtension("sku_code", "sku_code")]
        public string sku_code { get; set; }

        [EntityPropertyExtension("expire_date", "expire_date")]
        public string expire_date { get; set; }

        [EntityPropertyExtension("destination_location_code", "destination_location_code")]
        public string destination_location_code { get; set; }

        [EntityPropertyExtension("sku_batch", "sku_batch")]
        public string sku_batch { get; set; }

        [EntityPropertyExtension("inventory_status", "inventory_status")]
        public string inventory_status { get; set; }

        [EntityPropertyExtension("inventory_status", "inventory_status")]
        public double inventory_qty { get; set; }

        [EntityPropertyExtension("estimated_date", "estimated_date")]
        public string estimated_date { get; set; }
    }
}

using ORLTransferOrderPush.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ORLTransferOrderPush.Entity
{
    public class OMS_IntransitInventory
    {
        [EntityPropertyExtension("inventoryID", "inventoryID")]
        public long inventoryID { get; set; }

        [EntityPropertyExtension("entryorder_intransitID", "entryorder_intransitID")]
        public long entryorder_intransitID { get; set; }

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

        [EntityPropertyExtension("inventory_qty", "inventory_qty")]
        public double inventory_qty { get; set; }

        [EntityPropertyExtension("estimated_date", "estimated_date")]
        public string estimated_date { get; set; }
    }
}

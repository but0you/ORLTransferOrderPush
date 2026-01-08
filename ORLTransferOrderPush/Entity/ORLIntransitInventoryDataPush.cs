using ORLTransferOrderPush.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ORLTransferOrderPush.Entity
{
    public class ORLIntransitInventoryDataPush
    {
        [EntityPropertyExtension("id", "id")]
        public long id { get; set; }

        [EntityPropertyExtension("sku_code", "sku_code")]
        public string sku_code { get; set; }

        [EntityPropertyExtension("expire_date", "expire_date")]
        public DateTime? expire_date { get; set; }

        [EntityPropertyExtension("destination_location_code", "destination_location_code")]
        public string destination_location_code { get; set; }

        [EntityPropertyExtension("sku_batch", "sku_batch")]
        public string sku_batch { get; set; }

        [EntityPropertyExtension("inventory_status", "inventory_status")]
        public int inventory_status { get; set; }

        [EntityPropertyExtension("inventory_qty", "inventory_qty")]
        public double inventory_qty { get; set; }

        [EntityPropertyExtension("estimated_date", "estimated_date")]
        public DateTime? estimated_date { get; set; }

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

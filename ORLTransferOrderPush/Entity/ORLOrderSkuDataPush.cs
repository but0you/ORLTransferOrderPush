using ORLTransferOrderPush.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ORLTransferOrderPush.Entity
{
    public class ORLOrderSkuDataPush
    {
        [EntityPropertyExtension("id", "id")]
        public long id { get; set; }

        [EntityPropertyExtension("order_id", "order_id")]
        public string order_id { get; set; }

        [EntityPropertyExtension("order_line_id", "order_line_id")]
        public string order_line_id { get; set; }

        [EntityPropertyExtension("sku_code", "sku_code")]
        public string sku_code { get; set; }

        [EntityPropertyExtension("plan_outbound_qty", "plan_outbound_qty")]
        public double plan_outbound_qty { get; set; }

        [EntityPropertyExtension("actual_outbound_qty", "actual_outbound_qty")]
        public double actual_outbound_qty { get; set; }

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

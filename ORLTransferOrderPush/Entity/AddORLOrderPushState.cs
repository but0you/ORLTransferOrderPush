using ORLTransferOrderPush.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ORLTransferOrderPush.Entity
{
    public class AddORLOrderPushState
    {
        [EntityPropertyExtension("id", "id")]
        public long id { get; set; }
        
        [EntityPropertyExtension("api_name", "api_name")]
        public string api_name { get; set; }

        [EntityPropertyExtension("deliveryorder_ID", "deliveryorder_ID")]
        public long deliveryorder_ID { get; set; }

        [EntityPropertyExtension("inventory_ID", "inventory_ID")]
        public long inventory_ID { get; set; }

        [EntityPropertyExtension("entryorder_intransit_ID", "entryorder_intransit_ID")]
        public long entryorder_intransit_ID { get; set; }

        [EntityPropertyExtension("push_Status", "push_Status")]
        public string push_Status { get; set; }

        [EntityPropertyExtension("push_Date", "push_Date")]
        public DateTime? push_Date { get; set; }

        [EntityPropertyExtension("creator", "creator")]
        public string creator { get; set; }

        [EntityPropertyExtension("createTime", "createTime")]
        public DateTime createTime { get; set; }

        [EntityPropertyExtension("Str1", "Str1")]
        public string Str1 { get; set; }

        [EntityPropertyExtension("Str2", "Str2")]
        public string Str2 { get; set; }

        [EntityPropertyExtension("Str3", "Str3")]
        public string Str3 { get; set; }

        [EntityPropertyExtension("DateTime1", "DateTime1")]
        public DateTime? DateTime1 { get; set; }

        [EntityPropertyExtension("DateTime2", "DateTime2")]
        public DateTime? DateTime2 { get; set; }

        [EntityPropertyExtension("DateTime3", "DateTime3")]
        public DateTime? DateTime3 { get; set; }
    }
}

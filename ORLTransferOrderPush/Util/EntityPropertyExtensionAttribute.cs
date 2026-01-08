using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ORLTransferOrderPush.Util
{
    public class EntityPropertyExtensionAttribute : System.Attribute
    {
        public string DBTableColumnName { get; set; }

        public string ToStringVal { get; set; }

        public string ViewTableColumnName { get; set; }

        public EntityPropertyExtensionAttribute(string dbTableColumnName, string viewTableColumnName)
        {
            DBTableColumnName = dbTableColumnName;
            ViewTableColumnName = viewTableColumnName;
        }
    }
}

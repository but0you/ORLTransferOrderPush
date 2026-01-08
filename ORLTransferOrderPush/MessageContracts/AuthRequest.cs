using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ORLTransferOrderPush.MessageContracts
{
    public class AuthRequest
    {
        public string apiResultCode { get; set; }
        
        public string apiErrorMsg { get; set; }

        public string apiResponseID { get; set; }

        public string apiResultData { get; set; }
    }

    public class apiResultData
    {
        public long code { get; set; }

        public string logId { get; set; }

        public string message { get; set; }

        public bool ok { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Academy.Models.Models
{
    public class LogItem
    {
        public LogItem(string Message)
        {
            Timestamp = DateTime.Now;
            AdditionalInfo = new Dictionary<string, object>(); 
            UserName = "Mahmoud";
            this.Message = Message;
        }


        public DateTime Timestamp { get; set; }

        public string Message { get; set; }

        public string UserId { get; set; }

        public string UserName { get; set; }

        public long? ElapsedMilliseconds { get; set; }

        public Exception Exception { get; set; }

        public Dictionary<string, object> AdditionalInfo { get; set; }
    }
}

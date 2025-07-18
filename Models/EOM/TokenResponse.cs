using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace TorreControl.Models.EOM
{
    public class TokenResponse
    {
        public string access_token { get; set; }
        public int expires_in { get; set; }
        public int refresh_expires_in { get; set; }
        public string refresh_token { get; set; }
        public string token_type { get; set; }
        public string id_token { get; set; }
        public string session_state { get; set; }
        public bool HasError { get; set; }
        public string error { get; set; }
        public string error_description { get; set; }
        public DateTime ExpiredTokenDate { get; set; }
        public string TokenRefreshed { get; set; }
    }

}
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScreenShotService.Models
{
    public class Response
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public User Data { get; set; }
        public string JWT { get; set; }
        public List<Staff>? InvalidRows { get; set; }
        public UserLoginResponse UserLoginResponse { get; set; }
        public bool FeedStatus { get; set; }
    }

}

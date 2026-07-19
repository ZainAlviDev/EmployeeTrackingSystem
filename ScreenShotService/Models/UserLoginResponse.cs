using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScreenShotService.Models
{

    public class UserLoginResponse
    {
        public string? Message { get; set; }

        public string? Token { get; set; }

        public int UserId { get; set; }

        public bool IsExpired { get; set; }

        public string StripeCustomerId { get; set; }
    }
}


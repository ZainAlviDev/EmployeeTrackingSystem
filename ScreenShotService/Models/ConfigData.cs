using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScreenShotService.Models
{
    public class ConfigData
    {
        public int Id { get; set; }
        public int? StaffId { get; set; }
        public decimal? TimeInterval { get; set; }
        public string? UserName { get; set; }
        public string? Password { get; set; }
        public string? FtpUrl { get; set; }
        public bool Isenable { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScreenShotService.Models
{
    public class StaffEvent
    {
        public string? ImgName { get; set; }
        public string? FolderName { get; set; }
        public DateTime EventDate { get; set; }
        public int? StaffId { get; set; }
    }
}

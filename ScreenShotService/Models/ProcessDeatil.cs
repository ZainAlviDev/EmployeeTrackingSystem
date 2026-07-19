using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScreenShotService.Models
{
    public class ProcessDetail
    {
        public string? ProcessName { get; set; }
        public string? StartTime { get; set; }
        public string? TotalProcessorTime { get; set; }
         public int? StaffId { get; set; }   
        public int? Pid { get; set; }
        public DateTime CreatedOn { get; set; }
        public int? CreatedBy { get; set; } 


    }
}

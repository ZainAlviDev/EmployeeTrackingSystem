using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScreenShotService.Models
{
    public  class User
    {

        public int UserId { get; set; }
        public string UserName { get; set; } = null!;
        public string? Password { get; set; }
        public int StaffId { get; set; }
        public bool IsActive { get; set; }
        public int? CreateBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public int? CompanyId { get; set; }
        public int? GroupId { get; set; }
        public string? UserImage { get; set; }
        public DateTime? LastSeen { get; set; }
    }
}
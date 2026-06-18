using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomm_Project_0854.Models
{
    public class GroupOrder
    {
        public int Id { get; set; }

        public string HostUserId { get; set; }

        public string GroupName { get; set; }

        public string InviteCode { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}

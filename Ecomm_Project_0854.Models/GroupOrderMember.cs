using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomm_Project_0854.Models
{
    public class GroupOrderMember
    {
        public int Id { get; set; }

        public int GroupOrderId { get; set; }

        public string UserId { get; set; }

        public DateTime JoinedDate { get; set; }
    }
}

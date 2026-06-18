using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomm_Project_0854.Models
{
    public class SharedCartInvitation
    {
        public int Id { get; set; }

        public int GroupOrderId { get; set; }

        public string UserId { get; set; }

        public bool IsAccepted { get; set; }

        public bool IsRejected { get; set; }

        public DateTime SentDate { get; set; } = DateTime.Now;
    }
}

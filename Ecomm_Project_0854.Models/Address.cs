using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomm_Project_0854.Models
{
    public class Address
    {
        public int Id { get; set; }
        public string UserId { get; set; }

        public string Name { get; set; }
        public string Phone { get; set; }
        public string Street { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string PostalCode { get; set; }
    }
}

using Microsoft.CodeAnalysis.CSharp.Syntax;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomm_Project_0854.Utility
{
    public static class SD
    {
    //Roles
    public const string Role_Admin = "Admin User";
        public const string Role_Employee = "Employee User";
        public const string Role_Individual = "Individual User";
        public const string Role_Company = "Company User";
        //Session
        public const string Ss_CartSessionCount = "Cart Session Count";
        //Price
        public static double GetPriceBasedOnQuantity(double quantity,double price, double price50, double price100)
        {
            if (quantity < 50)
                return price;
            else if (quantity < 100)
                return price50;return price100;
        }
        //OrderStatus
        public const string OrderStatusPending = "Pending";
        public const string OrderStatusApproved = "Approved";
        public const string OrderStatusInProgress = "Processing";
        public const string OrderStatusShipped = "Shipped";
        public const string OrderStatusCancelled = "Cancelled";
        public const string OrderStatusRefunded = "Refunded";

        //PaymentStatus
        public const string PaymentStatusPending = "Pending";
        public const string PaymentStatusApproved = "Approved";
        public const string PaymentStatusDelayPayment = "PaymentStatusDelay";
        public const string PaymentStatusRejected = "Rejected";
    }
}

using StreamingWebAPI.Constants;
using System;
using System.ComponentModel.DataAnnotations;

namespace StreamingWebAPI.Models
{
    public class Payment
    {
        public int Id { get; set; }

        // Razorpay's ORDER ID (from client order creation)
        public string RazorpayOrderId { get; set; }

        public int PlanId { get; set; }

        public Plan Plan { get; set; }

        // Razorpay's PAYMENT ID (from successful transaction)
        public string? RazorpayPaymentId { get; set; }

        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

        public double Amount { get; set; }

        // Store method like "card", "upi", "wallet" etc.
        //public string? PaymentMethodType { get; set; }
        public int? PaymentMethodId { get; set; }

        public PaymentMethod? PaymentMethod { get; set; }  

        public DateTime PaymentDate { get; set; }

        public PaymentStatus Status { get; set; }
    }
}

using System;

namespace Fu_School.Models;

public partial class TuitionPayment
{
    public int PaymentId { get; set; }

    public int? UserId { get; set; }

    public int? SemesterId { get; set; }

    public decimal Amount { get; set; }

    public decimal? PaidAmount { get; set; }

    public string Status { get; set; } = "Unpaid"; // Unpaid, Partial, Paid, Overdue

    public string? PaymentMethod { get; set; } // Cash, BankTransfer, VNPay, MoMo

    public string? TransactionCode { get; set; }

    public DateTime? DueDate { get; set; }

    public DateTime? PaidDate { get; set; }

    public string? Note { get; set; }

    public virtual User? User { get; set; }

    public virtual Semester? Semester { get; set; }
}

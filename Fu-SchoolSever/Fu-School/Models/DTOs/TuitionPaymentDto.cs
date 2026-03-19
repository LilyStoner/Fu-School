namespace Fu_School.Models.DTOs
{
    public class TuitionPaymentDto
    {
        public int PaymentId { get; set; }
        public decimal Amount { get; set; }
        public decimal? PaidAmount { get; set; }
        public decimal RemainingAmount => Amount - (PaidAmount ?? 0);
        public string Status { get; set; } = "Unpaid";
        public string? PaymentMethod { get; set; }
        public string? TransactionCode { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? PaidDate { get; set; }
        public string? Note { get; set; }
        public SemesterDto? Semester { get; set; }
    }

    public class TuitionSummaryDto
    {
        public decimal TotalAmount { get; set; }
        public decimal TotalPaid { get; set; }
        public decimal TotalRemaining { get; set; }
        public int PaidCount { get; set; }
        public int UnpaidCount { get; set; }
        public int OverdueCount { get; set; }
        public List<TuitionPaymentDto> Payments { get; set; } = new();
    }
}

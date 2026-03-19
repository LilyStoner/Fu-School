using Fu_School.Models;
using Fu_School.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Fu_School.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TuitionController : ControllerBase
    {
        private readonly FuSchoolContext _context;

        public TuitionController(FuSchoolContext context)
        {
            _context = context;
        }

        // GET: api/tuition/user/{userId}  — All tuition info for a student
        [HttpGet("user/{userId}")]
        public async Task<ActionResult<TuitionSummaryDto>> GetByUser(int userId)
        {
            var payments = await _context.TuitionPayments
                .Where(p => p.UserId == userId)
                .Include(p => p.Semester)
                .OrderByDescending(p => p.Semester!.StartDate)
                .Select(p => new TuitionPaymentDto
                {
                    PaymentId = p.PaymentId,
                    Amount = p.Amount,
                    PaidAmount = p.PaidAmount,
                    Status = p.Status,
                    PaymentMethod = p.PaymentMethod,
                    TransactionCode = p.TransactionCode,
                    DueDate = p.DueDate,
                    PaidDate = p.PaidDate,
                    Note = p.Note,
                    Semester = p.Semester != null ? new SemesterDto
                    {
                        SemesterId = p.Semester.SemesterId,
                        SemesterName = p.Semester.SemesterName,
                        StartDate = p.Semester.StartDate,
                        EndDate = p.Semester.EndDate
                    } : null
                })
                .ToListAsync();

            var summary = new TuitionSummaryDto
            {
                TotalAmount = payments.Sum(p => p.Amount),
                TotalPaid = payments.Sum(p => p.PaidAmount ?? 0),
                TotalRemaining = payments.Sum(p => p.Amount - (p.PaidAmount ?? 0)),
                PaidCount = payments.Count(p => p.Status == "Paid"),
                UnpaidCount = payments.Count(p => p.Status == "Unpaid"),
                OverdueCount = payments.Count(p => p.Status == "Overdue"),
                Payments = payments
            };

            return Ok(summary);
        }

        // GET: api/tuition/{paymentId}  — Single payment detail
        [HttpGet("{paymentId}")]
        public async Task<ActionResult<TuitionPaymentDto>> GetById(int paymentId)
        {
            var p = await _context.TuitionPayments
                .Include(p => p.Semester)
                .FirstOrDefaultAsync(p => p.PaymentId == paymentId);

            if (p == null) return NotFound("Khong tim thay thong tin hoc phi");

            return Ok(new TuitionPaymentDto
            {
                PaymentId = p.PaymentId,
                Amount = p.Amount,
                PaidAmount = p.PaidAmount,
                Status = p.Status,
                PaymentMethod = p.PaymentMethod,
                TransactionCode = p.TransactionCode,
                DueDate = p.DueDate,
                PaidDate = p.PaidDate,
                Note = p.Note,
                Semester = p.Semester != null ? new SemesterDto
                {
                    SemesterId = p.Semester.SemesterId,
                    SemesterName = p.Semester.SemesterName,
                    StartDate = p.Semester.StartDate,
                    EndDate = p.Semester.EndDate
                } : null
            });
        }

        // POST: api/tuition/{paymentId}/pay  — Simulate payment
        [HttpPost("{paymentId}/pay")]
        public async Task<IActionResult> Pay(int paymentId, [FromBody] PayRequest request)
        {
            var payment = await _context.TuitionPayments.FindAsync(paymentId);
            if (payment == null) return NotFound("Khong tim thay hoc phi");
            if (payment.Status == "Paid") return BadRequest("Hoc phi nay da duoc thanh toan");

            var newPaid = (payment.PaidAmount ?? 0) + request.Amount;
            if (newPaid > payment.Amount) return BadRequest("So tien vuot qua hoc phi can nop");

            payment.PaidAmount = newPaid;
            payment.PaymentMethod = request.PaymentMethod;
            payment.PaidDate = DateTime.Now;
            payment.TransactionCode = request.TransactionCode ?? $"TXN{DateTime.Now:yyyyMMddHHmmss}";
            payment.Note = request.Note;

            if (newPaid >= payment.Amount)
                payment.Status = "Paid";
            else
                payment.Status = "Partial";

            await _context.SaveChangesAsync();
            return Ok(new
            {
                Message = newPaid >= payment.Amount ? "Thanh toan hoc phi thanh cong!" : "Da nop mot phan hoc phi",
                Status = payment.Status,
                PaidAmount = payment.PaidAmount,
                Remaining = payment.Amount - payment.PaidAmount,
                TransactionCode = payment.TransactionCode
            });
        }
    }

    public class PayRequest
    {
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; } = "Cash";
        public string? TransactionCode { get; set; }
        public string? Note { get; set; }
    }
}

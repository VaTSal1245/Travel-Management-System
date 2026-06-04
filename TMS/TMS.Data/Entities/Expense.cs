using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TMS.Data.Entities
{
    public class Expense
    {
        public int ExpenseId { get; set; }

        public int TravelRequestId { get; set; }

        public TravelRequest TravelRequest { get; set; } = null!;

        public int UserId { get; set; }

        public User User { get; set; } = null!;

        public string Category { get; set; } = string.Empty;

        public decimal Amount { get; set; }

        public string? ProofFilePath { get; set; }

        public string Status { get; set; } = "Submitted";

        public string? FinanceComment { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}

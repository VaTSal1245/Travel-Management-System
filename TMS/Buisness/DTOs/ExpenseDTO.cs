using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TMS.Buisness.DTOs
{
    public class ExpenseDTO
    {
        public int ExpenseId { get; set; }
        public int TravelRequestId { get; set; }

        public string Category { get; set; } = string.Empty;
        public decimal Amount { get; set; }

        public IFormFile? ProofFile { get; set; }
        public string? ProofFilePath { get; set; }
        public string? FinanceComment { get; set; }
    }
}

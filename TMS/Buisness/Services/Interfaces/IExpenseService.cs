using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMS.Buisness.DTOs;

namespace TMS.Buisness.Services.Interfaces
{
    public interface IExpenseService
    {
        Task<object> SubmitExpense(int userId, ExpenseDTO dto);

        Task<object> GetMyExpenses(int userId);

        Task<object> GetExpensesByRequest(int travelRequestId);

        Task<object> GetPendingExpenses();

        Task<object> ApproveExpense(int expenseId, int financeUserId, ExpenseDTO dto);

        Task<object> RejectExpense(int expenseId, int financeUserId, ExpenseDTO dto);

        Task<object> MarkReimbursed(int expenseId, int financeUserId);
    }
}

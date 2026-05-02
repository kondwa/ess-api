using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
    public interface ILoanApplicationRepository
    {
        Task<LoanApplication?> GetByIdAsync(Guid id);
        Task AddAsync(LoanApplication application);
        Task SaveChangesAsync();
    }
}

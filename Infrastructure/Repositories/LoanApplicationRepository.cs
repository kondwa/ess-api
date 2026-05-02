using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class LoanApplicationRepository : ILoanApplicationRepository
    {
        private readonly EssDbContext context;
        public LoanApplicationRepository(EssDbContext context)
        {
            this.context = context;
        }
        public async Task AddAsync(LoanApplication application)
        {
            await context.LoanApplications.AddAsync(application);
        }

        public async Task<LoanApplication?> GetByIdAsync(Guid id)
        {
            return await context.LoanApplications.FirstOrDefaultAsync(l => l.Id == id);
        }

        public async Task SaveChangesAsync()
        {
            await context.SaveChangesAsync();
        }
    }
}

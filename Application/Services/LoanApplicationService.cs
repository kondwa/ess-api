using Application.Dtos;
using Application.Interfaces;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class LoanApplicationService
    {
        private readonly ILoanApplicationRepository _repository;

        public LoanApplicationService(ILoanApplicationRepository repository)
        {
            _repository = repository;
        }

        public async Task<Guid> CreateAsync(CreateLoanApplicationRequest request)
        {
            var application = new LoanApplication(
                request.EmployeeId,
                request.Amount,
                request.RepaymentMonths
            );

            await _repository.AddAsync(application);
            await _repository.SaveChangesAsync();

            return application.Id;
        }

        //public async Task SubmitAsync(Guid id)
        //{
        //    var application = await GetApplicationAsync(id);
        //    application.Submit();
        //    await _repository.SaveChangesAsync();
        //}

        //public async Task ApproveAsync(Guid id)
        //{
        //    var application = await GetApplicationAsync(id);
        //    application.MarkAsApproved();
        //    await _repository.SaveChangesAsync();
        //}

        //public async Task RejectAsync(Guid id)
        //{
        //    var application = await GetApplicationAsync(id);
        //    application.MarkAsRejected();
        //    await _repository.SaveChangesAsync();
        //}

        //public async Task CancelAsync(Guid id)
        //{
        //    var application = await GetApplicationAsync(id);
        //    application.Cancel();
        //    await _repository.SaveChangesAsync();
        //}

        //private async Task<LoanApplication> GetApplicationAsync(Guid id)
        //{
        //    return await _repository.GetByIdAsync(id)
        //        ?? throw new InvalidOperationException("Loan application not found.");
        //}
    }
}

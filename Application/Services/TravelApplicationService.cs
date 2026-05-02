using Application.Dtos;
using Application.Interfaces;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class TravelApplicationService
    {
        private readonly ITravelApplicationRepository _repository;

        public TravelApplicationService(ITravelApplicationRepository repository)
        {
            _repository = repository;
        }

        public async Task<Guid> CreateAsync(CreateTravelApplicationRequest request)
        {
            var application = new TravelApplication(
                request.EmployeeId,
                request.Destination,
                request.Purpose,
                request.DepartureDate,
                request.ReturnDate
            );

            await _repository.AddAsync(application);
            await _repository.SaveChangesAsync();

            return application.Id;
        }

        public async Task SubmitAsync(Guid id)
        {
            var application = await GetApplicationAsync(id);
            application.Submit();
            await _repository.SaveChangesAsync();
        }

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

        //private async Task<TravelApplication> GetApplicationAsync(Guid id)
        //{
        //    return await _repository.GetByIdAsync(id)
        //        ?? throw new InvalidOperationException("Travel application not found.");
        //}
    }
}

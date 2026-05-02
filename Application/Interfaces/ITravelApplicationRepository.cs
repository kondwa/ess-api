using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
    public interface ITravelApplicationRepository
    {
        Task<TravelApplication?> GetByIdAsync(Guid id);
        Task AddAsync(TravelApplication application);
        Task SaveChangesAsync();
    }
}

using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class TravelApplicationRepository : ITravelApplicationRepository
    {
        private readonly EssDbContext context;

        public TravelApplicationRepository(EssDbContext context)
        {
            this.context = context;
        }

        public async Task AddAsync(TravelApplication application)
        {
            await context.AddAsync(application);
        }

        public async Task<TravelApplication?> GetByIdAsync(Guid id)
        {
            return await context.TravelApplications.FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task SaveChangesAsync()
        {
            await context.SaveChangesAsync();
        }
    }
}

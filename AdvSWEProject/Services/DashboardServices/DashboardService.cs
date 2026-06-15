using AdvSWEProject.Data;
using AdvSWEProject.DTOs.DashboardDTOs;
using Microsoft.EntityFrameworkCore;

namespace AdvSWEProject.Services.DashboardServices
{
    public class DashboardService:IDashboardService
    {
        private readonly AppDbContext _context;
        public DashboardService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<DashboardDto> GetDashboardAsync()
        {
            var activeMembers = await _context.Members
           .CountAsync(m => m.IsActive);

            var activeTrainers = await _context.Trainers
                .CountAsync(t => t.IsActive);

            var totalRevenue = await _context.Payments
                .Where(p => p.Status == "Completed")
                .SumAsync(p => (double?)p.Amount) ?? 0;

            return new DashboardDto
            {
                ActiveMembers = activeMembers,
                ActiveTrainers = activeTrainers,
                TotalRevenue = totalRevenue
            };
        }
    }
}

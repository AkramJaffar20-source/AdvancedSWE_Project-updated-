using AdvSWEProject.DTOs.DashboardDTOs;

namespace AdvSWEProject.Services.DashboardServices
{
    public interface IDashboardService
    {
        Task<DashboardDto> GetDashboardAsync();
    }
}

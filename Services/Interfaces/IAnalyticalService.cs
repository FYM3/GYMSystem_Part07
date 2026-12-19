using GYMSystem_Part07.ViewModels.Analytical;

namespace GYMSystem_Part07.Services.Interfaces
{
    public interface IAnalyticalService
    {
        Task<AnalyticsViewModel> GetAnalyticalDataAsync(CancellationToken ct = default);

    }
}

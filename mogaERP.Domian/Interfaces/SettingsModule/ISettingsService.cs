using mogaERP.Domain.Contracts.SettingsModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Interfaces.SettingsModule
{
    public interface ISettingsService
    {
        Task<ApiResponse<SystemConfigurationDTO>> GetAsync(
            CancellationToken cancellationToken = default);

        Task<ApiResponse<string>> SaveAsync(
            SystemConfigurationDTO request,
            CancellationToken cancellationToken = default);
    }
}

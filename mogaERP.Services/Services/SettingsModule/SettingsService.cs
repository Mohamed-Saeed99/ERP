using mogaERP.Domain.Contracts.SettingsModule;
using mogaERP.Domain.Interfaces.SettingsModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Services.Services.SettingsModule
{

    public class SettingsService : ISettingsService
    {
        private readonly IUnitOfWork _unitOfWork;

        public SettingsService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<SystemConfigurationDTO>> GetAsync(
            CancellationToken cancellationToken = default)
        {
            try
            {
                var settings = await _unitOfWork.Repository<SystemSetting>()
                    .GetAllAsync(cancellationToken);

                var dict = settings
                    .Where(x => x.IsActive)
                    .ToDictionary(x => x.Key, x => x.Value);

                var response = new SystemConfigurationDTO
                {
                    ShiftRevenueAccountId = GetInt(dict, SystemSettingKey.ShiftRevenueAccountId),
                    MainStoreId = GetInt(dict, SystemSettingKey.MainStoreId),
                    InventoryGainAccountId = GetInt(dict, SystemSettingKey.InventoryGainAccountId),
                    InventoryLossAccountId = GetInt(dict, SystemSettingKey.InventoryLossAccountId),
                    SuppliersAccountId = GetInt(dict, SystemSettingKey.SuppliersAccountId),
                    DoctorsAccountId = GetInt(dict, SystemSettingKey.DoctorsAccountId),
                    RevenueExpenditureAccountId = GetInt(dict, SystemSettingKey.RevenueExpenditureAccountId),
                    Benchmark = GetDecimal(dict, SystemSettingKey.Benchmark)
                };

                return ApiResponse<SystemConfigurationDTO>.Success(AppErrors.Success, response);
            }
            catch
            {
                return ApiResponse<SystemConfigurationDTO>
                    .Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<string>> SaveAsync(
            SystemConfigurationDTO request,
            CancellationToken cancellationToken = default)
        {
            try
            {
                if (request.Benchmark <= 0)
                    return ApiResponse<string>.Failure(AppErrors.TransactionFailed);

                await UpsertAsync(SystemSettingKey.ShiftRevenueAccountId, request.ShiftRevenueAccountId, cancellationToken);
                await UpsertAsync(SystemSettingKey.MainStoreId, request.MainStoreId, cancellationToken);
                await UpsertAsync(SystemSettingKey.InventoryGainAccountId, request.InventoryGainAccountId, cancellationToken);
                await UpsertAsync(SystemSettingKey.InventoryLossAccountId, request.InventoryLossAccountId, cancellationToken);
                await UpsertAsync(SystemSettingKey.SuppliersAccountId, request.SuppliersAccountId, cancellationToken);
                await UpsertAsync(SystemSettingKey.DoctorsAccountId, request.DoctorsAccountId, cancellationToken);
                await UpsertAsync(SystemSettingKey.RevenueExpenditureAccountId, request.RevenueExpenditureAccountId, cancellationToken);
                await UpsertAsync(SystemSettingKey.Benchmark, request.Benchmark, cancellationToken);

                await _unitOfWork.CompleteAsync(cancellationToken);

                return ApiResponse<string>.Success(AppErrors.Success);
            }
            catch
            {
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }

        private async Task UpsertAsync(
            SystemSettingKey key,
            object value,
            CancellationToken cancellationToken)
        {
            var repo = _unitOfWork.Repository<SystemSetting>();
            var stringValue = value.ToString()!;

            var settings = await repo.GetAllAsync(cancellationToken);

            var setting = settings.FirstOrDefault(x =>
                x.Key == key.ToString() &&
                !x.IsDeleted);

            if (setting == null)
            {
                setting = new SystemSetting
                {
                    Key = key.ToString(),
                    Value = stringValue,
                    IsActive = true
                };

                await repo.AddAsync(setting, cancellationToken);
            }
            else
            {
                setting.Value = stringValue;
                repo.Update(setting);
            }
        }

        // Helpers
        private static int GetInt(Dictionary<string, string> dict, SystemSettingKey key)
            => dict.TryGetValue(key.ToString(), out var v) ? int.Parse(v) : 0;

        private static decimal GetDecimal(Dictionary<string, string> dict, SystemSettingKey key)
            => dict.TryGetValue(key.ToString(), out var v) ? decimal.Parse(v) : 0m;
    }

}

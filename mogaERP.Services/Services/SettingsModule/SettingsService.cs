using mogaERP.Domain.Contracts.SettingsModule;
using mogaERP.Domain.Interfaces.SettingsModule;
namespace mogaERP.Services.Services.SettingsModule
{

    public class SettingsService : ISettingsService
    {
        private readonly IUnitOfWork _unitOfWork;

        public SettingsService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<SystemConfigurationDTO>> GetAsync(CancellationToken cancellationToken = default)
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
                    OperatingExpensesAccountId = GetInt(dict, SystemSettingKey.OperatingExpensesAccountId),
                    WageExpensesAccountId = GetInt(dict, SystemSettingKey.WageExpensesAccountId),
                    ProductionStoreAccountId = GetInt(dict, SystemSettingKey.ProductionStoreAccountId),
                    COGSAccountId = GetInt(dict, SystemSettingKey.COGSAccountId),
                    COGSReturnAccountId = GetInt(dict, SystemSettingKey.COGSReturnAccountId),
                    MainStoreId = GetInt(dict, SystemSettingKey.MainStoreId),
                    InventoryGainAccountId = GetInt(dict, SystemSettingKey.InventoryGainAccountId),
                    InventoryLossAccountId = GetInt(dict, SystemSettingKey.InventoryLossAccountId),
                    SuppliersAccountId = GetInt(dict, SystemSettingKey.SuppliersAccountId),
                    ClientsAccountId = GetInt(dict, SystemSettingKey.ClientsAccountId),
                    RevenueExpenditureAccountId = GetInt(dict, SystemSettingKey.RevenueExpenditureAccountId),
                    SalesReturnAccountId = GetInt(dict, SystemSettingKey.SalesReturnAccountId),
                    VATReturnAccountId = GetInt(dict, SystemSettingKey.VATReturnAccountId),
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

        public async Task<ApiResponse<string>> SaveAsync(SystemConfigurationDTO request,CancellationToken cancellationToken = default)
        {
            try
            {
                if (request.Benchmark <= 0)
                    return ApiResponse<string>.Failure(AppErrors.TransactionFailed);

                await UpsertAsync(SystemSettingKey.OperatingExpensesAccountId, request.OperatingExpensesAccountId, cancellationToken);
                await UpsertAsync(SystemSettingKey.WageExpensesAccountId, request.WageExpensesAccountId, cancellationToken);
                await UpsertAsync(SystemSettingKey.ProductionStoreAccountId, request.ProductionStoreAccountId, cancellationToken);
                await UpsertAsync(SystemSettingKey.COGSAccountId, request.COGSAccountId, cancellationToken);
                await UpsertAsync(SystemSettingKey.COGSReturnAccountId, request.COGSReturnAccountId, cancellationToken);

                await UpsertAsync(SystemSettingKey.MainStoreId, request.MainStoreId, cancellationToken);

                await UpsertAsync(SystemSettingKey.InventoryGainAccountId, request.InventoryGainAccountId, cancellationToken);
                await UpsertAsync(SystemSettingKey.InventoryLossAccountId, request.InventoryLossAccountId, cancellationToken);

                await UpsertAsync(SystemSettingKey.SuppliersAccountId, request.SuppliersAccountId, cancellationToken);
                await UpsertAsync(SystemSettingKey.ClientsAccountId, request.ClientsAccountId, cancellationToken);

                await UpsertAsync(SystemSettingKey.RevenueExpenditureAccountId, request.RevenueExpenditureAccountId, cancellationToken);

                await UpsertAsync(SystemSettingKey.SalesReturnAccountId, request.SalesReturnAccountId, cancellationToken);
                await UpsertAsync(SystemSettingKey.VATReturnAccountId, request.VATReturnAccountId, cancellationToken);

                await UpsertAsync(SystemSettingKey.Benchmark, request.Benchmark, cancellationToken);

                await _unitOfWork.CompleteAsync(cancellationToken);

                return ApiResponse<string>.Success(AppErrors.Success);
            }
            catch
            {
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }

        private async Task UpsertAsync(SystemSettingKey key,object value,CancellationToken cancellationToken)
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

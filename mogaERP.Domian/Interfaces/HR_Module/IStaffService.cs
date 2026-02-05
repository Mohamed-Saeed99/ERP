using mogaERP.Domain.Contracts.HR.Staff;
using mogaERP.Domain.Enums.Permissions;
using mogaERP.Domain.Wrappers;

namespace mogaERP.Domain.Interfaces.HR_Module;

public interface IStaffService
{
    Task<ApiResponse<string>> CreateAsync(StaffRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<StaffResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ApiResponse<StaffResponse>> GetStaffProfileByUserIdAsync(string userLoginId, CancellationToken cancellationToken = default);
    Task<ApiResponse<PagedResponse<StaffListResponse>>> GetAllAsync(SearchRequest searchRequest, CancellationToken cancellationToken = default);
    Task<ApiResponse<string>> UpdateAsync(int id, StaffRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken cancellationToken);
    Task<ApiResponse<string>> InActiveStaffAsync(int id, CancellationToken cancellationToken = default);

    Task<ApiResponse<string>> ActiveStaffAsync(int id, CancellationToken cancellationToken = default);

    Task<ApiResponse<string>> SuspendedStaffAsync(int id, CancellationToken cancellationToken = default);

    Task<ApiResponse<string>> OnLeaveStaffAsync(int id, CancellationToken cancellationToken = default);
    Task<ApiResponse<StaffCountsResponse>> GetStaffCountsAsync(CancellationToken cancellationToken = default);
    Task<ApiResponse<string>> AssignFeaturesAsync(string userId, IEnumerable<AppFeature> features, CancellationToken cancellationToken);
    Task<ApiResponse<List<UserLookupResponse>>> GetUsersForPermissionsAsync(CancellationToken cancellationToken);
    Task<ApiResponse<List<string>>> GetUserFeaturesAsync(string userId, CancellationToken cancellationToken);
}

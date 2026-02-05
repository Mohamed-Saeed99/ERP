using mogaERP.Domain.Contracts.HR.Staff;
using mogaERP.Domain.Enums.Permissions;
using mogaERP.Domain.Interfaces.HR_Module;

namespace mogaERP.API.Controllers;
public class StaffController(IStaffService staffService) : BaseApiController
{
    private readonly IStaffService _staffService = staffService;

    [HttpPost]
    public async Task<IActionResult> CreateStaff([FromForm] StaffRequest request, CancellationToken cancellationToken)
    {
        var result = await _staffService.CreateAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateStaff(int id, [FromForm] StaffRequest request, CancellationToken cancellationToken)
    {
        var result = await _staffService.UpdateAsync(id, request, cancellationToken);
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetStaff(int id, CancellationToken cancellationToken)
    {
        var result = await _staffService.GetByIdAsync(id, cancellationToken);
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }

    [HttpGet("profile/{userId}")]
    public async Task<IActionResult> GetStaffProfile(string userId, CancellationToken cancellationToken)
    {
        var result = await _staffService.GetStaffProfileByUserIdAsync(userId, cancellationToken);
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }

    [HttpGet("")]
    public async Task<IActionResult> GetAllStaff([FromQuery] SearchRequest searchRequest, CancellationToken cancellationToken)
    {
        var result = await _staffService.GetAllAsync(searchRequest, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpGet("counts")]
    public async Task<IActionResult> GetStaffCounts(CancellationToken cancellationToken)
    {
        var result = await _staffService.GetStaffCountsAsync(cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPut("inActive/{id}")]
    public async Task<IActionResult> InActiveStaff(int id, CancellationToken cancellationToken)
    {
        var result = await _staffService.InActiveStaffAsync(id, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPut("active/{id}")]
    public async Task<IActionResult> ActivateStaff(int id, CancellationToken cancellationToken)
    {
        var result = await _staffService.ActiveStaffAsync(id, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPut("onLeave/{id}")]
    public async Task<IActionResult> OnLeaveStaff(int id, CancellationToken cancellationToken)
    {
        var result = await _staffService.OnLeaveStaffAsync(id, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPut("suspended/{id}")]
    public async Task<IActionResult> SuspendedStaff(int id, CancellationToken cancellationToken)
    {
        var result = await _staffService.SuspendedStaffAsync(id, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteStaff(int id, CancellationToken cancellationToken)
    {
        var result = await _staffService.DeleteAsync(id, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPut("users/{userId}/features")]
    public async Task<IActionResult> AssignUserFeatures(string userId, [FromBody] IEnumerable<AppFeature> features, CancellationToken cancellationToken)
    {
        var result = await _staffService.AssignFeaturesAsync(userId, features, cancellationToken);

        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpGet("users")]
    public async Task<IActionResult> GetUsersForPermissions(CancellationToken cancellationToken)
    {
        var result = await _staffService.GetUsersForPermissionsAsync(cancellationToken);

        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
    [HttpGet("users/{userId}/features")]
    public async Task<IActionResult> GetUserFeatures(string userId, CancellationToken cancellationToken)
    {
        var result = await _staffService.GetUserFeaturesAsync(userId, cancellationToken);

        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}

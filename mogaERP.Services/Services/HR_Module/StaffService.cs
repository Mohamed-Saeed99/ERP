using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using mogaERP.Domain.Common;
using mogaERP.Domain.Contracts.HR.Staff;
using mogaERP.Domain.Enums.Permissions;
using mogaERP.Domain.Interfaces.HR_Module;

namespace mogaERP.Services.Services.HR_Module;
public class StaffService(
    IUnitOfWork unitOfWork,
    ILogger<StaffService> logger,
    IFileService fileService,
    UserManager<ApplicationUser> userManager) : IStaffService
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly ILogger<StaffService> _logger = logger;
    private readonly IFileService _fileService = fileService;
    private readonly UserManager<ApplicationUser> _userManager = userManager;

    public async Task<ApiResponse<string>> CreateAsync(StaffRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            if (!Enum.TryParse(request.Status, true, out StaffStatus status))
                return ApiResponse<string>.Failure(new ErrorModel("الحالة غير صحيحة", AppStatusCode.Failed));

            if (!Enum.TryParse(request.Gender, true, out Gender gender))
                return ApiResponse<string>.Failure(new ErrorModel("النوع غير صحيح", AppStatusCode.Failed));

            if (!Enum.TryParse(request.JobType, true, out JobTypes jobType))
                return ApiResponse<string>.Failure(new ErrorModel("المستوى الوظيفي غير صحيح", AppStatusCode.Failed));

            if (!Enum.TryParse(request.MaritalStatus, true, out MaritalStatus maritalStatus))
                return ApiResponse<string>.Failure(new ErrorModel("الحالة الاجتماعية غير صحيحة", AppStatusCode.Failed));

            if (!Enum.TryParse(request.Role, true, out UserRole userRole))
                return ApiResponse<string>.Failure(new ErrorModel("الدور الوظيفي غير صحيح", AppStatusCode.Failed));

            var jobDepartment = await _unitOfWork
                .Repository<JobDepartment>()
                .GetByIdAsync(request.JobDepartmentId, cancellationToken);

            if (jobDepartment == null)
                return ApiResponse<string>.Failure(new ErrorModel("القسم غير موجود", AppStatusCode.NotFound));

            var systemDepartment = jobDepartment.SystemDepartment;

            var exists = await _unitOfWork.Repository<Staff>()
                .AnyAsync(s => s.Email == request.Email, cancellationToken);

            if (exists)
                return ApiResponse<string>.Failure(
                    new ErrorModel("يوجد موظف بنفس البريد الإلكتروني", AppStatusCode.Conflict));

            var taxDeduction = request.BasicSalary * (request.Tax / 100m);
            var insuranceDeduction = request.BasicSalary * (request.Insurance / 100m);
            var totalDeductions = taxDeduction + insuranceDeduction;
            var netSalary = request.BasicSalary - totalDeductions + request.Allowances;

            var staff = new Staff
            {
                FullName = request.FullName.Trim(),
                Code = request.Code?.Trim(),
                Email = request.Email.Trim(),
                PhoneNumber = request.PhoneNumber.Trim(),
                HireDate = request.HireDate,
                Status = status,
                NationalId = request.NationalId?.Trim(),
                MaritalStatus = maritalStatus,
                Address = request.Address?.Trim(),
                Gender = gender,
                Notes = request.Notes?.Trim(),
                IsAuthorized = request.IsAuthorized,

                JobTitleId = request.JobTitleId,
                JobType = jobType,
                JobDepartmentId = request.JobDepartmentId,
                BranchId = request.BranchId,

                BasicSalary = request.BasicSalary,
                Tax = request.Tax,
                Insurance = request.Insurance,
                Allowances = request.Allowances,
                AnnualDays = request.AnnualDays,
                VisaCode = request.VisaCode?.Trim(),
                BirthDate = request.BirthDate,

                NetSalary = netSalary,
                Deductions = totalDeductions
            };

            if (request.Avatar != null)
            {
                staff.AvatarPath =
                    await _fileService.UploadFileAsync(request.Avatar, "staff/avatars");
            }

            await _unitOfWork.Repository<Staff>().AddAsync(staff, cancellationToken);
            await _unitOfWork.CompleteAsync(cancellationToken);

            if (request.Files?.Any() == true)
            {
                foreach (var file in request.Files)
                {
                    var url = await _fileService.UploadFileAsync(file, "staff");
                    await _unitOfWork.Repository<StaffAttachments>().AddAsync(
                        new StaffAttachments
                        {
                            StaffId = staff.Id,
                            FileUrl = url
                        }, cancellationToken);
                }

                await _unitOfWork.CompleteAsync(cancellationToken);
            }

            if (request.IsAuthorized && !string.IsNullOrWhiteSpace(request.UserName))
            {
                ApplicationUser user = await _userManager.FindByNameAsync(request.UserName);

                if (user == null)
                {
                    user = new ApplicationUser
                    {
                        UserName = request.UserName,
                        Email = request.Email,
                        Name = request.FullName,
                        IsActive = true
                    };

                    var createUser = await _userManager.CreateAsync(user, request.Password);
                    if (!createUser.Succeeded)
                        throw new Exception(string.Join("; ",
                            createUser.Errors.Select(e => e.Description)));

                    await _userManager.AddToRoleAsync(user, DefaultRoles.Employee.Name);
                }
                else
                {
                    user.Email = request.Email;
                    user.Name = request.FullName;
                    user.IsActive = true;

                    if (!string.IsNullOrWhiteSpace(request.Password))
                    {
                        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                        await _userManager.ResetPasswordAsync(user, token, request.Password);
                    }
                }

                user.Role = userRole;

                var userPageRepo = _unitOfWork.Repository<UserPage>();

                var oldPages = await userPageRepo
                    .Query(p => p.UserId == user.Id)
                    .ToListAsync(cancellationToken);

                if (oldPages.Any())
                    userPageRepo.RemoveRange(oldPages);

                AppPage[] pages = DepartmentPages.Map[systemDepartment];

                foreach (var page in pages)
                {
                    await userPageRepo.AddAsync(
                        new UserPage { UserId = user.Id, Page = page },
                        cancellationToken);
                }

                await _userManager.UpdateAsync(user);

                staff.UserLoginId = user.Id;
                _unitOfWork.Repository<Staff>().Update(staff);

                await _unitOfWork.CompleteAsync(cancellationToken);
            }

            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return ApiResponse<string>.Success(ErrorModel.None, staff.Id.ToString());
        }
            catch (Exception ex)
            {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            _logger.LogError(ex, "Error creating staff");

            return ApiResponse<string>.Failure(
                new ErrorModel(ex.Message, AppStatusCode.Failed));
        }
    }

    public async Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        try
        {
            var staff = await _unitOfWork.Repository<Staff>().GetByIdAsync(id, cancellationToken);

            if (staff == null)
                return ApiResponse<string>.Failure(AppErrors.NotFound);

            staff.IsDeleted = true;

            _unitOfWork.Repository<Staff>().Update(staff);

            await _unitOfWork.CompleteAsync(cancellationToken);

            return ApiResponse<string>.Success(AppErrors.DeleteSuccess);
        }
        catch (Exception)
        {
            return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
        }
    }

    public async Task<ApiResponse<PagedResponse<StaffListResponse>>> GetAllAsync(SearchRequest searchRequest, CancellationToken cancellationToken = default)
    {
        try
        {
            var spec = new StaffSpecification(searchRequest);

            var staff = await _unitOfWork.Repository<Staff>().ListAsync(spec, cancellationToken);

            var countSpec = new StaffSpecification(searchRequest);
            countSpec.DisablePagination();
            var totalCount = await _unitOfWork.Repository<Staff>().CountBySpecAsync(countSpec, cancellationToken);

            var staffResponses = staff.Select(s => new StaffListResponse
            {
                Id = s.Id,
                FullName = s.FullName,
                UserId = s.UserLoginId,
                Status = s.Status.ToString(),
                JobTitleId = s.JobTitleId,
                JobTitleName = s.JobTitle?.Name,
                JobDepartmentId = s.JobDepartmentId,
                JobDepartmentName = s.JobDepartment?.Name,

            }).ToList();

            var pagedResponse = new PagedResponse<StaffListResponse>(staffResponses, totalCount, searchRequest.PageNumber, searchRequest.PageSize);

            return ApiResponse<PagedResponse<StaffListResponse>>.Success(AppErrors.Success, pagedResponse);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all staff members");
            return ApiResponse<PagedResponse<StaffListResponse>>.Failure(AppErrors.TransactionFailed);
        }
    }

    public async Task<ApiResponse<StaffResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            var spec = new StaffSpecification(id);
            var staff = await _unitOfWork.Repository<Staff>().GetEntityWithSpecAsync(spec, cancellationToken);

            if (staff == null)
                return ApiResponse<StaffResponse>.Failure(AppErrors.NotFound);

            var response = new StaffResponse
            {
                Id = staff.Id,
                FullName = staff.FullName,
                Code = staff.Code,
                Email = staff.Email,
                PhoneNumber = staff.PhoneNumber,
                HireDate = staff.HireDate,
                Status = staff.Status.ToString(),
                NationalId = staff.NationalId,
                MaritalStatus = staff.MaritalStatus?.ToString(),
                Address = staff.Address,
                Gender = staff.Gender.ToString(),
                Notes = staff.Notes,
                AttachmentsUrls = staff.StaffAttachments?.Select(a => a.FileUrl).ToList() ?? [],
                IsAuthorized = staff.IsAuthorized,
                JobTitleId = staff.JobTitleId,
                JobTitleName = staff.JobTitle?.Name,
                JobDepartmentName = staff.JobDepartment?.Name,
                JobLevelName = staff.JobLevel?.Name,
                JobLevelId = staff.JobLevelId,
                JobDepartmentId = staff.JobDepartmentId,
                BranchId = staff.BranchId,
                //Role = staff?.UserLogin.Role.ToString(),
                BranchName = staff.Branch?.Name,
                AnnualDays = staff.AnnualDays,
                Tax = staff.Tax,
                Insurance = staff.Insurance,
                VisaCode = staff.VisaCode,
                Allowances = staff.Allowances,
                CreatedById = staff.CreatedById,
                CreatedBy = staff.CreatedBy?.UserName,
                CreatedOn = staff.CreatedOn,
                UpdatedById = staff.UpdatedById,
                UpdatedBy = staff.UpdatedBy?.UserName,
                UpdatedOn = staff.UpdatedOn,
                BasicSalary = staff.BasicSalary,
                BirthDate = staff.BirthDate,
                NetSalary = staff.NetSalary,
                Deductions = staff.Deductions,
                AvatarPath = staff.AvatarPath,
                Rate = staff.Rate,
                ResignationDate = staff.ResignationDate,
            };

            return ApiResponse<StaffResponse>.Success(AppErrors.Success, response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting staff member {Id}", id);
            return ApiResponse<StaffResponse>.Failure(AppErrors.TransactionFailed);
        }
    }

    public async Task<ApiResponse<StaffResponse>> GetStaffProfileByUserIdAsync(string userLoginId, CancellationToken cancellationToken)
    {
        try
        {
            var spec = new StaffSpecification(userLoginId);
            var staff = await _unitOfWork.Repository<Staff>().GetEntityWithSpecAsync(spec);

            if (staff == null)
                return ApiResponse<StaffResponse>.Failure(AppErrors.NotFound);

            var response = new StaffResponse
            {
                Id = staff.Id,
                FullName = staff.FullName,
                Code = staff.Code,
                Email = staff.Email,
                PhoneNumber = staff.PhoneNumber,
                HireDate = staff.HireDate,
                Status = staff.Status.ToString(),
                NationalId = staff.NationalId,
                MaritalStatus = staff.MaritalStatus?.ToString(),
                Address = staff.Address,
                Gender = staff.Gender.ToString(),
                Notes = staff.Notes,
                AttachmentsUrls = staff.StaffAttachments?.Select(a => a.FileUrl).ToList() ?? [],
                IsAuthorized = staff.IsAuthorized,
                JobTitleId = staff.JobTitleId,
                JobTitleName = staff.JobTitle?.Name,
                JobDepartmentName = staff.JobDepartment?.Name,
                JobLevelName = staff.JobLevel?.Name,
                JobLevelId = staff.JobLevelId,
                JobDepartmentId = staff.JobDepartmentId,
                BranchId = staff.BranchId,
                BranchName = staff.Branch?.Name,
                AnnualDays = staff.AnnualDays,
                Tax = staff.Tax,
                Insurance = staff.Insurance,
                VisaCode = staff.VisaCode,
                Allowances = staff.Allowances,
                CreatedById = staff.CreatedById,
                CreatedBy = staff.CreatedBy?.UserName,
                CreatedOn = staff.CreatedOn,
                UpdatedById = staff.UpdatedById,
                UpdatedBy = staff.UpdatedBy?.UserName,
                UpdatedOn = staff.UpdatedOn,
                BasicSalary = staff.BasicSalary,
                BirthDate = staff.BirthDate,
                NetSalary = staff.NetSalary,
                Deductions = staff.Deductions,
                ResignationDate = staff.ResignationDate,
                Rate = staff.Rate,
                AvatarPath = staff.AvatarPath,
            };

            return ApiResponse<StaffResponse>.Success(AppErrors.Success, response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting staff profile by user login ID: {UserLoginId}", userLoginId);
            return ApiResponse<StaffResponse>.Failure(AppErrors.TransactionFailed);
        }
    }

    public async Task<ApiResponse<StaffCountsResponse>> GetStaffCountsAsync(CancellationToken cancellationToken = default)
    {
        var jobTitleCounts = await _unitOfWork.Repository<Staff>()
        .Query()
        .Include(s => s.JobTitle)
        .GroupBy(s => s.JobTitle.Name)
        .Select(g => new { JobTitleName = g.Key, Count = g.Count() })
        .ToDictionaryAsync(x => x.JobTitleName, x => x.Count, cancellationToken);

        var response = new StaffCountsResponse
        {
            JobTitleCounts = jobTitleCounts
        };

        return ApiResponse<StaffCountsResponse>.Success(AppErrors.Success, response);
    }

    public async Task<ApiResponse<string>> InActiveStaffAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            var staff = await _unitOfWork.Repository<Staff>().GetByIdAsync(id, cancellationToken);
            if (staff == null || staff.IsDeleted)
                return ApiResponse<string>.Failure(new ErrorModel("Staff not found.", AppStatusCode.NotFound));

            if (staff.Status == StaffStatus.Inactive)
                return ApiResponse<string>.Failure(new ErrorModel("Staff is already inactive.", AppStatusCode.Failed));

            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            staff.Status = StaffStatus.Inactive;


            _unitOfWork.Repository<Staff>().Update(staff);
            await _unitOfWork.CompleteAsync(cancellationToken);

            await _unitOfWork.CommitTransactionAsync(cancellationToken);
            return ApiResponse<string>.Success(ErrorModel.None, staff.Id.ToString());
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            _logger.LogError(ex, "Error deactivating staff {Id}", id);
            return ApiResponse<string>.Failure(new ErrorModel("Failed to deactivate staff.", AppStatusCode.Failed));
        }
    }
    public async Task<ApiResponse<string>> ActiveStaffAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            var staff = await _unitOfWork.Repository<Staff>().GetByIdAsync(id, cancellationToken);
            if (staff == null || staff.IsDeleted)
                return ApiResponse<string>.Failure(new ErrorModel("Staff not found.", AppStatusCode.NotFound));

            if (staff.Status == StaffStatus.Active)
                return ApiResponse<string>.Failure(new ErrorModel("Staff is already active.", AppStatusCode.Failed));

            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            staff.Status = StaffStatus.Active;
            staff.ResignationDate = null;


            _unitOfWork.Repository<Staff>().Update(staff);
            await _unitOfWork.CompleteAsync(cancellationToken);

            await _unitOfWork.CommitTransactionAsync(cancellationToken);
            return ApiResponse<string>.Success(ErrorModel.None, staff.Id.ToString());
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            _logger.LogError(ex, "Error activating staff {Id}", id);
            return ApiResponse<string>.Failure(new ErrorModel("Failed to activate staff.", AppStatusCode.Failed));
        }
    }

    public async Task<ApiResponse<string>> OnLeaveStaffAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            var staff = await _unitOfWork.Repository<Staff>().GetByIdAsync(id, cancellationToken);
            if (staff == null || staff.IsDeleted)
                return ApiResponse<string>.Failure(new ErrorModel("Staff not found.", AppStatusCode.NotFound));

            if (staff.Status == StaffStatus.OnLeave)
                return ApiResponse<string>.Failure(new ErrorModel("Staff is already onLeave.", AppStatusCode.Failed));

            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            staff.Status = StaffStatus.OnLeave;
            staff.ResignationDate = DateTime.UtcNow;
            staff.JobTitleId = null;
            staff.JobLevelId = null;
            staff.JobDepartmentId = null;
            staff.BranchId = null;


            _unitOfWork.Repository<Staff>().Update(staff);
            await _unitOfWork.CompleteAsync(cancellationToken);

            await _unitOfWork.CommitTransactionAsync(cancellationToken);
            return ApiResponse<string>.Success(ErrorModel.None, staff.Id.ToString());
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            _logger.LogError(ex, "Error onleaving staff {Id}", id);
            return ApiResponse<string>.Failure(new ErrorModel("Failed to onleave staff.", AppStatusCode.Failed));
        }
    }

    public async Task<ApiResponse<string>> SuspendedStaffAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            var staff = await _unitOfWork.Repository<Staff>().GetByIdAsync(id, cancellationToken);
            if (staff == null || staff.IsDeleted)
                return ApiResponse<string>.Failure(new ErrorModel("Staff not found.", AppStatusCode.NotFound));

            if (staff.Status == StaffStatus.Suspended)
                return ApiResponse<string>.Failure(new ErrorModel("Staff is already suspended.", AppStatusCode.Failed));

            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            staff.Status = StaffStatus.Suspended;
            staff.ResignationDate = DateTime.UtcNow;
            staff.JobTitleId = null;
            staff.JobLevelId = null;
            staff.JobDepartmentId = null;
            staff.BranchId = null;


            _unitOfWork.Repository<Staff>().Update(staff);
            await _unitOfWork.CompleteAsync(cancellationToken);

            await _unitOfWork.CommitTransactionAsync(cancellationToken);
            return ApiResponse<string>.Success(ErrorModel.None, staff.Id.ToString());
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            _logger.LogError(ex, "Error Suspending staff {Id}", id);
            return ApiResponse<string>.Failure(new ErrorModel("Failed to Suspended staff.", AppStatusCode.Failed));
        }
    }

    public async Task<ApiResponse<string>> UpdateAsync(int id, StaffRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            var staff = await _unitOfWork.Repository<Staff>().GetByIdAsync(id, cancellationToken);
            if (staff == null || staff.IsDeleted)
                return ApiResponse<string>.Failure(new ErrorModel("Staff not found.", AppStatusCode.NotFound));

            var status = Enum.Parse<StaffStatus>(request.Status, true);
            var gender = Enum.Parse<Gender>(request.Gender, true);
            var maritalStatus = Enum.Parse<MaritalStatus>(request.MaritalStatus, true);

            // Update staff properties
            staff.FullName = request.FullName.Trim();
            staff.Code = request.Code?.Trim();
            staff.Email = request.Email.Trim();
            staff.PhoneNumber = request.PhoneNumber.Trim();
            staff.HireDate = request.HireDate;
            staff.Status = status;
            staff.NationalId = request.NationalId?.Trim();
            staff.MaritalStatus = maritalStatus;
            staff.Address = request.Address?.Trim();
            staff.Gender = gender;
            staff.Notes = request.Notes?.Trim();
            staff.IsAuthorized = request.IsAuthorized;
            staff.JobTitleId = request.JobTitleId;
            //staff.JobTypeId = request.JobTypeId;
            //staff.JobLevelId = request.JobLevelId;
            staff.JobDepartmentId = request.JobDepartmentId;
            staff.BranchId = request.BranchId;
            staff.BasicSalary = request.BasicSalary;
            staff.Tax = request.Tax;
            staff.Insurance = request.Insurance;
            staff.AnnualDays = request.AnnualDays;
            staff.VisaCode = request.VisaCode?.Trim();
            staff.Allowances = request.Allowances;

            staff.NetSalary = request.BasicSalary
                          - (request.BasicSalary * (request.Tax / 100))
                          - (request.BasicSalary * (request.Insurance / 100))
                          + (request.Allowances);

            staff.Deductions = (request.BasicSalary * (request.Tax / 100))
                              + (request.BasicSalary * (request.Insurance / 100));

            // Handle avatar upload if provided (delete pervious and add new avatar)
            if (request.Avatar != null)
            {
                if (!string.IsNullOrWhiteSpace(staff.AvatarPath))
                {
                    await _fileService.DeleteFileAsync(staff.AvatarPath);
                }

                var avatarPath = await _fileService.UploadFileAsync(request.Avatar, "staff/avatars");
                staff.AvatarPath = avatarPath;
            }


            _unitOfWork.Repository<Staff>().Update(staff);
            await _unitOfWork.CompleteAsync(cancellationToken);

            // Handle attachments
            if (staff.StaffAttachments != null && staff.StaffAttachments.Count > 0)
            {
                _unitOfWork.Repository<StaffAttachments>().RemoveRange(staff.StaffAttachments);
            }

            var newAttachments = new List<StaffAttachments>();
            foreach (var file in request.Files)
            {
                if (file.Length > 0)
                {
                    var fileUrl = await _fileService.UploadFileAsync(file, "staff");
                    newAttachments.Add(new StaffAttachments
                    {
                        FileUrl = fileUrl,
                        StaffId = staff.Id
                    });
                }
            }
            await _unitOfWork.Repository<StaffAttachments>().AddRangeAsync(newAttachments, cancellationToken);

            await _unitOfWork.CommitTransactionAsync(cancellationToken);
            return ApiResponse<string>.Success(ErrorModel.None, staff.Id.ToString());
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            _logger.LogError(ex, "Error updating staff {Id}", id);
            return ApiResponse<string>.Failure(new ErrorModel("Failed to update staff.", AppStatusCode.Failed));
        }
    }

    public async Task<ApiResponse<string>> AssignFeaturesAsync(string userId, IEnumerable<AppFeature> features, CancellationToken cancellationToken)
    {
        try
        {
            var userExists = await _unitOfWork
                .Repository<ApplicationUser>()
                .AnyAsync(u => u.Id == userId, cancellationToken);

            if (!userExists)
                return ApiResponse<string>.Failure(
                    new ErrorModel("المستخدم غير موجود", AppStatusCode.NotFound));

            if (features == null || !features.Any())
                return ApiResponse<string>.Failure(
                    new ErrorModel("يجب اختيار صلاحية واحدة على الأقل", AppStatusCode.Failed));

            var invalidFeatures = features
                .Where(f => !Enum.IsDefined(typeof(AppFeature), f))
                .ToList();

            if (invalidFeatures.Any())
                return ApiResponse<string>.Failure(
                    new ErrorModel("يوجد صلاحيات غير صحيحة", AppStatusCode.Failed));

            var repo = _unitOfWork.Repository<UserFeature>();

            var old = await repo.Query(x => x.UserId == userId)
                .ToListAsync(cancellationToken);

            if (old.Any())
                repo.RemoveRange(old);

            foreach (var feature in features.Distinct())
            {
                await repo.AddAsync(new UserFeature
                {
                    UserId = userId,
                    Feature = feature
                }, cancellationToken);
            }

            await _unitOfWork.CompleteAsync(cancellationToken);

            return ApiResponse<string>.Success(AppErrors.Success);
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            return ApiResponse<string>.Failure(
                new ErrorModel("فشل تحديث صلاحيات المستخدم", AppStatusCode.Failed));
        }
    }

    public async Task<ApiResponse<List<UserLookupResponse>>> GetUsersForPermissionsAsync(CancellationToken cancellationToken)
    {
        var users = await _unitOfWork.Repository<Staff>()
            .Query(s => s.UserLoginId != null)
            .Include(s => s.UserLogin)
            .Select(s => new UserLookupResponse
            {
                UserId = s.UserLogin!.Id,
                FullName = s.FullName,
                DepartmentName = s.JobDepartment.Name
            })
            .OrderBy(x => x.FullName)
            .ToListAsync(cancellationToken);

        return ApiResponse<List<UserLookupResponse>>.Success(AppErrors.Success, users);
    }

    public async Task<ApiResponse<List<string>>> GetUserFeaturesAsync(string userId, CancellationToken cancellationToken)
    {
        var user = await _userManager.Users
            .Include(u => u.Features)
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

        if (user == null)
            return ApiResponse<List<string>>.Failure(
                new ErrorModel("المستخدم غير موجود", AppStatusCode.NotFound));

        var features = user.Features.Select(f => f.Feature.ToString()).ToList();

        return ApiResponse<List<string>>.Success(AppErrors.Success, features);
    }

    public static class DepartmentPages
    {
        public static readonly Dictionary<SystemDepartment, AppPage[]> Map =
            new()
            {
                [SystemDepartment.Finance] = new[]
                {
                AppPage.Finance,
                AppPage.Reports,
                AppPage.TaskManagement
                },

                [SystemDepartment.Inventory] = new[]
                {
                AppPage.Purchases,
                AppPage.Inventory,
                AppPage.TaskManagement
                },

                [SystemDepartment.Sales] = new[]
                {
                AppPage.Sales,
                AppPage.CRM,
                AppPage.Reports,
                AppPage.TaskManagement
                },

                [SystemDepartment.HR] = new[]
                {
                AppPage.HR,
                AppPage.Reports,
                AppPage.TaskManagement
                },

                [SystemDepartment.CRM] = new[]
                {
                AppPage.CRM,
                AppPage.Reports,
                AppPage.TaskManagement
                },

                [SystemDepartment.Manufacturing] = new[]
                {
                AppPage.Manufacturing,
                AppPage.Inventory,
                AppPage.Reports,
                AppPage.TaskManagement
                },

                [SystemDepartment.Admin] = Enum.GetValues<AppPage>()
            };
    }

}

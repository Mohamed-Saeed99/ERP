using Microsoft.AspNetCore.Identity;
using mogaERP.Domain.Contracts.Auth;
using mogaERP.Domain.Entities;
using mogaERP.Domain.Interfaces.Auth;
using mogaERP.Domain.Wrappers;

namespace mogaERP.Services.Services.Auth;
public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IJwtProvider _jwtProvider;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IJwtProvider jwtProvider,
        RoleManager<IdentityRole> roleManager

        )
    {
        _userManager = userManager;
        _jwtProvider = jwtProvider;
        _roleManager = roleManager;
        _signInManager = signInManager;
    }

    public async Task<ApiResponse<AuthResponse>> LoginAsync(LoginUserRequest request, CancellationToken cancellationToken)
    {
        var user = await _userManager.Users
            .Include(u => u.Pages)
            .Include(s => s.Features)
            .FirstOrDefaultAsync(u => u.UserName == request.UserName, cancellationToken);

        if (user == null)
            return ApiResponse<AuthResponse>.Failure(AppErrors.InvalidCredentials);

        var result = await _signInManager.PasswordSignInAsync(
            user, request.Password, false, false);

        if (!result.Succeeded)
            return ApiResponse<AuthResponse>.Failure(AppErrors.InvalidCredentials);

        var (token, expiresIn) = _jwtProvider.GenerateToken(user);

        var response = new AuthResponse
        {
            UserId = user.Id,
            UserName = user.UserName,
            FullName = user.Name,
            Token = token,
            ExpiresIn = expiresIn,

            Role = GetEnumName(user.Role),

            Features = user.Features
                .SelectMany(f => GetFlags(f.Feature))
                .Distinct()
                .ToList(),

            Pages = user.Pages
                .SelectMany(p => GetFlags(p.Page))
                .Distinct()
                .ToList()
        };

        return ApiResponse<AuthResponse>.Success(AppErrors.SuccessLogin, response);
    }


    public async Task<ApiResponse<string>> RegisterAsync(RegisterUserRequest request, CancellationToken cancellationToken)
    {
        var emailIsExists = await _userManager.FindByEmailAsync(request.Email) is not null;

        if (emailIsExists)
            return ApiResponse<string>.Failure(AppErrors.DuplicateEmail);

        var user = new ApplicationUser
        {
            Name = request.Name,
            Email = request.Email,
            UserName = request.Username,
            IsActive = true,
        };

        var result = await _userManager.CreateAsync(user, request.Password);

        if (result.Succeeded)
        {
            //var roleAssignResult = await _userManager.AddToRoleAsync(user, request.RoleName);

            //if (!roleAssignResult.Succeeded)
            //    return ApiResponse<string>.Failure(AppErrors.TransactionFailed);

            return ApiResponse<string>.Success(AppErrors.SuccessRegister);
        }

        var error = result.Errors.First();

        return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
    }

    private static string? GetEnumName<TEnum>(TEnum value) where TEnum : struct, Enum
    {
        return Enum.GetName(typeof(TEnum), value);
    }

    private static List<string> GetFlags<TEnum>(TEnum value) where TEnum : struct, Enum
    {
        return Enum.GetValues<TEnum>()
            .Where(v => Convert.ToInt32(v) != 0 && value.HasFlag(v))
            .Select(v => v.ToString())
            .ToList();
    }

}

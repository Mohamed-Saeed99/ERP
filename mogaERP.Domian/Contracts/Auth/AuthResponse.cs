namespace mogaERP.Domain.Contracts.Auth;

public class AuthResponse
{
    public string UserId { get; set; }
    public string UserName { get; set; }
    public string Token { get; set; }
    public int ExpiresIn { get; set; }
    public string FullName { get; set; }
    public string Role { get; set; }
    public List<string> Pages { get; set; }
    public List<string> Features { get; set; }

}
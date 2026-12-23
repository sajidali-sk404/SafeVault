// Tests/AuthTests.cs
using System.IdentityModel.Tokens.Jwt;
using Microsoft.Extensions.Configuration;
using NUnit.Framework;

[TestFixture]
public class AuthTests
{
    private AuthService _authService = null!;

    [SetUp]
    public void Setup()
    {
        var repo = new InMemoryUserRepository();
        _authService = new AuthService(repo);
    }

    [Test]
    public void TestInvalidLogin()
    {
        bool result = _authService.Login("nonexistent", "wrongpassword");
        Assert.That(result, Is.False);
    }

    [Test]
    public void TestValidLogin()
    {
        _authService.Register("testuser", "test@example.com", "SecurePass123!", "user");
        bool result = _authService.Login("testuser", "SecurePass123!");
        Assert.That(result, Is.True);
    }

    [Test]
    public void TestWrongPasswordRejected()
    {
        _authService.Register("testuser", "test@example.com", "SecurePass123!", "user");
        bool result = _authService.Login("testuser", "WrongPass123!");
        Assert.That(result, Is.False);
    }

    [Test]
    public void TestRoleAuthorization_AdminAccess()
    {
        _authService.Register("adminuser", "admin@example.com", "AdminPass!", "admin");
        var user = _authService.Authenticate("adminuser", "AdminPass!");

        Assert.That(user, Is.Not.Null);
        Assert.That(user!.Role, Is.EqualTo("admin"));
    }

    [Test]
    public void TestPasswordIsHashed()
    {
        var repo = new InMemoryUserRepository();
        var service = new AuthService(repo);
        service.Register("hashuser", "hash@example.com", "SecurePass123!", "user");

        var stored = repo.GetUserByUsername("hashuser");
        Assert.That(stored, Is.Not.Null);
        Assert.That(stored!.PasswordHash, Is.Not.EqualTo("SecurePass123!"));
        Assert.That(stored.PasswordHash, Does.StartWith("$2"));
    }

    [Test]
    public void TestDuplicateRegistrationRejected()
    {
        _authService.Register("testuser", "test@example.com", "SecurePass123!", "user");

        Assert.Throws<InvalidOperationException>(() =>
            _authService.Register("testuser", "other@example.com", "SecurePass123!", "user")
        );
    }

    [Test]
    public void TestTokenContainsRoleClaim()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["Jwt:Key"] = "UnitTest-Signing-Key-At-Least-32-Bytes-Long!!",
                    ["Jwt:Issuer"] = "SafeVault",
                    ["Jwt:Audience"] = "SafeVaultUsers",
                    ["Jwt:DurationInMinutes"] = "30",
                }
            )
            .Build();

        var tokenService = new TokenService(configuration);
        var token = tokenService.GenerateToken(
            new User
            {
                UserID = 7,
                Username = "adminuser",
                Email = "admin@example.com",
                Role = "admin",
            }
        );

        var parsed = new JwtSecurityTokenHandler().ReadJwtToken(token);
        Assert.That(parsed.Issuer, Is.EqualTo("SafeVault"));
        Assert.That(parsed.Claims.Any(c => c.Value == "admin"), Is.True);
        Assert.That(parsed.ValidTo, Is.GreaterThan(DateTime.UtcNow));
    }
}

using Microsoft.IdentityModel.Tokens;

namespace CipherBank.AuthService.Tests
{

using CipherBank.AuthService.Application.Service.Contract;
using CipherBank.AuthService.Domain.Entities;
using CipherBank.AuthService.Identity.TokenService;
public class JwtTokenServiceTests
{

    public  ITokenService _tokenService;
    public CancellationToken _ct;
    public JwtTokenServiceTests(ITokenService tokenService, CancellationToken ct)
    {
        _tokenService = tokenService;
        _ct = ct;
    }

    [OneTimeSetUp]
    public void Setup()
    {
        
    }

    [Test]
    public void GenerateTokenFor_Null_ThrowsArgumentNullException()
    {
        User user = null;
        var value = _tokenService.GenerateAsync(user,_ct);
        var ex = Assert.ThrowsAsync<ArgumentNullException>(async() => await _tokenService.GenerateAsync(user,_ct));

        StringAssert.Contains("User parameter not be null", ex.Message);

        Assert.AreEqual("user",ex.ParamName);
    }
}
}
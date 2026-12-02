using ABP.Application.Features.Users.Queries;
using Xunit;

namespace ABP.UnitTests.Validators;

public class UserQueryValidatorTests
{
    private readonly GetUsersQueryValidator _validator = new();

    [Theory]
    [InlineData(1, 20, null)]
    [InlineData(1, 10, "cliente")]
    [InlineData(2, 5, "cajero")]
    [InlineData(1, 20, "Administrador")]
    public void ValidQuery_ShouldPass(
        int page, int pageSize, string? role)
    {
        var query = new GetUsersQuery(
            page, pageSize, role);

        Assert.True(_validator.Validate(query).IsValid);
    }

    [Theory]
    [InlineData(0, 20, null)]
    [InlineData(-1, 20, null)]
    [InlineData(1, 21, null)]
    [InlineData(1, 0, null)]
    [InlineData(1, 20, "Comercio")]
    [InlineData(1, 20, "invalido")]
    public void InvalidQuery_ShouldFail(
        int page, int pageSize, string? role)
    {
        var query = new GetUsersQuery(
            page, pageSize, role);

        Assert.False(_validator.Validate(query).IsValid);
    }
}

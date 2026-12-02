using ABP.Application.DTOs;
using Xunit;

namespace ABP.UnitTests.Domain;

public class PaginationTests
{
    [Theory]
    [InlineData(0, 20, 0)]
    [InlineData(1, 20, 1)]
    [InlineData(20, 20, 1)]
    [InlineData(21, 20, 2)]
    [InlineData(40, 20, 2)]
    [InlineData(41, 20, 3)]
    [InlineData(100, 20, 5)]
    public void TotalPages_ShouldBeCalculatedCorrectly(
        int totalRecords,
        int pageSize,
        int expectedPages)
    {
        var result = new PagedResult<string>
        {
            TotalRecords = totalRecords,
            PageSize = pageSize
        };

        Assert.Equal(expectedPages, result.TotalPages);
    }
}

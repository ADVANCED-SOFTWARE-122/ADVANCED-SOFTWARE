using Qaryati.Contracts.DTO.Responses.Common;

namespace Qaryati.Application.UnitTests;

public class PagedResponseTests
{
    [Fact]
    public void NewPagedResponse_Defaults_AreExpected()
    {
        var response = new PagedResponse<string>();

        Assert.NotNull(response.Items);
        Assert.Empty(response.Items);
        Assert.Equal(0, response.Page);
        Assert.Equal(0, response.PageSize);
        Assert.Equal(0, response.TotalCount);
        Assert.Equal(0, response.TotalPages);
    }

    [Fact]
    public void PagedResponse_CanSetProperties()
    {
        var response = new PagedResponse<int>
        {
            Items = [1, 2, 3],
            Page = 2,
            PageSize = 10,
            TotalCount = 25,
            TotalPages = 3
        };

        Assert.Equal([1, 2, 3], response.Items);
        Assert.Equal(2, response.Page);
        Assert.Equal(10, response.PageSize);
        Assert.Equal(25, response.TotalCount);
        Assert.Equal(3, response.TotalPages);
    }
}

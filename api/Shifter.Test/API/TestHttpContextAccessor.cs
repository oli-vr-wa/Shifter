using Microsoft.AspNetCore.Http;

namespace Shifter.Test.API;

/// <summary>
/// A test implementation of <see cref="IHttpContextAccessor"/> that allows setting a custom <see cref="HttpContext"/> for testing purposes.
/// </summary>
public class TestHttpContextAccessor : IHttpContextAccessor
{
    public HttpContext? HttpContext { get; set; } = new DefaultHttpContext();
}

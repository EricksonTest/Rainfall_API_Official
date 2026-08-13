using System.Net;

namespace Rainfall_API.Models;

public sealed record ApiResult<T>(HttpStatusCode StatusCode, T? Body)
{
    public bool IsSuccess => (int)StatusCode is >= 200 and <= 299;
}

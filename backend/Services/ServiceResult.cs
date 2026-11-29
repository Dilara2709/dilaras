
namespace backend.Services;

public enum ResultCode
{
    Success,
    NotFound,
    Conflict,
    Invalid,
    Forbidden
}

public record ServiceResult<T>(
    ResultCode Code,
    T? Value,
    string? Message = null)
{
    public static ServiceResult<T> Ok(T value)
        => new(ResultCode.Success, value);

    public static ServiceResult<T> Fail(
        ResultCode code, string message)
        => new(code, default, message);
}

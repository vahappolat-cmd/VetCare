namespace VetCareSystem.DTOs;

/// <summary>
/// Servis katmanı işlem sonucu sarmalayıcısı (MVC, REST API ve MCP için ortak).
/// </summary>
public class ServiceResult
{
    public bool Success { get; init; }
    public string? Message { get; init; }
    public List<string> Errors { get; init; } = [];

    public static ServiceResult Ok(string? message = null) => new()
    {
        Success = true,
        Message = message
    };

    public static ServiceResult Fail(string error) => new()
    {
        Success = false,
        Message = error,
        Errors = [error]
    };

    public static ServiceResult Fail(IEnumerable<string> errors)
    {
        var list = errors.ToList();
        return new()
        {
            Success = false,
            Message = list.FirstOrDefault(),
            Errors = list
        };
    }
}

public class ServiceResult<T> : ServiceResult
{
    public T? Data { get; init; }

    public static ServiceResult<T> Ok(T data, string? message = null) => new()
    {
        Success = true,
        Data = data,
        Message = message
    };

    public new static ServiceResult<T> Fail(string error) => new()
    {
        Success = false,
        Message = error,
        Errors = [error]
    };

    public new static ServiceResult<T> Fail(IEnumerable<string> errors)
    {
        var list = errors.ToList();
        return new()
        {
            Success = false,
            Message = list.FirstOrDefault(),
            Errors = list
        };
    }
}

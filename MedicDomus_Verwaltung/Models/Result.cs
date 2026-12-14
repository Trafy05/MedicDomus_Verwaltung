namespace MedicDomus_Verwaltung.Models;

public static class Result
{
    public static ResultDto Success(int statusCode, string? message = null, object? model = null)
    {
        return new ResultDto
        {
            StatusCode = statusCode,
            Message = message,
            Object = model,
            Success = true
        };
    }

    public static ResultDto UnSuccess(int statusCode, string? message = null)
    {
        return new ResultDto
        {
            StatusCode = statusCode,
            Message = message,
            Object = null,
            Success = false
        };
    }
}

public class ResultDto
{
    public int StatusCode { get; set; }
    public string? Message { get; set; }
    public object? Object { get; set; }
    public bool Success { get; set; }
}
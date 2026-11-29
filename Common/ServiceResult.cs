namespace EmployeeCrudApps.Common;

public class ServiceResult
{
    public bool IsSuccess { get; init; }
    public bool IsNotFound { get; init; }
    public string? ErrorField { get; init; }
    public string? ErrorMessage { get; init; }

    public static ServiceResult Success() => new() { IsSuccess = true };

    public static ServiceResult NotFound(string message = "The requested record was not found.") =>
        new() {
            IsSuccess = false,
            IsNotFound = true, 
            ErrorMessage = message 
        };

    public static ServiceResult ValidationError(string field, string message) =>
        new() { 
            IsSuccess = false, 
            ErrorField = field, 
            ErrorMessage = message 
        };

    public static ServiceResult Failure(string message) =>
        new() { 
            IsSuccess = false, 
            ErrorMessage = message 
        };
}
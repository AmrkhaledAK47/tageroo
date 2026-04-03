namespace TagerAI.Common.GeneralResult;

public static class Errors
{
    public const string ValidationType = "Validation";
    public const string UnauthorizedType = "Unauthorized";
    public const string NotFoundType = "NotFound";
    public const string ConflictType = "Conflict";
    public const string FailureType = "Failure";

    public static Error Unauthorized(string message = "Unauthorized access.", string code = "Unauthorized") =>
        new(UnauthorizedType, code, message);

    public static Error NotFound(string message = "Resource not found.", string code = "NotFound") =>
        new(NotFoundType, code, message);

    public static Error Validation(string message, string code = "Validation") =>
        new(ValidationType, code, message);

    public static Error Conflict(string message, string code = "Conflict") =>
        new(ConflictType, code, message);

    public static Error Failure(string message = "Operation failed.", string code = "Failure") =>
        new(FailureType, code, message);
}
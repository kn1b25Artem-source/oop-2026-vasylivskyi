namespace TravelApp.Generics;

/// <summary>
/// Узагальнений результат виконання однієї операції предметної області.
/// </summary>
public sealed class OperationResult<T>
{
    public bool IsSuccess { get; }
    public T? Value { get; }
    public string Message { get; }

    private OperationResult(bool isSuccess, T? value, string message)
    {
        IsSuccess = isSuccess;
        Value = value;
        Message = message;
    }

    public static OperationResult<T> Success(T value, string message = "Операцію виконано") =>
        new(true, value, message);

    public static OperationResult<T> Failure(string message) =>
        new(false, default, message);

    public override string ToString() =>
        IsSuccess
            ? $"[УСПІХ] {Message}"
            : $"[ПОМИЛКА] {Message}";
}

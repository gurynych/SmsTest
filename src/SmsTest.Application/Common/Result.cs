namespace SmsTest.Application.Common
{
    public sealed class Result<T>
    {
        private readonly T? value;

        public IReadOnlyCollection<string> Errors { get; }

        public bool IsSuccess => Errors.Count == 0;

        public bool IsFailure => !IsSuccess;

        public T Value =>
            IsSuccess ?
                value! :
                throw new InvalidOperationException("Нельзя получить значение из неуспешного результата.");

        private Result(T value)
        {
            this.value = value;
            Errors = Array.Empty<string>();
        }

        private Result(IReadOnlyCollection<string> errors)
        {
            value = default;
            Errors = errors;
        }

        public static Result<T> Success(T value)
        {
            return new Result<T>(value);
        }

        public static Result<T> Failure(IReadOnlyCollection<string> errors)
        {
            return new Result<T>(errors);
        }

        public static Result<T> Failure(string error)
        {
            return Failure(new[] { error });
        }

        public static implicit operator Result<T>(T value)
        {
            return Success(value);
        }
    }
}

namespace S2SBridge.Application.Common.Results
{
    public class Result
    {
        protected Result(bool isSuccess,IReadOnlyList<Error> errors)
        {
            if (isSuccess && errors.Count > 0)
                throw new ArgumentException(
                    "A successful result cannot contain errors.");

            if (!isSuccess && errors.Count == 0)
                throw new ArgumentException(
                    "A failed result must contain at least one error.");

            IsSuccess = isSuccess;
            Error = errors;
        }

        public bool IsSuccess { get; }

        public bool IsFailure => !IsSuccess;

        public IReadOnlyList<Error> Error { get; }

        public static Result Success()
            => new(true, Array.Empty<Error>());

        public static Result Failure(Error error)
            => new(false, new[] { error });

        public static Result Failure(IEnumerable<Error> errors)
            => new(false, errors.ToList());
    }
}
    
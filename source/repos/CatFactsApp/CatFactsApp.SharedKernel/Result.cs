using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace CatFactsApp.SharedKernel
{
    public class Result
    {
        public Result()
        {

        }

        [JsonConstructor]
        protected internal Result(bool isSuccess, List<Error> errors)
        {
            if (isSuccess && errors.Any() == true)
            {
                throw new InvalidOperationException();
            }

            if (!isSuccess && errors.Any() == false)
            {
                throw new InvalidOperationException();
            }

            IsSuccess = isSuccess;
            Errors = errors;
        }

        [JsonPropertyName("isSuccess")]
        public bool IsSuccess { get; }
        [JsonIgnore]
        public bool IsFailure => !IsSuccess;

        [JsonPropertyName("errors")]
        public List<Error> Errors { get; } = new List<Error>();

        public static Result Success() => new(true, new List<Error>());

        public static Result Failure(List<Error> errors) => new(false, errors);

        public static Result<TValue> Success<TValue>(TValue value) => new(value, true, new List<Error>());

        public static Result<TValue> Failure<TValue>(List<Error> errors) => new(default, false, errors);

        public static Result<TValue> Create<TValue>(TValue? value) =>
            value is not null ? Success(value) : Failure<TValue>(new List<Error>());
    }

    public class Result<TValue> : Result
    {
        private readonly TValue? _value;

        [JsonConstructor]
        protected internal Result(TValue? value, bool isSuccess, List<Error> errors)
            : base(isSuccess, errors)
        {
            _value = value;
        }

        [NotNull]
        public TValue Value => IsSuccess
            ? _value!
            : default!;

        public static implicit operator Result<TValue>(TValue? value) => Create(value);
    }
}

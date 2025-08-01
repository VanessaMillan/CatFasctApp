namespace CatFactsApp.SharedKernel
{
    public interface IValidator<T>
    {
        Task<Result> IsValid(T value);
    }
}

using CatFactsApp.Fact.Errors;
using CatFactsApp.Fact.Repository;
using CatFactsApp.SharedKernel;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CatFactsApp.Fact.Services
{
    public class FactService : IFactService
    {
        private readonly ICatFactRepository _repo;

        public FactService(ICatFactRepository repo)
        {
            _repo = repo;
        }
        public async Task<Result<string>> GetRandomFactAsync()
        {
            List<SharedKernel.Error> errors = new List<SharedKernel.Error>();

            var response = await _repo.GetRandomFactAsync();

            if (response == null)
            {
                errors.Add(FactErrors.FactNotFound);
                return Result.Failure<string>(errors);
            }
            else
            {
                return Result.Success(response.Fact);
            }
        }
    }
}

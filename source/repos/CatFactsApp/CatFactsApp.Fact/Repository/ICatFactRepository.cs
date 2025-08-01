
using CatFactsApp.Fact.Entities;

namespace CatFactsApp.Fact.Repository
{
    public interface ICatFactRepository
    {
        Task<CatFact> GetRandomFactAsync();
    }
}

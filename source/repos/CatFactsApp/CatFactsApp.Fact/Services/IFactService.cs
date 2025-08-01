using CatFactsApp.SharedKernel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CatFactsApp.Fact.Services
{
    public interface IFactService
    {
        Task<Result<string>> GetRandomFactAsync();
    }
}

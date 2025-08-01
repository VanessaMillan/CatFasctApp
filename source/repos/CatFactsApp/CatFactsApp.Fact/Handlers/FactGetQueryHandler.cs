using CatFactsApp.Fact.Services;
using CatFactsApp.Integration.Facts.Query;
using CatFactsApp.SharedKernel;
using MediatR;

namespace CatFactsApp.Fact.Handlers
{
    public class FactGetQueryHandler : IRequestHandler<FactGetQuery, Result<string>>
    {
        private readonly IFactService _service;

        public FactGetQueryHandler(IFactService service)
        {
            _service = service;
        }

        public async Task<Result<string>> Handle(FactGetQuery request, CancellationToken cancellationToken)
        {
            return await _service.GetRandomFactAsync();
        }
    }
}

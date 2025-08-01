using CatFactsApp.SharedKernel;
using MediatR;

namespace CatFactsApp.Integration.Facts.Query
{
    public class FactGetQuery : IRequest<Result<string>>
    {

    }
}

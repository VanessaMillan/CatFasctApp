using CatFactsApp.SharedKernel;

namespace CatFactsApp.Fact.Errors
{
    public class FactErrors
    {
        public static Error FactNotFound = new Error("FactErrors.FactNotFound", "Error al encontrar Fact");
    }
}

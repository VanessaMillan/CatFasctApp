namespace CatFactsApp.SharedKernel
{
    public record Error(string Code, string Name)
    {
        public static Error None = new(string.Empty, string.Empty);

        public static Error Null = new("Error.Null", "Un valor nulo ha sido suministrado");
    }
}

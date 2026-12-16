internal static class Program
{
    private static void Main(string[] args)
    {
        using var dbContext = new AppDbContextFactory().CreateDbContext(args);

       
    }
}

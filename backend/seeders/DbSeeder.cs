namespace PcShop.Seeders;

using Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        await UserSeeder.SeedAsync(context);

        await ComponentSeeder.SeedAsync(context);

        await BuildSeeder.SeedAsync(context);

        await context.SaveChangesAsync();
    }
}

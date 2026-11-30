namespace PcShop.Seeders;

using Data;
using Models.Builds;

public static class BuildSeeder
{
    public static readonly Guid GamingBuildId = Guid.Parse("40000000-0000-0000-0000-000000000001");
    public static readonly Guid WorkstationBuildId = Guid.Parse("40000000-0000-0000-0000-000000000002");

    public static async Task SeedAsync(AppDbContext context)
    {
        if (context.Builds.Any())
        {
            return;
        }

        var gamingBuild = new Build
        {
            Id = GamingBuildId,
            UserId = UserSeeder.JohnId,
            Name = "Ultimate Gaming Rig",
            CalculatedPrice = 3249.90m
        };

        var workstationBuild = new Build
        {
            Id = WorkstationBuildId,
            UserId = UserSeeder.JaneId,
            Name = "Content Creation Workstation",
            CalculatedPrice = 2849.92m
        };

        context.Builds.AddRange(gamingBuild, workstationBuild);
        await context.SaveChangesAsync();
    }
}

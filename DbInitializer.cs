using Microsoft.EntityFrameworkCore;

namespace EntityFramework_Session04;

public class DbInitializer
{
    public static void DataSeed(AppDbContext context)
    {
        context.Database.Migrate();
    }
}
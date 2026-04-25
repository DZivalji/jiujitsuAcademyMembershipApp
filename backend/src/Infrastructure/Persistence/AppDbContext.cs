using Microsoft.EntityFrameworkCore;

namespace JiuJitsuAcademyMembershipApp.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }
}

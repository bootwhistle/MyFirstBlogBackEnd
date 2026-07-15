#nullable enable
namespace MyFirstBlog.Helpers;

using Microsoft.EntityFrameworkCore;
using MyFirstBlog.Entities;


public class DataContext : DbContext
{
    protected readonly IConfiguration? Configuration;

    public DataContext(IConfiguration configuration)
    {
        Configuration = configuration;
    }

    internal DataContext(DbContextOptions<DataContext> options) : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        if (!options.IsConfigured)
        {
            options.UseNpgsql(ConnectionHelper.GetConnectionString(Configuration!));
        }
    }

    public DbSet<Post> Posts { get; set; }
}
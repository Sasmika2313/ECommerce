
using ECommerce.Api.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        var databaseName = $"ECommerceTestDb_{Guid.NewGuid()}";

        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<ECommerceDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<ECommerceDbContext>>();
            services.RemoveAll<ECommerceDbContext>();

            services.AddDbContext<ECommerceDbContext>(options =>
                options.UseInMemoryDatabase(databaseName));
        });
    }
}

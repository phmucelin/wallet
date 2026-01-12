using Microsoft.EntityFrameworkCore;
using Wallet.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<WalletDbContext>(options =>
{
    options.UseMySql(
        builder.Configuration.GetConnectionString("MySql"),
        ServerVersion.AutoDetect(
            builder.Configuration.GetConnectionString("MySql")
        )
    );
});

var app = builder.Build();

app.MapControllers();
app.Run();

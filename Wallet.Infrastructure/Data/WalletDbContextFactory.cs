using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Wallet.Infrastructure.Data
{
    public class WalletDbContextFactory 
        : IDesignTimeDbContextFactory<WalletDbContext>
    {
        public WalletDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<WalletDbContext>();

            optionsBuilder.UseMySql(
                "server=localhost;port=3307;database=walletdb;user=wallet;password=wallet123",
                ServerVersion.AutoDetect("server=localhost;port=3307;database=walletdb;user=wallet;password=wallet123")
            );

            return new WalletDbContext(optionsBuilder.Options);
        }
    }
}

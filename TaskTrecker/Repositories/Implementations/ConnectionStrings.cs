using System;
using Microsoft.Extensions.Configuration;

namespace TaskTrecker.Repositories.Implementations
{
    internal class ConnectionStrings : IConnectionString
    {
        public string ConnectionString { get; }

        public ConnectionStrings()
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json")
                .Build();
            ConnectionString = config.GetConnectionString("DefaultConnection") ?? string.Empty;
        }
    }
}
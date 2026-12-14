using System;
using Microsoft.Extensions.Configuration;

namespace TravelMate.App.Util
{
    public static class PropertyUtil
    {
        public static string GetPropertyString()
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            return config.GetConnectionString("TravelMateDB")
                ?? throw new InvalidOperationException("Connection string 'TravelMateDB' not found in appsettings.json.");
        }
    }
}
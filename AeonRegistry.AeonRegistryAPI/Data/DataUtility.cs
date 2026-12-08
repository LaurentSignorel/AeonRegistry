using System;

namespace AeonRegistry.AeonRegistryAPI.Data;

public static class DataUtility
{
    public static string GetConnectionString(IConfiguration config)
    {
        var connectionString = config.GetConnectionString("DbConnection");
        return connectionString!;
    }
}

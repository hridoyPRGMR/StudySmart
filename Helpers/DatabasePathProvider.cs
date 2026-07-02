using System;
using System.IO;

namespace StudySmart.Helpers;

public static class DatabasePathProvider
{
    public static string GetDatabasePath()
    {
        var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var appFolder = Path.Combine(localAppData, "StudySmart");
        Directory.CreateDirectory(appFolder);
        return Path.Combine(appFolder, "studysmart.db");
    }

    public static void EnsureDatabaseCreated()
    {
        using var db = new Data.StudySmartDbContext();
        db.Database.EnsureCreated();
    }
}

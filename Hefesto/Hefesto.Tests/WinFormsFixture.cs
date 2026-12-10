using Hefesto.Core;
using Xunit;

namespace Hefesto.Tests;

/// <summary>
/// Fixture compartida: inicializa una base SQLite temporal para que
/// los tests de formularios puedan consultar datos sin romperse.
/// </summary>
public class WinFormsFixture : IDisposable
{
    public WinFormsFixture()
    {
        // SQLite nativo
        try { SQLitePCL.Batteries_V2.Init(); } catch { }

        // DB temporal aislada por ejecución de tests
        var dbPath = Path.Combine(Path.GetTempPath(), $"hefesto_tests_{Guid.NewGuid():N}.db");
        Db.Configure(dbPath);
        Db.EnsureCreated();
    }

    public void Dispose()
    {
        try
        {
            var path = Db.DbPath;
            Db.Configure(null!);
            if (File.Exists(path)) File.Delete(path);
            foreach (var suffix in new[] { "-wal", "-shm" })
            {
                var f = path + suffix;
                if (File.Exists(f)) File.Delete(f);
            }
        }
        catch { }
    }
}

[CollectionDefinition("WinForms")]
public class WinFormsCollection : ICollectionFixture<WinFormsFixture>
{
    // Esta clase nunca se instancia; solo vincula la fixture a la colección.
}
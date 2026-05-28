using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using FerreteriaMVC.Web.Data;
using FerreteriaMVC.Web.Models;

namespace FerreteriaMVC.Tests.Helpers;

/// <summary>Helper para crear DbContext InMemory para pruebas unitarias.</summary>
public static class TestDbHelper
{
    public const string TestUserId = "test-user-001";

    public static AppDbContext CreateInMemoryContext(string? dbName = null)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: dbName ?? Guid.NewGuid().ToString())
            .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options;

        var context = new AppDbContext(options);
        context.Database.EnsureCreated();
        return context;
    }

    /// <summary>Crea un usuario de prueba para que Include(p => p.Cliente/Usuario) funcione.</summary>
    public static ApplicationUser SeedTestUser(AppDbContext db, string? userId = null)
    {
        var id = userId ?? TestUserId;
        var existing = db.Users.Find(id);
        if (existing != null) return existing;

        var user = new ApplicationUser
        {
            Id = id,
            UserName = "testuser@test.com",
            NormalizedUserName = "TESTUSER@TEST.COM",
            Email = "testuser@test.com",
            NormalizedEmail = "TESTUSER@TEST.COM",
            NombreCompleto = "Usuario Test",
            Activo = true
        };
        db.Users.Add(user);
        db.SaveChanges();
        return user;
    }
}

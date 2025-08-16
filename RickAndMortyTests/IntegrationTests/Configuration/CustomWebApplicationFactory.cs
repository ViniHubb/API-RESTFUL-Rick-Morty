using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RickAndMortyData.Data;
using RickAndMortyDomain.Character;
using RickAndMortyDomain.ENUMs.Character;
using RickAndMortyDomain.ENUMs.User;
using RickAndMortyDomain.Location;
using RickAndMortyDomain.User;
using RickAndMortyTests.IntegrationTests.Configuration;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    private const string TestSecret = "bJk9LxYQvG3mHp6NtRqFcD2WwZaX7yV1sK4P0oU8IeMj5BdOuQrTlEn_ShzA";
    private readonly SqliteConnection _connection = new("DataSource=:memory:");
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        Environment.SetEnvironmentVariable("Settings__SecretKey", TestSecret);
        _connection.Open();

        builder.UseEnvironment("Testes");

        builder.ConfigureServices(services =>
        {
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<RickAndMortyDBContext>));
            if (descriptor != null) { services.Remove(descriptor); }

            services.AddDbContext<RickAndMortyDBContext>(options => 
                options.UseSqlite(_connection)
            );

            ConfigureTestAuthentication(services);

            var sp = services.BuildServiceProvider();
            using var scope = sp.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<RickAndMortyDBContext>();
            db.Database.EnsureCreated();
            SeedTestData(db);
        });
    }
    private void SeedTestData(RickAndMortyDBContext db)
    {
        db.Locations.AddRange(new List<LocationSchema>
            {
                new LocationSchema{ Name = "Earth", Type = "Planet", Dimension = "Dimension C-137" },
                new LocationSchema{ Name = "Mars", Type = "Planet", Dimension = "Dimension C-137" },
                new LocationSchema{ Name = "Jupiter", Type = "Planet", Dimension = "Dimension C-137" }
            });
        db.SaveChanges();

        db.Characters.AddRange(new List<CharacterSchema>
            {
                new CharacterSchema { Name = "Rick", Status = EnumStatus.Alive, Species = "Human", Type = "", Gender = EnumGenders.Male, Image = "https://rickandmortyapi.com/api/character/avatar/1.jpeg", LocationId = 1},
                new CharacterSchema { Name = "Morty", Status = EnumStatus.Alive, Species = "Human", Type = "", Gender = EnumGenders.Male, Image = "https://rickandmortyapi.com/api/character/avatar/2.jpeg", LocationId = 1},
                new CharacterSchema { Name = "Summer", Status = EnumStatus.Alive, Species = "Human", Type = "", Gender = EnumGenders.Female, Image = "https://rickandmortyapi.com/api/character/avatar/3.jpeg", LocationId = 1}
            });
        db.SaveChanges();

        db.Users.AddRange(new List<UserSchema>
            {
                new UserSchema{ Name = "João", Password = "senha", Role = EnumRole.manager, ExpirationDate = DateTime.MaxValue, UserKey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJ1bmlxdWVfbmFtZSI6ImFkbWluIiwicm9sZSI6Im1hbmFnZXIiLCJuYmYiOjE3NDQ5OTQxMDQsImV4cCI6MTc0NDk5NDQwNCwiaWF0IjoxNzQ0OTk0MTA0fQ.F7nxYgEdMsgDV3wOUub1gl5qg2dqOdCry2MeNKlLumI"},
                new UserSchema{ Name = "Maria", Password = "password", Role = EnumRole.manager, ExpirationDate = DateTime.Now, UserKey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJ1bmlxdWVfbmFtZSI6InZpbmljaW5obyIsInJvbGUiOiJndWVzdCIsIm5iZiI6MTczNDA2NTQyMiwiZXhwIjoxNzM0MDY1NzIyLCJpYXQiOjE3MzQwNjU0MjJ9.7M-IUao-EWYWNcaXYyIPtWcSGef7zBdyecqMiXuY5b8"},
                new UserSchema{ Name = "Vini", Password = "123456", Role = EnumRole.manager, ExpirationDate = DateTime.Now, UserKey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJ1bmlxdWVfbmFtZSI6ImFkbWluIiwicm9sZSI6Im1hbmFnZXIiLCJuYmYiOjE3NDUwMDEzMDgsImV4cCI6MTc0NTAwMTYwOCwiaWF0IjoxNzQ1MDAxMzA4fQ.auG6Qc8xd5i0yOD9Yaj6MVLqezYXvrgZJxGRn63GLC0"}
            });
        db.SaveChanges();
    }
    private void ConfigureTestAuthentication(IServiceCollection services)
    {
        services.AddAuthentication(options => {
            options.DefaultAuthenticateScheme = "Test";
            options.DefaultChallengeScheme = "Test";
        }).AddScheme<AuthenticationSchemeOptions, TestAuthHandler>("Test", opts => {
            opts.TimeProvider = TimeProvider.System;
        });
    }
}
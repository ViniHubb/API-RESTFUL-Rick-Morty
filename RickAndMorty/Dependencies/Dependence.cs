using Microsoft.AspNetCore.Authentication.JwtBearer;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using RickAndMortyAuthentication.Interfaces;
using RickAndMortyAuthentication.Tokens;
using RickAndMortyCache.Cache;
using RickAndMortyCache.Interfaces;
using RickAndMortyData.Data;
using RickAndMortyData.Interfaces;
using RickAndMortyData.Repositories;
using RickAndMortyExternalApi.Conection;
using RickAndMortyExternalApi.Interfaces;
using RickAndMortyExternalApi.Services;
using RickAndMortyService.AutoMapper;
using RickAndMortyService.Interfaces;
using RickAndMortyService.Services;
using RickAndMortyService.Validators;
using RickAndMortyAuthentication.Settings;

namespace RickAndMorty.Dependencies
{
    public class Dependence
    {
        public WebApplicationBuilder BuilderConstruction(WebApplicationBuilder builder, string[] args)
        {
            builder.Services.AddRazorPages();
            builder.Services.AddDbContext<RickAndMortyDBContext>(options => options.UseSqlite(
                builder.Configuration.GetConnectionString("localDb")));

            builder.Services.AddScoped<ILocationRepository, LocationRepository>();
            builder.Services.AddScoped<ILocationService, LocationService>();
            builder.Services.AddScoped<ILocationValidator, LocationValidatior>();

            builder.Services.AddScoped<ICharacterRepository, CharacterRepository>();
            builder.Services.AddScoped<ICharacterService, CharacterService>();
            builder.Services.AddScoped<ICharacterValidator, CharacterValidatior>();

            builder.Services.AddScoped<IAllServices, AllServices>();

            builder.Services.AddScoped<IExternalApiService, ExternalApiService>();
            builder.Services.AddScoped<IExternalApiConection, ExternalApiConection>();
            builder.Services.AddHttpClient();

            builder.Services.AddScoped<ICharacterCache, CharacterCache>();
            builder.Services.AddScoped<ILocationCache, LocationCache>();

            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IUserValidator, UserValidator>();

            builder.Services.AddAutoMapper(typeof(EntitiesProfile));

            builder.Services.AddSingleton<IToken, Token>();

            builder.Services.Configure<TokenSettings>(builder.Configuration.GetSection("Settings"));

            builder.Services.AddMemoryCache();

            builder.Services.AddControllers()
                .AddApplicationPart(typeof(Program).Assembly);

            if (args.Length == 0 || args[0] == "--environment=Testes")
            {
                builder = CreationSecret(builder);
            }
            
            return builder;
        }

        public WebApplicationBuilder CreationSecret(WebApplicationBuilder builder)
        {
            var secretKey = builder.Configuration["Settings:SecretKey"];

            if (string.IsNullOrEmpty(secretKey))
            {
                throw new Exception("A chave secreta para JWT nao foi encontrada na configuracao");
            }

            var key = Encoding.ASCII.GetBytes(secretKey);

            builder.Services.AddAuthentication(x =>
            {
                x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(x =>
            {
                x.RequireHttpsMetadata = false;
                x.SaveToken = true;
                x.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = false,
                    ValidateAudience = false,
                };
            });

            return builder;
        }

    }
}
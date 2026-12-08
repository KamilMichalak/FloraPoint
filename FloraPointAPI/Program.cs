using FirebaseAdmin;
using FloraPointAPI.Services;
using Google.Apis.Auth.OAuth2;
using Google.Cloud.Firestore;
using Grpc.Auth;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Reflection;

namespace FloraPointAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            string projectId = "florapoint-6390f";

            GoogleCredential? credential = null;
            var keyJson = Environment.GetEnvironmentVariable("FIREBASE_KEY_JSON");
            var keyPath = Path.Combine(Directory.GetCurrentDirectory(), "firebase-key.json");

            if (!string.IsNullOrWhiteSpace(keyJson))
            {
                credential = CredentialFactory.FromJson<ServiceAccountCredential>(keyJson).ToGoogleCredential();
            }
            else if (File.Exists(keyPath))
            {
                credential = CredentialFactory.FromFile<ServiceAccountCredential>(keyPath).ToGoogleCredential();
            }

            if (credential != null && FirebaseApp.DefaultInstance == null)
            {
                FirebaseApp.Create(new AppOptions
                {
                    Credential = credential
                });
            }

            // rejestracja instancji bazy danych
            builder.Services.AddSingleton(provider =>
            {
                var dbBuilder = new FirestoreDbBuilder
                {
                    ProjectId = projectId
                };

                if (credential != null)
                {
                    dbBuilder.Credential = credential;
                }

                return dbBuilder.Build();
            });

            //autentyfikacja
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.Authority = $"https://securetoken.google.com/{projectId}";
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = $"https://securetoken.google.com/{projectId}",
                        ValidateAudience = true,
                        ValidAudience = projectId,
                        ValidateLifetime = true
                    };
                });


            builder.Services.AddAuthorizationBuilder()
            .AddPolicy("AdminOnly", policy =>
                policy.RequireAssertion(context =>
                    context.User.HasClaim(c => c.Type == "admin" && bool.TryParse(c.Value, out var isAdmin) && isAdmin)));


            //rejestracja serwisów
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();


            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new() { Title = "FloraPointAPI", Version = "v1" });


                //autoryzacja w swaggerze
                c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                {
                    Description = "Przyk³ad: \"Bearer eyJhbGciOi...\"",
                    Name = "Authorization",
                    In = Microsoft.OpenApi.Models.ParameterLocation.Header,
                    Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
                    Scheme = "Bearer"
                });

                c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement()
                {
                    {
                        new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                        {
                            Reference = new Microsoft.OpenApi.Models.OpenApiReference
                            {
                                Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            },
                            Scheme = "oauth2",
                            Name = "Bearer",
                            In = Microsoft.OpenApi.Models.ParameterLocation.Header,
                        },
                        new List<string>()
                    }
                });

                // wskazanie pliku z dokumentacj¹
                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                c.IncludeXmlComments(xmlPath);
            });


            builder.Services.AddScoped<IPlantService, PlantService>();
            builder.Services.AddScoped<IPhotoService, PhotoService>();
            builder.Services.AddScoped<IImageProcessingService, ImageProcessingService>();


            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();


        }
    }
}
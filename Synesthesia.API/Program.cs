using Synesthesia.Core.Interfaces;
using Synesthesia.Infrastructure.Services;
using Synesthesia.Infrastructure.Services.Mocks;

namespace Synesthesia.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", policy =>
                {
                    policy.AllowAnyOrigin() // Temporary for development.
                          .AllowAnyMethod()
                          .AllowAnyHeader();
                });
            });

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();



            builder.Services.AddHttpClient<IVisionService, GeminiVisionService>();

            builder.Services.AddScoped<IMusicService, SpotifyService>();

            // ---------------------------------------------

            var app = builder.Build();

            app.UseCors("AllowAll");

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();

            app.Run();
        }
    }
}

// Image format changing.
// Better Frontend.
// Integrate Spotify metrics into selection process.
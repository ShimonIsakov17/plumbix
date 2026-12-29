using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.FileProviders;
using PlumbixWS.PlumbixORM;
using PlumbixWS.Services;

namespace PlumbixWS
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Keep the C# names in the JSON (JobId, not jobId): the website uses the same names.
            builder.Services.AddControllers()
                .AddJsonOptions(options => options.JsonSerializerOptions.PropertyNamingPolicy = null);

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // One connection and one set of repositories per request.
            builder.Services.AddSingleton<UOWCreators>();
            builder.Services.AddScoped<IDbContext, DbContext>();
            builder.Services.AddScoped<UOWRepositories>();

            // After login, an encrypted cookie remembers who the user is and their role.
            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.Cookie.Name = "PlumbixLogin";
                    options.Cookie.SameSite = SameSiteMode.Strict;
                    options.ExpireTimeSpan = TimeSpan.FromHours(8);

                    // This is a web service, so answer with a status code instead of a login page.
                    options.Events.OnRedirectToLogin = context =>
                    {
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        return Task.CompletedTask;
                    };
                    options.Events.OnRedirectToAccessDenied = context =>
                    {
                        context.Response.StatusCode = StatusCodes.Status403Forbidden;
                        return Task.CompletedTask;
                    };
                });
            builder.Services.AddAuthorization();

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();

                using var scope = app.Services.CreateScope();
                DemoPasswords.Apply(scope.ServiceProvider.GetRequiredService<UOWRepositories>());
            }

            app.UseHttpsRedirection();

            // The website is served from here too, so the pages and the API share one address.
            string sitePath = Path.GetFullPath(Path.Combine(app.Environment.ContentRootPath, "..", "PlumbixSite"));
            app.UseFileServer(new FileServerOptions { FileProvider = new PhysicalFileProvider(sitePath) });

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}

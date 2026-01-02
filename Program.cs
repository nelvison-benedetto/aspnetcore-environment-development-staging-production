using System.Net;

namespace _7_aspnetcore_environment_development_staging_production
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllersWithViews();
            var app = builder.Build();

            if (app.Environment.IsDevelopment() || app.Environment.IsStaging() || app.Environment.IsEnvironment("Beta")) { 
                app.UseDeveloperExceptionPage();
            } //added

            app.UseStaticFiles();
            app.UseRouting();
            app.MapControllers();

            app.Run(); 


        }
    }
}

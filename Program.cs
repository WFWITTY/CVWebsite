namespace CVWebsite
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            // IMPORTANT: This allows the site to load CSS and JS files from wwwroot
            app.UseStaticFiles();

            app.UseRouting();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=CV}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
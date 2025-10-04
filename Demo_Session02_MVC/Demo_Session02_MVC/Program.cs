namespace Demo_Session02_MVC
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            #region  Register Services in DI Container

            builder.Services.AddControllersWithViews();
            #endregion
            var app = builder.Build();
            #region MapGet
            //app.MapGet("/", () => "Hello World!"); //Default
            ////app.MapGet("/", () => "Hello World!"); // Error
            //app.MapGet("/kerolos", () => "Hello kerolos basha !"); //Static Segment
            //app.MapGet("/{name}", async(context) => {

            //    var name = context.GetRouteValue("name");
            //    await context.Response.WriteAsync($"Hello {name}!");

            //    }); //Dynamic Segment

            //app.MapGet("/mister{name}", async (context) => {

            //    var name = context.GetRouteValue("name");
            //    await context.Response.WriteAsync($"Hello mister {name}!");

            //}); //Mixed Segment
            #endregion
            app.UseStaticFiles();
            app.MapControllerRoute(
                name:"Default",
                pattern: "{controller=Home}/{Action=Index}/{id?}"
                
                );


            app.Run();
        }
    }
}

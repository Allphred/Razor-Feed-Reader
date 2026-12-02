using RssAgregator.Web.Services;


var builder = WebApplication.CreateBuilder(args);

// Registra Razor Pages (el motor que convierte .cshtml + .cshtml.cs en HTML).
builder.Services.AddRazorPages();

// Registra el servicio que consume la Web API.
// AddHttpClient<TInterfaz, TImplementación> entrega a RssApiService un HttpClient
// ya configurado y permite inyectar IRssApiService en cualquier PageModel.
builder.Services.AddHttpClient<IRssApiService, RssApiService>(cliente =>
{
    // Refrescar un feed descarga el RSS completo; se da margen de tiempo.
    cliente.Timeout = TimeSpan.FromSeconds(60);
});

var app = builder.Build();

// En desarrollo se muestra la página de excepciones detallada de ASP.NET Core.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

// Sirve los archivos de wwwroot (css, js, imágenes).
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Asocia cada archivo .cshtml de /Pages con su URL.
app.MapRazorPages();

app.Run();

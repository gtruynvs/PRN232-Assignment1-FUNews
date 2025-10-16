using FUNews.RpWeb.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

// Add HttpClient for API calls with SSL bypass for development
builder.Services.AddHttpClient<ApiClient>(client =>
{
    // Ignore SSL certificate errors for development
    client.DefaultRequestHeaders.Add("User-Agent", "FUNews-Frontend/1.0");
}).ConfigurePrimaryHttpMessageHandler(() =>
{
    var handler = new HttpClientHandler();
    if (builder.Environment.IsDevelopment())
    {
        handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;
    }
    return handler;
});

// Add data protection for cookie encryption
builder.Services.AddDataProtection();

// Register services
builder.Services.AddScoped<FUNews.RpWeb.Services.ApiClient>();
builder.Services.AddScoped<FUNews.RpWeb.Services.CookieAuthenticationService>();
builder.Services.AddScoped<FUNews.RpWeb.Services.ViewAuthenticationService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.MapRazorPages();

// Add default route
app.MapGet("/", () => Results.Redirect("/Public/Index"));

app.Run();

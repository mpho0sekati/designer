using WebApplication1.Models;
using WebApplication1.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddSingleton<GeometryGenerator>();
builder.Services.AddSingleton<GeometryValidator>();
builder.Services.AddSingleton<GeometryRefiner>();
builder.Services.AddSingleton<CodeImprovementService>();
builder.Services.AddSingleton<BackgroundCodeImprovementService>();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

// Serve static files from wwwroot
app.UseStaticFiles();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// Map the default route to the index.html file
app.MapFallbackToFile("/index.html");

app.Run();
using Microsoft.EntityFrameworkCore;
using RFF_EmployeeManagement.API.Data;

var builder = WebApplication.CreateBuilder(args);

// ✅ WAJIB
builder.Services.AddControllers();

// ✅ DB
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));

// ✅ CORS (Blazor WASM)
builder.Services.AddCors(options =>
{
    options.AddPolicy("cors", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader());
});

var app = builder.Build();

// ✅ HARUS DI SINI (HANYA PANGGIL 1x)
app.UseCors("cors");

// ✅ INI BIANG 404 JIKA HILANG
app.MapControllers();

app.MapGet("/_routes", (IEnumerable<EndpointDataSource> sources) =>
{
    return sources.SelectMany(s => s.Endpoints)
        .OfType<RouteEndpoint>()
        .Select(e => e.RoutePattern.RawText);
});

// ❌ HAPUS BARIS INI (duplikat & policy tidak ada)
// app.UseCors("AllowBlazorClient");

app.Run();
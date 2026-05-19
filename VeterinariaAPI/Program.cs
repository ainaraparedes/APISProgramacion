using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Datos;
using VeterinariaAPI.Endpoints;
using VeterinariaAPI.Logica.Logicas;
using VeterinariaAPI.Repositorios;
using VeterinariaAPI.Repositorios.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// ── Base de datos ─────────────────────────────────────────────────────────────
builder.Services.AddDbContext<VeterinariaDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("VeterinariaDB")));

// ── Repositorios ──────────────────────────────────────────────────────────────
builder.Services.AddScoped<IAnimalRepositorio, AnimalRepositorio>();
builder.Services.AddScoped<IDuenoRepositorio, DuenoRepositorio>();
builder.Services.AddScoped<IConsultaRepositorio, ConsultaRepositorio>();
builder.Services.AddScoped<ITratamientoRepositorio, TratamientoRepositorio>();
builder.Services.AddScoped<ITipoAnimalRepositorio, TipoAnimalRepositorio>();
builder.Services.AddScoped<IRazaRepositorio, RazaRepositorio>();
builder.Services.AddScoped<IMedicamentoRepositorio, MedicamentoRepositorio>();

// ── Lógica de negocio ─────────────────────────────────────────────────────────
builder.Services.AddScoped<AnimalLogica>();
builder.Services.AddScoped<DuenoLogica>();
builder.Services.AddScoped<ConsultaLogica>();
builder.Services.AddScoped<TratamientoLogica>();
builder.Services.AddScoped<TipoAnimalLogica>();
builder.Services.AddScoped<RazaLogica>();
builder.Services.AddScoped<MedicamentoLogica>();

var app = builder.Build();

// ── Migraciones automáticas ───────────────────────────────────────────────────
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<VeterinariaDbContext>();
    db.Database.Migrate();
}


// ── Endpoints ─────────────────────────────────────────────────────────────────
app.MapAnimalEndpoints();
app.MapDuenoEndpoints();
app.MapConsultaEndpoints();
app.MapTratamientoEndpoints();
app.MapTipoAnimalEndpoints();
app.MapRazaEndpoints();
app.MapMedicamentoEndpoints();

app.Run();

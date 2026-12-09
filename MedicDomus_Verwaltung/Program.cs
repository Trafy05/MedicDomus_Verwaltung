using MedicDomus_Verwaltung.Data;
using MedicDomus_Verwaltung.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);
// builder.Services.AddDbContext<AppDbContext>(options =>
//     options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
        policy.WithOrigins("http://localhost:3000", "http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod());
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "MedicDomus",
        Version = "v1"
    }));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "MedicDomus V1");
    });

    // using var scope = app.Services.CreateScope();
    // var database = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    // await database.Database.EnsureCreatedAsync();
}

//app.UseHttpsRedirection();
app.UseCors("Frontend");

// app.MapGet("/api/patienten", async (AppDbContext database, CancellationToken cancellationToken) =>
// {
//     var patienten = await database.Patienten
//         .AsNoTracking()
//         .OrderBy(patient => patient.Name)
//         .ThenBy(patient => patient.Vorname)
//         .ToListAsync(cancellationToken);
//
//     return Results.Ok(patienten);
// });
//
// app.MapGet("/api/patienten/{id:int}", async (int id, AppDbContext database, CancellationToken cancellationToken) =>
// {
//     var patient = await database.Patienten.FindAsync([id], cancellationToken);
//     return patient is null ? Results.NotFound() : Results.Ok(patient);
// });
//
// app.MapPost("/api/patienten", async (PatientRequest request, AppDbContext database, CancellationToken cancellationToken) =>
// {
//     var patient = new Patient
//     {
//         Name = request.Name,
//         Vorname = request.Vorname,
//         Straße = request.Straße,
//         Hausnummer = request.Hausnummer,
//         PLZ = request.PLZ,
//         Ort = request.Ort
//     };
//
//     database.Patienten.Add(patient);
//     await database.SaveChangesAsync(cancellationToken);
//     return Results.Created($"/api/patienten/{patient.Id}", patient);
// });
//
// app.MapPut("/api/patienten/{id:int}", async (int id, PatientRequest request, AppDbContext database, CancellationToken cancellationToken) =>
// {
//     var patient = await database.Patienten.FindAsync([id], cancellationToken);
//     if (patient is null)
//     {
//         return Results.NotFound();
//     }
//
//     patient.Name = request.Name;
//     patient.Vorname = request.Vorname;
//     patient.Straße = request.Straße;
//     patient.Hausnummer = request.Hausnummer;
//     patient.PLZ = request.PLZ;
//     patient.Ort = request.Ort;
//
//     await database.SaveChangesAsync(cancellationToken);
//     return Results.NoContent();
// });
//
// app.MapDelete("/api/patienten/{id:int}", async (int id, AppDbContext database, CancellationToken cancellationToken) =>
// {
//     var patient = await database.Patienten.FindAsync([id], cancellationToken);
//     if (patient is null)
//     {
//         return Results.NotFound();
//     }
//
//     database.Patienten.Remove(patient);
//     await database.SaveChangesAsync(cancellationToken);
//     return Results.NoContent();
// });

app.Run();
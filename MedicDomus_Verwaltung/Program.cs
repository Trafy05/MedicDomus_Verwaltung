using MedicDomus_Verwaltung.Data;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<Database>(c =>
{
    var config = c.GetRequiredService<IConfiguration>();
    var connectionString = config.GetConnectionString("DefaultConnectionString")
                           ?? throw new ArgumentNullException();
    return new Database(connectionString);
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
        policy.WithOrigins("http://localhost:3000", "http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod());
});
builder.Services.AddControllers();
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
}

//app.UseHttpsRedirection();
app.MapControllers();
app.UseCors("Frontend");
app.Run();
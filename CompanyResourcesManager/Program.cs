
using CompanyResourcesManager.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddCors(options =>
{
    options.AddPolicy("UiPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:5034")
      .AllowAnyHeader()
      .AllowAnyMethod()
      .AllowCredentials();
    });
});
builder.Services.AddSignalR();

builder.Services.AddSingleton<CompanyResourcesManager.Sync.RabbitMqConsumer>();
builder.Services.AddHostedService<CompanyResourcesManager.Sync.RabbitMqBackgroundService>();
builder.Services.AddSingleton<CompanyResourcesManager.Sync.RabbitMqPublisher>();
builder.Services.AddSingleton<CompanyResourcesManager.Sync.SyncMessageSerializer>();
builder.Services.AddSingleton<CompanyResourcesManager.Sync.SyncConflictDetector>();


builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI(options =>
    {
        options.RoutePrefix = "swagger";
        options.SwaggerEndpoint(
            "./v1/swagger.json",
            "CompanyResourcesManager API v1");
    });
}

app.UseHttpsRedirection();

app.UseDefaultFiles();
app.UseStaticFiles();
app.UseCors("UiPolicy");
app.UseAuthorization();

app.MapControllers();

app.MapHub<CompanyResourcesManager.Sync.DeviceSyncHub>("/deviceSyncHub");

app.Run();

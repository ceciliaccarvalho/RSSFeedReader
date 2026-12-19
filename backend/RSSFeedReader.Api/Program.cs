using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using RSSFeedReader.Api.Data;
using RSSFeedReader.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddScoped<SubscriptionService>();
var databasePath = DatabasePathProvider.GetDatabasePath(builder.Configuration);
var connectionString = new SqliteConnectionStringBuilder
{
    DataSource = databasePath
}.ToString();
builder.Services.AddDbContext<SubscriptionDbContext>(options => options.UseSqlite(connectionString));
var allowedOrigins = builder.Configuration.GetSection("AllowedOrigins").Get<string[]>() ?? [];
if (allowedOrigins.Length == 0)
{
    throw new InvalidOperationException("At least one frontend origin must be configured for CORS.");
}

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors();
app.UseAuthorization();

using (var scope = app.Services.CreateScope())
{
    var database = scope.ServiceProvider.GetRequiredService<SubscriptionDbContext>();
    await database.Database.MigrateAsync();
}

app.MapControllers();

app.Run();

public partial class Program
{
}

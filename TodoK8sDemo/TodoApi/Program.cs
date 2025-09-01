using Microsoft.EntityFrameworkCore;
using TodoApi.Data;

var builder = WebApplication.CreateBuilder(args);

// Build connection string from env vars if provided (works well in k8s)
string? connFromEnv = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection");
if (string.IsNullOrEmpty(connFromEnv))
{
    var server = Environment.GetEnvironmentVariable("SQL_SERVER") ?? "localhost";
    var db = Environment.GetEnvironmentVariable("SQL_DB") ?? "TodoDb";
    var user = Environment.GetEnvironmentVariable("SQL_USER") ?? "sa";
    var pwd = Environment.GetEnvironmentVariable("SQL_PASSWORD") ?? "YourStrong!Passw0rd";
    connFromEnv = $"Server={server};Database={db};User Id={user};Password={pwd};TrustServerCertificate=True;";
}

builder.Services.AddDbContext<TodoContext>(options =>
    options.UseSqlServer(connFromEnv));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// apply migrations automatically (dev only — helpful for k8s demo)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<TodoContext>();
    db.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();
app.Run();

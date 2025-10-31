using webbanhang_api.Data;
using webbanhang_api.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<WebDbContext>(options =>
    options.UseSqlServer(connectionString)
         );
  //.UseSeeding((context, _) =>
  // {
  //     if (!context.Set<User>().Any())
  //     {
  //         var users = new List<User>
  //                 {
  //                     new User { username = "admin", password = "admin" },
  //                     new User { username = "binh", password = "binh" }
  //                 };

  //         context.Set<User>().AddRange(users);
  //         context.SaveChanges();

  //         Console.WriteLine("✅ Seeded initial users successfully!");
  //     }
  // })

var app = builder.Build();

// Ensure database exists
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<WebDbContext>();
    db.Database.Migrate();
}

// Swagger & middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();
app.Run();

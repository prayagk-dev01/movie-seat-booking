using Booking.Api.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ✅ ALL services go here
builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);


builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseInMemoryDatabase("BookingDb");
});


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ❌ NOTHING after this can modify services
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();
app.Run();

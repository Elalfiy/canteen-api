using Canteen.Generic.IRepo;
using Canteen.Generic.Repo;
using Canteen.Models.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<ApplicationDbcontext>
    (options=>options.UseSqlServer(builder.Configuration.GetConnectionString("connection")));

builder.Services.AddScoped(typeof(IRepo<>),typeof(Repo<>));
builder.Services.AddScoped<ICustomer, CustomerRepo >();
builder.Services.AddScoped<IMenu, MenuRepo >();
builder.Services.AddScoped<Iorder, orderRepo >();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

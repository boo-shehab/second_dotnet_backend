using TaskManager.Application; 
using TaskManager.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// 1. add services to the container
builder.Services.AddControllers();
// 2. add swagger for API documentation
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 3. add application services (like MediatR handlers, etc.)
builder.Services.AddApplication(); 

// 1. get the connection string from configuration (appsettings.json)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// 2. add infrastructure services and pass the connection string to set up the database context
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

// 1. if we are in development environment, we can enable some dev-specific features (like detailed error pages, etc.)
if (app.Environment.IsDevelopment())
{
}
    app.UseSwagger();
    app.UseSwaggerUI();

// 2. configure the HTTP request pipeline (middleware)
app.UseHttpsRedirection();
app.MapControllers();

// 3. run the application
app.Run();
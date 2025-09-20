    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.DependencyInjection;
    
var builder = WebApplication.CreateBuilder(args);
    // Add services to the container.
    // Configura la conexión a SQL Server usando la cadena de conexión en `appsettings.json`
builder.Services.AddDbContext<RoyalData>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DBConnection")));

        












// Agregar controladores
builder.Services.AddControllers();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();

    var app = builder.Build();

    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseHttpsRedirection();


    app.MapControllers(); 

   

    app.Run();

   

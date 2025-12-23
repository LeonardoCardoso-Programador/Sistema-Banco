using ApiBanco.Data;
using ApiBanco.Models;
using ApiBanco.Repository.ClientesRepository;
using ApiBanco.Repository.ContaRepository;
using ApiBanco.Repository.TransacaoRepository;
using ApiBanco.Services.ClienteServices;
using ApiBanco.Services.ContaServices;
using ApiBanco.Services.TransacaoService;
using Microsoft.EntityFrameworkCore;




var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddScoped(typeof(IGeririRepository<>), typeof(GerirRepository<>));
builder.Services.AddScoped<IClienteServices, ClienteServices>();

builder.Services.AddScoped<IContaRepository, ContaRepository>();
builder.Services.AddScoped<IContaServices, ContaServices>();

builder.Services.AddScoped<ITransacaoService, TransacaoServices>();
builder.Services.AddScoped<ITransacaoRepositorycs, TransacaoRepository>();




builder.Services.AddControllers()
    .AddJsonOptions(x =>
        x.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        "Server=localhost\\SQLEXPRESS;Database=ApiBanco;Trusted_Connection=True;TrustServerCertificate=True"
    )
);

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder => builder
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader());
});

var app = builder.Build();

app.UseCors("AllowAll");  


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

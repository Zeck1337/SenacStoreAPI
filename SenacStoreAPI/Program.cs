using Microsoft.EntityFrameworkCore;
using SenacStoreAPI.Data;
using SenacStoreAPI.Interface;
using SenacStoreAPI.Repositorio;

internal class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        // Configura conexão com banco
        builder.Services.AddDbContext<SenacStoreDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

        builder.Services.AddControllers();
        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();
        //fiquei muito tempo aqui por que tem que por esse builder service antes do builder.Build() rsrs
        builder.Services.AddScoped<IProduto, ProdutoRepositorio>();
        var app = builder.Build();

        // Add services to the container.

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}
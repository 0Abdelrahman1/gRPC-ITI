
using Lab2.OrderService.Client.Services;
namespace Lab2.OrderService.Client
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddCors(opt => 
            {
                opt.AddPolicy("AllowAll", policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader()
                          .WithExposedHeaders("Grpc-Status", "Grpc-Message", "Grpc-Encoding", "Grpc-Accept-Encoding");
                });
            });
            builder.Services.AddGrpc();
            builder.Services.AddOpenApi();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseCors("AllowAll");
            app.UseGrpcWeb(new GrpcWebOptions() { DefaultEnabled = true }); // so that it is enabled for all services
            app.UseAuthorization();

            app.MapGrpcService<Services.OrderService>().RequireCors("AllowAll");//.EnableGrpcWeb();
            app.MapControllers();

            app.Run();
        }
    }
}

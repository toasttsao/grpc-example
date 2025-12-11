using servicerpc;

namespace client;

public class Program
{
    public static void Main(string[] args)
    {
        AppContext.SetSwitch("System.Net.Http.SocketsHttpHandler.Http2UnencryptedSupport", true);
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.

        builder.Services.AddControllers();
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();

        
        // 從設定檔取得位址（建議）
        var grpcServerBaseAddress = builder.Configuration["Grpc:Endpoints:Main"]; // e.g. https://grpc.mycompany.local:5001
        builder.Services.AddGrpcClient<Member.MemberClient>(o =>
        {
            o.Address = new Uri(grpcServerBaseAddress);
        });

        
        
        
        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        app.MapControllers();

        app.Run();
    }
}
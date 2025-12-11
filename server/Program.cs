using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using server.service;

//using server.Services; // 放你剛做的 GreeterService

var builder = WebApplication.CreateBuilder(args);

// 1) 註冊 gRPC
builder.Services.AddGrpc();

// 指定 Kestrel 監聽埠與協定
builder.WebHost.ConfigureKestrel(options =>
{
    // 只開一個明文的 gRPC 端點（內網用）。
    options.ListenAnyIP(9453, listenOptions =>
    {
        listenOptions.Protocols = HttpProtocols.Http2; // h2c（無 TLS）
    });

    // 如需同時提供 HTTPS 的 gRPC 端點可加：
    // options.ListenAnyIP(5001, listenOptions =>
    // {
    //     listenOptions.UseHttps();
    //     listenOptions.Protocols = HttpProtocols.Http2;
    // });
});


var app = builder.Build();

// 3) 映射你的 gRPC 服務類別
app.MapGrpcService<MemberSrv>();

// 4) 可選：提供一個根路由的提示文字
app.MapGet("/", () => "This server requires a gRPC client.");

app.Run();
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Notificacoes.Infra.Database.Contextos;
using Notificacoes.Worker;
using Notificacoes.Worker.Consumer;
using Notificacoes.Worker.Interfaces;
using Notificacoes.Worker.Servicos;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

builder.Services.AddMassTransit(x =>
{
    x.SetKebabCaseEndpointNameFormatter();

    x.AddConsumer<UsuarioRegistradoSendMailConsumer>();
    x.AddConsumer<UsuarioRegistradoLoggerConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("localhost", "/", h => 
        { 
            h.Username("guest"); 
            h.Password("guest"); 
        });

        //cfg.ConfigureEndpoints(context);
        cfg.ReceiveEndpoint("fila-usuario-registrado", e =>
        {
            e.ConfigureConsumer<UsuarioRegistradoSendMailConsumer>(context);
        });

        cfg.ReceiveEndpoint("fila-usuario-registrado-logger", e =>
        {
            e.ConfigureConsumer<UsuarioRegistradoLoggerConsumer>(context);
        });
    });
});

builder.Services.AddScoped<IEmailServico, EmailServico>();

builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();

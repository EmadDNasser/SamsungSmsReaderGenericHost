using System;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SamsungSmsReader;

Host.CreateDefaultBuilder(args)
    .ConfigureServices((context, services) =>
    {
        // Register Logger as singleton
        services.AddSingleton(new Logger(
            Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "sms_reader_log.txt"
            )
        ));

        // Register SmsReaderService
        services.AddScoped<SmsReaderService>();

        // Register main App
        services.AddScoped<App>();
    })
    .Build()
    .Services
    .GetRequiredService<App>()
    .Run();

using Rescuemap.consumer.Context;
using Rescuemap.consumer.Models;
using Rescuemap.consumer.Services;
using Rescuemap.consumer.Workers;

var builder = Host.CreateApplicationBuilder(args);
{
   builder.Services.Configure<KafkaSettings>(builder.Configuration.GetSection("Kafka"));

   builder.Services.AddHttpClient("ServiceApis");

   builder.Services.AddRescueContext(builder.Configuration);

   builder.Services.AddScoped<KafkaConsumerService>();

   builder.Services.AddHostedService<ConsumerWorker>();
}


var app = builder.Build();
{
   app.Run();
}

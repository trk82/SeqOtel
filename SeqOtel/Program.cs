using System.Diagnostics;
using System.Net.Http.Headers;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using OpenTelemetry;
using OpenTelemetry.Exporter;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace SeqOtel;

public class Program
{
    public static async Task Main(string[] args)
    {

        ActivitySource tracingSource = new("Example.Source");

        using var tracerProvider = Sdk.CreateTracerProviderBuilder()
                .ConfigureResource(r => r.AddService("My Service"))
                .AddSource("Example.Source")    
                .AddHttpClientInstrumentation()
                //.AddSqlClientInstrumentation();
            .AddConsoleExporter()
            .AddOtlpExporter(opt =>
            {
                opt.Endpoint = new Uri("http://localhost:5341/ingest/otlp/v1/traces");
                opt.Protocol = OtlpExportProtocol.HttpProtobuf;
               // opt.Headers = "X-Seq-ApiKey=8SpqPydk1V5uUk88ssm6";
            })    
            .Build();

        
        var services = new ServiceCollection();

        //services
        //    .AddOpenTelemetry()
        //    .ConfigureResource(res => res.AddService("ConsoleApp"))
        //    //.WithMetrics()
        //    .WithTracing(tracing =>
        //        tracing
        //            .AddHttpClientInstrumentation()
        //            .AddSource("Abc")
        //            .AddOtlpExporter(options =>
        //            {
        //                options.Endpoint = new Uri("http://localhost:5341/ingest/otlp/v1/traces");
        //                options.Protocol = OtlpExportProtocol.HttpProtobuf;
        //                options.Headers = "X-Seq-ApiKey=8SpqPydk1V5uUk88ssm6";
        //            })
        //            .AddConsoleExporter()
        //        );

        services.AddHttpClient("token",
            httpClient => { httpClient.BaseAddress = new Uri("http://localhost:8001"); });

        var sp = services.BuildServiceProvider();

        var client = sp.GetRequiredService<IHttpClientFactory>().CreateClient("token");

        try
        {
            using (Activity activity = tracingSource.StartActivity("Hello {Name}"))
            {
                activity?.SetTag("Name", "world");
                var h = GetHeader("mingazovrr1162", "", Encoding.UTF8);
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", h);
                var r = await client.PostAsync("api/v1/tokens", null);
            }
        }
        catch (Exception e)
        {
            
        }

        Console.WriteLine("Hello, World!");
    }

    static string GetHeader(string username, string password, Encoding encoding)
        => Convert.ToBase64String(encoding.GetBytes($"{username}:{password}"));
}
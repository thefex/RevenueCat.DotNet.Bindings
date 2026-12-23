using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MvvmCross.DependencyInjection;
using MvvmCross.Platforms.Ios.Hosting;
using MvvmCross.Platforms.Ios.Views;
using Sample.Core.Services;
using Sample.Core.ViewModels;
using Sample.iOS.Services;
using Serilog;
using Serilog.Events;

namespace Sample.iOS;

internal static class SampleHost
{
    public static void Start(UIWindow window)
    {
        Log.Logger = new LoggerConfiguration()
#if DEBUG
            .MinimumLevel.Verbose()
#else
            .MinimumLevel.Warning()
#endif
            .MinimumLevel.Override("MvxBind", LogEventLevel.Warning)
            .WriteTo.NSLog()
            .CreateLogger();

        MvxIosHostBuilder.CreateBuilder(window)
            .StartWith<MainViewModel>()
            .ConfigureServices(services =>
            {
                services.AddLogging(logging => logging.AddSerilog());
                services.AddMvxBindings(_ => { });
                services.AddSingleton<IRevenueCatService, RevenueCatService>();
                services.AddMvxViewModels(typeof(MainViewModel).Assembly);
                services.AddMvxIosViews(typeof(SampleHost).Assembly);
            })
            .Build()
            .Start()
            .GetAwaiter()
            .GetResult();
    }
}

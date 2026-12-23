using Android.Runtime;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MvvmCross.DependencyInjection;
using MvvmCross.Platforms.Android;
using MvvmCross.Platforms.Android.Core;
using MvvmCross.Platforms.Android.Hosting;
using MvvmCross.Platforms.Android.Views;
using MvvmCross.Plugin.Visibility.Platforms.Android;
using Sample.Android.Services;
using Sample.Core;
using Sample.Core.Services;
using Sample.Core.ViewModels;
using Serilog;
using Serilog.Events;

namespace Sample.Android;

[Application]
public class MainApplication : MvxAndroidApplication
{
    public MainApplication(IntPtr javaReference, JniHandleOwnership transfer)
        : base(javaReference, transfer) { }

    public override void OnCreate()
    {
        base.OnCreate();

        // Verbose RevenueCat SDK logging in debug builds (must be set before configuring).
#if DEBUG
        Com.Revenuecat.Purchases.Purchases.LogLevel = Com.Revenuecat.Purchases.LogLevel.Debug!;
#endif

        Com.Revenuecat.Purchases.Purchases.Configure(
            new Com.Revenuecat.Purchases.PurchasesConfiguration.Builder(this, KeyConstants.RevenueCatApiKey)
                .Build());

        StartHost();
    }

    private void StartHost()
    {
        Log.Logger = new LoggerConfiguration()
#if DEBUG
            .MinimumLevel.Verbose()
#else
            .MinimumLevel.Warning()
#endif
            .MinimumLevel.Override("MvxBind", LogEventLevel.Warning)
            .WriteTo.AndroidLog()
            .CreateLogger();

        MvxAndroidHostBuilder.CreateBuilder(this)
            .UsePresenter(services => new PaywallPresenter(
                [typeof(MainApplication).Assembly],
                services.GetRequiredService<IMvxAndroidActivityLifetimeListener>(),
                services.GetRequiredService<IMvxAndroidCurrentTopActivity>()))
            .StartWith<MainViewModel>()
            .ConfigureServices(services =>
            {
                services.AddLogging(logging => logging.AddSerilog());
                services.AddMvxBindings(_ => { });
                services.AddMvxVisibility();
                services.AddSingleton<IRevenueCatService, RevenueCatService>();
                services.AddMvxViewModels(typeof(MainViewModel).Assembly);
                services.AddMvxAndroidViews(typeof(MainApplication).Assembly);
            })
            .Build()
            .Start()
            .GetAwaiter()
            .GetResult();
    }
}

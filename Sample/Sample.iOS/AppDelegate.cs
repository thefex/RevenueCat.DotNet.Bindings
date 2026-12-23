using MvvmCross.Platforms.Ios.Core;
using Sample.Core;

namespace Sample.iOS;

[Register("AppDelegate")]
public class AppDelegate : MvxSceneApplicationDelegate
{
    public override bool FinishedLaunching(UIApplication application, NSDictionary launchOptions)
    {
        // Verbose RevenueCat SDK logging in debug builds (must be set before configuring).
#if DEBUG
        RevenueCat.RCPurchases.LogLevel = RevenueCat.RCLogLevel.Debug;
#endif

        // Configure RevenueCat — API key is set in KeyConstants
        RevenueCat.RCPurchases.ConfigureWithAPIKey(KeyConstants.RevenueCatApiKey);
        return base.FinishedLaunching(application, launchOptions);
    }
}

[Register("AppSceneDelegate")]
public class AppSceneDelegate : MvxSceneDelegate
{
    public override void WillConnect(UIScene scene, UISceneSession session, UISceneConnectionOptions connectionOptions)
    {
        Window = new UIWindow((UIWindowScene)scene);
        SampleHost.Start(Window);
        Window.MakeKeyAndVisible();
    }
}

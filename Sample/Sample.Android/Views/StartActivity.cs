using MvvmCross.Platforms.Android.Views;

namespace Sample.Android.Views;

/// <summary>Launcher Activity: MvvmCross runs the first navigation once it is in the foreground.</summary>
[Activity(Label = "RevenueCat Sample", MainLauncher = true, NoHistory = true, Theme = "@style/AppTheme")]
public class StartActivity : MvxStartActivity;

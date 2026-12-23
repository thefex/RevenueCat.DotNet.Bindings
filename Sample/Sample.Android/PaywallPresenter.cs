using MvvmCross.Platforms.Android;
using MvvmCross.Platforms.Android.Core;
using MvvmCross.Platforms.Android.Presenters;
using MvvmCross.Platforms.Android.Views;
using MvvmCross.ViewModels;
using Sample.Android.Views;
using Sample.Core.ViewModels;

namespace Sample.Android;

/// <summary>
/// Custom presenter that intercepts navigation to <see cref="PaywallViewModel"/> and instead
/// calls <see cref="MainView.LaunchPaywall"/> on the current top Activity, using RevenueCat's
/// <c>PaywallActivityLauncher</c>. This keeps the paywall launch tied to the Activity Result API
/// registered in <see cref="MainView.OnCreate"/> without MvvmCross managing a separate view.
/// All other navigation is handled by the default MvvmCross Android presenter.
/// </summary>
public class PaywallPresenter : MvxAndroidViewPresenter
{
    private readonly IMvxAndroidCurrentTopActivity _currentTopActivity;

    public PaywallPresenter(
        IEnumerable<System.Reflection.Assembly> androidViewAssemblies,
        IMvxAndroidActivityLifetimeListener activityLifetimeListener,
        IMvxAndroidCurrentTopActivity currentTopActivity)
        : base(androidViewAssemblies, activityLifetimeListener)
    {
        _currentTopActivity = currentTopActivity;
    }

    public override async Task<bool> Show(MvxViewModelRequest request)
    {
        if (request.ViewModelType == typeof(PaywallViewModel))
        {
            if (_currentTopActivity.Activity is MainView mainView)
            {
                mainView.LaunchPaywall();
                return true;
            }
        }

        return await base.Show(request);
    }
}

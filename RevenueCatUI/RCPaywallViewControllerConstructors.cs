using System;
using Foundation;
using RevenueCat;

namespace RevenueCatUI;

// The native initializers taking a RCPaywallPurchaseHandlerWithContext only differ from the older
// purchaseHandler ones by the handler type, so binding both as plain constructors would make existing
// calls resolve differently. Here the handler comes first, which keeps old calls unchanged.

public partial class RCPaywallViewController
{
    /// <summary>initWithOffering:displayCloseButton:shouldBlockTouchEvents:purchaseHandlerWithContext:dismissRequestedHandler:</summary>
    public RCPaywallViewController(
        RCPaywallPurchaseHandlerWithContext purchaseHandlerWithContext,
        RCOffering? offering,
        bool displayCloseButton,
        bool shouldBlockTouchEvents,
        Action<RCPaywallViewController>? dismissRequestedHandler)
        : base(NSObjectFlag.Empty)
    {
        InitializeHandle(
            InitWithPurchaseHandlerWithContext(offering, displayCloseButton, shouldBlockTouchEvents, purchaseHandlerWithContext, dismissRequestedHandler),
            "initWithOffering:displayCloseButton:shouldBlockTouchEvents:purchaseHandlerWithContext:dismissRequestedHandler:");
    }
}

public partial class RCPaywallFooterViewController
{
    /// <summary>initWithOffering:purchaseHandlerWithContext:dismissRequestedHandler:</summary>
    public RCPaywallFooterViewController(
        RCPaywallPurchaseHandlerWithContext purchaseHandlerWithContext,
        RCOffering? offering,
        Action<RCPaywallViewController>? dismissRequestedHandler)
        : base(NSObjectFlag.Empty)
    {
        InitializeHandle(
            InitWithPurchaseHandlerWithContext(offering, purchaseHandlerWithContext, dismissRequestedHandler),
            "initWithOffering:purchaseHandlerWithContext:dismissRequestedHandler:");
    }
}

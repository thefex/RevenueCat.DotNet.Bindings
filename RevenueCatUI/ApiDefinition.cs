using System;
using CoreFoundation;
using CoreGraphics;
using Foundation;
using ObjCRuntime;
using RevenueCat;
using RevenueCatUI;
using UIKit;

namespace RevenueCatUI {
	[Static]
	partial interface Constants {
		// extern double RevenueCatUIVersionNumber;
		[Field ("RevenueCatUIVersionNumber", "__Internal")]
		double RevenueCatUIVersionNumber { get; }


	}

	// @interface RCCustomerCenterViewController : UIViewController
	[NoWatch, NoTV, NoMac, iOS (15, 0)]
	[BaseType (typeof (UIViewController))]
	interface RCCustomerCenterViewController {
		// -(instancetype _Nonnull)initWithDelegate:(id<RCCustomerCenterViewControllerDelegate> _Nullable)delegate __attribute__((objc_designated_initializer));
		[Export ("initWithDelegate:")]
		[DesignatedInitializer]
		NativeHandle Constructor ([NullAllowed] RCCustomerCenterViewControllerDelegate @delegate);

		// -(void)viewDidLoad;
		[Export ("viewDidLoad")]
		void ViewDidLoad ();

		// -(void)viewDidDisappear:(BOOL)animated;
		[Export ("viewDidDisappear:")]
		void ViewDidDisappear (bool animated);
	}

	// @protocol RCCustomerCenterViewControllerDelegate <NSObject>
	[NoWatch, NoTV, NoMac, iOS (15, 0)]
	[Protocol, Model]
	[BaseType (typeof (NSObject))]
	interface RCCustomerCenterViewControllerDelegate {
		// @optional -(void)customerCenterViewControllerDidStartRestore:(RCCustomerCenterViewController * _Nonnull)controller;
		[Export ("customerCenterViewControllerDidStartRestore:")]
		void CustomerCenterViewControllerDidStartRestore (RCCustomerCenterViewController controller);

		// @optional -(void)customerCenterViewController:(RCCustomerCenterViewController * _Nonnull)controller didInitiateRestoreWithResume:(void (^ _Nonnull)(BOOL))resume;
		[Export ("customerCenterViewController:didInitiateRestoreWithResume:")]
		void CustomerCenterViewController (RCCustomerCenterViewController controller, Action<bool> resume);

		// @optional -(void)customerCenterViewController:(RCCustomerCenterViewController * _Nonnull)controller didFinishRestoringWithCustomerInfo:(RCCustomerInfo * _Nonnull)customerInfo;
		[Export ("customerCenterViewController:didFinishRestoringWithCustomerInfo:")]
		void CustomerCenterViewController (RCCustomerCenterViewController controller, RCCustomerInfo customerInfo);

		// @optional -(void)customerCenterViewController:(RCCustomerCenterViewController * _Nonnull)controller didFailRestoringWithError:(NSError * _Nonnull)error;
		[Export ("customerCenterViewController:didFailRestoringWithError:")]
		void CustomerCenterViewController (RCCustomerCenterViewController controller, NSError error);

		// @optional -(void)customerCenterViewControllerDidShowManageSubscriptions:(RCCustomerCenterViewController * _Nonnull)controller;
		[Export ("customerCenterViewControllerDidShowManageSubscriptions:")]
		void CustomerCenterViewControllerDidShowManageSubscriptions (RCCustomerCenterViewController controller);

		// @optional -(void)customerCenterViewController:(RCCustomerCenterViewController * _Nonnull)controller didStartRefundRequestForProductId:(NSString * _Nonnull)productId;
		[Export ("customerCenterViewController:didStartRefundRequestForProductId:")]
		void CustomerCenterViewController (RCCustomerCenterViewController controller, string productId);

		// @optional -(void)customerCenterViewController:(RCCustomerCenterViewController * _Nonnull)controller didCompleteRefundRequestForProductId:(NSString * _Nonnull)productId withStatus:(enum RCRefundRequestStatus)status;
		[Export ("customerCenterViewController:didCompleteRefundRequestForProductId:withStatus:")]
		void CustomerCenterViewControllerDidCompleteRefundRequest (RCCustomerCenterViewController controller, string productId, RCRefundRequestStatus status);

		// @optional -(void)customerCenterViewController:(RCCustomerCenterViewController * _Nonnull)controller didCompleteFeedbackSurveyWithOptionId:(NSString * _Nonnull)optionId;
		[Export ("customerCenterViewController:didCompleteFeedbackSurveyWithOptionId:")]
		void CustomerCenterViewControllerDidCompleteFeedbackSurvey (RCCustomerCenterViewController controller, string optionId);

		// @optional -(void)customerCenterViewController:(RCCustomerCenterViewController * _Nonnull)controller didSelectChangePlansWithOptionId:(NSString * _Nonnull)optionId;
		[Export ("customerCenterViewController:didSelectChangePlansWithOptionId:")]
		void CustomerCenterViewControllerDidSelectChangePlans (RCCustomerCenterViewController controller, string optionId);

		// @optional -(void)customerCenterViewController:(RCCustomerCenterViewController * _Nonnull)controller didSelectCustomActionWithIdentifier:(NSString * _Nonnull)actionIdentifier purchaseIdentifier:(NSString * _Nullable)purchaseIdentifier;
		[Export ("customerCenterViewController:didSelectCustomActionWithIdentifier:purchaseIdentifier:")]
		void CustomerCenterViewController (RCCustomerCenterViewController controller, string actionIdentifier, [NullAllowed] string purchaseIdentifier);

		// @optional -(void)customerCenterViewControllerDidSucceedWithPromotionalOffer:(RCCustomerCenterViewController * _Nonnull)controller;
		[Export ("customerCenterViewControllerDidSucceedWithPromotionalOffer:")]
		void CustomerCenterViewControllerDidSucceedWithPromotionalOffer (RCCustomerCenterViewController controller);

		// @optional -(void)customerCenterViewController:(RCCustomerCenterViewController * _Nonnull)controller didSucceedWithPromotionalOffer:(NSString * _Nonnull)offerId customerInfo:(RCCustomerInfo * _Nonnull)customerInfo transaction:(RCStoreTransaction * _Nonnull)transaction;
		[Export ("customerCenterViewController:didSucceedWithPromotionalOffer:customerInfo:transaction:")]
		void CustomerCenterViewController (RCCustomerCenterViewController controller, string offerId, RCCustomerInfo customerInfo, RCStoreTransaction transaction);

		// @optional -(void)customerCenterViewControllerWasDismissed:(RCCustomerCenterViewController * _Nonnull)controller;
		[Export ("customerCenterViewControllerWasDismissed:")]
		void CustomerCenterViewControllerWasDismissed (RCCustomerCenterViewController controller);
	}

	// @interface RCPaywallViewController : UIViewController
	[TV (15, 0), Mac (12, 0), iOS (15, 0)]
	[BaseType (typeof (UIViewController))]
	interface RCPaywallViewController {
		[Wrap ("WeakDelegate")]
		[NullAllowed]
		RCPaywallViewControllerDelegate Delegate { get; set; }

		// @property (nonatomic, weak) id<RCPaywallViewControllerDelegate> _Nullable delegate;
		[NullAllowed, Export ("delegate", ArgumentSemantic.Weak)]
		NSObject WeakDelegate { get; set; }

		// -(void)setCustomVariable:(NSString * _Nonnull)value forKey:(NSString * _Nonnull)key;
		[Export ("setCustomVariable:forKey:")]
		void SetCustomVariable (string value, string key);

		// -(void)setCustomVariableNumber:(double)value forKey:(NSString * _Nonnull)key;
		[Export ("setCustomVariableNumber:forKey:")]
		void SetCustomVariableNumber (double value, string key);

		// -(void)setCustomVariableBool:(BOOL)value forKey:(NSString * _Nonnull)key;
		[Export ("setCustomVariableBool:forKey:")]
		void SetCustomVariableBool (bool value, string key);

		// -(instancetype _Nonnull)initWithOffering:(RCOffering * _Nullable)offering displayCloseButton:(BOOL)displayCloseButton shouldBlockTouchEvents:(BOOL)shouldBlockTouchEvents dismissRequestedHandler:(void (^ _Nullable)(RCPaywallViewController * _Nonnull))dismissRequestedHandler;
		[Export ("initWithOffering:displayCloseButton:shouldBlockTouchEvents:dismissRequestedHandler:")]
		NativeHandle Constructor ([NullAllowed] RCOffering offering, bool displayCloseButton, bool shouldBlockTouchEvents, [NullAllowed] Action<RCPaywallViewController> dismissRequestedHandler);

		// -(instancetype _Nonnull)initWithOffering:(RCOffering * _Nullable)offering displayCloseButton:(BOOL)displayCloseButton shouldBlockTouchEvents:(BOOL)shouldBlockTouchEvents purchaseHandler:(id<RCPaywallPurchaseHandler> _Nullable)purchaseHandler dismissRequestedHandler:(void (^ _Nullable)(RCPaywallViewController * _Nonnull))dismissRequestedHandler;
		[Export ("initWithOffering:displayCloseButton:shouldBlockTouchEvents:purchaseHandler:dismissRequestedHandler:")]
		NativeHandle Constructor ([NullAllowed] RCOffering offering, bool displayCloseButton, bool shouldBlockTouchEvents, [NullAllowed] NSObject purchaseHandler, [NullAllowed] Action<RCPaywallViewController> dismissRequestedHandler);

		// Exposed as a constructor in RCPaywallViewControllerConstructors.cs (would be ambiguous with the purchaseHandler one).
		// -(instancetype _Nonnull)initWithOffering:(RCOffering * _Nullable)offering displayCloseButton:(BOOL)displayCloseButton shouldBlockTouchEvents:(BOOL)shouldBlockTouchEvents purchaseHandlerWithContext:(id<RCPaywallPurchaseHandlerWithContext> _Nonnull)purchaseHandlerWithContext dismissRequestedHandler:(void (^ _Nullable)(RCPaywallViewController * _Nonnull))dismissRequestedHandler;
		[Internal]
		[Export ("initWithOffering:displayCloseButton:shouldBlockTouchEvents:purchaseHandlerWithContext:dismissRequestedHandler:")]
		NativeHandle InitWithPurchaseHandlerWithContext ([NullAllowed] RCOffering offering, bool displayCloseButton, bool shouldBlockTouchEvents, RCPaywallPurchaseHandlerWithContext purchaseHandlerWithContext, [NullAllowed] Action<RCPaywallViewController> dismissRequestedHandler);

		// -(void)viewDidLoad;
		[Export ("viewDidLoad")]
		void ViewDidLoad ();

		// -(void)viewWillAppear:(BOOL)animated;
		[Export ("viewWillAppear:")]
		void ViewWillAppear (bool animated);

		// -(void)viewDidDisappear:(BOOL)animated;
		[Export ("viewDidDisappear:")]
		void ViewDidDisappear (bool animated);

		// -(void)updateWithOffering:(RCOffering * _Nonnull)offering;
		[Export ("updateWithOffering:")]
		void UpdateWithOffering (RCOffering offering);

		// -(void)updateWithOfferingIdentifier:(NSString * _Nonnull)offeringIdentifier __attribute__((deprecated("use init with Offering instead")));
		[Export ("updateWithOfferingIdentifier:")]
		void UpdateWithOfferingIdentifier (string offeringIdentifier);

		// -(void)updateWithOfferingIdentifier:(NSString * _Nonnull)offeringIdentifier presentedOfferingContext:(RCPresentedOfferingContext * _Nullable)presentedOfferingContext;
		[Export ("updateWithOfferingIdentifier:presentedOfferingContext:")]
		void UpdateWithOfferingIdentifier (string offeringIdentifier, [NullAllowed] RCPresentedOfferingContext presentedOfferingContext);

		// -(void)updateWithDisplayCloseButton:(BOOL)displayCloseButton;
		[Export ("updateWithDisplayCloseButton:")]
		void UpdateWithDisplayCloseButton (bool displayCloseButton);

		// -(void)updateFontWithFontName:(NSString * _Nonnull)fontName;
		[Export ("updateFontWithFontName:")]
		void UpdateFontWithFontName (string fontName);

		// -(void)touchesBegan:(NSSet<UITouch *> * _Nonnull)touches withEvent:(UIEvent * _Nullable)event;
		[Export ("touchesBegan:withEvent:")]
		void TouchesBegan (NSSet<UITouch> touches, [NullAllowed] UIEvent @event);

		// -(void)touchesMoved:(NSSet<UITouch *> * _Nonnull)touches withEvent:(UIEvent * _Nullable)event;
		[Export ("touchesMoved:withEvent:")]
		void TouchesMoved (NSSet<UITouch> touches, [NullAllowed] UIEvent @event);

		// -(void)touchesEnded:(NSSet<UITouch *> * _Nonnull)touches withEvent:(UIEvent * _Nullable)event;
		[Export ("touchesEnded:withEvent:")]
		void TouchesEnded (NSSet<UITouch> touches, [NullAllowed] UIEvent @event);

		// -(void)touchesCancelled:(NSSet<UITouch *> * _Nonnull)touches withEvent:(UIEvent * _Nullable)event;
		[Export ("touchesCancelled:withEvent:")]
		void TouchesCancelled (NSSet<UITouch> touches, [NullAllowed] UIEvent @event);

		// (merged from RevenueCatUI_Swift_574 — UIAdaptivePresentationControllerDelegate extension)
		[Export ("presentationControllerShouldDismiss:")]
		bool PresentationControllerShouldDismiss (UIPresentationController presentationController);

		[Export ("presentationControllerDidAttemptToDismiss:")]
		void PresentationControllerDidAttemptToDismiss (UIPresentationController presentationController);

		[Export ("presentationControllerWillDismiss:")]
		void PresentationControllerWillDismiss (UIPresentationController presentationController);

		[Export ("presentationControllerDidDismiss:")]
		void PresentationControllerDidDismiss (UIPresentationController presentationController);
	}

	// @interface RCPaywallFooterViewController : RCPaywallViewController
	[TV (15, 0), Mac (12, 0), iOS (15, 0)]
	[BaseType (typeof (RCPaywallViewController))]
	interface RCPaywallFooterViewController {
		// -(instancetype _Nonnull)initWithOffering:(RCOffering * _Nullable)offering purchaseHandler:(id<RCPaywallPurchaseHandler> _Nullable)purchaseHandler dismissRequestedHandler:(void (^ _Nullable)(RCPaywallViewController * _Nonnull))dismissRequestedHandler __attribute__((objc_designated_initializer));
		[Export ("initWithOffering:purchaseHandler:dismissRequestedHandler:")]
		[DesignatedInitializer]
		NativeHandle Constructor ([NullAllowed] RCOffering offering, [NullAllowed] NSObject purchaseHandler, [NullAllowed] Action<RCPaywallViewController> dismissRequestedHandler);

		// Exposed as a constructor in RCPaywallViewControllerConstructors.cs (would be ambiguous with the purchaseHandler one).
		// -(instancetype _Nonnull)initWithOffering:(RCOffering * _Nullable)offering purchaseHandlerWithContext:(id<RCPaywallPurchaseHandlerWithContext> _Nonnull)purchaseHandlerWithContext dismissRequestedHandler:(void (^ _Nullable)(RCPaywallViewController * _Nonnull))dismissRequestedHandler __attribute__((objc_designated_initializer));
		[Internal]
		[Export ("initWithOffering:purchaseHandlerWithContext:dismissRequestedHandler:")]
		NativeHandle InitWithPurchaseHandlerWithContext ([NullAllowed] RCOffering offering, RCPaywallPurchaseHandlerWithContext purchaseHandlerWithContext, [NullAllowed] Action<RCPaywallViewController> dismissRequestedHandler);

		// -(instancetype _Nonnull)initWithOffering:(RCOffering * _Nullable)offering dismissRequestedHandler:(void (^ _Nullable)(RCPaywallViewController * _Nonnull))dismissRequestedHandler __attribute__((objc_designated_initializer));
		[Export ("initWithOffering:dismissRequestedHandler:")]
		[DesignatedInitializer]
		NativeHandle Constructor ([NullAllowed] RCOffering offering, [NullAllowed] Action<RCPaywallViewController> dismissRequestedHandler);

		// -(instancetype _Nonnull)initWithOfferingIdentifier:(NSString * _Nonnull)offeringIdentifier dismissRequestedHandler:(void (^ _Nullable)(RCPaywallViewController * _Nonnull))dismissRequestedHandler __attribute__((objc_designated_initializer)) __attribute__((deprecated("use init with Offering instead")));
		[Export ("initWithOfferingIdentifier:dismissRequestedHandler:")]
		[DesignatedInitializer]
		NativeHandle Constructor (string offeringIdentifier, [NullAllowed] Action<RCPaywallViewController> dismissRequestedHandler);

		// -(instancetype _Nonnull)initWithOfferingIdentifier:(NSString * _Nonnull)offeringIdentifier presentedOfferingContext:(RCPresentedOfferingContext * _Nullable)presentedOfferingContext dismissRequestedHandler:(void (^ _Nullable)(RCPaywallViewController * _Nonnull))dismissRequestedHandler __attribute__((objc_designated_initializer));
		[Export ("initWithOfferingIdentifier:presentedOfferingContext:dismissRequestedHandler:")]
		[DesignatedInitializer]
		NativeHandle Constructor (string offeringIdentifier, [NullAllowed] RCPresentedOfferingContext presentedOfferingContext, [NullAllowed] Action<RCPaywallViewController> dismissRequestedHandler);

		// -(instancetype _Nonnull)initWithOfferingIdentifier:(NSString * _Nonnull)offeringIdentifier fontName:(NSString * _Nonnull)fontName dismissRequestedHandler:(void (^ _Nullable)(RCPaywallViewController * _Nonnull))dismissRequestedHandler __attribute__((objc_designated_initializer)) __attribute__((deprecated("use init with Offering instead")));
		[Export ("initWithOfferingIdentifier:fontName:dismissRequestedHandler:")]
		[DesignatedInitializer]
		NativeHandle Constructor (string offeringIdentifier, string fontName, [NullAllowed] Action<RCPaywallViewController> dismissRequestedHandler);

		// -(instancetype _Nonnull)initWithOfferingIdentifier:(NSString * _Nonnull)offeringIdentifier presentedOfferingContext:(RCPresentedOfferingContext * _Nullable)presentedOfferingContext fontName:(NSString * _Nonnull)fontName dismissRequestedHandler:(void (^ _Nullable)(RCPaywallViewController * _Nonnull))dismissRequestedHandler __attribute__((objc_designated_initializer));
		[Export ("initWithOfferingIdentifier:presentedOfferingContext:fontName:dismissRequestedHandler:")]
		[DesignatedInitializer]
		NativeHandle Constructor (string offeringIdentifier, [NullAllowed] RCPresentedOfferingContext presentedOfferingContext, string fontName, [NullAllowed] Action<RCPaywallViewController> dismissRequestedHandler);

	}

	// @protocol RCPaywallPurchaseHandler
	/*
  Check whether adding [Model] to this declaration is appropriate.
  [Model] is used to generate a C# class that implements this protocol,
  and might be useful for protocols that consumers are supposed to implement,
  since consumers can subclass the generated class instead of implementing
  the generated interface. If consumers are not supposed to implement this
  protocol, then [Model] is redundant and will generate code that will never
  be used.
*/
	[TV (15, 0), Mac (12, 0), iOS (15, 0)]
	[Protocol, Model]
	[BaseType (typeof (NSObject))]
	interface RCPaywallPurchaseHandler {
		// @required -(void)performPurchaseFor:(RCPackage * _Nonnull)package completion:(void (^ _Nonnull)(BOOL, NSError * _Nullable))completion;
		[Abstract]
		[Export ("performPurchaseFor:completion:")]
		void PerformPurchaseFor (RCPackage package, Action<bool, NSError> completion);

		// @required -(void)performRestoreWithCompletion:(void (^ _Nonnull)(BOOL, NSError * _Nullable))completion;
		[Abstract]
		[Export ("performRestoreWithCompletion:")]
		void PerformRestoreWithCompletion (Action<bool, NSError> completion);
	}

	// @interface RCPaywallPurchaseContext : NSObject
	[TV (15, 0), Mac (12, 0), iOS (15, 0)]
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface RCPaywallPurchaseContext {
		// @property (readonly, nonatomic, strong) RCPackage * _Nonnull package;
		[Export ("package", ArgumentSemantic.Strong)]
		RCPackage Package { get; }

		// @property (readonly, nonatomic, strong) RCPromotionalOffer * _Nullable promotionalOffer;
		[NullAllowed, Export ("promotionalOffer", ArgumentSemantic.Strong)]
		RCPromotionalOffer PromotionalOffer { get; }
	}

	// @protocol RCPaywallPurchaseHandlerWithContext
	[TV (15, 0), Mac (12, 0), iOS (15, 0)]
	[Protocol, Model]
	[BaseType (typeof (NSObject))]
	interface RCPaywallPurchaseHandlerWithContext {
		// @required -(void)performPurchaseWith:(RCPaywallPurchaseContext * _Nonnull)context completion:(void (^ _Nonnull)(BOOL, NSError * _Nullable))completion;
		[Abstract]
		[Export ("performPurchaseWith:completion:")]
		void PerformPurchaseWith (RCPaywallPurchaseContext context, Action<bool, NSError> completion);

		// @required -(void)performRestoreWithCompletion:(void (^ _Nonnull)(BOOL, NSError * _Nullable))completion;
		[Abstract]
		[Export ("performRestoreWithCompletion:")]
		void PerformRestoreWithCompletion (Action<bool, NSError> completion);
	}

	// @interface RCFlowEvent : NSObject
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface RCFlowEvent {
		// @property (readonly, copy, nonatomic) NSDictionary<NSString *,id> * _Nonnull rawProperties;
		[Export ("rawProperties", ArgumentSemantic.Copy)]
		NSDictionary<NSString, NSObject> RawProperties { get; }

		// -(BOOL)isEqual:(id _Nullable)object __attribute__((warn_unused_result("")));
		[Export ("isEqual:")]
		bool IsEqual ([NullAllowed] NSObject @object);

		// @property (readonly, nonatomic) NSUInteger hash;
		[Export ("hash")]
		nuint Hash { get; }

		// @property (readonly, copy, nonatomic) NSString * _Nonnull description;
		[Export ("description")]
		string Description { get; }
	}

	// @interface RCPaywallInteractionEvent : NSObject
	[BaseType (typeof (NSObject))]
	[DisableDefaultCtor]
	interface RCPaywallInteractionEvent {
		// @property (readonly, copy, nonatomic) NSDictionary<NSString *,id> * _Nonnull rawProperties;
		[Export ("rawProperties", ArgumentSemantic.Copy)]
		NSDictionary<NSString, NSObject> RawProperties { get; }

		// -(BOOL)isEqual:(id _Nullable)object __attribute__((warn_unused_result("")));
		[Export ("isEqual:")]
		bool IsEqual ([NullAllowed] NSObject @object);

		// @property (readonly, nonatomic) NSUInteger hash;
		[Export ("hash")]
		nuint Hash { get; }

		// @property (readonly, copy, nonatomic) NSString * _Nonnull description;
		[Export ("description")]
		string Description { get; }
	}

	// @protocol RCPaywallViewControllerDelegate
	[TV (15, 0), Mac (12, 0), iOS (15, 0)]
	[Protocol, Model]
	[BaseType (typeof (NSObject))]
	interface RCPaywallViewControllerDelegate {
		// @optional -(void)paywallViewControllerDidStartPurchase:(RCPaywallViewController * _Nonnull)controller;
		[Export ("paywallViewControllerDidStartPurchase:")]
		void PaywallViewControllerDidStartPurchase (RCPaywallViewController controller);

		// @optional -(void)paywallViewController:(RCPaywallViewController * _Nonnull)controller didStartPurchaseWithPackage:(RCPackage * _Nonnull)package;
		[Export ("paywallViewController:didStartPurchaseWithPackage:")]
		void PaywallViewController (RCPaywallViewController controller, RCPackage package);

		// @optional -(void)paywallViewController:(RCPaywallViewController * _Nonnull)controller didFinishPurchasingWithCustomerInfo:(RCCustomerInfo * _Nonnull)customerInfo;
		[Export ("paywallViewController:didFinishPurchasingWithCustomerInfo:")]
		void PaywallViewController (RCPaywallViewController controller, RCCustomerInfo customerInfo);

		// @optional -(void)paywallViewController:(RCPaywallViewController * _Nonnull)controller didFinishPurchasingWithCustomerInfo:(RCCustomerInfo * _Nonnull)customerInfo transaction:(RCStoreTransaction * _Nullable)transaction;
		[Export ("paywallViewController:didFinishPurchasingWithCustomerInfo:transaction:")]
		void PaywallViewController (RCPaywallViewController controller, RCCustomerInfo customerInfo, [NullAllowed] RCStoreTransaction transaction);

		// @optional -(void)paywallViewControllerDidCancelPurchase:(RCPaywallViewController * _Nonnull)controller;
		[Export ("paywallViewControllerDidCancelPurchase:")]
		void PaywallViewControllerDidCancelPurchase (RCPaywallViewController controller);

		// @optional -(void)paywallViewController:(RCPaywallViewController * _Nonnull)controller didFailPurchasingWithError:(NSError * _Nonnull)error;
		[Export ("paywallViewController:didFailPurchasingWithError:")]
		void PaywallViewController (RCPaywallViewController controller, NSError error);

		// @optional -(void)paywallViewControllerDidStartRestore:(RCPaywallViewController * _Nonnull)controller;
		[Export ("paywallViewControllerDidStartRestore:")]
		void PaywallViewControllerDidStartRestore (RCPaywallViewController controller);

		// @optional -(void)paywallViewController:(RCPaywallViewController * _Nonnull)controller didFinishRestoringWithCustomerInfo:(RCCustomerInfo * _Nonnull)customerInfo;
		[Export ("paywallViewController:didFinishRestoringWithCustomerInfo:")]
		void PaywallViewControllerDidFinishRestoring (RCPaywallViewController controller, RCCustomerInfo customerInfo);

		// @optional -(void)paywallViewController:(RCPaywallViewController * _Nonnull)controller didFailRestoringWithError:(NSError * _Nonnull)error;
		[Export ("paywallViewController:didFailRestoringWithError:")]
		void PaywallViewControllerDidFailRestoring (RCPaywallViewController controller, NSError error);

		// @optional -(void)paywallViewControllerWasDismissed:(RCPaywallViewController * _Nonnull)controller;
		[Export ("paywallViewControllerWasDismissed:")]
		void PaywallViewControllerWasDismissed (RCPaywallViewController controller);

		// @optional -(void)paywallViewController:(RCPaywallViewController * _Nonnull)controller didChangeSizeTo:(CGSize)size;
		[Export ("paywallViewController:didChangeSizeTo:")]
		void PaywallViewControllerDidChangeSize (RCPaywallViewController controller, CGSize size);

		// @optional -(void)paywallViewController:(RCPaywallViewController * _Nonnull)controller willPresentExitOfferController:(RCPaywallViewController * _Nonnull)exitOfferController;
		[Export ("paywallViewController:willPresentExitOfferController:")]
		void PaywallViewControllerWillPresentExitOffer (RCPaywallViewController controller, RCPaywallViewController exitOfferController);

		// @optional -(void)paywallViewController:(RCPaywallViewController * _Nonnull)controller didInitiatePurchaseWithPackage:(RCPackage * _Nonnull)package resume:(void (^ _Nonnull)(BOOL))resume;
		[Export ("paywallViewController:didInitiatePurchaseWithPackage:resume:")]
		void PaywallViewController (RCPaywallViewController controller, RCPackage package, Action<bool> resume);

		// @optional -(void)paywallViewController:(RCPaywallViewController * _Nonnull)controller didInitiateRestoreWithResume:(void (^ _Nonnull)(BOOL))resume;
		[Export ("paywallViewController:didInitiateRestoreWithResume:")]
		void PaywallViewController (RCPaywallViewController controller, Action<bool> resume);

		// @optional -(void)paywallViewControllerDidOpenWebCheckout:(RCPaywallViewController * _Nonnull)controller;
		[Export ("paywallViewControllerDidOpenWebCheckout:")]
		void PaywallViewControllerDidOpenWebCheckout (RCPaywallViewController controller);

		// @optional -(void)paywallViewController:(RCPaywallViewController * _Nonnull)controller didOpenURL:(NSURL * _Nonnull)url;
		[Export ("paywallViewController:didOpenURL:")]
		void PaywallViewController (RCPaywallViewController controller, NSUrl url);

		// @optional -(void)paywallViewController:(RCPaywallViewController * _Nonnull)controller didTrackInteraction:(RCPaywallInteractionEvent * _Nonnull)event;
		[Export ("paywallViewController:didTrackInteraction:")]
		void PaywallViewController (RCPaywallViewController controller, RCPaywallInteractionEvent @event);

		// @optional -(void)paywallViewController:(RCPaywallViewController * _Nonnull)controller didTrackFlowEvent:(RCFlowEvent * _Nonnull)event;
		[Export ("paywallViewController:didTrackFlowEvent:")]
		void PaywallViewController (RCPaywallViewController controller, RCFlowEvent @event);
	}

	// @interface RevenueCatUI_Swift_705 (RCPurchases) — web checkout paywall presentation (5.84.0)
	[Category]
	[BaseType (typeof (RCPurchases))]
	interface RCPurchases_RevenueCatUI_WebCheckout {
		// -(BOOL)presentPaywallFrom:(NSURL * _Nonnull)url viewController:(UIViewController * _Nullable)viewController __attribute__((warn_unused_result(""))) __attribute__((availability(macos, introduced=12.0))) __attribute__((availability(ios, introduced=15.0)));
		[Mac (12, 0), iOS (15, 0)]
		[Export ("presentPaywallFrom:viewController:")]
		bool PresentPaywallFrom (NSUrl url, [NullAllowed] UIViewController viewController);

		// -(BOOL)presentPaywallFrom:(NSURL * _Nonnull)url window:(UIWindow * _Nullable)window __attribute__((warn_unused_result(""))) __attribute__((availability(macos, introduced=12.0))) __attribute__((availability(ios, introduced=15.0)));
		[Mac (12, 0), iOS (15, 0)]
		[Export ("presentPaywallFrom:window:")]
		bool PresentPaywallFromWindow (NSUrl url, [NullAllowed] UIWindow window);

		// -(BOOL)presentPaywallFrom:(NSURL * _Nonnull)url scene:(UIWindowScene * _Nullable)scene __attribute__((warn_unused_result(""))) __attribute__((availability(macos, introduced=12.0))) __attribute__((availability(ios, introduced=15.0)));
		[Mac (12, 0), iOS (15, 0)]
		[Export ("presentPaywallFrom:scene:")]
		bool PresentPaywallFromScene (NSUrl url, [NullAllowed] UIWindowScene scene);

		// -(BOOL)presentPaywallFrom:(NSURL * _Nonnull)url __attribute__((warn_unused_result(""))) __attribute__((availability(macos, introduced=12.0))) __attribute__((availability(ios, introduced=15.0)));
		[Mac (12, 0), iOS (15, 0)]
		[Export ("presentPaywallFrom:")]
		bool PresentPaywallFrom (NSUrl url);
	}
}

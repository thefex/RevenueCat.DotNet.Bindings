# Build New Version of RevenueCat Frameworks and .NET Bindings

Follow these steps whenever a new version of RevenueCat is released and you need to update the xcframeworks and regenerate the .NET iOS bindings.

---

## Prerequisites

- Xcode installed, in the version the .NET iOS workload expects (Xcode 27.3 for workload set 11.0.101.2). If
  `xcode-select` points at another one, set `DEVELOPER_DIR=/Applications/Xcode.app/Contents/Developer` for the
  commands below instead of switching it globally. The Xcode version also matters for the API: RevenueCat compiles
  the newest StoreKit features only when the SDK has them.
- CocoaPods installed (`sudo gem install cocoapods`)
- Objective Sharpie installed (`dotnet tool install -g dotnet-sharpie`, available as `sharpie`). If its runtime is
  missing, run it with `DOTNET_ROLL_FORWARD=Major`.
- .NET 11 SDK with iOS workload installed (`dotnet workload install ios`)

---

## Step 1 — Prepare a temporary Xcode workspace

Create a temporary working directory outside the repo, then set up a minimal Xcode project with CocoaPods.

```bash
mkdir -p ~/tmp/rcbuild && cd ~/tmp/rcbuild
```

Create a blank Xcode project named `revenuecatbindings` (single-view iOS app target), then add a `Podfile` in the same folder.

> RevenueCat stopped publishing to CocoaPods trunk (last version there: 5.99.2), so a plain `pod 'RevenueCat'`
> silently installs an old SDK. The podspecs are still maintained in the repo: install from the git tag.

```ruby
platform :ios, '16.0'
use_frameworks!

RC_VERSION = 'NEW_VERSION'
RC_GIT = 'https://github.com/RevenueCat/purchases-ios.git'

target 'revenuecatbindings' do
  pod 'RevenueCat', :git => RC_GIT, :tag => RC_VERSION
  pod 'RevenueCatUI', :git => RC_GIT, :tag => RC_VERSION
end

# Xcode 27+ only supports deployment targets 15.0+, but the RevenueCat podspecs
# default to 13.0 — without this hook every pod target fails to build.
post_install do |installer|
  installer.pods_project.targets.each do |target|
    target.build_configurations.each do |config|
      config.build_settings['IPHONEOS_DEPLOYMENT_TARGET'] = '15.0'
    end
  end
end
```

> The resulting frameworks have `MinimumOSVersion 15.0`, so keep
> `<SupportedOSPlatformVersion>` in both iOS binding csproj files at `15.0`.

Install pods:

```bash
pod install
```

---

## Step 2 — Build Debug configuration (device + simulator)

> **Note:** pass `CODE_SIGNING_ALLOWED=NO CODE_SIGNING_REQUIRED=NO CODE_SIGN_IDENTITY=` on every
> xcodebuild invocation — the dummy app target has no development team and device builds fail on
> signing otherwise. The frameworks don't need to be signed (app packaging re-signs them).

```bash
# Device — Debug
xcodebuild \
  -workspace revenuecatbindings.xcworkspace \
  -scheme revenuecatbindings \
  -configuration Debug \
  -sdk iphoneos \
  -derivedDataPath temporary-debug \
  ONLY_ACTIVE_ARCH=NO \
  BUILD_LIBRARY_FOR_DISTRIBUTION=YES \
  CODE_SIGNING_ALLOWED=NO CODE_SIGNING_REQUIRED=NO CODE_SIGN_IDENTITY= \
  build

# Simulator — Debug
xcodebuild \
  -workspace revenuecatbindings.xcworkspace \
  -scheme revenuecatbindings \
  -configuration Debug \
  -sdk iphonesimulator \
  -derivedDataPath temporary-debug-sim \
  ONLY_ACTIVE_ARCH=NO \
  BUILD_LIBRARY_FOR_DISTRIBUTION=YES \
  build
```

---

## Step 3 — Build Release configuration (device + simulator)

```bash
# Device — Release
xcodebuild \
  -workspace revenuecatbindings.xcworkspace \
  -scheme revenuecatbindings \
  -configuration Release \
  -sdk iphoneos \
  -derivedDataPath temporary-release \
  ONLY_ACTIVE_ARCH=NO \
  BUILD_LIBRARY_FOR_DISTRIBUTION=YES \
  build

# Simulator — Release
xcodebuild \
  -workspace revenuecatbindings.xcworkspace \
  -scheme revenuecatbindings \
  -configuration Release \
  -sdk iphonesimulator \
  -derivedDataPath temporary-release-sim \
  ONLY_ACTIVE_ARCH=NO \
  BUILD_LIBRARY_FOR_DISTRIBUTION=YES \
  build
```

---

## Step 4 — Create xcframeworks

Do this for both `RevenueCat` and `RevenueCatUI`. Repeat the pattern below, replacing `RevenueCat` with `RevenueCatUI` where needed.

> **Note:** CocoaPods puts each pod's products in a per-pod subdirectory:
> `Build/Products/<Config>-<sdk>/RevenueCat/RevenueCat.framework` (not directly in the products dir).

### RevenueCat — Debug xcframework

```bash
xcodebuild -create-xcframework \
  -framework temporary-debug/Build/Products/Debug-iphoneos/RevenueCat/RevenueCat.framework \
  -framework temporary-debug-sim/Build/Products/Debug-iphonesimulator/RevenueCat/RevenueCat.framework \
  -output RevenueCat-debug.xcframework
```

### RevenueCat — Release xcframework

```bash
xcodebuild -create-xcframework \
  -framework temporary-release/Build/Products/Release-iphoneos/RevenueCat/RevenueCat.framework \
  -framework temporary-release-sim/Build/Products/Release-iphonesimulator/RevenueCat/RevenueCat.framework \
  -output RevenueCat.xcframework
```

### RevenueCatUI — Debug xcframework

```bash
xcodebuild -create-xcframework \
  -framework temporary-debug/Build/Products/Debug-iphoneos/RevenueCatUI/RevenueCatUI.framework \
  -framework temporary-debug-sim/Build/Products/Debug-iphonesimulator/RevenueCatUI/RevenueCatUI.framework \
  -output RevenueCatUI-debug.xcframework
```

### RevenueCatUI — Release xcframework

```bash
xcodebuild -create-xcframework \
  -framework temporary-release/Build/Products/Release-iphoneos/RevenueCatUI/RevenueCatUI.framework \
  -framework temporary-release-sim/Build/Products/Release-iphonesimulator/RevenueCatUI/RevenueCatUI.framework \
  -output RevenueCatUI.xcframework
```

---

## Step 5 — Copy xcframeworks into the binding projects

Replace the existing xcframeworks in the repo:

```bash
REPO=<path-to-repo-root>

# RevenueCat
rm -rf $REPO/RevenueCat/RevenueCat-debug.xcframework
rm -rf $REPO/RevenueCat/RevenueCat.xcframework
cp -R RevenueCat-debug.xcframework $REPO/RevenueCat/
cp -R RevenueCat.xcframework $REPO/RevenueCat/

# RevenueCatUI
rm -rf $REPO/RevenueCatUI/RevenueCatUI-debug.xcframework
rm -rf $REPO/RevenueCatUI/RevenueCatUI.xcframework
cp -R RevenueCatUI-debug.xcframework $REPO/RevenueCatUI/
cp -R RevenueCatUI.xcframework $REPO/RevenueCatUI/
```

---

## Step 6 — Regenerate API definitions with Objective Sharpie

Run sharpie against the **Release device** headers. Check the available iOS SDK version with `sharpie xcode -sdks` first.

### 6a — Generate into a temp folder

> **Important (sharpie 26.x):** pass the header via `--header=` — a positional header argument is
> parsed as plain C (`__OBJC__` undefined), which silently skips every `@interface` and produces
> only `StructsAndEnums.cs`. Also pass an **absolute** `--scope=` (relative paths match nothing and
> yield empty output) to keep system/module declarations out of the output. RevenueCatUI-Swift.h
> does `@import RevenueCat;`, so its invocation needs `-c -fmodules -F<dir-containing-RevenueCat.framework>`.

```bash
P=$PWD/temporary-release/Build/Products/Release-iphoneos

sharpie bind \
  -output RevenueCat-bindings-new \
  -namespace RevenueCat \
  -sdk iphoneos \
  --scope=$P/RevenueCat/RevenueCat.framework/Headers \
  --header=$P/RevenueCat/RevenueCat.framework/Headers/RevenueCat-Swift.h

sharpie bind \
  -output RevenueCatUI-bindings-new \
  -namespace RevenueCatUI \
  -sdk iphoneos \
  --scope=$P/RevenueCatUI/RevenueCatUI.framework/Headers \
  --header=$P/RevenueCatUI/RevenueCatUI.framework/Headers/RevenueCatUI-Swift.h \
  -c -fmodules -F$P/RevenueCat
```

### 6b — Diff against the previous generated files

> sharpie 26.4 names its output `ApiDefinition.cs`; the snapshot keeps the older `ApiDefinitions.cs` name.
> Most of the diff is renumbered `_Swift_NNNN` names; normalise them first (`sed -E 's/Swift_[0-9]+/Swift_N/g'`).
> sharpie drops the nullability of properties followed by `SWIFT_AVAILABILITY(...)`: check those in the header.

The `generated/` folder in the repo contains the sharpie output from the **previous** release. Diff the freshly generated files against it to understand exactly what changed:

```bash
diff $REPO/generated/RevenueCat/ApiDefinitions.cs  RevenueCat-bindings-new/ApiDefinition.cs
diff $REPO/generated/RevenueCat/StructsAndEnums.cs RevenueCat-bindings-new/StructsAndEnums.cs

diff $REPO/generated/RevenueCatUI/ApiDefinitions.cs RevenueCatUI-bindings-new/ApiDefinition.cs
```

Look for:
- **New types / methods** — must be added to the binding `ApiDefinitions.cs` / `ApiDefinition.cs`
- **Removed types / methods** — must be removed from the binding files
- **New enum cases or structs** — must be added to `StructsAndEnums.cs`
- **`[Verify]` attributes** on any new items — review and resolve each one before building

### 6c — Merge changes into the binding project files

Apply the diff results manually (or with your editor's merge tool) into the actual binding files in the repo:

```
RevenueCat/ApiDefinitions.cs      ← merge new/changed API definitions
RevenueCat/StructsAndEnums.cs     ← merge new/changed enums and structs

RevenueCatUI/ApiDefinition.cs     ← merge new/changed API definitions
RevenueCatUI/StructsAndEnums.cs   ← merge new/changed enums and structs
```

> **Do not blindly overwrite** the binding files with the raw sharpie output — the binding files may contain manual fixes and hand-written extensions (e.g. `RCPaywallViewControllerExtensions.cs`) that sharpie does not know about.

### 6d — Update the `generated/` snapshot

Once the merge is done, update the `generated/` folder so it reflects the current release for future diffs:

```bash
cp RevenueCat-bindings-new/ApiDefinition.cs  $REPO/generated/RevenueCat/ApiDefinitions.cs
cp RevenueCat-bindings-new/StructsAndEnums.cs $REPO/generated/RevenueCat/StructsAndEnums.cs
cp RevenueCatUI-bindings-new/ApiDefinition.cs $REPO/generated/RevenueCatUI/ApiDefinitions.cs
```

---

## Step 7 — Merge split Swift extension interfaces

Objective Sharpie generates a separate `interface` block for every Swift `extension` on a type, giving them auto-generated names like `RevenueCat_Swift_3187`, `RevenueCat_Swift_4021`, etc. Merge all of these into the **primary interface for that type** so the SDK surface is clean and unified.

### 7a — Identify extension interfaces to merge

Look for any `[BaseType (typeof (SomeType))]` interface whose name contains `_Swift_NNNN`. Group them by the base type they extend:

```csharp
// These three all extend RCPurchases
[BaseType (typeof (RCPurchases))]
interface RCPurchases_RevenueCat_Swift_3187 { ... }

[BaseType (typeof (RCPurchases))]
interface RCPurchases_RevenueCat_Swift_4021 { ... }

[BaseType (typeof (RCPurchases))]
interface RCPurchases_RevenueCat_Swift_5902 { ... }
```

If any of them carry `[Category]`, **remove it** — it causes bgen to generate an incompatible static class when instance members or properties are present.

### 7b — Move members into the primary interface

Find the existing primary `interface RCPurchases { ... }` declaration and append all members from the `_Swift_NNNN` blocks directly into it:

```csharp
// Primary interface — extension members folded in
[TV (15, 0), Mac (12, 0), iOS (15, 0)]
[BaseType (typeof (NSObject))]
interface RCPurchases {
    // ... original members ...

    // --- from RCPurchases_RevenueCat_Swift_3187 ---
    [Export ("someMethod")]
    void SomeMethod ();

    // --- from RCPurchases_RevenueCat_Swift_4021 ---
    [Export ("anotherMethod")]
    void AnotherMethod ();

    // --- from RCPurchases_RevenueCat_Swift_5902 ---
    [Export ("thirdMethod")]
    void ThirdMethod ();
}
```

> If no primary interface exists for the base type (rare — only happens for types that are entirely defined via Swift extensions), create one with the correct `[BaseType]` and move everything there.

### 7c — Delete the individual split interfaces

Remove all the original `_Swift_NNNN` interface blocks from the file once their members have been moved.

### 7d — Ensure a single `[BaseType]` attribute per interface

After merging, each interface must have **exactly one** `[BaseType(...)]` attribute. bgen will produce duplicate member errors if two `[BaseType]` lines appear on the same interface. Remove any orphaned `[BaseType]` lines that get left behind when extension blocks are deleted.

### 7e — Remove `partial interface Constants` blocks that import native symbols

Sharpie generates `partial interface Constants` blocks for C-level symbols (version number fields, `__Internal` library imports). These are **not needed** in the .NET binding surface and will cause build errors (`[Field]` on a `byte[]`). Remove any `partial interface Constants` block whose body references `__Internal`:

```csharp
// REMOVE THIS BLOCK
[Static]
partial interface Constants {
    // extern double RevenueCatVersionNumber;
    [Field ("RevenueCatVersionNumber", "__Internal")]
    double RevenueCatVersionNumber { get; }

    // extern NSString * _Nonnull RevenueCatVersionString;
    [Field ("RevenueCatVersionString", "__Internal")]
    NSString RevenueCatVersionString { get; }
}
```

Use a brace-stack parser (not regex) to find the block boundaries reliably, since inner `{ get; }` bodies contain `}` characters.

### 7f — Fix nested `Action<Action<...>>` delegates

Sharpie generates `Action<Action<T1, T2, T3, T4>>` for ObjC blocks-within-blocks (e.g. the "start purchase" callback). bgen cannot generate trampolines for nested generic delegates. Fix by defining custom delegates and replacing the nested Action:

```csharp
// At the top of the namespace, define:
delegate void RCPurchaseCompletionBlock (RCStoreTransaction transaction, RCCustomerInfo info, NSError error, bool userCancelled);
delegate void RCStartPurchaseBlock (RCPurchaseCompletionBlock purchaseBlock);

// Then replace every occurrence of:
//   Action<Action<RCStoreTransaction, RCCustomerInfo, NSError, bool>>
// with:
//   RCStartPurchaseBlock
```

Place delegate declarations **inside** the namespace block (not at file scope), otherwise bgen generates `global::` references without a namespace that result in `CS1001: Identifier expected`.

### 7g — Fix duplicate C# method signatures from merged extensions

Extensions from different `_Swift_NNNN` blocks may bring in methods with the same C# name and parameter types (e.g. `logIn:completion:` and `logIn:completionHandler:` both map to `void LogIn(string, Action<...>)`). Rename the second occurrence to avoid `CS0111`:

```csharp
// First occurrence (keep as-is)
[Export ("logIn:completion:")]
void LogIn (string appUserID, Action<RCCustomerInfo, bool, NSError> completion);

// Second occurrence — rename to make unique
[Export ("logIn:completionHandler:")]
void LogInWithCompletionHandler (string appUserID, Action<RCCustomerInfo, bool, NSError> completionHandler);
```

### Rules of thumb

| Situation | Action |
|---|---|
| `_Swift_NNNN` interfaces for a type that has a primary interface | Move members into that primary interface |
| `_Swift_NNNN` interfaces for a type with **no** primary interface | Create `interface X { }` and move all members there |
| A `_Swift_NNNN` interface has `[Category]` | Remove `[Category]` before merging |
| A `_Swift_NNNN` interface has `: ISomeProtocol` conformance and `[Category]` | Drop the protocol conformance too (a static Category class can't implement interfaces) |
| Multiple `_Swift_NNNN` blocks extend the same type | Only one `[BaseType]` on the final merged interface |
| `partial interface Constants` with `__Internal` fields | Remove the entire block (not needed in SDK surface) |
| Nested `Action<Action<T1,T2,...>>` | Define custom delegate + replace (see 7f above) |
| Two merged methods have the same C# signature | Rename the second one (see 7g above) |

### 7h — Bind `RCPurchases.delegate` as `Weak`

`RevenueCat-Swift.h` declares `delegate` on `RCPurchases` and `RCPurchasesType` as `strong`, but the SDK keeps only a weak reference behind it (`private weak var privateDelegate` in `Purchases.swift`). With `ArgumentSemantic.Strong` the generated wrapper does not hold the managed delegate either, so the garbage collector frees it and the app can crash. Change both occurrences:

```csharp
[NullAllowed, Export ("delegate", ArgumentSemantic.Weak)]
NSObject WeakDelegate { get; set; }
```

After building, check that `RCPurchases.g.cs` contains `__mt_WeakDelegate_var`. The raw snapshot in `generated/` keeps `Strong`, so this has to be reapplied after each regeneration.


---

## Step 8 — Update version numbers in csproj files

Update the `<Version>` (Release) and the Debug `<Version>` (with `-rc1` suffix) in both:

- `RevenueCat/RevenueCat.csproj`
- `RevenueCatUI/RevenueCatUI.csproj`

Example for version `5.59.0`:

```xml
<Version>5.59.0</Version>           <!-- in the main PropertyGroup -->
...
<Version>5.59.0-rc1</Version>       <!-- in the Debug-only PropertyGroup -->
```

---

## Step 9 — Build the .NET binding projects

```bash
cd $REPO

# Build Release NuGet packages
dotnet build RevenueCat/RevenueCat.csproj -c Release
dotnet build RevenueCatUI/RevenueCatUI.csproj -c Release

# Optionally build Debug packages (rc1)
dotnet build RevenueCat/RevenueCat.csproj -c Debug
dotnet build RevenueCatUI/RevenueCatUI.csproj -c Debug
```

NuGet packages will be output to `RevenueCat/bin/Release/` and `RevenueCatUI/bin/Release/`.

---

## Step 10 — Prove that the packages link

A binding project compiles even when a class it binds does not exist in the native framework (5.84.0 shipped with an
undefined `_OBJC_CLASS_$_RCRevocationReason`). Two checks catch that:

```bash
# 1. Every bound class must be in this list. Swift classes without an explicit @objc name are exported mangled
#    (e.g. _TtC10RevenueCat22PurchasesReceiptParser) and need [BaseType (..., Name = "_TtC...")].
nm -gU RevenueCat/RevenueCat.xcframework/ios-arm64/RevenueCat.framework/RevenueCat | grep '_OBJC_CLASS_'

# 2. Build the sample untrimmed, so that every bound class is referenced by the app binary.
dotnet build Sample/Sample.iOS/Sample.iOS.csproj -c Debug -p:MtouchLink=None
dotnet build Sample/Sample.iOS/Sample.iOS.csproj -c Release -r ios-arm64 -p:MtouchLink=None -p:EnableCodeSigning=false
```

NuGet caches packages by version: after rebuilding a package with an unchanged version, delete that version's folder
under `~/.nuget/packages/revenuecat.dotnet.bindings/` (and `revenuecatui.dotnet.bindings/`) before building the sample.

---

## Cleanup

Remove the temporary build directory when done:

```bash
rm -rf ~/tmp/rcbuild
```

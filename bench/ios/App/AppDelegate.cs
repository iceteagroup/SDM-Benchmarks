// Copyright (c) Ice Tea Group LLC.

using System;
using System.Globalization;
using System.Threading;
using DrawingBenchmarks.Host;
using Foundation;
using UIKit;

namespace DrawingBenchmarks.Ios;

/// <summary>The entry point.</summary>
public static class Program
{
	private static void Main(string[] args) => UIApplication.Main(args, null, typeof(AppDelegate));
}

/// <summary>
/// Starts one benchmark run on a background thread at launch, then exits. Started by run-device.sh with the launch
/// arguments <c>-lib sdm|skia -suites "A B" -run name [-cases text] [-iterations 5] [-iterationms 150]</c>
/// (<c>xcrun simctl launch</c> on the simulator, <c>xcrun devicectl device process launch</c> on an iPhone). The run
/// is written to Documents/&lt;name&gt;.log (see <see cref="Harness"/>) and ends with the line DONE. Without
/// arguments (started from the home screen) it runs nothing and stays open: start it from the script.
/// </summary>
[Register("AppDelegate")]
public class AppDelegate : UIApplicationDelegate
{
	/// <summary>Gets the text the window shows.</summary>
	public static string Status { get; private set; } = "SDM bench";

	/// <inheritdoc/>
	public override bool FinishedLaunching(UIApplication application, NSDictionary? launchOptions)
	{
		var args = NSProcessInfo.ProcessInfo.Arguments;
		string? Arg(string name)
		{
			int i = Array.IndexOf(args, "-" + name);
			return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
		}

		application.IdleTimerDisabled = true;
		string? lib = Arg("lib");
		if (lib == null)
		{
			Status = "SDM bench: start it with run-device.sh (launch arguments -lib, -suites, -run).";
			return true;
		}

		var options = new RunnerOptions
		{
			Library = lib,
			Suites = (Arg("suites") ?? string.Empty).Split(' ', ',', StringSplitOptions.RemoveEmptyEntries),
			CaseFilter = Arg("cases"),
			Iterations = int.TryParse(Arg("iterations"), NumberStyles.Integer, CultureInfo.InvariantCulture, out int n) && n > 1 ? n : 5,
			IterationMs = int.TryParse(Arg("iterationms"), NumberStyles.Integer, CultureInfo.InvariantCulture, out int ms) && ms > 0 ? ms : 150,
		};
		string run = Arg("run") ?? $"{lib}-{string.Join("-", options.Suites)}";
		bool stay = Arg("exit") == "no";
		Status = $"Running {lib} {string.Join(" ", options.Suites)}; results in Documents/{run}.log";

		// UIKit is read on the main thread: the device description is taken here.
		var device = Harness.DeviceMeta();
		var thread = new Thread(
			() =>
			{
				int code = Harness.Run(run, options, device);
				if (stay)
				{
					Status = "Done.";
					return;
				}

				// The script waits for DONE in the log; the process ends so that the next run starts fresh.
				Environment.Exit(code);
			},
			16 * 1024 * 1024)
		{
			Name = "bench",
		};
		thread.Start();
		return true;
	}
}

/// <summary>The window of the app's one scene: a label with <see cref="AppDelegate.Status"/>.</summary>
[Register("SceneDelegate")]
public class SceneDelegate : UIResponder, IUIWindowSceneDelegate
{
	/// <summary>Gets or sets the window.</summary>
	[Export("window")]
	public UIWindow? Window { get; set; }

	/// <summary>Creates the window.</summary>
	[Export("scene:willConnectToSession:options:")]
	public void WillConnect(UIScene scene, UISceneSession session, UISceneConnectionOptions connectionOptions)
	{
		if (scene is not UIWindowScene windowScene)
		{
			return;
		}

		var root = new UIViewController();
		root.View!.BackgroundColor = UIColor.White;
		var label = new UILabel
		{
			Text = AppDelegate.Status,
			TextAlignment = UITextAlignment.Center,
			Lines = 0,
			Frame = root.View.Bounds,
			AutoresizingMask = UIViewAutoresizing.FlexibleDimensions,
		};
		root.View.AddSubview(label);
		this.Window = new UIWindow(windowScene) { RootViewController = root };
		this.Window.MakeKeyAndVisible();
	}
}

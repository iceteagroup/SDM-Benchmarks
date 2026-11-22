// Copyright (c) Ice Tea Group LLC.

using System;
using System.Threading;
using Android.App;
using Android.OS;
using Android.Util;
using Android.Views;
using Android.Widget;
using DrawingBenchmarks.Host;

namespace DrawingBenchmarks.Droid;

/// <summary>
/// Starts one benchmark run on a background thread. Started by run-device.sh with
/// <c>am start -n com.sdmbench.android/com.sdmbench.android.MainActivity --es lib sdm|skia --es suites "A B" [--es cases text] [--es iterations 5]</c>;
/// everything is reported to logcat under the tag BENCH and the run ends with the line DONE.
/// </summary>
[Activity(Name = "com.sdmbench.android.MainActivity", Label = "SDM bench", MainLauncher = true, Exported = true)]
public class MainActivity : Activity
{
	/// <inheritdoc/>
	protected override void OnCreate(Bundle? savedInstanceState)
	{
		base.OnCreate(savedInstanceState);
		this.Window?.AddFlags(WindowManagerFlags.KeepScreenOn);
		var text = new TextView(this) { Text = "Running the benchmarks; see logcat (tag BENCH)." };
		this.SetContentView(text);

		var options = new RunnerOptions
		{
			Library = this.Intent?.GetStringExtra("lib") ?? "sdm",
			Suites = (this.Intent?.GetStringExtra("suites") ?? string.Empty).Split(' ', ',', StringSplitOptions.RemoveEmptyEntries),
			CaseFilter = this.Intent?.GetStringExtra("cases"),
			Iterations = int.TryParse(this.Intent?.GetStringExtra("iterations"), out int n) && n > 1 ? n : 5,
			IterationMs = int.TryParse(this.Intent?.GetStringExtra("iterationms"), out int ms) && ms > 0 ? ms : 150,
		};

		var thread = new Thread(
			() =>
			{
				try
				{
					Harness.Run(this, options);
				}
				catch (Exception e)
				{
					Log.Error(Harness.Tag, "FATAL " + e.ToString().Replace('\n', ' '));
				}
				finally
				{
					Log.Info(Harness.Tag, "DONE");
					this.RunOnUiThread(() => text.Text = "Done.");
				}
			},
			16 * 1024 * 1024)
		{
			Name = "bench",
		};
		thread.Start();
	}
}

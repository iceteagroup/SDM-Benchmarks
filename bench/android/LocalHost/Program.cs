// Copyright (c) Ice Tea Group LLC.

using System;
using System.IO;
using System.Linq;
using System.Reflection;
using DrawingBenchmarks.Host;

// Usage: BenchLocalHost sdm|skia <inputs dir> <font file> [suite ...] [--cases text] [--iterations n]
var rest = args.Skip(3).ToList();
string? Take(string name)
{
	int i = rest.IndexOf(name);
	if (i < 0 || i + 1 >= rest.Count)
	{
		return null;
	}

	string v = rest[i + 1];
	rest.RemoveRange(i, 2);
	return v;
}

var options = new RunnerOptions { Library = args[0], CaseFilter = Take("--cases") };
if (int.TryParse(Take("--iterations"), out int n))
{
	options.Iterations = n;
}

options.Suites = rest.ToArray();
Environment.SetEnvironmentVariable("BENCH_INPUTS", Path.GetFullPath(args[1]));
Environment.SetEnvironmentVariable("BENCH_FONT", "DejaVu Sans");
Environment.SetEnvironmentVariable("BENCH_FONT_FILE", Path.GetFullPath(args[2]));
var cases = Assembly.Load(options.AssemblyName);
Console.WriteLine("META library: " + CaseRunner.Init(cases, Path.GetFullPath(args[2])));
CaseRunner.Run(cases, options, Console.WriteLine, Console.Error.WriteLine);

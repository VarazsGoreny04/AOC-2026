using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace AOC_2026;

public static partial class Five
{
	[GeneratedRegex(@"^\d$")]
	private static partial Regex DigitRegex();

	[GeneratedRegex(@"^\*\d$")]
	private static partial Regex MultiplyRegex();

	[GeneratedRegex(@"^/\d$")]
	private static partial Regex DivideRegex();

	[GeneratedRegex(@"^\d\->\d$")]
	private static partial Regex ReplaceRegex();

	private static Func<string, string> FunctionFromString(string action)
	{
		return action switch
		{
			_ when DigitRegex().IsMatch(action) => x => x != "0" ? x + action : action,
			_ when MultiplyRegex().IsMatch(action) => x => (int.Parse(x) * (action[1] - '0')).ToString(),
			_ when DivideRegex().IsMatch(action) => x => (int.Parse(x) / (action[1] - '0')).ToString(),
			_ when ReplaceRegex().IsMatch(action) => x => x.Replace(action[0], action[3]),
			_ when action == "oct" => x => Convert.ToString(int.Parse(x), 8),
			_ when action == "bksp" => x => x.Length > 1 ? x[..^1] : "0",
			_ => throw new Exception()
		};
	}

	public static void First()
	{
		Func<string, string>[] functions;

		{
			StreamReader sr = new("5/5.txt");
			string instructions = sr.ReadLine()!;
			sr.Close();

			functions = [.. instructions.Replace("[", "").Replace("]", "").Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(FunctionFromString)];
		}

		HashSet<string> options = ["0"];

		{
			int startIndex = 0;
			int endIndex = options.Count;
			for (int i = 0; i < 3; ++i)
			{
				for (int j = startIndex; j < endIndex; ++j)
				{
					for (int k = 0; k < functions.Length; ++k)
					{
						string result = functions[k].Invoke(options.ElementAt(j));

						if (result.Length <= 4)
							options.Add(result);
					}
				}

				startIndex = endIndex;
				endIndex = options.Count;
			}
		}

		Console.WriteLine(options.Sum(int.Parse));
	}

	public static void Second()
	{
		Func<string, string>[] functions;

		{
			StreamReader sr = new("5/5.txt");
			string instructions = sr.ReadLine()!;
			sr.Close();

			functions = [.. instructions.Replace("[", "").Replace("]", "").Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(FunctionFromString)];
		}

		HashSet<string> options = ["0"];

		{
			int startIndex = 0;
			int endIndex = options.Count;
			while (startIndex != endIndex)
			{
				for (int i = startIndex; i < endIndex; ++i)
				{
					for (int j = 0; j < functions.Length; ++j)
					{
						string result = functions[j].Invoke(options.ElementAt(i));

						if (result.Length <= 4)
							options.Add(result);
					}
				}

				startIndex = endIndex;
				endIndex = options.Count;
			}
		}

		Console.WriteLine(options.Sum(int.Parse));
	}
}
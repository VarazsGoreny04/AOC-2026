using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace AOC_2026;

public static class Four
{
	public static void First()
	{
		uint result = 0;

		{
			StreamReader sr = new("4/4.txt");

			string? line;
			while ((line = sr.ReadLine()) != null)
			{
				List<(char Key, int Index)> items = [];

				int lineLength = line.Length;
				for (int i = 0; i < lineLength; ++i)
				{
					if (line[i] != '?')
						items.Add((line[i], i));
				}

				{
					int i = Math.Max(items.DistinctBy(x => x.Key).Count(), 1);
					IEnumerable<(char, int)> selected;

					while (i < lineLength &&
						(selected = items.Select(x => (x.Key, Index: x.Index % i)).Distinct()).DistinctBy(x => x.Item2).Count() != selected.Count())
					{ 
						++i;
					}

					result += (uint)i;
				}
			}

			sr.Close();
		}

		Console.WriteLine(result);
	}

	public static void Second()
	{
		uint result = 0;

		int textLength = 0;
		List<(char Key, int Index)> items = [];

		{
			StreamReader sr = new("4/4.txt");

			string? line;
			while ((line = sr.ReadLine()) != null)
			{
				int lineLength = line.Length;

				for (int i = 0; i < lineLength; ++i)
				{
					if (line[i] != '?')
						items.Add((line[i], textLength + i));
				}

				textLength += lineLength;
			}

			sr.Close();
		}

		{
			int i = Math.Max(items.DistinctBy(x => x.Key).Count(), 1);
			IEnumerable<(char, int)> selected;
			while (i < textLength && (selected = items.Select(x => (x.Key, Index: x.Index % i)).Distinct()).DistinctBy(x => x.Item2).Count() != selected.Count())
				++i;

			result += (uint)i;
		}

		Console.WriteLine(result);
	}
}
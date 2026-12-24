using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace AOC_2026;

public static class Eight
{
	private static (string Seed, int Start, int Length) Read(string fileName)
	{
		string seed;
		int start;
		int length;

		{
			StreamReader sr = new(fileName);

			seed = sr.ReadLine()!.Split(' ', StringSplitOptions.RemoveEmptyEntries)[1];
			start = int.Parse(sr.ReadLine()!.Split(' ', StringSplitOptions.RemoveEmptyEntries)[2]);
			length = int.Parse(sr.ReadLine()!.Split(' ', StringSplitOptions.RemoveEmptyEntries)[2]);

			sr.Close();
		}

		return (seed, start, length);
	}

	private static string GetString(string seed, long start, long length)
	{
		static long IndexToIterations(long index, long seedLength) => (long)Math.Ceiling((Math.Sqrt(8 * (index - seedLength) + 1) - 1d) / 2d);
		static long IterationsToIndex(long iterations, long seedLength) => iterations * (iterations + 1) / 2 + seedLength;

		static string MakeString(string seed, int length)
		{
			{
				int addNext = 1;
				int iteration = 0;

				while (seed.Length < length)
					seed += new string([.. seed[iteration..(iteration++ + addNext++)].Reverse()]);
			}

			return seed;
		}

		static string NextString(string seed, int addNext)
		{
			if (addNext < 1 || addNext > seed.Length)
				throw new Exception();

			string result = string.Empty;

			{
				int index = 0;

				while (index + addNext <= seed.Length)
					result += new string([.. seed[index..(index++ + addNext++)].Reverse()]);
			}

			return result;
		}

		List<(long Start, long End)> substrings = [(start, start + length - 1)];

		while (substrings[^1].Start > seed.Length)
		{
			long startIteration = IndexToIterations(substrings[^1].Start, seed.Length);
			long endIteration = IndexToIterations(substrings[^1].End, seed.Length);

			substrings.Add((startIteration, endIteration * 2 - 1));
		}

		string nextString = MakeString(seed, (int)substrings[^1].End)[(int)(substrings[^1].Start - 1)..(int)substrings[^1].End];

		for (int i = substrings.Count - 1; i > 0; --i)
		{
			long startFromIteration = IterationsToIndex(substrings[i].Start - 1, seed.Length) + 1;

			nextString = NextString(nextString, (int)substrings[i].Start)
				[(int)(substrings[i - 1].Start - startFromIteration)..(int)(substrings[i - 1].End - startFromIteration + 1)];
		}

		return nextString;
	}

	public static void First()
	{
		(string seed, long start, int length) = Read("8/8.txt");

		string result = GetString(seed, start, length);

		Console.WriteLine(result);
	}

	public static void Second()
	{
		(string seed, long start, int length) = Read("8/8.txt");

		start += 100_000_000_000_000;

		string result = GetString(seed, start, length);

		Console.WriteLine(result);
	}
}
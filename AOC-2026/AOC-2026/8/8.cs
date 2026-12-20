using System;
using System.IO;
using System.Linq;

namespace AOC_2026;

public class Eight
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

	private static string MakeString(string seed, long start, long length)
	{
		const long END_RECURSION = 12; // a fairly small number te end the recursion on

		static double IndexToIterations(long index) => (Math.Sqrt(8 * index + 1) - 1d) / 2d;
		static long IndexToIterationsFloor(long index) => (long)IndexToIterations(index);
		static long IndexToIterationsCeiling(long index) => (long)Math.Ceiling(IndexToIterations(index));

		static long IterationsToIndex(long iterations) => iterations * (iterations + 1) / 2;

		long end = start + length;

		{
			long endIteration = IndexToIterationsCeiling(end);
			if (endIteration >= END_RECURSION)
			{
				long startIteration = IndexToIterationsFloor(start);

				seed = MakeString(seed, startIteration, endIteration - startIteration);

				long startOfStartIteration = IterationsToIndex(startIteration);
				start -= startOfStartIteration;
				end -= startOfStartIteration;
			}
		}
/*
abcdeacbedccaedebcaecdebcaaccdebcdeaccdebbedeaccde
abcdeacbedccaedebcaecdebcaaccdebcdeaccdebbedeaccdeacbedeaccdceacbedeacc
*/
		{
			int index = 0;
			int addNext = 1;

			while (seed.Length < end)
				seed += new string([.. seed[index..(index++ + addNext++)].Reverse()]);
		}

		return seed[(int)start..(int)(start + length)];
	}

	public static void First()
	{
		(string seed, int start, int length) = Read("8/8.txt");

		string result = MakeString(seed, start - 1, length);

		Console.WriteLine(result);
	}

	public static void Second()
	{
		(string seed, long start, int length) = Read("8/8.txt");

		//start += 100000000000000;

		string result = MakeString(seed, start - 1, length);

		Console.WriteLine(result);
	}
}
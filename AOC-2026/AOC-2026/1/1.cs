using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace AOC_2026;

public static class One
{
	private static Dictionary<int, uint> Read(string fileName)
	{
		Dictionary<int, uint> result = [];

		StreamReader sr = new(fileName);

		string? line;
		while ((line = sr.ReadLine()) != null)
		{
			int num = int.Parse(line);

			if (result.ContainsKey(num))
				result[num] += 1;
			else
				result.Add(num, 1);
		}

		sr.Close();

		return result;
	}

	public static void First()
	{
		Dictionary<int, uint> numberCount = Read("1/1.txt");

		KeyValuePair<int, uint>[] result = [
			new(0, 0),
			new(0, 0),
			new(0, 0)
		];
		int resultLength = result.Length;

		foreach (KeyValuePair<int, uint> item in numberCount)
		{
			KeyValuePair<int, uint> orderer = item;
			for (int i = 0; i < resultLength; ++i)
			{
				if (orderer.Value > result[i].Value)
					(orderer, result[i]) = (result[i], orderer);
			}
		}

		Console.WriteLine(result.Aggregate(1, (res, x) => res * x.Key));
	}

	public static void Second()
	{
		Dictionary<int, uint> numberCount = Read("1/1.txt");

		KeyValuePair<int, uint>[] result = [
			new(0, uint.MaxValue),
			new(0, uint.MaxValue),
			new(0, uint.MaxValue)
		];
		int resultLength = result.Length;

		foreach (KeyValuePair<int, uint> item in numberCount)
		{
			KeyValuePair<int, uint> orderer = item;
			for (int i = 0; i < resultLength; ++i)
			{
				if (orderer.Value < result[i].Value)
					(orderer, result[i]) = (result[i], orderer);
			}
		}

		Console.WriteLine(result.Aggregate(1, (res, x) => res * x.Key));
	}
}
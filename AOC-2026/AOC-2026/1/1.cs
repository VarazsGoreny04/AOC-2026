using System;
using System.Collections.Generic;
using System.IO;

namespace AOC_2026;

public static class One
{
	public static void First()
	{
		Dictionary<int, uint> numberCount = [];

		{
			StreamReader sr = new("1/1.txt");

			string? line;
			while ((line = sr.ReadLine()) != null)
			{
				int num = int.Parse(line);

				if (numberCount.ContainsKey(num))
					numberCount[num] += 1;
				else
					numberCount.Add(num, 1);
			}

			sr.Close();
		}

		KeyValuePair<int, uint>[] result = [
			new(0, 0),
			new(0, 0),
			new(0, 0)
		];
		{
			foreach (KeyValuePair<int, uint> item in numberCount)
			{
				KeyValuePair<int, uint> orderer = item;
				for (int i = 0; i < 3; ++i)
				{
					if (result[i].Value < orderer.Value)
						(orderer, result[i]) = (result[i], orderer);
				}
			}
		}

		Console.WriteLine(result[0].Key * result[1].Key * result[2].Key);
	}

	public static void Second()
	{
		StreamReader sr = new("1/1.txt");
		Dictionary<int, uint> numberCount = [];

		{
			string? line;
			while ((line = sr.ReadLine()) != null)
			{
				int num = int.Parse(line);

				if (numberCount.ContainsKey(num))
					numberCount[num] += 1;
				else
					numberCount.Add(num, 1);
			}
		}

		KeyValuePair<int, uint>[] result = [
			new(0, uint.MaxValue),
			new(0, uint.MaxValue),
			new(0, uint.MaxValue)
		];
		{
			foreach (KeyValuePair<int, uint> item in numberCount)
			{
				KeyValuePair<int, uint> orderer = item;
				for (int i = 0; i < 3; ++i)
				{
					if (result[i].Value < orderer.Value)
						(orderer, result[i]) = (result[i], orderer);
				}
			}
		}

		Console.WriteLine(result[0].Key * result[1].Key * result[2].Key);

		sr.Close();
	}
}
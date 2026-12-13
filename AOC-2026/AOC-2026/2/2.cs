using System;
using System.IO;

namespace AOC_2026;

public static class Two
{
	public static void First()
	{
		uint result = 0;

		{
			StreamReader sr = new("2/2.txt");
			string instructions = sr.ReadLine()!;
			sr.Close();

			uint prev = 0;
			foreach (char instruction in instructions)
			{
				uint next = instruction switch
				{
					'r' => 0,
					'o' => 1,
					'y' => 2,
					'g' => 3,
					'b' => 4,
					'v' => 5,
					_ => throw new Exception()
				};

				result += next > prev ? next - prev : (next + 6) - prev;
				prev = next;
			}
		}

		Console.WriteLine(result);
	}

	public static void Second()
	{
		StreamReader sr = new("2/2.txt");
		string instructions = sr.ReadLine()!;
		sr.Close();

		uint[] numberCounts = [0, 0, 0, 0, 0, 0];
		foreach (char instruction in instructions)
		{
			int index = instruction switch
			{
				'r' => 0,
				'o' => 1,
				'y' => 2,
				'g' => 3,
				'b' => 4,
				'v' => 5,
				_ => throw new Exception()
			};

			++numberCounts[index];
		}

		uint minus = 5;
		for (int i = 1; i < 6 && numberCounts[i] == 0; ++i)
			--minus;

		Console.WriteLine(instructions.Length * 6 - minus);
	}
}
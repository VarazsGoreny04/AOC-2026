namespace AOC_2026;

public class Two
{
	public static void First()
	{
		uint result = 0;

		{
			StreamReader sr = new("2/2.txt");
			string instructions = sr.ReadLine()!;
			sr.Close();

			uint prev = 0;
			uint next;
			foreach (char instruction in instructions)
			{
				next = instruction switch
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

		Console.WriteLine(instructions.Length * 6 - 5);
	}
}
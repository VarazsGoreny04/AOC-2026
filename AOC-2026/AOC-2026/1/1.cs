namespace AOC_2026;

public class One
{
	public static void First()
	{
		Dictionary<int, uint> numberCount = [];

		{
			StreamReader sr = new("1/1.txt");

			int num;
			string? line;
			while ((line = sr.ReadLine()) != null)
			{
				num = int.Parse(line);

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
			KeyValuePair<int, uint> orderer, temp;
			foreach (KeyValuePair<int, uint> item in numberCount)
			{
				orderer = item;
				for (int i = 0; i < 3; ++i)
				{
					if (result[i].Value < orderer.Value)
					{
						temp = result[i];
						result[i] = orderer;
						orderer = temp;
					}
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
			int num;
			string? line;
			while ((line = sr.ReadLine()) != null)
			{
				num = int.Parse(line);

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
			KeyValuePair<int, uint> orderer, temp;
			foreach (KeyValuePair<int, uint> item in numberCount)
			{
				orderer = item;
				for (int i = 0; i < 3; ++i)
				{
					if (result[i].Value > orderer.Value)
					{
						temp = result[i];
						result[i] = orderer;
						orderer = temp;
					}
				}
			}
		}

		Console.WriteLine(result[0].Key * result[1].Key * result[2].Key);

		sr.Close();
	}
}
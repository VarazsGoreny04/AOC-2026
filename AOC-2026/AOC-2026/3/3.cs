using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace AOC_2026;

public static class Three
{
	public static void First()
	{
		List<List<int>> treeList = [];

		{
			StreamReader sr = new("3/3.txt");

			string? line;
			while ((line = sr.ReadLine()) != null)
			{
				List<int> indices = [];

				int lineLength = line.Length;
				for (int i = 0; i < lineLength; ++i)
				{
					if (line[i] == '#')
						indices.Add(i);
				}

				treeList.Add(indices);
			}

			sr.Close();
		}

		int[][] trees = new int[treeList.Count][];
		int rows = trees.Length;
		{
			for (int row = 0; row < rows; ++row)
				trees[row] = [.. treeList[row]];
		}

		int result = 0;
		{
			for (int y1 = 0; y1 < rows - 1; ++y1)
			{
				for (int i = 0; i < trees[y1].Length - 1; ++i)
				{
					int x1 = trees[y1][i];

					for (int j = i + 1; j < trees[y1].Length; ++j)
					{
						int x2 = trees[y1][j];
						int y2 = y1 + (x2 - x1);

						if (rows > y2 && trees[y2].Contains(x1) && trees[y2].Contains(x2))
							++result;
					}
				}
			}
		}

		Console.WriteLine(result);
	}

	public static void Second()
	{
		List<List<int>> treeList = [];

		{
			StreamReader sr = new("3/3.txt");

			string? line;
			while ((line = sr.ReadLine()) != null)
			{
				List<int> indices = [];

				int lineLength = line.Length;
				for (int i = 0; i < lineLength; ++i)
				{
					if (line[i] == '#')
						indices.Add(i);
				}

				treeList.Add(indices);
			}

			sr.Close();
		}

		int[][] trees = new int[treeList.Count][];
		int rows = trees.Length;
		{
			for (int row = 0; row < rows; ++row)
				trees[row] = [.. treeList[row]];
		}

		int result = 0;
		{
			for (int y1 = 0; y1 < rows - 1; ++y1)
			{
				for (int i = 0; i < trees[y1].Length; ++i)
				{
					int x1 = trees[y1][i];

					for (int y2 = y1; y2 < rows; ++y2)
					{
						for (int j = 0; j < trees[y2].Length; ++j)
						{
							int x2 = trees[y2][j];

							if (x2 <= x1)
								continue;

							int xDiff = x2 - x1;
							int yDiff = y2 - y1;

							(int x3, int y3) = (x1 - yDiff, y1 + xDiff);
							(int x4, int y4) = (x2 - yDiff, y2 + xDiff);

							if (rows > y3 && rows > y4 && trees[y3].Contains(x3) && trees[y4].Contains(x4))
								++result;
						}
					}
				}
			}
		}

		Console.WriteLine(result);
	}
}
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Drawing;
using System.IO;
using System.Linq;

namespace AOC_2026;

public static partial class Seven
{
	private static (Dictionary<string, float>, Point) DataFromString(string coordinate)
	{
		string[] tokens = coordinate.Split([' ', ','], StringSplitOptions.RemoveEmptyEntries);

		return coordinate switch
		{
			_ when tokens[2] == "at" =>
			(
				new([new KeyValuePair<string, float>(tokens[0], 1)]),
				new(int.Parse(tokens[3]), int.Parse(tokens[4]))
			),
			_ when tokens[4] == "from" =>
			(
				new([
					new KeyValuePair<string, float>(tokens[0], 1),
					new KeyValuePair<string, float>(tokens[5], -1)
				]),
				new(int.Parse(tokens[2]), int.Parse(tokens[3]))
			),
			_ when tokens[2] == "between" =>
			(
				new([
					new KeyValuePair<string, float>(tokens[0], 2),
					new KeyValuePair<string, float>(tokens[3], -1),
					new KeyValuePair<string, float>(tokens[5], -1)
				]),
				new()
			),
			_ => throw new Exception()
		};
	}

	private static List<(Dictionary<string, float>, Point)> Read(string fileName)
	{
		List<(Dictionary<string, float>, Point)> result = [];

		{
			StreamReader sr = new(fileName);

			string? line;
			while ((line = sr.ReadLine()) != null && line != "")
				result.Add(DataFromString(line));

			sr.Close();
		}

		return result;
	}

	private static (ImmutableArray<string> ColumnNames, float[,] Matrix) MakeMatrix(List<(Dictionary<string, float>, Point)> data)
	{
		ImmutableArray<string> columnNames;
		{
			HashSet<string> columnNamesSet = [];
			foreach ((Dictionary<string, float> points, Point position) in data)
			{
				foreach (KeyValuePair<string, float> item in points)
					columnNamesSet.Add(item.Key);
			}

			columnNames = [.. columnNamesSet];
		}

		float[,] matrix;
		{
			int rowCount = data.Count;
			int columnCount = columnNames.Length;

			matrix = new float[rowCount, columnCount + 2];

			for (int row = 0; row < rowCount; ++row)
			{
				(Dictionary<string, float> values, Point position) = data[row];

				for (int col = 0; col < columnCount; ++col)
				{
					if (values.TryGetValue(columnNames[col], out float value))
						matrix[row, col] = value;
				}

				matrix[row, columnCount] = position.X;
				matrix[row, columnCount + 1] = position.Y;
			}
		}

		return (columnNames, matrix);
	}

	private static void GaussJordanElimination(ref float[,] A)
	{
		int n = A.GetLength(0);
		int m = A.GetLength(1);

		int row = 0;
		int col = 0;
		while (row < n && col < m)
		{
			if (A[row, col] == 0)
			{
				int rowToSwap = row + 1;
				while (rowToSwap < n && A[rowToSwap, col] == 0)
					++rowToSwap;

				if (rowToSwap >= n)
				{
					++col;
					continue;
				}

				for (int i = col; i < m; ++i)
					(A[row, i], A[rowToSwap, i]) = (A[rowToSwap, i], A[row, i]);
			}

			float diagonal = A[row, col];

			for (int i = 0; i < n; ++i)
			{
				if (i == row)
					continue;

				float temp = A[i, col] / diagonal;

				A[i, col] = 0;
				for (int j = col + 1; j < m; ++j)
					A[i, j] -= A[row, j] * temp;
			}

			++row;
			++col;
		}
	}

	private static void WriteAllSolutionsForSign(ImmutableArray<string> columnNames, float[,] matrix, string sign)
	{
		(int Index, string Item)[] columnNamesIndexer = [.. columnNames.Index()];
		int xCol = columnNamesIndexer.First(x => x.Item == sign).Index;

		for (int xRow = matrix.GetLength(0) - 1; xRow >= 0; --xRow)
		{
			if (Math.Abs(matrix[xRow, xCol]) > 0)
			{
				List<(string, float)> components = [];

				for (int col = matrix.GetLength(1) - 3; col >= 0; --col)
				{
					if (Math.Abs(matrix[xRow, col]) > 0)
						components.Add((columnNamesIndexer[col].Item, matrix[xRow, col]));
				}

				if (components.Count == 1)
					Console.WriteLine($"{matrix[xRow, columnNames.Length] / components[0].Item2},{matrix[xRow, columnNames.Length + 1] / components[0].Item2}");
			}
		}
	}

	public static void Second()
	{
		List<(Dictionary<string, float>, Point)> data = Read("7/7.txt");

		(ImmutableArray<string> columnNames, float[,] matrix) = MakeMatrix(data);

		GaussJordanElimination(ref matrix);

		WriteAllSolutionsForSign(columnNames, matrix, "X");
	}
}
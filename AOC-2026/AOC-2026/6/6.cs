using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;

namespace AOC_2026;

public static class Six
{
	private static Dictionary<int, HashSet<int>> Read(string fileName)
	{
		Dictionary<int, HashSet<int>> result = [];

		StreamReader sr = new(fileName);

		string? line;
		while ((line = sr.ReadLine()) != null)
		{
			string[] keyValueString = line.Split('-');
			int key = int.Parse(keyValueString[0]);

			IEnumerable<int> connections = keyValueString[1].Split(",").Select(int.Parse);

			if (result.TryGetValue(key, out HashSet<int>? keyValue))
			{
				foreach (int connection in connections)
					keyValue.Add(connection);
			}
			else
			{
				HashSet<int> value = new(4);
				foreach (int connection in connections)
					value.Add(connection);

				result.Add(key, value);
			}

			foreach (int connection in connections)
			{
				if (result.TryGetValue(connection, out HashSet<int>? connectionValue))
					connectionValue.Add(key);
				else
				{
					HashSet<int> value = new(4) { key };

					result.Add(connection, value);
				}
			}
		}

		sr.Close();

		return result;
	}

	public static void First()
	{
		Dictionary<int, HashSet<int>> nodes = Read("6/6.txt");

		List<KeyValuePair<int, HashSet<int>>> prevNodes;
		List<KeyValuePair<int, HashSet<int>>> currentNodes;
		int size = 0;

		{
			KeyValuePair<int, HashSet<int>> corner = nodes.First(x => x.Value.Count == 2);
			int firstKey = corner.Value.ElementAt(0);
			int secondKey = corner.Value.ElementAt(1);

			prevNodes = [corner];
			currentNodes = [
				nodes.First(x => x.Key == firstKey),
				nodes.First(x => x.Key == secondKey)
			];
			++size;

			while (!currentNodes.Any(x => x.Value.Count == 2))
			{
				List<KeyValuePair<int, HashSet<int>>> nextNodes = [];

				foreach (KeyValuePair<int, HashSet<int>> currentNode in currentNodes)
				{
					foreach (int nodeKey in currentNode.Value)
					{
						if (!prevNodes.Any(x => x.Key == nodeKey) && !nextNodes.Any(x => x.Key == nodeKey))
							nextNodes.Add(nodes.First(x => x.Key == nodeKey));
					}
				}

				prevNodes = currentNodes;
				currentNodes = nextNodes;
				++size;
			}
		}

		{
			KeyValuePair<int, HashSet<int>> currentElement = currentNodes.First(x => x.Value.Count == 2);
			KeyValuePair<int, HashSet<int>> prevElement = currentElement;

			for (int i = size / 2; i > 0; --i)
			{
				prevElement = prevNodes.First(x => x.Value.Contains(currentElement.Key) && x.Key != prevElement.Key);
				currentElement = currentNodes.First(x => x.Value.Contains(prevElement.Key) && x.Key != currentElement.Key);
			}

			Console.WriteLine(currentElement.Key);
		}
	}

	public static void Second()
	{
		static (bool Found, Point Diff) TransformFound(int sideLength, (int Key, Size Coordinate, Point Found)[] data, int dataLength, Func<Point, Point> transform)
		{
			int halfSideLength = sideLength / 2;
			Size offset = new(halfSideLength, halfSideLength);

			Point prevDiff = transform.Invoke(data[0].Found - offset) + offset - data[0].Coordinate;
			for (int i = 1; i < dataLength; ++i)
			{
				Point nextDiff = transform.Invoke(data[i].Found - offset) + offset - data[i].Coordinate;

				if (prevDiff != nextDiff)
					return (false, new Point());
			}

			return (true, transform.Invoke(data[dataLength].Found - offset) + offset - new Size(prevDiff));
		}

		(int Key, Size Coordinate, Point Found)[] data = [
			(1, new Size(47, 30), new Point(0, 0)),
			(2, new Size(29, 59), new Point(0, 0)),
			(3, new Size(56, 35), new Point(0, 0)),
			(2026, new Size(0, 0), new Point(0, 0))
		];

		Func<Point, Point>[] transforms = [
			p => p,
				p => new Point(-p.X, p.Y),
				p => new Point(p.X, -p.Y),
				p => new Point(-p.X, -p.Y),
				p => new Point(p.Y, p.X),
				p => new Point(-p.Y, p.X),
				p => new Point(p.Y, -p.X),
				p => new Point(-p.Y, -p.X)
		];

		Dictionary<int, HashSet<int>> nodes = Read("6/6.txt");

		List<KeyValuePair<int, HashSet<int>>> prevNodes;
		List<KeyValuePair<int, HashSet<int>>> currentNodes;
		KeyValuePair<int, HashSet<int>> sideX;
		int size = 0;

		// First two diagonals
		{
			KeyValuePair<int, HashSet<int>> corner = nodes.First(x => x.Value.Count == 2);
			int firstKey = corner.Value.ElementAt(0);
			int secondKey = corner.Value.ElementAt(1);

			prevNodes = [corner];
			currentNodes = [
				nodes.First(x => x.Key == firstKey),
				nodes.First(x => x.Key == secondKey)
			];
			++size;

			sideX = currentNodes[0];

			int dataLength = data.Length;
			for (int i = 0; i < dataLength; ++i)
			{
				if (data[i].Key == corner.Key)
					data[i].Found = new Point(0, 0);
				else if (data[i].Key == currentNodes[0].Key)
					data[i].Found = new Point(1, 0);
				else if (data[i].Key == currentNodes[0].Key)
					data[i].Found = new Point(0, 1);
			}
		}

		int sideLength = 0;

		// Rest of the diagonals
		bool firstHalf = true;
		do
		{
			List<KeyValuePair<int, HashSet<int>>> nextNodes = [];

			foreach (KeyValuePair<int, HashSet<int>> currentNode in currentNodes)
			{
				foreach (int nodeKey in currentNode.Value)
				{
					if (!prevNodes.Any(x => x.Key == nodeKey) && !nextNodes.Any(x => x.Key == nodeKey))
						nextNodes.Add(nodes.First(x => x.Key == nodeKey));
				}
			}

			{
				prevNodes = currentNodes;
				currentNodes = nextNodes;

				List<KeyValuePair<int, HashSet<int>>> sides = currentNodes.FindAll(x => x.Value.Count < 4);
				sideX = sideX.Value.Contains(sides[0].Key) ? sides[0] : sides[1];

				size += firstHalf ? 1 : -1;
			}

			if (data.Any(point => currentNodes.Any(node => node.Key == point.Key)))
			{
				KeyValuePair<int, HashSet<int>> currentElement = sideX;
				KeyValuePair<int, HashSet<int>> prevElement = currentElement;

				for (int i = data.Length - 1; i >= 0; --i)
				{
					if (data[i].Key == currentElement.Key)
						data[i].Found = firstHalf ? new Point(size, 0) : new Point(sideLength - 1, sideLength - (size + 1));
				}

				for (int index = 1; index <= size; ++index) // Climb the stairs
				{
					prevElement = prevNodes.First(x => x.Value.Contains(currentElement.Key) && x.Key != prevElement.Key);
					currentElement = currentNodes.First(x => x.Value.Contains(prevElement.Key) && x.Key != currentElement.Key);

					for (int i = data.Length - 1; i >= 0; --i)
					{
						if (data[i].Key == currentElement.Key)
							data[i].Found = firstHalf ? new Point(size - index, index) : new Point(sideLength - (index + 1), sideLength - (size + 1) + index);
					}
				}
			}

			if (firstHalf && sideX.Value.Count == 2)
			{
				sideLength = size + 1;
				firstHalf = false;
			}
		} while (currentNodes.Count > 1);

		// Find the transformation
		{
			int dataLength = data.Length - 1;

			foreach (Func<Point, Point> transform in transforms)
			{
				(bool found, Point result) = TransformFound(sideLength, data, dataLength, transform);

				if (found)
				{
					Console.WriteLine($"{result.X}, {result.Y}");

					return;
				}
			}

			throw new Exception();
		}
	}
}
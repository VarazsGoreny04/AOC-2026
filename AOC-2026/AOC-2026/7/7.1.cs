using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace AOC_2026;

public static partial class Seven
{
	private abstract partial class Coordinate
	{
		protected string sign;
		protected readonly string[] references;

		public string Sign => sign;
		public string[] References => references;

		public Coordinate(string sign, string[] references)
		{
			this.sign = sign;
			this.references = references;
		}

		[GeneratedRegex(@"^(\w*) is at ([+-]?\d*),([+-]?\d*)$")]
		private static partial Regex AtRegex();

		[GeneratedRegex(@"^(\w*) is ([+-]?\d*),([+-]?\d*) from (\w*)$")]
		private static partial Regex FromRegex();

		[GeneratedRegex(@"^(\w*) is between (\w*) and (\w*)")]
		private static partial Regex BetweenRegex();

		public static Coordinate CoordinateFromString(string coordinate)
		{
			string[] tokens = coordinate.Split([' ', ','], StringSplitOptions.RemoveEmptyEntries);

			return coordinate switch
			{
				_ when AtRegex().IsMatch(coordinate) => new At(tokens[0], int.Parse(tokens[3]), int.Parse(tokens[4])),
				_ when FromRegex().IsMatch(coordinate) => new From(tokens[0], new Size(int.Parse(tokens[2]), int.Parse(tokens[3])), tokens[5]),
				_ when BetweenRegex().IsMatch(coordinate) => new Between(tokens[0], tokens[3], tokens[5]),
				_ => throw new Exception()
			};
		}

		public static Dictionary<string, List<Coordinate>> Read(string fileName)
		{
			List<Coordinate> data = [];

			List<Between> betweens = [];

			{
				StreamReader sr = new(fileName);

				string? line;
				while ((line = sr.ReadLine()) != null && line != "")
				{
					Coordinate coordinate = CoordinateFromString(line);

					data.Add(coordinate);

					if (coordinate is Between between)
						betweens.Add(between);
				}

				sr.Close();
			}

			for (int i = betweens.Count - 1; i > 0; --i)
			{
				for (int j = i - 1; j >= 0; --j)
				{
					Between between1 = betweens[i];
					Between between2 = betweens[j];

					string[] references1 = [between1.sign, between1.Other1, between1.Other2];
					string[] references2 = [between2.sign, between2.Other1, between2.Other2];

					for (int index = 0; index < 3; ++index)
					{
						if (references1[index] == references2[index] && references1[(index + 1) % 3] == references2[(index + 1) % 3])
							data.Add(new From(references1[(index + 2) % 3], new Size(), references2[(index + 2) % 3]));
					}
				}
			}

			Dictionary<string, List<Coordinate>> result = [];

			foreach (Coordinate coordinate in data)
			{
				if (result.TryGetValue(coordinate.sign, out List<Coordinate>? value))
					value.Add(coordinate);
				else
					result.Add(coordinate.sign, [coordinate]);
			}

			return result;
		}

		protected static Point? GetPointBySign(Dictionary<string, List<Coordinate>> coordinates, string sign, HashSet<string> forbiddenSigns)
		{
			IEnumerable<Coordinate> all = coordinates
				.SelectMany(x => x.Value
					.Where(c =>
						!forbiddenSigns.Contains(c.sign) &&
						!forbiddenSigns.Intersect(c.references).Any()
					)
				);

			List<Coordinate> forward = [.. all.Where(x => x.sign == sign)];
			List<Coordinate> reversed = [.. all.Where(x => x.references.Contains(sign))];

			forbiddenSigns.Add(sign);

			foreach (Coordinate otherCoordinate in forward)
			{
				if (otherCoordinate.GetValue(coordinates, forbiddenSigns) is Point result)
				{
					forbiddenSigns.Remove(sign);

					return result;
				}
			}

			foreach (Coordinate otherCoordinate in reversed)
			{
				if (otherCoordinate.GetReverseValue(coordinates, sign, forbiddenSigns) is Point result)
				{
					forbiddenSigns.Remove(sign);

					return result;
				}
			}

			return null;
		}

		public abstract Point? GetValue(Dictionary<string, List<Coordinate>> coordinates, HashSet<string> forbiddenSigns);

		protected abstract Point? GetReverseValue(Dictionary<string, List<Coordinate>> coordinates, string sign, HashSet<string> forbiddenSigns);
	}

	private sealed class At : Coordinate
	{
		private readonly Point point;

		public Point Point => point;

		public At(string sign, int x, int y) : base(sign, []) => point = new Point(x, y);

		public override Point? GetValue(Dictionary<string, List<Coordinate>> _, HashSet<string> __) => point;

		protected override Point? GetReverseValue(Dictionary<string, List<Coordinate>> _, string __, HashSet<string> ___) => null;
	}

	private sealed class From : Coordinate
	{
		private readonly Size offset;

		public string Other => references[0];
		public Size Offset => offset;

		public From(string sign, Size offset, string other) : base(sign, [other]) => this.offset = offset;

		public override Point? GetValue(Dictionary<string, List<Coordinate>> coordinates, HashSet<string> forbiddenSigns)
		{
			Point? otherPoint = GetPointBySign(coordinates, Other, forbiddenSigns);

			return otherPoint is Point p ? p + offset : null;
		}

		protected override Point? GetReverseValue(Dictionary<string, List<Coordinate>> coordinates, string _, HashSet<string> forbiddenSigns)
		{
			Point? otherPoint = GetPointBySign(coordinates, Sign, forbiddenSigns);

			return otherPoint is Point p ? p - offset : null;
		}
	}

	private sealed class Between : Coordinate
	{
		public string Other1 => references[0];
		public string Other2 => references[1];

		public Between(string sign, string other1, string other2) : base(sign, [other1, other2]) { }

		public override Point? GetValue(Dictionary<string, List<Coordinate>> coordinates, HashSet<string> forbiddenSigns)
		{
			Point? other1Point = GetPointBySign(coordinates, Other1, forbiddenSigns);
			Point? other2Point = other1Point is not null ? GetPointBySign(coordinates, Other2, forbiddenSigns) : null;

			return other1Point is Point p1 && other2Point is Point p2 ? new Point(new Size(p1 + new Size(p2)) / 2) : null;
		}

		protected override Point? GetReverseValue(Dictionary<string, List<Coordinate>> coordinates, string sign, HashSet<string> forbiddenSigns)
		{
			Point? signPoint = GetPointBySign(coordinates, Sign, forbiddenSigns);
			Point? otherPoint = signPoint is not null ? GetPointBySign(coordinates, Other1 != sign ? Other1 : Other2, forbiddenSigns) : null;

			return signPoint is Point sp && otherPoint is Point op ? op + new Size(op - new Size(sp)) : null;
		}
	}

	public static void First()
	{
		Dictionary<string, List<Coordinate>> coordinates = Coordinate.Read("7/7.txt");

		Point result = coordinates["SHOVEL"][0].GetValue(coordinates, ["SHOVEL"]) ?? throw new Exception();

		Console.WriteLine($"{result.X},{result.Y}");
	}
}
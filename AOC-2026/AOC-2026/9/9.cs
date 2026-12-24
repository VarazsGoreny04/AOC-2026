using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;

namespace AOC_2026;

public static class Nine
{
	[Flags]
	private enum Connection : byte
	{
		Top = 0b0001,
		Bottom = 0b0010,
		Left = 0b0100,
		Right = 0b1000,

		Obstruction = 0,
		Vertical = Top | Bottom,
		Horizontal = Left | Right,
		TopLeft = Top | Left,
		TopRight = Top | Right,
		BottomLeft = Bottom | Left,
		BottomRight = Bottom | Right,

		None = Top | Bottom | Left | Right,
	}

	private const byte DIRECTION_START = 0;
	private const byte DIRECTION_END = 4;

	class Node(Point point, Connection connection)
	{
		public Point Point = point;
		public Connection Connection = connection;
	}

	private static Connection ConnectionFromChar(char connection)
	{
		return connection switch
		{
			'.' => Connection.None,
			'L' => Connection.TopRight,
			'J' => Connection.TopLeft,
			'F' => Connection.BottomRight,
			'7' => Connection.BottomLeft,
			'|' => Connection.Vertical,
			'-' => Connection.Horizontal,
			'#' => Connection.Obstruction,
			_ => throw new Exception()
		};
	}

	private static char CharFromConnection(Connection connection)
	{
		return connection switch
		{
			Connection.None => '.',
			Connection.TopRight => '└',
			Connection.TopLeft => '┘',
			Connection.BottomRight => '┌',
			Connection.BottomLeft => '┐',
			Connection.Vertical => '│',
			Connection.Horizontal => '─',
			Connection.Obstruction => '#',
			_ => throw new Exception()
		};
	}

	private static Connection[,] Read(string fileName)
	{
		List<Connection[]> listOfConnections = [];

		{
			StreamReader sr = new(fileName);

			string? line;
			while ((line = sr.ReadLine()) != null && line != "")
			{
				Connection[] connections = new Connection[line.Length];
				for (int i = line.Length - 1; i >= 0; --i)
					connections[i] = ConnectionFromChar(line[i]);

				listOfConnections.Add(connections);
			}

			sr.Close();
		}

		Connection[,] result;

		{
			int rows = listOfConnections.Count;
			int cols = listOfConnections[0].Length;
			result = new Connection[rows, cols];

			for (int row = 0; row < rows; ++row)
			{
				Connection[] connections = listOfConnections[row];

				for (int col = 0; col < cols; ++col)
					result[row, col] = connections[col];
			}
		}

		return result;
	}

	static bool BoundCheck(int rows, int cols, int row, int col) => 0 <= row && 0 <= col && row < rows && col < cols;

	private static void FillAllObvious(ref Connection[,] matrix)
	{
		static bool FillObviousElement(ref Connection[,] matrix, int row, int col)
		{
			static bool CanConnectVertically(Connection above, Connection below)
			{
				return Convert.ToBoolean((byte)(above & Connection.Bottom)) && Convert.ToBoolean((byte)(below & Connection.Top));
			}

			static bool CanConnectHorizontally(Connection left, Connection right)
			{
				return Convert.ToBoolean((byte)(left & Connection.Right)) && Convert.ToBoolean((byte)(right & Connection.Left));
			}

			static void ConnectionFound(Connection connection, Connection add, ref int number, ref Connection type, ref int fixNumber, ref Connection fixType)
			{
				++number;
				type |= add;

				if (connection != Connection.None)
				{
					++fixNumber;
					fixType |= add;
				} 
			}

			Connection current = matrix[row, col];

			if (current == Connection.None)
			{
				int connectionNumber = 0;
				Connection type = 0;

				int fixConnectionNumber = 0;
				Connection fixType = 0;

				if (BoundCheck(matrix.GetLength(0), matrix.GetLength(1), row - 1, col) && CanConnectVertically(matrix[row - 1, col], current))
					ConnectionFound(matrix[row - 1, col], Connection.Top, ref connectionNumber, ref type, ref fixConnectionNumber, ref fixType);
				if (BoundCheck(matrix.GetLength(0), matrix.GetLength(1), row + 1, col) && CanConnectVertically(current, matrix[row + 1, col]))
					ConnectionFound(matrix[row + 1, col], Connection.Bottom, ref connectionNumber, ref type, ref fixConnectionNumber, ref fixType);

				if (BoundCheck(matrix.GetLength(0), matrix.GetLength(1), row, col - 1) && CanConnectHorizontally(matrix[row, col - 1], current))
					ConnectionFound(matrix[row, col - 1], Connection.Left, ref connectionNumber, ref type, ref fixConnectionNumber, ref fixType);
				if (BoundCheck(matrix.GetLength(0), matrix.GetLength(1), row, col + 1) && CanConnectHorizontally(current, matrix[row, col + 1]))
					ConnectionFound(matrix[row, col + 1], Connection.Right, ref connectionNumber, ref type, ref fixConnectionNumber, ref fixType);

				if (fixConnectionNumber == 2)
					matrix[row, col] = fixType;
				else if (connectionNumber == 0)
					matrix[row, col] = Connection.Obstruction;
				else if (connectionNumber == 2)
					matrix[row, col] = type;
				else
					return false;
			}
			else
				return false;

			return true;
		}

		static bool FillObvious(ref Connection[,] matrix)
		{
			int rows = matrix.GetLength(0);
			int cols = matrix.GetLength(1);
			bool hasChanged = false;

			for (int row = 0; row < rows; ++row)
			{
				for (int col = 0; col < cols; ++col)
					hasChanged |= FillObviousElement(ref matrix, row, col);
			}

			return hasChanged;
		}


		while (FillObvious(ref matrix)) ;
	}

	private static void FillAll(ref Connection[,] matrix)
	{
		static Node FindFirstNotObstruction(Connection[,] matrix)
		{
			int rows = matrix.GetLength(0);
			int cols = matrix.GetLength(1);

			for (int row = 0; row < rows; ++row)
			{
				for (int col = 0; col < cols; ++col)
				{
					if (matrix[row, col] is not Connection.Obstruction)
						return new Node(new Point(row, col), matrix[row, col]);
				}
			}

			throw new Exception();
		}

		static Connection NextConnection(Connection connections)
		{
			int temp = 1 << (DIRECTION_END - 1);

			for (int i = DIRECTION_START; i < DIRECTION_END && !Convert.ToBoolean(temp & (int)connections); ++i)
				temp >>= 1;

			return (Connection)temp;
		}

		static Connection InvertDirection(Connection connection)
		{
			int topBottom = (int)(Connection.Top | Connection.Bottom);
			int leftRight = (int)(Connection.Left | Connection.Right);

			if (Convert.ToBoolean((int)connection & topBottom))
				return (Connection)((int)connection ^ topBottom);
			else if (Convert.ToBoolean((int)connection & leftRight))
				return (Connection)((int)connection ^ leftRight);

			return Connection.Obstruction;
		}

		static Connection DeleteFromOptions(Connection connections, Connection toDelete) => connections ^ toDelete;

		static Node? FindNewLegalNode(Connection[,] matrix, Stack<Node> line, Point point, ref Connection possibilities)
		{
			static Node? CreateNode(Connection[,] matrix, Point from, Connection to)
			{
				static Point ApplyDirectionToPoint(Point point, Connection direction)
				{
					return direction switch
					{
						Connection.Top => new Point(point.X, point.Y - 1),
						Connection.Bottom => new Point(point.X, point.Y + 1),
						Connection.Left => new Point(point.X - 1, point.Y),
						Connection.Right => new Point(point.X + 1, point.Y),
						_ => throw new Exception()
					};
				}

				static Connection GetConnectionsAtPoint(Connection[,] matrix, Point point, Connection from)
				{
					if (!BoundCheck(matrix.GetLength(0), matrix.GetLength(1), point.Y, point.X))
						return Connection.Obstruction;

					Connection connection = matrix[point.Y, point.X];

					if (!Convert.ToBoolean((int)(connection & from)))
						return Connection.Obstruction;

					if (connection != Connection.None)
						return DeleteFromOptions(connection, from);

					int mandatory = 0;
					int result = 0;
					{
						int temp = 1;

						for (byte i = DIRECTION_START; i < DIRECTION_END; ++i)
						{
							Point sidePoint = ApplyDirectionToPoint(point, (Connection)temp);

							if (!Convert.ToBoolean(temp & (int)from) &&
								BoundCheck(matrix.GetLength(0), matrix.GetLength(1), sidePoint.Y, sidePoint.X) &&
								Convert.ToBoolean(matrix[sidePoint.Y, sidePoint.X] & InvertDirection((Connection)temp)))
							{
								if (matrix[sidePoint.Y, sidePoint.X] is not Connection.None)
									mandatory |= temp;

								result |= temp;
							}

							temp <<= 1;
						}
					}

					return (Connection)(Convert.ToBoolean(mandatory) ? mandatory : result);
				}

				Point newPoint = ApplyDirectionToPoint(from, to);

				Connection connectionAtNewPoint = GetConnectionsAtPoint(matrix, newPoint, InvertDirection(to));

				return connectionAtNewPoint is not Connection.Obstruction ? new Node(newPoint, connectionAtNewPoint) : null;
			}

			Connection to;
			Node? newNode;
			bool failed;

			do
			{
				to = NextConnection(possibilities);

				if (to == Connection.Obstruction)
					return null;

				newNode = CreateNode(matrix, point, to);

				failed = newNode is null || line.Any(x => x.Point == newNode.Point);

				if (failed)
					possibilities = DeleteFromOptions(possibilities, to);
			} while (failed);

			return newNode;
		}

		/*static bool Loops(Stack<Node> line)
		{
			Node first = line.Last();
			Node last = line.First();

			Point endPointDiff = last.Point - new Size(first.Point);

			if (Math.Abs(endPointDiff.X + endPointDiff.Y) == 1)
			{
				
			}

			return false;
		}*/

		static bool AnyNotObstructionFree(Connection[,] matrix, Stack<Node> line)
		{
			int rows = matrix.GetLength(0);
			int cols = matrix.GetLength(1);

			for (int row = 0; row < rows; ++row)
			{
				for (int col = 0; col < cols; ++col)
				{
					if (matrix[row, col] is not Connection.Obstruction && !line.Any(x => x.Point == new Point(col, row)))
						return true;
				}
			}

			return false;
		}

		static void ApplyChanges(ref Connection[,] matrix, Stack<Node> line)
		{
			Node[] lineArray = [.. line];

			for (int i = lineArray.Length - 2; i >= 0; --i)
			{
				Node currentNode = lineArray[i];

				if (matrix[currentNode.Point.Y, currentNode.Point.X] is Connection.None)
				{
					Node prevNode = lineArray[i + 1];

					matrix[currentNode.Point.Y, currentNode.Point.X] =
						NextConnection(currentNode.Connection) |
						InvertDirection(NextConnection(prevNode.Connection));
				}
			}

			{
				Node currentNode = lineArray[^1];

				if (matrix[currentNode.Point.Y, currentNode.Point.X] is Connection.None)
				{
					Node prevNode = lineArray[0];

					matrix[currentNode.Point.Y, currentNode.Point.X] =
						NextConnection(currentNode.Connection) |
						InvertDirection(NextConnection(currentNode.Connection));
				}
			}
		}

		static void PrintNode(Connection[,] matrix, Node node, char sign)
		{
			if (matrix[node.Point.Y, node.Point.X] is Connection.None)
			{
				Console.SetCursorPosition(node.Point.X, node.Point.Y);
				Console.Write(sign);
			}
		}

		Stack<Node> line = [];
		line.Push(FindFirstNotObstruction(matrix));

		do
		{
			Node lastNode = line.First();

			Node? moveMaybe = FindNewLegalNode(matrix, line, lastNode.Point, ref lastNode.Connection);

			if (moveMaybe is Node move)
			{
				line.Push(move);
				//PrintNode(matrix, move, 'O');
			}
			else
			{
				//PrintNode(matrix, lastNode, '.');
				line.Pop();

				lastNode = line.First();

				Connection toRemove = NextConnection(lastNode.Connection);

				lastNode.Connection = DeleteFromOptions(lastNode.Connection, toRemove);
			}
		} while (line.Count > 0 /*&& !Loops(line)*/ && AnyNotObstructionFree(matrix, line));

		if (line.Count < 1)
			throw new Exception();

		ApplyChanges(ref matrix, line);
	}

	private static void WriteConnections(Connection[,] matrix)
	{
		int rows = matrix.GetLength(0);
		int cols = matrix.GetLength(1);

		for (int row = 0; row < rows; ++row)
		{
			string line = string.Empty;
			for (int col = 0; col < cols; ++col)
				line += CharFromConnection(matrix[row, col]);

			Console.WriteLine(line);
		}
	}

	private static long CalculateId(Connection[,] matrix)
	{
		static int ValueOfConnection(Connection connection)
		{
			return connection switch
			{
				Connection.None => 0,
				Connection.Obstruction => 0,
				Connection.Vertical => 2,
				Connection.Horizontal => 3,
				Connection.BottomRight => 5,
				Connection.BottomLeft => 7,
				Connection.TopRight => 11,
				Connection.TopLeft => 13,
				_ => throw new Exception()
			};
		}

		long result = 0;
		{
			int rows = matrix.GetLength(0);
			int cols = matrix.GetLength(1);

			for (int row = 0; row < rows; ++row)
			{
				for (int col = 0; col < cols; ++col)
					result += ValueOfConnection(matrix[row, col]) * (1 + row + 1000 * col);
			}
		}

		return result;
	}

	public static void First()
	{
		Connection[,] matrix = Read("9/9.txt");

		FillAllObvious(ref matrix);

		Console.WriteLine(CalculateId(matrix));
	}

	public static void Second()
	{
		Connection[,] matrix = Read("9/9.txt");

		FillAllObvious(ref matrix);

		WriteConnections(matrix);

		FillAll(ref matrix);

		WriteConnections(matrix);

		Console.WriteLine(CalculateId(matrix));
	}
}
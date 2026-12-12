using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.IO;
using System.Linq;
using System.Reflection;
using Draco18s.AoCLib;

namespace AdventofCode2026
{
	internal static class Day9
	{
		internal static long Part1(string input)
		{
			string[] lines = input.Split('\n');
			long result = 0l;
			Grid board = SolvePart1(input);
			//Console.WriteLine(board.ToString());
			result = GetBoardPrintTime(board);

			return result;
		}

		private static Grid SolvePart1(string input)
		{
			Grid board = new Grid(input, true);
			//Grid board2 = new Grid(input, true);
			bool changed = true;
			while (changed)
			{
				changed = false;
				foreach ((int x, int y, char c) in board)
				{
					char lft = (char)board[x - 1, y, false, () => '#'];
					char rit = (char)board[x + 1, y, false, () => '#'];
					char top = (char)board[x, y - 1, false, () => '#'];
					char bot = (char)board[x, y + 1, false, () => '#'];

					char trace = GetTrace(lft, rit, top, bot, c);
					changed |= board[x, y] != trace;
					board[x, y] = trace;
				}
			}

			return board;
		}

		private static long GetBoardPrintTime(Grid board)
		{
			long result = 0l;
			foreach ((int x, int y, char c) in board)
			{
				int posFactor = 1 + (1000 * x) + y;

				switch (c)
				{
					case '|':
						result += 2 * posFactor;
						break;
					case '-':
						result += 3 * posFactor;
						break;
					case 'F':
						result += 5 * posFactor;
						break;
					case '7':
						result += 7 * posFactor;
						break;
					case 'L':
						result += 11 * posFactor;
						break;
					case 'J':
						result += 13 * posFactor;
						break;
				}
			}

			return result;
		}

		private static char GetTrace(char lft, char rit, char top, char bot, char val)
		{
			if (val != '.') return val;

			int T = CanConnect(top, Vector2.UP);
			int B = CanConnect(bot, Vector2.DOWN);
			int L = CanConnect(lft, Vector2.LEFT);
			int R = CanConnect(rit, Vector2.RIGHT);

			if ((T >= 0 ? 1 : 0) + (B >= 0 ? 1 : 0) + (L >= 0 ? 1 : 0) + (R >= 0 ? 1 : 0) < 2) return val;

			if (T < 0 && B != -1 && L < 0 && R != -1)
			{
				return 'F';
			}
			if (T != -1 && B < 0 && L < 0 && R != -1)
			{
				return 'L';
			}
			if (T != -1 && B < 0 && L != -1 && R < 0)
			{
				return 'J';
			}
			if (T < 0 && B != -1 && L != -1 && R < 0)
			{
				return '7';
			}
			if ((T == 1 && B == 1) || (L == -1 && R == -1))
			{
				return '|';
			}
			if ((L == 1 && R == 1) || (B == -1 && T == -1))
			{
				return '-';
			}

			if (B == 1 && R == 1 && T != 1 && L != 1)
			{
				return 'F';
			}
			if (B != 1 && R == 1 && T == 1 && L != 1)
			{
				return 'L';
			}
			if (B != 1 && R != 1 && T == 1 && L == 1)
			{
				return 'J';
			}
			if (B == 1 && R != 1 && T != 1 && L == 1)
			{
				return '7';
			}
			return val;
		}

		private static char[] looseEnds = new[] { '<', '>', '^', 'v' };

		private static int CanConnect(char pos, Vector2 dir)
		{
			if (pos == '.') return 0;
			if (looseEnds.Contains(pos))
				return 0;

			if (dir == Vector2.UP)
			{
				return (pos != '#' && pos != 'L' && pos != 'J' && pos != '-') ? 1 : -1;
			}

			if (dir == Vector2.DOWN)
			{
				return (pos != '#' && pos != 'F' && pos != '7' && pos != '-') ? 1 : -1;
			}

			if (dir == Vector2.LEFT)
			{
				return (pos != '#' && pos != 'J' && pos != '7' && pos != '|') ? 1 : -1;
			}

			if (dir == Vector2.RIGHT)
			{
				return (pos != '#' && pos != 'F' && pos != 'L' && pos != '|') ? 1 : -1;
			}

			return 0;
		}

		protected class WireTrace
		{
			public int ID = -1;
			public Vector2 endA = Vector2.NEGINF;
			public Vector2 endB = Vector2.NEGINF;

			private readonly HashSet<Vector2> traces = new HashSet<Vector2>();

			private char[] traceChars = {'F','J','L','7','|','-'};

			public WireTrace(Grid board, Vector2 end)
			{
				traces.Add(end);
				board.FloodFill(end, (a, b) => (int)'.', (current, candidate, currentValue, candidateValue) =>
				{
					Vector2 dir = current - candidate;
					bool ret = false;
					char ff = (char)candidateValue;
					char ee = (char)currentValue;
					switch (ff)
					{
						case '-':
							ret = dir.y == 0;
							break;
						case '|':
							ret = dir.x == 0;
							break;
						case 'F':
							ret = (dir.x == 1 && dir.y == 0) || (dir.x == 0 && dir.y == 1);
							break;
						case '7':
							ret = (dir.x == -1 && dir.y == 0) || (dir.x == 0 && dir.y == 1);
							break;
						case 'L':
							ret = (dir.x == 1 && dir.y == 0) || (dir.x == 0 && dir.y == -1);
							break;
						case 'J':
							ret = (dir.x == -1 && dir.y == 0) || (dir.x == 0 && dir.y == -1);
							break;
						case '<':
						case '^':
						case '>':
						case 'v':
							if (endA == Vector2.NEGINF || endA == candidate)
								endA = candidate;
							else if (endB == Vector2.NEGINF)
								endB = candidate;
							break;
					}

					if (ret)
					{
						traces.Add(candidate);
					}
					else
					{
						;
					}
					return ret;
				}, () => '#', false);

				;
			}

			public bool IsPartOf(Vector2 p)
			{
				return traces.Contains(p);
			}
		}

		internal static long Part2(string input)
		{
			string[] lines = input.Split('\n');
			Grid board = SolvePart1(input);

			string p = Path.GetFullPath($"./../../../inputs/day9_test.txt");
			string testInput = File.ReadAllText(p);
			testInput = testInput.Replace("\r", "");
			if (testInput[^1] == '\n')
				testInput = testInput.Substring(0, testInput.Length - 1);

			Grid boardTest = SolvePart1(testInput);

			foreach ((int x, int y, char c) in board)
			{
				if (board[x, y] != '.' && boardTest[x,y] != board[x, y])
				{
					char testC = (char)boardTest[x, y];
					;

					List<char> arr = new List<char>();

					for(int xx = 0; xx < board.Width; xx++)
						arr.Add((char)board[xx,y]);

					string ln1 = string.Join("", arr);
					;
					arr.Clear();
					for (int xx = 0; xx < board.Width; xx++)
						arr.Add((char)boardTest[xx, y]);

					string ln2 = string.Join("", arr);

					;
				}
			}

			return 0;
			/*string[] lines = input.Split('\n');
			Grid board = SolvePart1(input);

			board = UpdateEnds(board);

			Grid board2 = new Grid(board);
			WireTrace w = new WireTrace(board2, Vector2.ZERO);

			return GetBoardPrintTime(board);*/
		}

		private static Grid UpdateEnds(Grid board)
		{
			foreach ((int x, int y, char c) in board)
			{
				char lft = (char)board[x - 1, y, false, () => '#'];
				char rit = (char)board[x + 1, y, false, () => '#'];
				char top = (char)board[x, y - 1, false, () => '#'];
				char bot = (char)board[x, y + 1, false, () => '#'];

				char trace = GetTraceFrag(lft, rit, top, bot, c);

				board[x, y] = trace;
			}

			return board;
		}

		private static char GetTraceFrag(char lft, char rit, char top, char bot, char c)
		{
			if (c != '.') return c;
			int T = CanConnect(top, Vector2.UP);
			int B = CanConnect(bot, Vector2.DOWN);
			int L = CanConnect(lft, Vector2.LEFT);
			int R = CanConnect(rit, Vector2.RIGHT);

			if (T == 1)
				return '^';
			if (B == 1)
				return 'v';
			if (L == 1)
				return '<';
			if (R == 1)
				return '>';

			return c;
		}
	}
}

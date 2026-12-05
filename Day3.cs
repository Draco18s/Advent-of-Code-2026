using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Draco18s.AoCLib;

namespace AdventofCode2026
{
	internal static class Day3
	{
		internal static long Part1(string input)
		{
			string[] lines = input.Split('\n');
			long result = 0l;
			Grid forest = new Grid(input, true);

			int wid = forest.Width;
			int hig = forest.Height;

			foreach ((int x, int y, char c) in forest)
			{
				if (c != '#') continue;
				;
				for (int ox = 1; x + ox < wid; ox++)
				{
					if(y+ox >= hig) break;
					if (forest[x + ox, y] == '#' && forest[x, y + ox] == '#' && forest[x + ox, y + ox] == '#')
					{
						result++;
					}
				}
			}

			return result;
		}

		internal static long Part2(string input)
		{
			string[] lines = input.Split('\n');
			long result = 0l;
			Grid forest = new Grid(input, true);

			int wid = forest.Width;
			int hig = forest.Height;

			foreach ((int x, int y, char c) in forest)
			{
				if (c != '#') continue;

				for (int x2 = x; x2 < wid; x2++)
				{
					for (int y2 = y+1; y2 < hig; y2++)
					{
						if (forest[x2, y2] != '#') continue;

						int ox = x2 - x;
						int oy = y2 - y;

						if (y + ox >= hig || x - oy + ox < 0 || x - oy < 0 || x - oy + ox >= wid || y + ox + oy >= hig) continue;
						if (forest[x - oy, y + ox] == '#' && forest[x - oy + ox, y + ox + oy] == '#')
						{
							result++;
						}
					}
				}
			}

			return result;
		}
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace AdventofCode2026
{
	internal static class Day2
	{
		internal static long Part1(string input)
		{
			string[] lines = input.Split('\n');
			long result = 0l;
			// waypoint sequence
			string path = "roygbv";
			long pos = 0;
			foreach (char inst in lines[0])
			{
				long p = pos % path.Length;
				long n = path.IndexOf(inst);
				long d = (6 - p + n) % 6;
				if (d == 0)
					d = 6;
				pos += d;
			}
			return pos;
		}

		internal static long Part2(string input)
		{
			string[] lines = input.Split('\n');
			long result = 0l;
			string sort = "rvbgyo";
			string path = "roygbv";
			string qq = string.Join("", lines[0].OrderBy(a => sort.IndexOf(a)));
			long pos = 0;
			foreach (char inst in qq)
			{
				long p = pos % path.Length;
				long n = path.IndexOf(inst);
				long d = (6 - p + n) % 6;
				if (d == 0)
					d = 6;
				pos += d;
			}
			return pos;
		}
	}
}

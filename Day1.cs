using System;
using System.Collections.Generic;
using System.Linq;

namespace AdventofCode2026
{
	internal static class Day1
	{
		internal static long Part1(string input)
		{
			string[] lines = input.Split('\n');
			long result = 0l;
			Dictionary<long, long> list = new Dictionary<long, long>();
			foreach (string line in lines)
			{
				long id = long.Parse(line);
				if (!list.TryAdd(id, 1))
					list[id]++;
			}

			IEnumerable<long> top = list.OrderByDescending(kvp => kvp.Value).Take(3).Select(kvp => kvp.Key);
			result = top.Aggregate((accumulator, next) => accumulator * next);
			return result;
		}

		internal static long Part2(string input)
		{
			string[] lines = input.Split('\n');
			long result = 0l;
			Dictionary<long, long> list = new Dictionary<long, long>();
			foreach (string line in lines)
			{
				long id = long.Parse(line);
				if (!list.TryAdd(id, 1))
					list[id]++;
			}

			IEnumerable<long> top = list.OrderByDescending(kvp => kvp.Value).TakeLast(3).Select(kvp => kvp.Key);
			result = top.Aggregate((accumulator, next) => accumulator * next);
			return result;
		}
	}
}

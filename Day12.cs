using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Draco18s.AoCLib;

namespace AdventofCode2026
{
	internal static class Day12
	{
		private class RoomTemplate
		{
			public readonly Grid mundane;
			public readonly Grid recursive;

			public RoomTemplate(string mun, string rec)
			{
				mundane = new Grid(mun, true);
				recursive = new Grid(rec, true);
			}

			public long GetPath(int depth, int targetDepth) {
				if (depth == targetDepth)
				{

				}

				return -1;
			}
		}

		internal static long Part1(string input)
		{
			string[] rooms = input.Split("\n\n\n");
			long result = 0l;

			Dictionary<string, RoomTemplate> roomTemplates = new Dictionary<string, RoomTemplate>();

			foreach (string line in rooms)
			{
				string[] templates = line.Split("\n\n");

				string roomID = templates[0].Split('\"')[1];
				string roomRecursive = templates[1];
				string roomMundane = templates[2];

				roomTemplates.Add(roomID, new RoomTemplate(roomMundane,roomRecursive));
			}


			return result;
		}

		internal static long Part2(string input)
		{
			return 0;
		}
	}
}

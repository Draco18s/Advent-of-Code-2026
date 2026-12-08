using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using Draco18s.AoCLib;

namespace AdventofCode2026
{
	internal static class Day6
	{
		public class LightConnection
		{
			public int ID;
			public List<int> connections = new List<int>();
			public Vector2 pos = new Vector2(int.MinValue, int.MinValue);

			private static Regex parse1 = new Regex(@"(\d+)-(.+)$");
			private static Regex parse2 = new Regex(@"^(\d+)(?:,(\d+))*$");

			public LightConnection(int dat)
			{
				ID = dat;
			}

			public LightConnection(string dat)
			{
				Match match = parse1.Match(dat);
				ID = int.Parse(match.Groups[1].Value);

				if (dat.Count(c => c == ',') >= 3)
				{
					;
				}

				match = parse2.Match(match.Groups[2].Value);

				/*for (int j = 1; j < match.Groups.Count; j++)
				{
					if (string.IsNullOrEmpty(match.Groups[j].Value)) break;
					int i = int.Parse(match.Groups[j].Value);
					connections.Add(i);
				}*/
				connections.Add(int.Parse(match.Groups[1].Value));
				foreach (Capture capture in match.Groups[2].Captures)
				{
					connections.Add(int.Parse(capture.Value));
				}
			}

			public void SetPos(Vector2 p)
			{
				if (pos.x > int.MinValue && pos.y > int.MinValue)
				{
					Console.WriteLine($"Can't write position {p} to {ID} it is already at {pos}!");
					return;
				}

				pos = p;
			}

			public override string ToString()
			{
				string pos = this.pos == Vector2.NEGINF ? "" : this.pos.ToString();
				return $"{ID}: {pos}|{string.Join(",",connections)}";
			}
		}
		internal static long Part1(string input)
		{
			string[] lines = input.Split('\n');
			long result = 0l;
			Dictionary<int, LightConnection> lights = new Dictionary<int, LightConnection>();
			foreach (string line in lines)
			{
				LightConnection light = new LightConnection(line);
				lights.Add(light.ID, light);
			}

			foreach (int id in GetAllRemainingIDs(lights))
			{
				LightConnection light = new LightConnection(id);
				lights.Add(light.ID, light);
			}

			foreach (LightConnection light in lights.Values)
			{
				foreach (int cid in light.connections)
				{
					if(lights[cid].connections.Contains(light.ID)) continue;
					lights[cid].connections.Add(light.ID);
				}
			}

			List<LightConnection> corners = lights.Where(l => l.Value.connections.Count == 2).Select(k => k.Value).ToList();

			LightConnection start = corners[0];
			start.SetPos(Vector2.ZERO);
			LightConnection startA = lights[start.connections[0]];
			LightConnection startB = lights[start.connections[1]];
			startA.SetPos(new Vector2(1,0));
			startB.SetPos(new Vector2(0,1));

			List<LightConnection> openSet = new List<LightConnection>(){ startA,startB };

			while (openSet.Count > 0)
			{
				LightConnection curr = openSet[0];
				openSet.RemoveAt(0);

				IEnumerable<int> sel = curr.connections.Where(c =>
				{
					LightConnection l = lights[c];
					return l.connections.Count == 3 && l.pos == Vector2.NEGINF;
				});
				if (!sel.Any())
				{
					foreach (int cid in curr.connections)
					{
						LightConnection l = lights[cid];
						;
					}
					continue;
				}
				int id = sel.First();
				LightConnection next = lights[id];

				next.pos = new Vector2((curr.pos.x == 0 ? 0 : curr.pos.x + 1), (curr.pos.y == 0 ? 0 : curr.pos.y + 1));
				openSet.Add(next);
			}

			openSet.AddRange(lights.Values.Where(l => l.connections.Count(c => lights[c].pos != Vector2.NEGINF) >= 2).OrderBy(l => l.pos.x).ThenBy(l => l.pos.y));
			;
			while (openSet.Count > 0)
			{
				LightConnection curr = openSet[0];
				openSet.RemoveAt(0);
				if (curr.pos != Vector2.NEGINF) continue;
				LightConnection[] sel = curr.connections.Where(c =>
				{
					LightConnection l = lights[c];
					return l.pos != Vector2.NEGINF;
				}).Select(id => lights[id]).ToArray();
				;
				if (!sel.Any())
				{
					continue;
				}

				if (curr.connections.Count == 3 && sel.Length == 1)
				{
					int x = sel[0].pos.x == 39 ? 40 : sel[0].pos.x;
					int y = sel[0].pos.y == 39 ? 40 : sel[0].pos.y;
					Vector2 p = new Vector2(x, y);
					curr.pos = p;
				}

				if (curr.connections.Count == 3 && sel.Length == 2)
				{
					LightConnection prev1 = sel.First();
					LightConnection prev2 = sel.Skip(1).First();

					int dx = prev1.pos.x - prev2.pos.x;
					int dy = prev1.pos.y - prev2.pos.y;
					if (Math.Abs(dx) == 1 && Math.Abs(dy) == 1)
					{
						int x = Math.Max(prev1.pos.x, prev2.pos.x);
						int y = Math.Max(prev1.pos.y, prev2.pos.y);
						curr.SetPos(new Vector2(x, y));

						openSet.AddRange(curr.connections.Select(c => lights[c]).Where(l => l.pos == Vector2.NEGINF));
					}
				}
				if (curr.connections.Count == 4)
				{
					LightConnection prev1 = sel.First();
					LightConnection prev2 = sel.Skip(1).First();

					int dx = prev1.pos.x - prev2.pos.x;
					int dy = prev1.pos.y - prev2.pos.y;
					if (Math.Abs(dx) == 1 && Math.Abs(dy) == 1)
					{
						int x = Math.Max(prev1.pos.x, prev2.pos.x);
						int y = Math.Max(prev1.pos.y, prev2.pos.y);
						curr.SetPos(new Vector2(x,y));

						openSet.AddRange(curr.connections.Select(c => lights[c]).Where(l => l.pos == Vector2.NEGINF));
					}
				}
			}

			int maxx = lights.Values.Max(l => l.pos.x);
			int maxy = lights.Values.Max(l => l.pos.y);
			Vector2 CenterPos = new Vector2(maxx / 2, maxy / 2);
			return lights.Values.FirstOrDefault(l => l.pos == CenterPos)?.ID ?? -1;
		}

		private static IEnumerable<int> GetAllRemainingIDs(Dictionary<int, LightConnection> lights)
		{
			List<int> newIds = new List<int>();

			foreach (LightConnection light in lights.Values)
			{
				newIds.AddRange(light.connections.Where(cid => !lights.ContainsKey(cid)));
			}

			return newIds.Distinct();
		}

		internal static long Part2(string input)
		{
			string[] lines = input.Split('\n');
			long result = 0l;
			Dictionary<int, LightConnection> lights = new Dictionary<int, LightConnection>();
			foreach (string line in lines)
			{
				LightConnection light = new LightConnection(line);
				lights.Add(light.ID, light);
			}

			foreach (int id in GetAllRemainingIDs(lights))
			{
				LightConnection light = new LightConnection(id);
				lights.Add(light.ID, light);
			}

			foreach (LightConnection light in lights.Values)
			{
				foreach (int cid in light.connections)
				{
					if (lights[cid].connections.Contains(light.ID)) continue;
					lights[cid].connections.Add(light.ID);
				}
			}

			List<LightConnection> corners = lights.Where(l => l.Value.connections.Count == 2).Select(k => k.Value).ToList();

			LightConnection start = corners[0];
			start.SetPos(Vector2.ZERO);
			LightConnection startA = lights[start.connections[0]];
			LightConnection startB = lights[start.connections[1]];
			startA.SetPos(new Vector2(1, 0));
			startB.SetPos(new Vector2(0, 1));

			List<LightConnection> openSet = new List<LightConnection>() { startA, startB };

			while (openSet.Count > 0)
			{
				LightConnection curr = openSet[0];
				openSet.RemoveAt(0);

				int[] sel = curr.connections.Where(c =>
				{
					LightConnection l = lights[c];
					return l.connections.Count == 3 && l.pos == Vector2.NEGINF;
				}).ToArray();
				if (sel.Length == 0)
				{
					continue;
				}
				int id = sel.First();
				LightConnection next = lights[id];

				next.pos = new Vector2((curr.pos.x == 0 ? 0 : curr.pos.x + 1), (curr.pos.y == 0 ? 0 : curr.pos.y + 1));
				openSet.Add(next);
			}

			openSet.AddRange(lights.Values.Where(l => l.connections.Count(c => lights[c].pos != Vector2.NEGINF) >= 2).OrderBy(l => l.pos.x).ThenBy(l => l.pos.y));
			;
			while (openSet.Count > 0)
			{
				LightConnection curr = openSet[0];
				openSet.RemoveAt(0);
				if (curr.pos != Vector2.NEGINF) continue;
				LightConnection[] sel = curr.connections.Where(c =>
				{
					LightConnection l = lights[c];
					return l.pos != Vector2.NEGINF;
				}).Select(id => lights[id]).ToArray();
				;
				if (sel.Length == 0)
				{
					continue;
				}

				if (curr.connections.Count == 3 && sel.Length == 1)
				{
					int x = sel[0].pos.x == 39 ? 40 : sel[0].pos.x;
					int y = sel[0].pos.y == 39 ? 40 : sel[0].pos.y;
					Vector2 p = new Vector2(x, y);
					curr.pos = p;
				}

				if (curr.connections.Count == 3 && sel.Length == 2)
				{
					LightConnection prev1 = sel.First();
					LightConnection prev2 = sel.Skip(1).First();

					int dx = prev1.pos.x - prev2.pos.x;
					int dy = prev1.pos.y - prev2.pos.y;
					if (Math.Abs(dx) == 1 && Math.Abs(dy) == 1)
					{
						int x = Math.Max(prev1.pos.x, prev2.pos.x);
						int y = Math.Max(prev1.pos.y, prev2.pos.y);
						curr.SetPos(new Vector2(x, y));

						openSet.AddRange(curr.connections.Select(c => lights[c]).Where(l => l.pos == Vector2.NEGINF));
					}
				}
				if (curr.connections.Count == 4)
				{
					LightConnection prev1 = sel.First();
					LightConnection prev2 = sel.Skip(1).First();

					int dx = prev1.pos.x - prev2.pos.x;
					int dy = prev1.pos.y - prev2.pos.y;
					if (Math.Abs(dx) == 1 && Math.Abs(dy) == 1)
					{
						int x = Math.Max(prev1.pos.x, prev2.pos.x);
						int y = Math.Max(prev1.pos.y, prev2.pos.y);
						curr.SetPos(new Vector2(x, y));

						openSet.AddRange(curr.connections.Select(c => lights[c]).Where(l => l.pos == Vector2.NEGINF));
					}
				}
			}

			LightConnection light1 = lights[1];
			LightConnection light2 = lights[2];
			LightConnection light3 = lights[3];

			Vector2 offset1 = new Vector2(47, 30) - light1.pos;
			Vector2 offset2 = new Vector2(29, 59) - light2.pos;
			Vector2 offset3 = new Vector2(56, 35) - light3.pos;
			Console.WriteLine($"{offset1}, {offset2}, {offset3}");

			//I got lucky and don't need to flip or rotate

			foreach (LightConnection l in lights.Values)
			{
				l.pos += offset1;
			}

			Console.WriteLine($"{light1.pos}, {light2.pos}, {light3.pos}");
			Console.WriteLine(lights[2026].pos);
			return 0;
		}
	}
}

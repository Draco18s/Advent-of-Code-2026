using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Draco18s.AoCLib;

namespace AdventofCode2026
{
	internal static class Day10
	{
		internal static long Part1(string input)
		{
			return 0;
			string[] regions = input.Split("\n\n");
			long result = 1l;
			foreach (string region in regions)
			{
				Grid farm = new Grid(region, true);
				List<Vector2> robots = farm.LocateFeature(v =>
				{
					return v[0,0] == '@';
				}, new List<Vector2>() { Vector2.ZERO }, () => '#');
				long totalInst = 0;
				foreach (Vector2 r in robots)
				{
					IEnumerable<Grid.PathNode> path = farm.FindShortestPath(r, (p, v) => ((char)v) == 'S', Vector2.ZERO, (v1, v2) =>
						{
							char o = (char)farm[v2];
							return (o == '.' || o == 'S');
						}
					, (vector2, vector3, arg3, arg4) => 1);
					Grid.PathNode p1 = path.First();
					totalInst += p1.cost;
				}

				result *= totalInst;
			}

			return result;
		}

		internal static long Part2(string input)
		{
			string[] regions = input.Split("\n\n");
			long result = 1l;
			foreach (string region in regions)
			{
				Grid farm = new Grid(region, true);
				List<Vector2> robots = farm.LocateFeature(v => v[0, 0] == '@', new List<Vector2>() { Vector2.ZERO }, () => '#');
				foreach (Vector2 r in robots)
				{
					farm[r] = '.';
				}
				long totalInst = 0;
				IEnumerable<PathNode> path = farm.FindShortestPath(robots, p =>
					{
						return p.All(t => farm[t] == 'S');
					}, Vector2.ZERO, (v1, v2) =>
					{
						char o = (char)farm[v2];
						return (o == '.' || o == 'S');
					}
					, (vector2, vector3, arg3, arg4) => 1);
				PathNode p1 = path.First();
				totalInst += p1.cost;
				Console.WriteLine($"Instructions needed: {p1.cost}");
				result *= totalInst;
			}

			return result;
		}

		public class PathNode
		{
			public readonly List<Vector2> pos;
			public readonly int cost;
			public readonly PathNode parent;
			public int expCost;

			public PathNode(List<Vector2> p, int c, PathNode parent = null)
			{
				pos = p;
				cost = c;
				this.parent = parent;
			}

			public PathNode(List<Vector2> p, Vector2 d, int c, PathNode parent = null)
			{
				pos = p;
				cost = c;
				this.parent = parent;
			}

			public override int GetHashCode()
			{
				long r = pos.Aggregate<Vector2, long>(1, (current, p) => current + (current * 13 + p.GetHashCode()));
				return (int)r;
			}

			public override bool Equals(object obj)
			{
				if (obj is not PathNode node) return false;
				bool ret = !node.pos.Where((t, x) => t != pos[x]).Any();
				return ret;
			}
		}

		public static IEnumerable<PathNode> FindShortestPath(this Grid grid, List<Vector2> start, Func<List<Vector2>, bool> isDestination, Vector2 fa, Func<Vector2, Vector2, bool> canMove, Func<Vector2, Vector2, Vector2, Vector2, int> getCost)
		{
			long maxCost = (long)grid.Width * grid.Height / 4;
			List<PathNode> paths = new List<PathNode>()
			{
				new PathNode(
					start,
					fa,
					int.MaxValue
				)
			};

			List<PathNode> open = new List<PathNode>();
			HashSet<PathNode> closed = new HashSet<PathNode>();
			open.Add(new PathNode(
				start,
				0
			));
			while (open.Count > 0)
			{
				PathNode p = open[^1];
				open.Remove(p);
				PathNode cl = closed.FirstOrDefault(o => o.Equals(p));
				if ((cl?.cost ?? int.MaxValue) > p.cost)
				{
					closed.Remove(cl);
					closed.Add(p);
				}
				if (isDestination(p.pos))
					paths.Add(p);
				foreach ((Vector2 d, char i) in Grid.FACING)
				{
					PathNode next = new PathNode(
						p.pos.Select(q => (!grid.IsInside(q + d) || !canMove(q, q + d)) ? q : q + d).ToList(),
						d,
						p.cost + 1,
						p
					);
					
					if (next.Equals(p)) 
						continue;
					
					PathNode clq = closed.FirstOrDefault(o => o.Equals(next));
					int q = clq?.cost ?? int.MaxValue;
					int v = open.Where(o => o.Equals(next)).DefaultIfEmpty(new PathNode(
						new List<Vector2>(){ Vector2.ZERO },
						int.MaxValue
					)).Min(o => o.cost);
					q = Math.Min(q, v);
					if (q > next.cost && next.cost < maxCost)
					{
						open.Add(next);
					}

					if (next.cost >= maxCost)
					{
						;
					}
				}
				open.Sort((b, a) =>
				{
					/*int costA = (from s in a.pos
							select grid.FindShortestPath(s, (qq, v) => ((char)v) == 'S', Vector2.ZERO, (v1, v2) =>
							{
								char o = (char)grid[v2];
								return (o == '.' || o == 'S');
							}, (_, _, _, _) => 1)
							into path
							select path.First()
							into p1
							select p1.cost)
						.Max();*/
					if (a.expCost <= 0)
					{
						a.expCost = (from s in b.pos
								select grid.FindShortestPath(s, (qq, v) => ((char)v) == 'S', Vector2.ZERO, (v1, v2) =>
								{
									char o = (char)grid[v2];
									return (o == '.' || o == 'S');
								}, (_, _, _, _) => 1)
								into path
								select path.First()
								into p1
								select p1.cost)
							.Max();
					}
					if (b.expCost <= 0)
					{
						b.expCost = (from s in b.pos
								select grid.FindShortestPath(s, (qq, v) => ((char)v) == 'S', Vector2.ZERO, (v1, v2) =>
								{
									char o = (char)grid[v2];
									return (o == '.' || o == 'S');
								}, (_, _, _, _) => 1)
								into path
								select path.First()
								into p1
								select p1.cost)
							.Max();
					}

					int r = (a.expCost).CompareTo(b.expCost);
					;
					return r;
				});
			}

			IOrderedEnumerable<PathNode> or = paths.OrderBy(p => p.cost);
			int m = or.First().cost;
			return or.TakeWhile(p => p.cost == m);
		}
	}
}

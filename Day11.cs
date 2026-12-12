using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;

namespace AdventofCode2026
{
	internal static class Day11
	{
		internal static long Part1(string input)
		{
			Regex accumAdd = new Regex(@"acc = acc \+ (?<add>[\d-]+)(?<check> if acc (?<gl>[<>]) (?<cond>[\d-]+))?");
			Regex accumSub = new Regex(@"acc = (?<sub>[\d-]+) - acc(?<check> if acc (?<gl>[<>]) (?<cond>[\d-]+))?");
			string[] lines = input.Split('\n');
			long result = 498l;
			foreach (string line in lines)
			{
				if (accumAdd.IsMatch(line))
				{
					Match m = accumAdd.Match(line);
					long v = long.Parse(m.Groups["add"].Value);
					bool checkSuccess = true;
					if (m.Groups["check"].Success)
					{
						char gtlt = m.Groups["gl"].Value[0];
						long c = long.Parse(m.Groups["cond"].Value);

						checkSuccess = (gtlt == '>' && result > c) || (gtlt == '<' && result < c);
					}

					if (checkSuccess)
					{
						result += v;
					}
				}
				else if (accumSub.IsMatch(line))
				{
					Match m = accumSub.Match(line);
					long v = long.Parse(m.Groups["sub"].Value);
					bool checkSuccess = true;
					if (m.Groups["check"].Success)
					{
						char gtlt = m.Groups["gl"].Value[0];
						long c = long.Parse(m.Groups["cond"].Value);

						checkSuccess = (gtlt == '>' && result > c) || (gtlt == '<' && result < c);
					}

					if (checkSuccess)
					{
						result = v - result;
					}
				}
			}
			return result;
		}

		public enum Op { Add, SubFrom }
		public enum Cmp { None, Greater, Less }
		internal struct Piece { public long lo, hi; public int s; public long c; }

		internal struct Instr
		{

			public readonly Op Op;
			public readonly long X;
			public readonly Cmp Cmp;
			public readonly long Y;

			public Instr(Op op, long x, Cmp cmp, long y)
			{
				Op = op; X = x; Cmp = cmp; Y = y;
			}

			public List<Piece> Try(Piece p)
			{
				List<Piece> pieces = new List<Piece>();
				long min = Math.Min(p.s * p.lo + p.c, p.s * p.hi + p.c);
				long max = Math.Max(p.s * p.lo + p.c, p.s * p.hi + p.c);

				if (Cmp == Cmp.None)
				{
					pieces.Add(Apply(p));
				}
				if (Cmp == Cmp.Greater)
				{
					if (min > Y && max > Y) // true for whole piece
					{
						pieces.Add(Apply(p));
					}
					else if(min <= Y && max <= Y) // false for whole piece
					{
						pieces.Add(p);
					}
					else
					{
						long aY = p.s * (Y - p.c);
						Piece skip = p.s == 1
							? new Piece
							{
								lo = p.lo, 
								hi = aY, 
								s = p.s, 
								c = p.c
							}
							: new Piece
							{
								lo = aY, 
								hi = p.hi, 
								s = p.s, 
								c = p.c
							};
						Piece run = p.s == 1
							? new Piece
							{
								lo = aY + 1, 
								hi = p.hi, 
								s = p.s, 
								c = p.c
							}
							: new Piece
							{
								lo = p.lo, 
								hi = aY - 1, 
								s = p.s, 
								c = p.c
							};

						pieces.Add(skip);
						pieces.Add(Apply(run));
					}
				}
				if (Cmp == Cmp.Less)
				{
					if (min < Y && max < Y) // true for whole piece
					{
						pieces.Add(Apply(p));
					}
					else if (min >= Y && max >= Y) // false for whole piece
					{
						pieces.Add(p);
					}
					else
					{
						long aY = p.s * (Y - p.c);
						Piece skip = p.s == -1
							? new Piece
							{
								lo = p.lo,
								hi = aY,
								s = p.s,
								c = p.c
							}
							: new Piece
							{
								lo = aY,
								hi = p.hi,
								s = p.s,
								c = p.c
							};
						Piece run = p.s == -1
							? new Piece
							{
								lo = aY + 1,
								hi = p.hi,
								s = p.s,
								c = p.c
							}
							: new Piece
							{
								lo = p.lo,
								hi = aY - 1,
								s = p.s,
								c = p.c
							};

						pieces.Add(skip);
						pieces.Add(Apply(run));
					}
				}

				return pieces;
			}

			private Piece Apply(Piece p)
			{
				return Op == Op.Add
					? new Piece
					{
						lo = p.lo,
						hi = p.hi,
						s = p.s,
						c = p.c + X
					}
					: new Piece
					{
						lo = p.lo,
						hi = p.hi,
						s = -p.s,
						c = X - p.c
					};
			}
		}

		internal static long Part2(string input)
		{
			Regex accumAdd = new Regex(@"acc = acc \+ (?<add>[\d-]+)(?<check> if acc (?<gl>[<>]) (?<cond>[\d-]+))?");
			Regex accumSub = new Regex(@"acc = (?<sub>[\d-]+) - acc(?<check> if acc (?<gl>[<>]) (?<cond>[\d-]+))?");
			string[] lines = input.Split('\n');
			Instr[] instrucitons = new Instr[lines.Length];
			long sumX = 2026;
			for (int i = 0; i < lines.Length; i++)
			{
				string line = lines[i];
				if (accumAdd.IsMatch(line))
				{
					Match m = accumAdd.Match(line);
					long v = long.Parse(m.Groups["add"].Value);
					sumX += Math.Abs(v);
					Cmp compare = Cmp.None;
					long y = 0;
					if (m.Groups["check"].Success)
					{
						char gtlt = m.Groups["gl"].Value[0];
						y = long.Parse(m.Groups["cond"].Value);
						compare = gtlt == '<' ? Cmp.Less : Cmp.Greater;
					}

					instrucitons[i] = new Instr(Op.Add, v, compare, y);
				}
				if (accumSub.IsMatch(line))
				{
					Match m = accumSub.Match(line);
					long v = long.Parse(m.Groups["sub"].Value);
					sumX += Math.Abs(v);
					Cmp compare = Cmp.None;
					long y = 0;
					if (m.Groups["check"].Success)
					{
						char gtlt = m.Groups["gl"].Value[0];
						y = long.Parse(m.Groups["cond"].Value);
						compare = gtlt == '<' ? Cmp.Less : Cmp.Greater;
					}

					instrucitons[i] = new Instr(Op.SubFrom, v, compare, y);
				}
			}

			/*List<Piece> pieces = new List<Piece>();
			List<Piece> next = new List<Piece>();

			pieces.Add(new Piece()
			{
				lo = -sumX,
				hi = sumX,
				s = 1,
				c = 0
			});

			for (var i = 0; i < instrucitons.Length; i++)
			{
				Instr inst = instrucitons[i];
				foreach (var p in pieces)
				{
					next.AddRange(inst.Try(p));
				}

				pieces = next;
				next = new List<Piece>();
				Console.WriteLine($"{i} / {lines.Length}");
			}

			long count = 0;
			foreach (Piece p in pieces)
			{
				long a = p.s * (2026 - p.c);
				if (a >= p.lo && a <= p.hi) count++;
			}

			return count;*/

			int rangeMax = 2;

			SortedDictionary<long, long> ranges = new SortedDictionary<long, long>
			{
				[-sumX] = 1,
				[sumX + 1] = -1
			};

			for (int i = 0; i < instrucitons.Length; i++)
			{
				Instr inst = instrucitons[i];
				ranges = Step(ranges, inst);
				rangeMax = Math.Max(rangeMax, ranges.Count);

				Console.WriteLine($"{i} / {lines.Length} ({ranges.Count})");
			}

			return ranges.Where(kv => kv.Key <= 2026).Max(kv => kv.Value);
		}

		static SortedDictionary<long, long> Step(SortedDictionary<long, long> diff, Instr ins)
		{
			// turn diff into segments [lo,hi] with count
			List<(long lo, long hi, long n)> segs = new List<(long lo, long hi, long n)>();
			long run = 0;

			List<long> keys = diff.Keys.ToList();
			for (int i = 0; i < keys.Count; i++)
			{
				run += diff[keys[i]];
				if (run != 0 && i + 1 < keys.Count) segs.Add((keys[i], keys[i + 1] - 1, run));
			}

			SortedDictionary<long, long> outD = new SortedDictionary<long, long>();

			foreach ((long lo, long hi, long n) in segs)
			{
				switch (ins.Cmp)
				{
					case Cmp.None:
						Moved(lo, hi, n);
						break;
					case Cmp.Greater:
						Add(lo, Math.Min(hi, ins.Y), n);
						Moved(Math.Max(lo, ins.Y + 1), hi, n);
						break;
					default:
						Add(Math.Max(lo, ins.Y), hi, n);
						Moved(lo, Math.Min(hi, ins.Y - 1), n);
						break;
				}
			}

			foreach (long k in outD.Where(kv => kv.Value == 0).Select(kv => kv.Key).ToList()) outD.Remove(k);
			return outD;

			void Moved(long lo, long hi, long n)
			{
				if (lo > hi) return;
				if (ins.Op == Op.Add) Add(lo + ins.X, hi + ins.X, n);
				else Add(ins.X - hi, ins.X - lo, n);
			}

			void Add(long lo, long hi, long n)
			{
				if (lo > hi || n == 0) return;
				outD[lo] = outD.GetValueOrDefault(lo) + n;
				outD[hi + 1] = outD.GetValueOrDefault(hi + 1) - n;
			}
		}

		/*internal static long Part2(string input)
		{
			Regex accumAdd = new Regex(@"acc = acc \+ (?<add>[\d-]+)(?<check> if acc (?<gl>[<>]) (?<cond>[\d-]+))?");
			Regex accumSub = new Regex(@"acc = (?<sub>[\d-]+) - acc(?<check> if acc (?<gl>[<>]) (?<cond>[\d-]+))?");
			string[] lines = input.Split('\n');

			Instr[] instrucitons = new Instr[lines.Length];
			for (var i = 0; i < lines.Length; i++)
			{
				var line = lines[i];
				if (accumAdd.IsMatch(line))
				{
					Match m = accumAdd.Match(line);
					long v = long.Parse(m.Groups["add"].Value);
					Cmp compare = Cmp.None;
					long y = 0;
					if (m.Groups["check"].Success)
					{
						char gtlt = m.Groups["gl"].Value[0];
						y = long.Parse(m.Groups["cond"].Value);
						compare = gtlt == '<' ? Cmp.Less : Cmp.Greater;
					}

					instrucitons[i] = new Instr(Op.Add, v, compare, y);
				}
				if (accumSub.IsMatch(line))
				{
					Match m = accumSub.Match(line);
					long v = long.Parse(m.Groups["sub"].Value);
					Cmp compare = Cmp.None;
					long y = 0;
					if (m.Groups["check"].Success)
					{
						char gtlt = m.Groups["gl"].Value[0];
						y = long.Parse(m.Groups["cond"].Value);
						compare = gtlt == '<' ? Cmp.Less : Cmp.Greater;
					}

					instrucitons[i] = new Instr(Op.SubFrom, v, compare, y);
				}
			}

			HashSet<long> registers = new HashSet<long>();
			HashSet<long> next = new HashSet<long>();
			registers.Add(2026l);
			int linesDone = 0;
			foreach (string line in lines.Reverse().ToArray())
			{
				Match mAdd = accumAdd.Match(line);
				Match mSub = accumSub.Match(line);
				if (mAdd.Success)
				{
					long v = long.Parse(mAdd.Groups["add"].Value);
					var subRes = registers.ToArray();
					foreach (var r in subRes)
					{
						long result = r - v;
						if (mAdd.Groups["check"].Success)
						{
							char gtlt = mAdd.Groups["gl"].Value[0];
							long c = long.Parse(mAdd.Groups["cond"].Value);

							bool guardR = (gtlt == '>' && r > c) || (gtlt == '<' && r < c);
							bool guardResult = (gtlt == '>' && result > c) || (gtlt == '<' && result < c);

							if (!guardR) next.Add(r);
							if (guardResult) next.Add(result);
						}
						else
						{
							next.Add(result);
						}
					}
				}
				else if (mSub.Success)
				{
					long v = long.Parse(mSub.Groups["sub"].Value);
					bool checkSuccess = true;
					var subRes = registers.ToArray();
					foreach (var r in subRes)
					{
						long result = v - r;
						if (mSub.Groups["check"].Success)
						{
							char gtlt = mSub.Groups["gl"].Value[0];
							long c = long.Parse(mSub.Groups["cond"].Value);

							bool guardR = (gtlt == '>' && r > c) || (gtlt == '<' && r < c);
							bool guardResult = (gtlt == '>' && result > c) || (gtlt == '<' && result < c);

							if (!guardR) next.Add(r);
							if (guardResult) next.Add(result);
						}
						else
						{
							next.Add(result);
						}
					}
				}

				registers = next;
				next = new HashSet<long>();
				linesDone++;
				//if(linesDone % 10 == 0)
				//	registers = ValidateFromToEnd(instrucitons.TakeLast(linesDone), registers);
				Console.WriteLine(linesDone);
			}
			Console.WriteLine($"\n{string.Join(", ", registers)}\n");

			return registers.Count;
		}

		private static HashSet<long> ValidateFromToEnd(IEnumerable<Instr> lines, HashSet<long> registers)
		{
			var arr = registers.ToArray();
			registers.Clear();
			foreach (long a in arr)
			{
				long r = a;
				foreach (Instr line in lines)
				{
					if (line.Cmp == Cmp.Greater && !(r > line.Y)) continue;
					if (line.Cmp == Cmp.Less && !(r < line.Y)) continue;
					r = line.Op == Op.Add ? r + line.X : line.X - r;
				}

				if (r == 2026)
					registers.Add(a);
			}

			return registers;
		}*/
	}
}

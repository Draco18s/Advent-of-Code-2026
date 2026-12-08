using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;

namespace AdventofCode2026
{
	internal static class Day5
	{
		public class MicButton
		{
			public readonly string rep;

			private static readonly Regex digit = new Regex(@"\[(\d)\]");
			private static readonly Regex multi = new Regex(@"\[\*(\d)\]");
			private static readonly Regex divid = new Regex(@"\[/(\d)\]");
			private static readonly Regex trans = new Regex(@"\[(\d)->(\d)\]");
			private static readonly Regex octet = new Regex(@"\[oct\]");
			private static readonly Regex baksp = new Regex(@"\[bksp\]");

			public MicButton(string representation)
			{
				rep = representation;
			}

			public long Press(long input)
			{
				if (digit.IsMatch(rep))
				{
					long press = long.Parse(digit.Match(rep).Groups[1].Value);
					return (input * 10 + press);
				}
				else if (multi.IsMatch(rep))
				{
					string str = multi.Match(rep).Groups[1].Value;
					long press = long.Parse(str);
					return (input * press);
				}
				else if (divid.IsMatch(rep))
				{
					long press = long.Parse(divid.Match(rep).Groups[1].Value);
					return (input / press);
				}
				else if (trans.IsMatch(rep))
				{
					string pressA = trans.Match(rep).Groups[1].Value;
					string pressB = trans.Match(rep).Groups[2].Value;

					string val = input.ToString();
					return long.Parse(val.Replace(pressA, pressB));
				}
				else if (octet.IsMatch(rep))
				{
					string octal = Convert.ToString(input, 8);
					return long.Parse(octal);
				}
				else if (baksp.IsMatch(rep))
				{
					return input / 10;
				}
				return -1;
			}
		}

		internal static long Part1(string input)
		{
			string[] lines = input.Split('\n');
			long result = 0l;
			List<MicButton> buttons = new List<MicButton>();
			foreach (string line in lines[0].Split(' '))
			{
				MicButton b = new MicButton(line);
				buttons.Add(b);
			}

			HashSet<long> results = new HashSet<long>();
			results.Add(0);

			CountResults(buttons, results, 3);

			return results.Sum();
		}

		private static void CountResults(List<MicButton> buttons, HashSet<long> results, int depth)
		{
			if (depth == 0) return;

			HashSet<long> set = new HashSet<long>(results);
			bool found = false;
			foreach (MicButton b in buttons)
			{
				foreach (long v in set)
				{
					long l = b.Press(v);
					if (depth < 0)
					{
						if (l > 9999)
						{
							continue;
						}
					}

					found = true;
					results.Add(l);
				}
			}

			if (!found || depth < -20)
				return;
			CountResults(buttons, results, depth-1);
		}

		internal static long Part2(string input)
		{
			string[] lines = input.Split('\n');
			long result = 0l;
			List<MicButton> buttons = new List<MicButton>();
			foreach (string line in lines[0].Split(' '))
			{
				MicButton b = new MicButton(line);
				buttons.Add(b);
			}

			HashSet<long> results = new HashSet<long>();
			results.Add(0);

			CountResults(buttons, results, -1);

			return results.Sum();
		}
	}
}

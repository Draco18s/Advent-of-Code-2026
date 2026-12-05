using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace AdventofCode2026
{
	internal static class Day4
	{
		private class Barcode
		{
			public readonly string originalCode;
			public Barcode(string code)
			{
				originalCode = code;
			}

			public long GetShortestSequence()
			{
				//if (!originalCode.Contains('?')) return 0;
				int nq = originalCode.Count(c => c != '?');
				if (nq <= 1) return 1;

				for (int i = 1; i <= originalCode.Length; i++)
				{
					;
					List<string> chunks = originalCode.SplitIntoChunks(i);
					bool success = true;

					for(int j = 0; j < i && success; j++)
					{
						char fnq = ' ';
						string first = chunks.FirstOrDefault(ch => j < ch.Length && ch[j] != '?');
						if (string.IsNullOrEmpty(first))
						{
							fnq = '?';
						}
						else
						{
							fnq = first[j];
						}

						;
						bool allmatch = chunks.All(p =>
						{
							bool rr = j > p.Length - 1 || p[j] == '?' || p[j] == fnq;
							return rr;
						});
						if (!allmatch)
						{
							success = false;
						}
					}

					if (success)
					{
						return i;
					}
				}

				return -1;
			}
		}

		internal static long Part1(string input)
		{
			string[] lines = input.Split('\n');
			long result = 0l;
			Dictionary<Barcode, int> entries = new Dictionary<Barcode, int>();
			foreach (string line in lines)
			{
				long n = (new Barcode(line)).GetShortestSequence();
				//Console.WriteLine($"{line}: {n}");
				result += n;
				//entries.Add(new Barcode(line), 0);
			}
			return result;
		}

		internal static long Part2(string input)
		{
			string[] lines = input.Split('\n');
			long result = 0l;

			string barcode = string.Join("", lines);
			Barcode bc = new Barcode(barcode);

			return bc.GetShortestSequence();
		}
	}
}

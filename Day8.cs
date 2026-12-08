using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace AdventofCode2026
{
	internal static class Day8
	{
		internal static long Part1(string input)
		{
			string[] lines = input.Split('\n');
			long result = 0l;
			string seed = lines[0] = "krdhjtcf";
			string stas = lines[0] = "1589";
			string lens = lines[0] = "16";

			int start = int.Parse(stas);
			int length = int.Parse(lens);

			string password = seed;

			for (int n = 1; password.Length < length + start + 1; n++)
			{
				int m = n + (n - 1);
				string part = password[(n-1)..m];
				part = string.Join("",part.Reverse());
				password += part;
			}
			int end = start + length-1;
			Console.WriteLine(password[(start - 1)..end]);
			return result;
		}

		internal static long Part2(string input)
		{
			string[] lines = input.Split('\n');
			long result = 0l;
			string seed = lines[0] = "krdhjtcf";
			string stas = lines[0] = "1589";
			string lens = lines[0] = "16";

			int start = int.Parse(stas) + 0; //100000000000000
			int length = int.Parse(lens);

			string password = seed;
			long pseudo = password.Length;
			long n = 0;

			// figure out how long the string would be
			for (n = 1; pseudo < length + start + 100000000000000; n++)
			{
				pseudo += n;
			}

			long trueStringLen = pseudo;
			long finalN = n;
			long offsetInsideLastCopyChunk = trueStringLen - 100000000000000;
			long startIndex = finalN + offsetInsideLastCopyChunk - start;

			pseudo = password.Length;
			for (n = 1; true; n++)
			{
				pseudo += n;
				int m = (int)n*2;
				string part = password[(int)n..m];
				part = string.Join("", part.Reverse());
				password += part;

				// effective end index: only need to build out enough to have the part that becomes the password
				// there are earlier instances, but 26M characters isn't that big
				if (pseudo > (startIndex))
				{
					break;
				}
			}

			string str = password[(int)(startIndex - length - 1)..(int)(startIndex - 1)];
			//Console.WriteLine(str); //reversed
			Console.WriteLine(string.Join("", str.Reverse()));

			/*long pseudo = password.Length;
			for (n = 1; pseudo < length + start + 100000000000000; n++)
			{
				pseudo += n;
			}*/

			// After step N the last N-12 digits are identical to step N-1's last (N-1)-11 digits
			// like this:
			//     ...     ??f
			//     ...    ??ef
			//     ...   ??def
			//     ...  ??cdef
			//     ... ??bcdef
			//     ...??abcdef

			//last n = 14142137
			//length = 100000012395979
			//                12395979+16 //position backwards to the password
			//                14142137
			
			return result;
		}
	}
}

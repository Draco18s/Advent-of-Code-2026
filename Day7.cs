using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text.RegularExpressions;
using Draco18s.AoCLib;
using RestSharp.Extensions;

namespace AdventofCode2026
{
	internal static class Day7
	{
		public class Address
		{
			public string ID;
			public string line;

			public Vector2 offset = Vector2.NEGINF;
			public string reference;
			public Vector2 position = Vector2.NEGINF;
			public string betweenA;
			public string betweenB;
			public string doubleA;
			public string doubleB;

			public override string ToString()
			{
				return line;
			}
		}

		private static Regex lineParse = new Regex(@"(?<name>[A-Z]+) is (?:(?<type>at) (?<at>[0-9,+-]+)|(?<type>between) (?<beta>[A-Z]+) and (?<betb>[A-Z]+)|(?<offset>[0-9,+-]+) (?<type>from) (?<from>[A-Z]+))");

		internal static long Part1(string input)
		{
			return 0;
			string[] lines = input.Split('\n');
			long result = 0l;

			Dictionary<string, List<Address>> parser = new Dictionary<string, List<Address>>();

			foreach (string line in lines)
			{
				Match match = lineParse.Match(line);
				string name = match.Groups["name"].Value;
				string ty = match.Groups["type"].Value;
				Address target = new Address();
				target.line = line;
				target.ID = name;
				switch (ty)
				{
					case "at":
						target.position = Vector2.Parse(match.Groups["at"].Value);
						break;
					case "between":
						target.betweenA = match.Groups["beta"].Value;
						target.betweenB = match.Groups["betb"].Value;
						break;
					case "from":
						target.reference = match.Groups["from"].Value;
						target.offset = Vector2.Parse(match.Groups["offset"].Value);
						break;
					default:
						Console.WriteLine($"Type {ty} not recognized");
						return -1;
				}

				if (!parser.ContainsKey(name))
				{
					parser.Add(name, new List<Address>());
				}
				parser[name].Add(target);
			}

			Stack<Address> solveStack = new Stack<Address>();
			Address shovel = parser["SHOVEL"].First();
			solveStack.Push(shovel);
			while (shovel.position == Vector2.NEGINF)
			{
				Address t = solveStack.Pop();
				if (t.position != Vector2.NEGINF)
				{
					continue;
				}

				if (!string.IsNullOrEmpty(t.reference))
				{
					List<Address> rf = parser[t.reference];
					if (rf.Any(r => r.position != Vector2.NEGINF))
					{
						t.position = t.offset + (rf.First(r => r.position != Vector2.NEGINF).position);
					}
					else
					{
						solveStack.Push(t);
						foreach(Address r in rf)
							solveStack.Push(r);
					}
				}
				else if (!string.IsNullOrEmpty(t.betweenA))
				{
					List<Address> bA = parser[t.betweenA];
					List<Address> bB = parser[t.betweenB];

					if (bA.All(r => r.position == Vector2.NEGINF))
					{
						solveStack.Push(t);
						foreach (Address r in bA)
							solveStack.Push(r);
					}
					if (bB.All(r => r.position == Vector2.NEGINF))
					{
						solveStack.Push(t);
						foreach (Address r in bB)
							solveStack.Push(r);
					}

					if (bA.Any(r => r.position != Vector2.NEGINF) && bB.Any(r => r.position != Vector2.NEGINF))
					{
						Address bba = bA.FirstOrDefault(r => r.position != Vector2.NEGINF);
						Address bbb = bB.FirstOrDefault(r => r.position != Vector2.NEGINF);
						if(bba != null && bbb != null)
							t.position = (bba.position + bbb.position) / 2;
						else
						{
							;
						}
					}
				}
				else
				{
					;
				}
			}
			Console.WriteLine(shovel.position);
			return result;
		}

		private static void SolveAddress(Address refAddr, Address t, Dictionary<string, List<Address>> parser, string[] lines)
		{
			parser.Add(refAddr.ID, new List<Address>() { });
			foreach (string line in lines)
			{
				if (!line.Contains(refAddr.ID))
				{
					continue;
				}

				Address newAddr = new Address();
				newAddr.ID = refAddr.ID;
				newAddr.line = line;
				Match match = lineParse.Match(line);
				if (match.Groups["beta"].Value == refAddr.ID)
				{
					newAddr.doubleA = match.Groups["name"].Value;
					newAddr.doubleB = match.Groups["betb"].Value;
					newAddr.line = $"{newAddr.ID} is inv[{line}]";
				}
				else if (match.Groups["betb"].Value == refAddr.ID)
				{
					newAddr.doubleA = match.Groups["beta"].Value;
					newAddr.doubleB = match.Groups["name"].Value;
					newAddr.line = $"{newAddr.ID} is inv[{line}]";
				}
				else if (match.Groups["from"].Value == refAddr.ID)
				{
					newAddr.reference = match.Groups["name"].Value;
					newAddr.offset = Vector2.Parse(match.Groups["offset"].Value) * -1;
					newAddr.line = $"{newAddr.ID} is inv[{line}]";
				}
				if(newAddr.reference == "X") 
					continue;
				parser[refAddr.ID].Add(newAddr);
			}
		}

		internal static long Part2(string input)
		{
			string[] lines = input.Split('\n');
			Dictionary<string, List<string>> replacements = new Dictionary<string, List<string>>();
			List<String> rules = new List<string>();
			List<String> equiv = new List<string>(){"\n\n"};
			rules.AddRange(lines);
			foreach (string line in lines)
			{
				if (!line.StartsWith("=> ")) break;
				string[] parts = line[3..].Split(" is ");
				rules.Remove(line);
				if (!replacements.ContainsKey(parts[0]))
				{
					replacements.Add(parts[0], new List<string>());
				}
				replacements[parts[0]].Add(parts[1]);
			}

			Regex isAt = new Regex(@"([A-Z]+) is at ([\d,-])");
			foreach (string line in rules.ToArray())
			{
				if (!isAt.IsMatch(line)) continue;
				string[] parts = line.Split(" is at ");
				rules.Remove(line);
				if (!replacements.ContainsKey(parts[0]))
				{
					replacements.Add(parts[0], new List<string>());
				}
				replacements[parts[0]].Add(parts[1]);
				equiv.Add($"{parts[0]} is ({parts[1]})");
			}

			foreach (KeyValuePair<string, List<string>> kvp in replacements)
			{
				Regex replaceRule = new Regex($"(^{kvp.Key} | {kvp.Key} | {kvp.Key}$)");
				foreach (string rule in rules.ToArray())
				{
					if (replaceRule.IsMatch(rule))
					{
						string nRule = replaceRule.Replace(rule, (m) =>
						{
							string rep = kvp.Value.DefaultIfEmpty(kvp.Value.Last()).FirstOrDefault(x => x.Any(char.IsDigit));
							if (string.IsNullOrEmpty(rep))
							{
								rep = kvp.Value.Last();
							}
							return $" {rep} ";
						}).Trim();
						rules.Remove(rule);
						rules.Add(nRule);
					}
				}
			}
			Regex posReplace = new Regex(@"(?<name>[A-Z]+) is (?<offset>[\d,+-]+) from (?<pos>[\d,-]+)");
			Regex offsetReplace = new Regex(@"(?<pos>[\d,-]+) is (?<offset>[\d,+-]+) from (?<name>[A-Z]+)$");
			Regex betweenReplace = new Regex(@"(?<name>[A-Z]+) is between (?<p1>[\d,-]+) and (?<p2>[\d,-]+)");
			Regex doubleReplace = new Regex(@"(?<p1>[\d,-]+) is between (?<name>[A-Z]+) and (?<p2>[\d,-]+)|(?<p1>[\d,-]+) is between (?<p2>[\d,-]+) and (?<name>[A-Z]+)$");
			bool changed = true;
			while (changed)
			{
				replacements.Clear();
				changed = false;
				foreach (string rule in rules.ToArray())
				{
					//QBF is -118,+213 from 19779,11499
					if (posReplace.IsMatch(rule))
					{

						Match match = posReplace.Match(rule);

						Vector2 p1 = Vector2.Parse(match.Groups["pos"].Value);
						Vector2 p2 = Vector2.Parse(match.Groups["offset"].Value);
						Vector2 p3 = (p1 + p2);

						if (!replacements.ContainsKey(match.Groups["name"].Value))
							replacements.Add(match.Groups["name"].Value, new List<string>() { $"{p3.x},{p3.y}" });
						else
						{
							replacements[match.Groups["name"].Value].Add($"{p3.x},{p3.y}");
							replacements[match.Groups["name"].Value] = replacements[match.Groups["name"].Value].Distinct().ToList();
						}

						rules.Remove(rule);
						equiv.Add($"{match.Groups["name"].Value} is {p3}");
						changed = true;
					}
					if (offsetReplace.IsMatch(rule))
					{
						// 19779,11499 is -118,+213 from QBF
						Match match = offsetReplace.Match(rule);

						Vector2 p1 = Vector2.Parse(match.Groups["pos"].Value);
						Vector2 p2 = Vector2.Parse(match.Groups["offset"].Value);
						//      p1 = p3 + p2
						Vector2 p3 = p1 - p2;

						if (!replacements.ContainsKey(match.Groups["name"].Value))
							replacements.Add(match.Groups["name"].Value, new List<string>() { $"{p3.x},{p3.y}" });
						else
						{
							replacements[match.Groups["name"].Value].Add($"{p3.x},{p3.y}");
							replacements[match.Groups["name"].Value] = replacements[match.Groups["name"].Value].Distinct().ToList();
						}

						rules.Remove(rule);
						equiv.Add($"{match.Groups["name"].Value} is {p3}");
						changed = true;
					}

					if (betweenReplace.IsMatch(rule))
					{
						Match match = betweenReplace.Match(rule);

						Vector2 p1 = Vector2.Parse(match.Groups["p1"].Value);
						Vector2 p2 = Vector2.Parse(match.Groups["p2"].Value);
						Vector2 p3 = (p1 + p2) / 2;

						if (!replacements.ContainsKey(match.Groups["name"].Value))
							replacements.Add(match.Groups["name"].Value, new List<string>() { $"{p3.x},{p3.y}" });
						else
						{
							replacements[match.Groups["name"].Value].Add($"{p3.x},{p3.y}");
							replacements[match.Groups["name"].Value] = replacements[match.Groups["name"].Value].Distinct().ToList();
						}

						rules.Remove(rule);
						equiv.Add($"{match.Groups["name"].Value} is {p3}");
						changed = true;
					}

					if (doubleReplace.IsMatch(rule))
					{
						//11796,11917 is between 11768,11947 and PCC
						Match match = doubleReplace.Match(rule);

						Vector2 p1 = Vector2.Parse(match.Groups["p1"].Value);
						Vector2 p2 = Vector2.Parse(match.Groups["p2"].Value);
						//      p1 = (p3 + p2) / 2;
						//  2 * p1 = p3 + p2
						Vector2 p3 = p1 * 2 - p2;

						if (!replacements.ContainsKey(match.Groups["name"].Value))
							replacements.Add(match.Groups["name"].Value, new List<string>() { $"{p3.x},{p3.y}" });
						else
						{
							replacements[match.Groups["name"].Value].Add($"{p3.x},{p3.y}");
							replacements[match.Groups["name"].Value] = replacements[match.Groups["name"].Value].Distinct().ToList();
						}

						rules.Remove(rule);
						equiv.Add($"{match.Groups["name"].Value} is {p3}");
						changed = true;
					}
				}
				foreach (KeyValuePair<string, List<string>> kvp in replacements)
				{
					Regex replaceRule = new Regex($"(^{kvp.Key} | {kvp.Key} | {kvp.Key}$)");
					foreach (string rule in rules.ToArray())
					{
						if (!replaceRule.IsMatch(rule)) continue;
						string nRule = replaceRule.Replace(rule, (m) =>
						{
							string rep = kvp.Value.DefaultIfEmpty(kvp.Value.Last()).FirstOrDefault(x => x.Any(char.IsDigit));
							if (string.IsNullOrEmpty(rep))
							{
								rep = kvp.Value.Last();
							}
							return $" {rep} ";
						}).Trim();
						rules.Remove(rule);
						rules.Add(nRule);
					}
				}
			}

			File.WriteAllLines("./../../../inputs/day7_part2.txt", rules.Concat(equiv).Distinct());

			return 0;
		}

		/*internal static long Part2(string input)
		{
			string[] lines = input.Split('\n');
			long result = 0l;
			Regex lineParse = new Regex(@"(?<name>[A-Z]+) is (?:(?<type>at) (?<at>[0-9,+-]+)|(?<type>between) (?<beta>[A-Z]+) and (?<betb>[A-Z]+)|(?<offset>[0-9,+-]+) (?<type>from) (?<from>[A-Z]+))");

			Dictionary<string, List<Address>> parser = new Dictionary<string, List<Address>>();

			foreach (string line in lines)
			{
				Match match = lineParse.Match(line);
				string name = match.Groups["name"].Value;
				string ty = match.Groups["type"].Value;
				Address target = new Address();
				target.ID = name;
				target.line = line;
				if (name == "BHQB")
					;
				switch (ty)
				{
					case "at":
						target.position = Vector2.Parse(match.Groups["at"].Value);
						break;
					case "between":
						target.betweenA = match.Groups["beta"].Value;
						target.betweenB = match.Groups["betb"].Value;
						break;
					case "from":
						target.reference = match.Groups["from"].Value;
						target.offset = Vector2.Parse(match.Groups["offset"].Value);

						Address revTarg = new Address();
						revTarg.ID = match.Groups["from"].Value;
						revTarg.offset = Vector2.Parse(match.Groups["offset"].Value) * -1;
						revTarg.reference = name;
						if (name != "X")
						{
							if (!parser.ContainsKey(revTarg.ID))
							{
								parser.Add(revTarg.ID, new List<Address>());
							}

							parser[revTarg.ID].Add(revTarg);
							revTarg.line = $"{revTarg.ID} is inv[{target.line}]";
						}

						break;
					default:
						Console.WriteLine($"Type {ty} not recognized");
						return -1;
				}

				if (!parser.ContainsKey(name))
				{
					parser.Add(name, new List<Address>());
				}
				parser[name].Add(target);
			}

			Stack<Address> solveStack = new Stack<Address>();
			Address giantX = parser["X"].First();
			solveStack.Push(giantX);
			Address lastAddr = null;
			while (giantX.position == Vector2.NEGINF)
			{
				Address t = solveStack.Pop();
				if (t.ID == "KRWMH") //is unsolvable
				{
					continue;
				}
				if (t.position != Vector2.NEGINF)
				{
					continue;
				}

				if (lastAddr == t && solveStack.Count > 0)
				{
					
					continue;
				}

				lastAddr = t;
				if (!string.IsNullOrEmpty(t.reference))
				{
					if (!parser.ContainsKey(t.reference))
					{
						Address newAddr = new Address();
						newAddr.ID = t.reference;
						SolveAddress(newAddr, t, parser, lines);
						solveStack.Push(t);
						continue;
					}
					List<Address> rf = parser[t.reference];
					if (rf.Any(r => r.position != Vector2.NEGINF))
					{
						t.position = t.offset + (rf.First(r => r.position != Vector2.NEGINF).position);
					}
					else if(t.reference != "KRWMH")
					{
						solveStack.Push(t);
						foreach (Address r in rf)
						{
							if(!solveStack.Contains(r))
								solveStack.Push(r);
						}
					}
				}
				else if (!string.IsNullOrEmpty(t.betweenA))
				{
					if (!parser.ContainsKey(t.betweenA))
					{
						Address newAddr = new Address();
						newAddr.ID = t.betweenA;
						SolveAddress(newAddr, t, parser, lines);
						solveStack.Push(t);
						continue;
					}
					if (!parser.ContainsKey(t.betweenB))
					{
						solveStack.Push(t);
						Address newAddr = new Address();
						newAddr.ID = t.betweenB;
						SolveAddress(newAddr, t, parser, lines);
						continue;
					}

					List<Address> bA = parser[t.betweenA];
					List<Address> bB = parser[t.betweenB];

					if (bA.All(r => r.position == Vector2.NEGINF))
					{
						solveStack.Push(t);
						foreach (Address r in bA)
						{
							if (!solveStack.Contains(r))
								solveStack.Push(r);
						}
					}
					if (bB.All(r => r.position == Vector2.NEGINF))
					{
						solveStack.Push(t);
						foreach (Address r in bB)
						{
							if (!solveStack.Contains(r))
								solveStack.Push(r);
						}
					}

					if (bA.Any(r => r.position != Vector2.NEGINF) && bB.Any(r => r.position != Vector2.NEGINF))
					{
						Address bba = bA.FirstOrDefault(r => r.position != Vector2.NEGINF);
						Address bbb = bB.FirstOrDefault(r => r.position != Vector2.NEGINF);
						if (bba != null && bbb != null)
							t.position = (bba.position + bbb.position) / 2;
						else
						{
							;
						}
					}
				}
				else if (!string.IsNullOrEmpty(t.doubleA))
				{
					if (!parser.ContainsKey(t.doubleA))
					{
						Address newAddr = new Address();
						newAddr.ID = t.doubleA;
						SolveAddress(newAddr, t, parser, lines);
						solveStack.Push(t);
						continue;
					}
					if (!parser.ContainsKey(t.doubleB))
					{
						solveStack.Push(t);
						Address newAddr = new Address();
						newAddr.ID = t.doubleB;
						SolveAddress(newAddr, t, parser, lines);
						continue;
					}

					List<Address> bA = parser[t.doubleA];
					List<Address> bB = parser[t.doubleB];

					if (bA.All(r => r.position == Vector2.NEGINF))
					{
						solveStack.Push(t);
						foreach (Address r in bA)
						{
							if (!solveStack.Contains(r))
								solveStack.Push(r);
						}
					}
					if (bB.All(r => r.position == Vector2.NEGINF))
					{
						solveStack.Push(t);
						foreach (Address r in bB)
						{
							if (!solveStack.Contains(r))
								solveStack.Push(r);
						}
					}

					if (bA.Any(r => r.position != Vector2.NEGINF) && bB.Any(r => r.position != Vector2.NEGINF))
					{
						Address bba = bA.FirstOrDefault(r => r.position != Vector2.NEGINF);
						Address bbb = bB.FirstOrDefault(r => r.position != Vector2.NEGINF);
						if (bba != null && bbb != null)
							;
						else
						{
							;
						}
					}
				}
				else
				{
					;
				}
			}
			Console.WriteLine(giantX.position);
			return result;
		}*/
	}
}

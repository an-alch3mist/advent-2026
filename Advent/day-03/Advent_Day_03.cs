using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using TMPro;
using SPACE_UTIL;

namespace SPACE_ADVENT
{
	public class Advent_Day_03 : MonoBehaviour
	{
		private void Update()
		{
			if (INPUT.M.InstantDown(0))
			{
				this.StopAllCoroutines();
				this.StartCoroutine(STIMULATE());
			}
		}

		IEnumerator STIMULATE()
		{
			yield return null;
			Gather();
			// Logic();
			yield return null;
		}

		void LogicPrev()
		{
			// Debug.Log(IsASquare((10, 10), (0, 10), (10, 0), (0, 0)));
			// Debug.Log(IsASquare((10, 10), (0, 10), (10, 0), (1, 1)));

			int sum = 0;
			for (int i0 = 0; i0 <= this.COORD.Count - 3; i0 += 1)
				for (int i1 = i0 + 1; i1 <= this.COORD.Count - 3; i1 += 1)
					for (int i2 = i1 + 1; i2 <= this.COORD.Count - 2; i2 += 1)
						for (int i3 = i2 + 1; i3 <= this.COORD.Count - 1; i3 += 1)
							if (IsASquare(COORD[i0], COORD[i1], COORD[i2], COORD[i3]))
							{
								Debug.Log(new
								{
									a = COORD[i0],
									b = COORD[i1],
									c = COORD[i2],
									d = COORD[i3]
								}.ToNSJson());
								sum += 1;
							}

			Debug.Log($"part-a: {sum}".colorTag("lime"));

			/*
			#.#.#
			.....
			#.#.#
			.....
			#.#.#

			{"a":{"x":0,"y":0},"b":{"x":2,"y":0},"c":{"x":0,"y":2},"d":{"x":2,"y":2}}
			UnityEngine.Debug:Log (object)
			SPACE_ADVENT.Advent_Day_03:Logic () (at Assets/Advent/day-03/Advent_Day_03.cs:43)
			SPACE_ADVENT.Advent_Day_03/<STIMULATE>d__1:MoveNext () (at Assets/Advent/day-03/Advent_Day_03.cs:27)
			UnityEngine.SetupCoroutine:InvokeMoveNext (System.Collections.IEnumerator,intptr)

			{"a":{"x":0,"y":0},"b":{"x":4,"y":0},"c":{"x":0,"y":4},"d":{"x":4,"y":4}}
			UnityEngine.Debug:Log (object)
			SPACE_ADVENT.Advent_Day_03:Logic () (at Assets/Advent/day-03/Advent_Day_03.cs:43)
			SPACE_ADVENT.Advent_Day_03/<STIMULATE>d__1:MoveNext () (at Assets/Advent/day-03/Advent_Day_03.cs:27)
			UnityEngine.SetupCoroutine:InvokeMoveNext (System.Collections.IEnumerator,intptr)

			{"a":{"x":2,"y":0},"b":{"x":4,"y":0},"c":{"x":2,"y":2},"d":{"x":4,"y":2}}
			UnityEngine.Debug:Log (object)
			SPACE_ADVENT.Advent_Day_03:Logic () (at Assets/Advent/day-03/Advent_Day_03.cs:43)
			SPACE_ADVENT.Advent_Day_03/<STIMULATE>d__1:MoveNext () (at Assets/Advent/day-03/Advent_Day_03.cs:27)
			UnityEngine.SetupCoroutine:InvokeMoveNext (System.Collections.IEnumerator,intptr)

			{"a":{"x":2,"y":0},"b":{"x":0,"y":2},"c":{"x":4,"y":2},"d":{"x":2,"y":4}}
			UnityEngine.Debug:Log (object)
			SPACE_ADVENT.Advent_Day_03:Logic () (at Assets/Advent/day-03/Advent_Day_03.cs:43)
			SPACE_ADVENT.Advent_Day_03/<STIMULATE>d__1:MoveNext () (at Assets/Advent/day-03/Advent_Day_03.cs:27)
			UnityEngine.SetupCoroutine:InvokeMoveNext (System.Collections.IEnumerator,intptr)

			{"a":{"x":0,"y":2},"b":{"x":2,"y":2},"c":{"x":0,"y":4},"d":{"x":2,"y":4}}
			UnityEngine.Debug:Log (object)
			SPACE_ADVENT.Advent_Day_03:Logic () (at Assets/Advent/day-03/Advent_Day_03.cs:43)
			SPACE_ADVENT.Advent_Day_03/<STIMULATE>d__1:MoveNext () (at Assets/Advent/day-03/Advent_Day_03.cs:27)
			UnityEngine.SetupCoroutine:InvokeMoveNext (System.Collections.IEnumerator,intptr)

			{"a":{"x":2,"y":2},"b":{"x":4,"y":2},"c":{"x":2,"y":4},"d":{"x":4,"y":4}}
			UnityEngine.Debug:Log (object)
			SPACE_ADVENT.Advent_Day_03:Logic () (at Assets/Advent/day-03/Advent_Day_03.cs:43)
			SPACE_ADVENT.Advent_Day_03/<STIMULATE>d__1:MoveNext () (at Assets/Advent/day-03/Advent_Day_03.cs:27)
			UnityEngine.SetupCoroutine:InvokeMoveNext (System.Collections.IEnumerator,intptr)


			*/

		}
		void Logic()
		{
			// Debug.Log(IsASquare((10, 10), (0, 10), (10, 0), (0, 0)));
			// Debug.Log(IsASquare((10, 10), (0, 10), (10, 0), (1, 1)));

			int sum = 0;
			for (int i0 = 0; i0 <= this.COORD.Count - 3; i0 += 1)
				for (int i1 = i0 + 1; i1 <= this.COORD.Count - 3; i1 += 1)
					for (int i2 = i1 + 1; i2 <= this.COORD.Count - 2; i2 += 1)
						for (int i3 = i2 + 1; i3 <= this.COORD.Count - 1; i3 += 1)
							if (IsASquare(COORD[i0], COORD[i1], COORD[i2], COORD[i3]))
							{
								sum += 1;
							}

			Debug.Log($"part-a: {sum}".colorTag("lime"));

		}
		bool IsASquare(params v2[] SQ)
		{
			if (SQ.Length != 4)
				return false;

			for (int i0 = 0; i0 <= SQ.Length - 2; i0 += 1)
				for (int i1 = i0 + 1; i1 <= SQ.Length - 1; i1 += 1)
					if (SQ[i0] == SQ[i1])
						return false;

			List<(v2 a, v2 b, int dist)> DIST = new List<(v2 a, v2 b, int dist)>();
			for (int i0 = 0; i0 <= SQ.Length - 2; i0 += 1)
				for (int i1 = i0 + 1; i1 <= SQ.Length - 1; i1 += 1)
					DIST.Add((
						a: SQ[i0],
						b: SQ[i1],
						dist: (int)(SQ[i0] - SQ[i1]).sqrMag()
					));

			//Debug.Log(DIST.ToNSJson());

			var newDIST = DIST.sort((a, b) => { return a.dist - b.dist; }); // ascending
																			//Debug.Log(newDIST.ToNSJson());
			if (newDIST.getAt(0).dist == newDIST.getAt(1).dist && newDIST.getAt(0).dist == newDIST.getAt(2).dist && newDIST.getAt(0).dist == newDIST.getAt(3).dist)
				if (newDIST.getAt(0).dist != newDIST.getAtLast(0).dist)
					if (newDIST.getAtLast(0).dist == newDIST.getAtLast(1).dist)
					{
						v2 a = newDIST.getAtLast(0).a,
						   b = newDIST.getAtLast(0).b;
						v2 n = b - a;
						// Debug.Log($"{SQ.ToNSJson()} {n}, {Mathf.Tan(n.y * 1f / n.x)}".colorTag("cyan"));
						if(n.x.abs() == n.y.abs())
						{
							// Debug.Log($"{SQ.ToNSJson()} {n}, {Mathf.Tan(n.y * 1f / n.x)}".colorTag("magenta"));
							return true;
						}
					}

			return false;
		}


		//
		Board<char> B;
		List<v2> COORD;
		void Gather()
		{
			Debug.Log(C.method(this, "lime"));

			// Gather >>
			string IN = LOG.LoadGameData("IN_03");
			int w = IN.split(@"\n").getAt(0).Length,
				h = IN.split(@"\n").Count();
			B = new Board<char>((w, h), '.');
			COORD = new List<v2>();
			IN.split(@"\n").forEach((line, y) =>
			{
				line.forEach((_char, x)=>
				{
					B[(x, y)] = _char;
					if (_char == '#')
						COORD.Add((x, y));
				});
			});
			Debug.Log(B.ToString<char>(detailed: false));
			Debug.Log(COORD.ToNSJson());
			LOG.AddLog(COORD.ToNSJson(pretify: true), "json");
			LOG.AddLog(COORD.Count.ToNSJson(), "json");
			// << Gather
		}
	}
}
using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using TMPro;
using SPACE_UTIL;

namespace SPACE_ADVENT
{
	public class Advent_Day_02 : MonoBehaviour
	{
		private void Update()
		{
			if (INPUT.M.InstantDown(0))
			{
				ITER.reset();
				this.StopAllCoroutines();
				this.StartCoroutine(STIMULATE());
			}
		}

		IEnumerator STIMULATE()
		{
			yield return null;
			Gather();
			Logic();
			yield return null;
		}
		void Logic()
		{

			Func<int, int, int, int> getDist = (from, to, clockSize) =>
			{
				if (to <= from)
				{
					int dx = (clockSize) - from;
					dx += to;
					return dx;
				}
				else
				{
					int dx = to - from;
					return dx;
				}
			};

			int curr = 0;
			int sum = 0;
			List<int> path = new List<int>();
			while(true)
			{
				if (COORD.Count == 0)
					break;

				if (ITER.iter_inc(10e4))
					break;

				List<(int coord, int dist)> COORD_DIST = new List<(int, int)>();
				foreach (int coord in COORD)
					COORD_DIST.Add((coord, getDist(curr, coord, clockSize)));

				var maxCoord = COORD_DIST.minMaxA(coord_dist =>
				{
					return -coord_dist.dist;
				}, splice: true);

				path.Add(maxCoord.coord);
				COORD.RemoveAt(COORD.findIndex(coord => coord == maxCoord.coord));

				sum += maxCoord.dist;
				curr = maxCoord.coord;
				Debug.Log($"{COORD.ToNSJson()}, dist: {maxCoord.dist}");
			}
			Debug.Log(path.ToNSJson());
			Debug.Log($"partB: {sum}".colorTag("lime"));
		}

		void LogicPartA()
		{
			int curr = 0;
			int measurement = 0;
			foreach(int coord in this.COORD)
			{
				if(coord <= curr)
				{
					int dx = (clockSize) - curr;
					dx += coord;
					Debug.Log($"from {curr} to next {coord} took {dx} distance".colorTag("cyan"));
					curr = coord;

					measurement += dx;
				}
				else
				{
					int dx = coord - curr;
					Debug.Log($"from {curr} to next {coord} took {dx} distance".colorTag("magenta"));
					curr = coord;

					measurement += dx;
				}
			}
			Debug.Log($"partA: {measurement}".colorTag("lime"));
		}
		//
		List<int> COORD;
		int clockSize;
		void Gather()
		{
			Debug.Log(C.method(this, "lime"));

			// Gather >>
			string IN = LOG.LoadGameData("IN_02");
			Debug.Log($"{IN}".colorTag("white"));

			string clock = "roygbv";
			this.clockSize = clock.Length;

			this.COORD = IN.toCHAR().map(_char =>
			{
				return clock.IndexOf(_char);
			}).ToList();
			Debug.Log(this.COORD.ToNSJson());
			// << Gather
		}
	}
}
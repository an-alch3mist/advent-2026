using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using TMPro;
using SPACE_UTIL;

namespace SPACE_ADVENT
{
	public class Advent_Day_03_REDO__After__Johnathan : MonoBehaviour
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
			// LogicA();
			LogicB();
			yield return null;
		}
		void LogicA()
		{
			bool IsThereSq(v2 a, v2 b, Board<char> B)
			{
				v2 n = b - a;
				// Debug.Log($"{a}, {b}, n: {n}");
				if (n.x.abs() == n.y.abs())
				{
					// Debug.Log($"{B[a.x, b.y]}, {B[a.y, b.x]}");
					if (B[a.x, b.y] == '#' && B[b.x, a.y] == '#')
					{
						// Debug.Log("it is a square".colorTag("cyan"));
						return true;
					}
				}
				return false;
			}

			List<(v2 a, v2 b)> DIAG = new List<(v2 a, v2 b)>();

			int sum = 0;
			// 1200 x 1199 checks around ~< 2million
			for (int i0 = 0; i0 <= this.COORD.Count - 2; i0 += 1)
				for (int i1 = i0 + 1; i1 <= this.COORD.Count - 1; i1 += 1)
				{
					
					// square already exist
					if (DIAG.findIndex(diag =>
					{
						v2 a = this.COORD[i0],
						   b = this.COORD[i1];
						return (diag.a == a && diag.b == b) || (diag.a == b && diag.b == a);
					}) != -1)
						continue;

					if (IsThereSq(this.COORD[i0], this.COORD[i1], this.B))
					{
						Debug.Log(new
						{
							a = this.COORD[i0],
							b = this.COORD[i1]
						}.ToNSJson().colorTag("cyan"));
						sum += 1;

						v2 a = this.COORD[i0],
						   b = this.COORD[i1];

						DIAG.Add((a, b));
						DIAG.Add(((a.x, b.y), (b.x, a.y)));
					}
				}
			Debug.Log($"part-a: {sum}".colorTag("lime"));
		}

		void LogicB()
		{
			(bool isSquare, (v2 otherA, v2 otherB) diag) IsThereSq(v2 a0, v2 b0, Board<char> B)
			{
				Vector2 n0 = b0 - a0;

				Vector2 o = (a0 + b0); o = o / 2f;


				Vector2 nX = n0 / 2f;
				Vector2 nY = new Vector2(-nX.y, nX.x);

				Vector2 a1Vec2 = (o + nY),
						b1Vec2 = (o - nY);

				if((a1Vec2.x - (int)a1Vec2.x) != 0)
					return (false, (v2.none, v2.none));


				v2 a1 = new v2(a1Vec2.x.round(), a1Vec2.y.round()),
				   b1 = new v2(b1Vec2.x.round(), b1Vec2.y.round());


				if (!a1.inRange(B.m, B.M) || !b1.inRange(B.m, B.M))
					return (false, (v2.none, v2.none));

				Debug.Log($"a0: {a0}, b0: {b0}, o: {o}, nX: {nX}, nY: {nY}, a1Vec2: {a1Vec2} , b1Vec2: {b1Vec2}, a1: {a1}, b1: {b1}, B-a: {B[a1.x, a1.y]}, B-b: {B[b1.x, b1.y]}");

				// if (n0.x.abs() == n0.y.abs())
				if (B[a1] == '#' && B[b1] == '#')
					return (true, (a1, b1));

				return (false, (v2.none, v2.none));
			}

			List<(v2 a, v2 b)> DIAG = new List<(v2 a, v2 b)>();

			int sum = 0;
			// 1200 x 1199 checks around ~< 2million
			for (int i0 = 0; i0 <= this.COORD.Count - 2; i0 += 1)
				for (int i1 = i0 + 1; i1 <= this.COORD.Count - 1; i1 += 1)
				{

					// square already exist
					if (DIAG.findIndex(diag =>
					{
						v2 a = this.COORD[i0],
						   b = this.COORD[i1];
						return (diag.a == a && diag.b == b) || (diag.a == b && diag.b == a);
					}) != -1)
						continue;

					var isThereSq = IsThereSq(this.COORD[i0], this.COORD[i1], this.B);
					if (isThereSq.isSquare)
					{
						Debug.Log(new
						{
							a = this.COORD[i0],
							b = this.COORD[i1]
						}.ToNSJson().colorTag("cyan"));
						sum += 1;

						v2 a = this.COORD[i0],
						   b = this.COORD[i1];

						DIAG.Add((a, b));
						DIAG.Add((isThereSq.diag.otherA, isThereSq.diag.otherB));
					}
				}
			Debug.Log($"part-a: {sum}".colorTag("lime"));
		}
		//
		List<v2> COORD;
		Board<char> B;
		void Gather()
		{
			string IN = LOG.LoadGameData("IN_03");
			int w = IN.split(@"\n").getAt(0).Length,
				h = IN.split(@"\n").Count();

			this.B = new Board<char>((w, h), '.');
			this.COORD = new List<v2>();
			IN.split(@"\n").forEach((line, y) =>
			{
				line.forEach((c, x) =>
				{
					B[x, y] = c;
					if (c == '#')
						COORD.Add((x, y));
				});
			});
			Debug.Log($"{COORD.ToNSJson()}");
			Debug.Log($"count: {COORD.Count}");
		}
	}
}
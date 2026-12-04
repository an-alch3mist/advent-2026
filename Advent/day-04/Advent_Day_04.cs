using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using TMPro;
using SPACE_UTIL;

namespace SPACE_ADVENT
{
	public class Advent_Day_04 : MonoBehaviour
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
			yield return Logic();
			yield return null;
		}

		IEnumerator Logic()
		{
			// Debug.Log( GetShortestSeq("rgbvrgbvrgbvrgbvr".toCHAR()).ToNSJson().colorTag("cyan"));
			// Debug.Log( GetShortestSeq("vbv".toCHAR()).ToNSJson().colorTag("cyan"));

			// DOC = new Dictionary<int, List<List<char>>>();

			DOC = new Dictionary<int, List<List<char>>>();
			for(int i0 = 0; i0 < this.BARCODE.Count; i0 += 1)
			{
				string barcode = this.BARCODE[i0];
				if (barcode.all(_char => (_char == '?')))
				{
					DOC[i0] = new List<List<char>>() { new List<char>() { 'r' } };
				}
				else
				{
					recursive(lineId: i0, barcode.toCHAR());
					yield return new WaitForSeconds(0.01f);
				}
				Debug.Log($"{barcode} minSeqfound: {DOC[i0].Count}".colorTag("cyan"));
			}
			Debug.Log(DOC.ToNSJson());

			int sum = 0;
			DOC.forEach(kvp =>
			{
				var SEQ = kvp.Value.sort((a, b) => (a.Count - b.Count));
				sum += SEQ.getAt(0).Count;
			});
			Debug.Log($"part-a: {sum}");
		}

		Dictionary<int, List<List<char>>> DOC;
		void recursive(int lineId, List<char> seqSoFar)
		{
			// terminal case
			int questionIndex = seqSoFar.findIndex(_char => (_char == '?'));
			// Debug.Log(questionIndex);
			if (questionIndex == -1)
			{
				if (DOC.ContainsKey(lineId) == false)
					DOC.Add(lineId, new List<List<char>>());

				var shortestSeq = GetShortestSeq(seqSoFar);
				if (shortestSeq != null)
					DOC[lineId].Add(shortestSeq);
				return;
			}

			// red(r), orange(o), yellow(y), green(g), blue(b), and violet(v).

			foreach (char c in "roygbv")
			{
				List<char> newSeqSoFar = new List<char>();
				foreach (char c1 in seqSoFar) newSeqSoFar.Add(c1);

				newSeqSoFar[questionIndex] = c;
				recursive(lineId, newSeqSoFar);
			}
		}

		List<char> GetShortestSeq(List<char> barcode)
		{
			List<char> minSeq = new List<char>();
			foreach (char c in barcode)
			{
				bool hasFoundMinSeq = true;
				// Debug.Log(minSeq.ToNSJson().colorTag("magenta"));
				// try to fit with the min sequence
				if (minSeq.Count > 0)
				{
					for (int i1 = 0; i1 <= (barcode.Count - 1); i1 += minSeq.Count)
					{
						for (int i2 = 0; i2 <= (minSeq.Count - 1); i2 += 1)
						{
							//if (ITER.iter_inc(1e2))
							//	return null;
							if ((i1 + i2) > barcode.Count - 1)
								break;
							if (barcode[i1 + i2] != minSeq[i2])
							{
								hasFoundMinSeq = false;
								break;
							}
						}
						if (hasFoundMinSeq == false)
							break;
					}
				}

				if (hasFoundMinSeq && minSeq.Count > 0)
					return minSeq;
				minSeq.Add(c);
			}
			// Debug.Log(minSeq.ToNSJson().colorTag("cyan"));
			return null;
		}
		//
		List<string> BARCODE;
		void Gather()
		{
			Debug.Log(C.method(this, "lime"));

			// Gather >>
			string IN = LOG.LoadGameData("IN_04");
			this.BARCODE = IN.split(@"\n").ToList();
			// Debug.Log(IN.split(@"\n").ToNSJson());
			// << Gather
		}
	}
}
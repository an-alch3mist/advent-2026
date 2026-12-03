using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using TMPro;
using SPACE_UTIL;

namespace SPACE_ADVENT
{
	public class Advent_Day_X : MonoBehaviour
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
			Logic();
			yield return null;
		}

		void Logic()
		{

		}
		//
		void Gather()
		{
			Debug.Log(C.method(this, "lime"));

			// Gather >>
			string IN = LOG.LoadGameData("IN_X");
			Debug.Log(IN.split(@"\n").ToNSJson());
			// << Gather
		}
	}
}
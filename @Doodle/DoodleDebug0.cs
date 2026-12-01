using System;
using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using TMPro;

using SPACE_UTIL;

namespace SPACE_DOODLE
{
	public class DoodleDebug0 : MonoBehaviour
	{

		private void Update()
		{
			if(Input.GetMouseButtonDown(0))
			{
				this.StopAllCoroutines();
				this.StartCoroutine(STIMULATE());
			}
		}

		IEnumerator STIMULATE()
		{
			yield return null;

			while(true)
			{

				yield return null;
			}

			yield return null;
		}
	}
}
using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using TMPro;
using SPACE_UTIL;
namespace SPACE_ADVENT
{
	public class Advent_Day_01 : MonoBehaviour
	{
		private void Update()
		{
			if (INPUT.M.InstantDown(0))
			{
				this.StopAllCoroutines();
				// this.StartCoroutine(STIMULATE_Check());
				this.StartCoroutine(STIMULATE());
			}
		}

		#region Check

		IEnumerator STIMULATE_Check()
		{
			yield return null;

			Debug.Log("somthng".colorTag("lime"));
			LOG.AddLog("somthng");

			string customStr = LOG.LoadGameData("CustomData", false); // get data inside `./LOG/GameData/CustomData.json`
																	  // string customStr = LOG.LoadGameData(GameDataType.CustomData, false);
			Debug.Log($"customStr: {customStr}".colorTag("cyan"));
			while (true)
			{
				// do somthng
				yield return null;
			}


			yield return null;
		}

		public enum GameDataType
		{
			CustomData,
		}
		#endregion

		IEnumerator STIMULATE()
		{
			yield return null;
			// Debug.Log("somthng".colorTag("lime"));
			Gather();
			Logic();
			yield return null;
		}

		void Logic()
		{
			var UNQ = NUM.UNQ((num) =>
			{
				return num;
			});

			Debug.Log($"UNQ: {UNQ.ToNSJson()}");
			LOG.AddLog(UNQ.ToNSJson(), "json");
			var newUNQ = UNQ.sort((a_kvp, b_kvp) =>
			{
				return -(a_kvp.Value.Count - b_kvp.Value.Count); // decscending order.
			});
			Debug.Log($"UNQ after sort: {newUNQ.ToNSJson()}");
			LOG.AddLog(newUNQ.ToNSJson(), "json");

			var LIST = newUNQ.map(kvp => kvp.Key);
			int measurementA = LIST.getAt(0) * LIST.getAt(1) * LIST.getAt(2);
			int mesaurementB = LIST.getAtLast(0) * LIST.getAtLast(1) * LIST.getAtLast(2);
			Debug.Log($"partA: {measurementA}".colorTag("lime"));
		}

		List<int> NUM;
		void Gather()
		{
			Debug.Log(C.method(this, "lime"));

			// Gather >>
			string IN = LOG.LoadGameData("IN");
			Debug.Log(IN.split(@"\n").ToNSJson());
			NUM = IN.split(@"\n").map(line => line.parseInt()).ToList();
			// << Gather
		}
	}
}
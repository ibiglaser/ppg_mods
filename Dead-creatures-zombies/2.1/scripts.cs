using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using Unity;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
namespace Mod
{
	public class Toggler : MonoBehaviour
	{
		private void Update()
		{
			if (InputSystem.Down("toggleZombScript"))
			{
				Mod.toggled = !Mod.toggled;
				string status = Mod.toggled ? " <color=#00E70E>on" : " <color=#E5000B>off";
				ModAPI.Notify("[Dead = Zombie] Zombifying dead creatures" + status);
				if (!Mod.toggled)
				{
					foreach (var shitClass in GameObject.FindObjectsOfType<ZombDeadChecker>())
					{
						if (shitClass.Zmob != false)
						{
						shitClass.Zmob = false;
						}
					}
				}
				else
				{
					foreach (var shitClass in GameObject.FindObjectsOfType<ZombDeadChecker>())
					{
						if (shitClass.Zmob != true)
						{
						shitClass.Zmob = true;
						}
					}
				}
			}
		}
	}
	public class Mod
	{
		public static void OnLoad()
		{
			ModAPI.RegisterInput("[Dead = Zombie] Toggle rebirth into a zombie after death", "toggleZombScript", KeyCode.O);
		}
		public static bool toggled = true;
		public static void Main()
		{
			ModAPI.Register<Toggler>();
			ModAPI.OnItemSpawned += ModAPI_OnItemSpawned;
		}

		private static void ModAPI_OnItemSpawned(object sender, UserSpawnEventArgs Void)
		{
			if (toggled)
			{
				try
				{
					if (Void.Instance.GetComponent<PersonBehaviour>() != null && Void.Instance.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<ZombDeadChecker>() == null)
					{
						Void.Instance.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<ZombDeadChecker>().Zmob = true;
					}
				}
				catch { }
			}
			else
			{
				try
				{
					if (Void.Instance.GetComponent<PersonBehaviour>() != null)
					{
						Void.Instance.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<ZombDeadChecker>().Zmob = false;
					}
				}
				catch { }
			}
		}
	}
	public class ZombDeadChecker : MonoBehaviour
	{
		private LimbBehaviour VoidheadLimb;
		public bool Zmob = true;
		private void Start()
		{
			VoidheadLimb = gameObject.GetComponent<LimbBehaviour>();
		}
		private void Update()
		{
			if (!VoidheadLimb.gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().IsAlive() && VoidheadLimb.IsZombie == false && VoidheadLimb.SpeciesIdentity != "Android" && Zmob == true)
			{
				if (StartCoroutine(Zomb(VoidheadLimb)) == null)
				{
				StartCoroutine(Zomb(VoidheadLimb));
				}
			}
			else
			{
				StopAllCoroutines();
			}
		}
		private IEnumerator Zomb(LimbBehaviour voidlimb)
		{
			yield return new WaitForSeconds(UnityEngine.Random.Range(25f, 47f));
			voidlimb.CirculationBehaviour.AddLiquid(Liquid.GetLiquid("REANIMATION AGENT"), 0.1f);
			foreach (var Void in this.transform.root.GetComponentsInChildren<LimbBehaviour>())
			{
				Void.gameObject.GetComponent<CirculationBehaviour>().AddLiquid(Liquid.GetLiquid("REANIMATION AGENT"), 0.1f);
				Void.gameObject.GetComponent<CirculationBehaviour>().AddLiquid(voidlimb.GetOriginalBloodType(), 1f);
			}
			yield return new WaitForSeconds(9000);
		}
	}
}

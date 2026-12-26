using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SkinFixer
{
	public class Mod
	{
		public static void Main()
		{
			ModAPI.OnItemSpawned += (object sender, UserSpawnEventArgs args) =>
			{
				if (args.Instance.TryGetComponent(out PersonBehaviour person))
				{
					args.Instance.GetOrAddComponent<SkinFixer>().Person = person;
				}
			};
		}
	}
	[SkipSerialisation]
	public class SkinFixer : MonoBehaviour
	{
		public static WaitForSeconds WaitForFiveSeconds = new WaitForSeconds(5);
		public PersonBehaviour Person;
		public void Start()
		{
			StartCoroutine(Fixer());
		}
		public IEnumerator Fixer()
		{
			while (Person != null)
			{
				foreach (LimbBehaviour limb in Person.Limbs)
				{
					SkinMaterialHandler handler = limb.SkinMaterialHandler;
					if (handler == null)
					{
						continue;
					}
					List<Vector4> normalPoints = new List<Vector4>();
					List<float> normalTime = new List<float>();
					Vector4[] damagePoints = handler.damagePoints;
					float[] timeSteps = handler.damagePointTimeStamps;

					for (int i = 0; i < 128; i++)
					{
						if (damagePoints[i].z > 0.35f * ((damagePoints[i].x == 0 || damagePoints[i].y == 0) ? 3 : 1))
						{
							normalPoints.Add(damagePoints[i]);
							normalTime.Add(timeSteps[i]);
						}
					}
					if (normalPoints.Count != handler.currentDamagePointCount)
					{
						handler.currentDamagePointCount = normalPoints.Count;
						float time = Time.time;
						for (int i = 0; i < 128; i++)
						{
							handler.damagePoints[i] = DamagePoint.None;
							handler.damagePointTimeStamps[i] = time;
						}
						for (int i = 0; i < normalPoints.Count; i++)
						{
							handler.damagePoints[i] = normalPoints[i];
							handler.damagePointTimeStamps[i] = normalTime[i];
						}
						handler.Sync();
					}
				}
				yield return WaitForFiveSeconds;
			}
		}
	}
}

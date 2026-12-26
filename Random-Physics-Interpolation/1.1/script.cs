using UnityEngine;

namespace script
{
	public class script
	{
		public static void Setup(PhysicalBehaviour Phys, RigidbodyInterpolation2D interpolation)
		{
			KeepInterpolation keepInterpolation = Phys.gameObject.AddComponent<KeepInterpolation>();
			keepInterpolation.rigidbody = Phys.rigidbody;
			keepInterpolation.rigidbodyInterpolationType = interpolation;
		}
		public static void Main()
		{
			ModAPI.OnItemSpawned += (object sender, UserSpawnEventArgs Item) =>
			{
				foreach (PhysicalBehaviour Phys in Item.Instance.GetComponentsInChildren<PhysicalBehaviour>())
				{
					float val = Random.value;
					if (val < 0.3333f)
					{
						Setup(Phys, RigidbodyInterpolation2D.None);
					}
					else if (val < 0.6666f)
					{
						Setup(Phys, RigidbodyInterpolation2D.Extrapolate);
					}
				}
			};
		}
	}
	[DisallowMultipleComponent]
	[SkipSerialisation]
	internal class KeepInterpolation : MonoBehaviour
	{
		public Rigidbody2D rigidbody;
		public RigidbodyInterpolation2D rigidbodyInterpolationType;
		public void FixedUpdate()
		{
			rigidbody.interpolation = rigidbodyInterpolationType;
		}
	}
}

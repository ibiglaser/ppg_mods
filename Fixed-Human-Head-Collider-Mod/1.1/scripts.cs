using UnityEngine;

namespace Fixer
{
	public class Fixer
	{
		public static void OnLoad()
		{
			Transform head = ModAPI.FindSpawnable("Human").Prefab.transform.Find("Head");
			Object.Destroy(head.GetComponent<BoxCollider2D>());
			head.gameObject.AddComponent<BoxCollider2D>();
		}
	}
}

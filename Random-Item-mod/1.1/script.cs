using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Mod
{
    public class Mod
    {
        public static void Main()
        {
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Random Item",
                    DescriptionOverride = "Random",
                    CategoryOverride = ModAPI.FindCategory("Misc."),
                    ThumbnailOverride = ModAPI.LoadSprite("1.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.AddComponent<MelonB>();
                    }
                });
        }
        public class MelonB : MonoBehaviour
        {
            public string ItemName;

            private void Start()
            {
                SpawnableAsset AssetItem;
                GameObject SpawnedItem;

                UnityEngine.Object[] assets = Resources.FindObjectsOfTypeAll(typeof(SpawnableAsset));
                UnityEngine.Object asset = assets[Random.Range(0, assets.Length)];
                ItemName = asset.name;
                AssetItem = ModAPI.FindSpawnable(ItemName);
                SpawnedItem = UnityEngine.Object.Instantiate(AssetItem.Prefab, this.transform.position, Quaternion.identity);
                SpawnedItem.name = AssetItem.name;
				if (transform.root.transform.localScale.x < 0)
				{
					SpawnedItem.transform.localScale = new Vector3(-SpawnedItem.transform.localScale.x, SpawnedItem.transform.localScale.y, SpawnedItem.transform.localScale.z);
				}
                CatalogBehaviour.PerformMod(AssetItem, SpawnedItem);
                Destroy(this.gameObject);
            }
        }
    }
}

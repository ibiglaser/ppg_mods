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

    public class Mod
    {
        public static List<Liquid> liquids = new List<Liquid>();
        public static void Main()
        {
            CategoryBuilder.Create("All liquids Generator", "", ModAPI.LoadSprite("Sprites/Category.png"));
            foreach (var newLiquid in Liquid.GetLiquid("ACID").GetAll())
            {
                var sprite = ModAPI.LoadSprite("Sprites/syringe.png");
                ModAPI.Register(
                    new Modification()
                    {
                        OriginalItem = ModAPI.FindSpawnable("Acid Syringe"),
                        NameOverride = newLiquid.GetDisplayName(),
                        DescriptionOverride = "",
                        CategoryOverride = ModAPI.FindCategory("All liquids Generator"),
                        ThumbnailOverride = sprite,
                        AfterSpawn = (Instance) =>
                        {
                            UnityEngine.Object.Destroy(Instance.GetComponent<SyringeBehaviour>());
                            Instance.AddComponent<CustomSyringe>().liquid = newLiquid;

                        }
                    }
                );
                liquids.Add(newLiquid);
            }
            var manager = new GameObject("changerIconManager");
            var comp = manager.AddComponent<ChangerIcon>();
        }
        public class CustomSyringe : SyringeBehaviour
        {
            public Liquid liquid;
            public override string GetLiquidID() => Liquid.GetIdentity(liquid);

        }
        public class ChangerIcon : MonoBehaviour
        {
            public List<Transform> transforms = new List<Transform>();
            private void Start()
            {
                var category = ModAPI.FindCategory("All liquids Generator");
                for (var i = 0; i < GameObject.Find("Canvas/Catalog/ItemPanel/Viewport/Content").transform.childCount; i++)
                {
                    transforms.Add(GameObject.Find("Canvas/Catalog/ItemPanel/Viewport/Content").transform.GetChild(i));
                }
                transforms.Remove(GameObject.Find("Canvas/Catalog/ItemPanel/Viewport/Content").transform.GetChild(0));
                foreach (Transform transform in transforms)
                {
                    if (transform.gameObject.GetComponent<ItemButtonBehaviour>().Item.Category == category)
                    {
                        foreach (var liquid in liquids)
                        {
                            if (transform.gameObject.GetComponent<ItemButtonBehaviour>().Item.name == liquid.GetDisplayName())
                            {
                                transform.gameObject.GetComponent<Image>().color = liquid.Color;
                            }
                        }
                    }
                }
            }
        }
    }
    public class CategoryBuilder
    {
        public static void Create(string name, string description, Sprite icon)
        {
            CatalogBehaviour manager = UnityEngine.Object.FindObjectOfType<CatalogBehaviour>();
            if (manager.Catalog.Categories.FirstOrDefault((Category c) => c.name == name) == null)
            {
                Category category = ScriptableObject.CreateInstance<Category>();
                category.name = name;
                category.Description = description;
                category.Icon = icon;
                Category[] NewCategories = new Category[manager.Catalog.Categories.Length + 1];
                Category[] categories = manager.Catalog.Categories;
                for (int i = 0; i < categories.Length; i++)
                {
                    NewCategories[i] = categories[i];
                }
                NewCategories[NewCategories.Length - 1] = category;
                manager.Catalog.Categories = NewCategories;
            }
        }
    }
}

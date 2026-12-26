using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using System.Reflection;
using System.Collections;
using TMPro;
using System.Threading.Tasks;
using UnityEngine.UI;
using Utility01;
using Ad01;
using System.Linq;
using UnityEngine.Rendering;

namespace UnderwaterThings
{
    public class Mod
    {
        public static List<GameObject> toDelete = new List<GameObject>();
        public static void RegisterCategory(string name, string description, Sprite icon)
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
        public static void OnLoad()
        {
            Utility.ModMetaCache(ModAPI.Metadata.MetaLocation);
            Ad.ShowAd(new Ad.Settings("FishMod", "https://youtu.be/-8t1DgGJr2Q", true, Utility.GetTranslatedString("Hello fishes, this mod is made with the support of the team of artists from INT TEAM, together with them we release to you this mod. \nAlso please watch the trailer, so you can support our work", "Этот мод сделан при поддержке команды художников из INT TEAM, совместно с ними мы выпускаем вам этот мод. \nТакже просим вас посмотреть трейлер, так вы сможете поддержать наш труд"), Utility.GetTranslatedString("Here you can go to our other sources, as well as join the INT TEAM discord server", "Здесь вы можете перейти на другие наши источники, а также присоединится к дискорд серверу INT TEAM")));
        }
        private static void ModAPI_OnItemRemoved(object sender, UserSpawnEventArgs e)
        {
            if (e.Instance.TryGetComponent<PersonBehaviour>(out PersonBehaviour personBehaviour))
            {
                foreach (var attachment in AttachemntsUtils.attachmentAttributes.Where(attachment => attachment.personBehaviour == personBehaviour))
                {
                    attachment.Detach();
                }
            }
        }
        public static void Main()
        {
            DescriptionRegistrator.descriptions.Clear();
            ModAPI.OnItemRemoved += ModAPI_OnItemRemoved;
            var categorySprite = ModAPI.LoadSprite("Sprites/Category.png");
            categorySprite.texture.filterMode = FilterMode.Trilinear;
            RegisterCategory("Underwater Things", "Some text", categorySprite);
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Metal Cube"),
                    NameOverride = "Big Aquarium",
                    DescriptionOverride = "",
                    NameToOrderByOverride = "aquarium",
                    CategoryOverride = ModAPI.FindCategory("Underwater Things"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbnails/Big Aquarium.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var glass = Utility.CreateChildObject("glass", Instance.transform);
                        Utility.SetPositionWithOffSet(glass.transform, Instance.transform);
                        glass.SetSprite(Utility.LoadSprite("Sprites/Aquarium/AquariumBig_Glass.png"), false, "Top");
                        glass.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 0.28f);
                        var water = Utility.CreateChildObject(Aquarium.GetSeaPrefab(), Instance.transform);
                        water.transform.Find("Ambience").gameObject.SetActive(false);
                        Utility.SetPositionWithOffSet(water.transform, Instance.transform, 0.0008f, 0.114f);
                        water.transform.localScale = new Vector3(3.887f, 1.571f, 1);
                        var waterCollider = water.GetComponent<Collider2D>();
                        var waterBehaviour = water.GetComponent<WaterBehaviour>();
                        waterBehaviour.SpriteRenderer.flipY = true;
                        waterBehaviour.SpriteRenderer.sortingLayerName = "Default";
                        waterBehaviour.IgnoreObject(Instance);
                        var aquarium = Instance.GetOrAddComponent<Aquarium>();
                        aquarium.waterObject = water;
                        aquarium.sprites = new Sprite[] { Utility.LoadSprite("Sprites/Aquarium/AquariumBig_BaseClosed.png"), Utility.LoadSprite("Sprites/Aquarium/AquariumBig_Base.png") };
                        aquarium.onActivate = () =>
                        {
                            PolygonCollider2D collider1 = Instance.AddComponent<PolygonCollider2D>();
                            Physics2D.IgnoreCollision(collider1, waterCollider);
                            collider1.pathCount = 1;
                            collider1.SetPath(0, new Vector2[]
                            {
                                new Vector2(1.51432157f,-0.871528387f),
                                new Vector2(1.52326214f,-0.957179785f),
                                new Vector2(1.71596026f,-0.957844257f),
                                new Vector2(1.71397173f,-0.9856534f),
                                new Vector2(1.94649792f,-0.985628605f),
                                new Vector2(1.94867337f,-0.95367074f),
                                new Vector2(2.11304092f,-0.955898166f),
                                new Vector2(2.14330029f,-0.675369263f),
                                new Vector2(2.05643249f,-0.672249079f),
                                new Vector2(2.05932689f,0.755500793f),
                                new Vector2(1.9418869f,0.758079529f),
                                new Vector2(1.94299138f,0.901382208f),
                                new Vector2(1.91361284f,0.90187335f),
                                new Vector2(1.91361284f,0.90187335f),
                                new Vector2(1.93997872f,-0.669021964f),
                                new Vector2(-1.9138701f,-0.670514703f),
                                new Vector2(-1.91747713f,0.901266575f),
                                new Vector2(-1.94158018f,0.900414586f),
                                new Vector2(-1.94228172f,0.755416393f),
                                new Vector2(-2.05865479f,0.756567478f),
                                new Vector2(-2.05916762f,-0.671088219f),
                                new Vector2(-2.14482784f,-0.673399448f),
                                new Vector2(-2.11411452f,-0.955945373f),
                                new Vector2(-1.94273365f,-0.958530188f),
                                new Vector2(-1.94478405f,-0.985135794f),
                                new Vector2(-1.71067309f,-0.984451771f),
                                new Vector2(-1.71465433f,-0.960786819f),
                                new Vector2(-1.51085162f,-0.957446694f),
                                new Vector2(-1.51975334f,-0.86366272f),
                                new Vector2(-0.911885142f,-0.862137079f),
                                new Vector2(-0.912172556f,-0.815656185f),
                                new Vector2(0.915356755f,-0.805690765f),
                                new Vector2(0.912498176f,-0.874130368f)
                            });
                            BoxCollider2D BodyTrigger = Instance.gameObject.AddComponent<BoxCollider2D>();
                            BodyTrigger.offset = new Vector2(0.0007331371f, 0.9129547f);
                            BodyTrigger.size = new Vector2(3.944389f, 0.03039968f);
                        };
                        aquarium.onDeactivate = () =>
                        {
                            PolygonCollider2D collider1 = Instance.AddComponent<PolygonCollider2D>();
                            collider1.pathCount = 1;
                            collider1.SetPath(0, new Vector2[]
                            {
                                new Vector2(1.51432157f,-0.871528387f),
                                new Vector2(1.52326214f,-0.957179785f),
                                new Vector2(1.71596026f,-0.957844257f),
                                new Vector2(1.71397173f,-0.9856534f),
                                new Vector2(1.94649792f,-0.985628605f),
                                new Vector2(1.94867337f,-0.95367074f),
                                new Vector2(2.11304092f,-0.955898166f),
                                new Vector2(2.14330029f,-0.675369263f),
                                new Vector2(2.05643249f,-0.672249079f),
                                new Vector2(2.05932689f,0.755500793f),
                                new Vector2(1.9418869f,0.758079529f),
                                new Vector2(1.94299138f,0.901382208f),
                                new Vector2(1.91361284f,0.90187335f),
                                new Vector2(1.91361284f,0.90187335f),
                                new Vector2(1.93997872f,-0.669021964f),
                                new Vector2(-1.9138701f,-0.670514703f),
                                new Vector2(-1.91747713f,0.901266575f),
                                new Vector2(-1.94158018f,0.900414586f),
                                new Vector2(-1.94228172f,0.755416393f),
                                new Vector2(-2.05865479f,0.756567478f),
                                new Vector2(-2.05916762f,-0.671088219f),
                                new Vector2(-2.14482784f,-0.673399448f),
                                new Vector2(-2.11411452f,-0.955945373f),
                                new Vector2(-1.94273365f,-0.958530188f),
                                new Vector2(-1.94478405f,-0.985135794f),
                                new Vector2(-1.71067309f,-0.984451771f),
                                new Vector2(-1.71465433f,-0.960786819f),
                                new Vector2(-1.51085162f,-0.957446694f),
                                new Vector2(-1.51975334f,-0.86366272f),
                                new Vector2(-0.911885142f,-0.862137079f),
                                new Vector2(-0.912172556f,-0.815656185f),
                                new Vector2(0.915356755f,-0.805690765f),
                                new Vector2(0.912498176f,-0.874130368f)
                            });
                        };
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Metal Cube"),
                    NameOverride = "Rectangular Aquarium",
                    DescriptionOverride = "",
                    NameToOrderByOverride = "aquarium",
                    CategoryOverride = ModAPI.FindCategory("Underwater Things"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbnails/Rectangular Aquarium.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var glass = Utility.CreateChildObject("glass", Instance.transform);
                        Utility.SetPositionWithOffSet(glass.transform, Instance.transform);
                        glass.SetSprite(Utility.LoadSprite("Sprites/Aquarium/AquariumBox_Glass.png"), false, "Top");
                        glass.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 0.28f);
                        var water = Utility.CreateChildObject(Aquarium.GetSeaPrefab(), Instance.transform);
                        water.transform.Find("Ambience").gameObject.SetActive(false);
                        Utility.SetPositionWithOffSet(water.transform, Instance.transform, 0, 0.028f);
                        water.transform.localScale = new Vector3(1.228f, 0.52f, 1);
                        var waterCollider = water.GetComponent<Collider2D>();
                        var waterBehaviour = water.GetComponent<WaterBehaviour>();
                        waterBehaviour.SpriteRenderer.sortingLayerName = "Default";
                        waterBehaviour.SpriteRenderer.flipY = true;
                        waterBehaviour.IgnoreObject(Instance);
                        var aquarium = Instance.GetOrAddComponent<Aquarium>();
                        aquarium.waterObject = water;
                        aquarium.sprites = new Sprite[] { Utility.LoadSprite("Sprites/Aquarium/AquariumBox_BaseClosed.png"), Utility.LoadSprite("Sprites/Aquarium/AquariumBox_Base.png") };
                        aquarium.onActivate = () =>
                        {
                            PolygonCollider2D collider1 = Instance.AddComponent<PolygonCollider2D>();
                            collider1.pathCount = 1;
                            collider1.SetPath(0, new Vector2[]
                            {
                            new Vector2(0.586156845f,0.285142034f),
                            new Vector2(0.584253311f,-0.226944804f),
                            new Vector2(-0.587554455f,-0.227936864f),
                            new Vector2(-0.585230589f,0.28576088f),
                            new Vector2(-0.614171445f,0.28590402f),
                            new Vector2(-0.615213215f,-0.228764251f),
                            new Vector2(-0.615213215f,-0.342760742f),
                            new Vector2(-0.559095621f,-0.344202816f),
                            new Vector2(-0.557084322f,-0.374473482f),
                            new Vector2(-0.471042156f,-0.372199625f),
                            new Vector2(-0.473096132f,-0.343519032f),
                            new Vector2(0.46988225f,-0.343963623f),
                            new Vector2(0.470388889f,-0.367723972f),
                            new Vector2(0.556928635f,-0.36962682f),
                            new Vector2(0.556853354f,-0.344808459f),
                            new Vector2(0.612771988f,-0.344169855f),
                            new Vector2(0.613858283f,0.285229653f)
                            });
                            BoxCollider2D BodyTrigger = Instance.gameObject.AddComponent<BoxCollider2D>();
                            BodyTrigger.offset = new Vector2(0f, 0.2997692f);
                            BodyTrigger.size = new Vector2(1.285714f, 0.030725f);
                        };
                        aquarium.onDeactivate = () =>
                        {

                            PolygonCollider2D collider1 = Instance.AddComponent<PolygonCollider2D>();
                            collider1.pathCount = 1;
                            collider1.SetPath(0, new Vector2[]
                            {
                            new Vector2(0.586156845f,0.285142034f),
                            new Vector2(0.584253311f,-0.226944804f),
                            new Vector2(-0.587554455f,-0.227936864f),
                            new Vector2(-0.585230589f,0.28576088f),
                            new Vector2(-0.614171445f,0.28590402f),
                            new Vector2(-0.615213215f,-0.228764251f),
                            new Vector2(-0.615213215f,-0.342760742f),
                            new Vector2(-0.559095621f,-0.344202816f),
                            new Vector2(-0.557084322f,-0.374473482f),
                            new Vector2(-0.471042156f,-0.372199625f),
                            new Vector2(-0.473096132f,-0.343519032f),
                            new Vector2(0.46988225f,-0.343963623f),
                            new Vector2(0.470388889f,-0.367723972f),
                            new Vector2(0.556928635f,-0.36962682f),
                            new Vector2(0.556853354f,-0.344808459f),
                            new Vector2(0.612771988f,-0.344169855f),
                            new Vector2(0.613858283f,0.285229653f)
                            });
                        };
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
                    NameOverride = "Underwater dynamite",
                    NameToOrderByOverride = "Underwater dynamite",
                    DescriptionOverride = "Can explode only in Water",
                    CategoryOverride = ModAPI.FindCategory("Underwater Things"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbnails/Dynamite stick.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.SetSprite(Utility.LoadSprite("Sprites/Dynamite_stick.png"));
                        Instance.AddComponent<UseEventTrigger>().Action += () =>
                        {
                            var physicalBehaviour = Instance.GetComponent<PhysicalBehaviour>();
                            if (physicalBehaviour.IsUnderWater)
                            {
                                ExplosionCreator.CreateExplosionWithWater(physicalBehaviour.IsUnderWater, new ExplosionCreator.ExplosionParameters(0, Instance.transform.position, 10, 20, true), true);
                                foreach (var fish in FishBehaviour.GetFishInRadius(Instance.transform, 10))
                                {
                                    fish.Stun(UnityEngine.Random.Range(7, 13));
                                }
                                foreach (var fish in FishBehaviour.GetFishInRadius(Instance.transform, 1))
                                {
                                    fish.Crush();
                                }
                                Instance.Destroy();
                            }
                        };
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Metal Cube"),
                    NameOverride = "Sphere Aquarium",
                    NameToOrderByOverride = "aquarium",
                    DescriptionOverride = "",
                    CategoryOverride = ModAPI.FindCategory("Underwater Things"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbnails/Sphere Aquarium.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var glass = Utility.CreateChildObject("glass", Instance.transform);
                        Utility.SetPositionWithOffSet(glass.transform, Instance.transform);
                        glass.SetSprite(Utility.LoadSprite("Sprites/Aquarium/AquariumSphere_Glass.png"), false, "Top");
                        glass.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 0.28f);
                        var water = Utility.CreateChildObject(Aquarium.GetSeaPrefab(), Instance.transform);
                        water.transform.Find("Ambience").gameObject.SetActive(false);
                        Utility.SetPositionWithOffSet(water.transform, Instance.transform);
                        water.transform.localScale = new Vector3(1, 1, 1);
                        foreach (var collider2D in water.GetComponents<Collider2D>())
                        {
                            collider2D.Destroy();
                        }
                        var newWaterCollider = water.AddComponent<PolygonCollider2D>();
                        newWaterCollider.isTrigger = true;
                        newWaterCollider.pathCount = 1;
                        newWaterCollider.SetPath(0, new Vector2[]
                        {
                            new Vector2(-0.2211331f, 0.2706426f),
                           new Vector2(-0.3412917f, 0.09764224f),
                           new Vector2(-0.3412915f, -0.1285592f),
                           new Vector2(-0.2510893f, -0.2669504f),
                           new Vector2(-0.1870654f, -0.2993925f),
                           new Vector2(0.1894016f, -0.2997157f),
                           new Vector2(0.2570395f, -0.2676451f),
                           new Vector2(0.3459883f, -0.1301248f),
                           new Vector2(0.3412915f, 0.09451097f),
                           new Vector2(0.2285714f, 0.273774f)
                        });
                        var waterBehaviour = water.GetComponent<WaterBehaviour>();
                        waterBehaviour.Trigger = newWaterCollider;
                        waterBehaviour.SpriteRenderer.flipY = true;
                        waterBehaviour.SpriteRenderer.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
                        waterBehaviour.SpriteRenderer.sortingLayerName = "Default";
                        waterBehaviour.IgnoreObject(Instance);
                        var aquarium = Instance.GetOrAddComponent<Aquarium>();
                        aquarium.waterObject = water;
                        var mask = Utility.CreateChildObject("mask", Instance.transform);
                        Utility.SetPositionWithOffSet(mask.transform, Instance.transform);
                        var waterMask = mask.AddComponent<SpriteMask>();
                        waterMask.frontSortingOrder = 1;
                        waterMask.isCustomRangeActive = true;
                        waterMask.isCustomRangeActive = false;
                        waterMask.frontSortingOrder = -1;
                        waterMask.isCustomRangeActive = true;
                        waterMask.frontSortingOrder = 1;
                        waterMask.sprite = Utility.LoadSprite("Sprites/Aquarium/aqmask.png");
                        aquarium.sprites = new Sprite[] { Utility.LoadSprite("Sprites/Aquarium/AquariumSphere_BaseClosed.png"), Utility.LoadSprite("Sprites/Aquarium/AquariumSphere_Base.png") };
                        aquarium.onActivate = () =>
                        {
                            PolygonCollider2D collider1 = Instance.AddComponent<PolygonCollider2D>();
                            collider1.pathCount = 1;
                            collider1.SetPath(0, new Vector2[]
                            {
                            new Vector2(0.327438831f,-0.122315168f),
                            new Vector2(0.329048634f,0.108811572f),
                            new Vector2(0.209491253f,0.271408796f),
                            new Vector2(0.197898388f,0.247133747f),
                            new Vector2(0.30801487f,0.0960603058f),
                            new Vector2(0.306814671f,-0.122762188f),
                            new Vector2(0.184178829f,-0.298978627f),
                            new Vector2(-0.176177025f,-0.299287558f),
                            new Vector2(-0.306916714f,-0.11225161f),
                            new Vector2(-0.311546326f,0.0922170281f),
                            new Vector2(-0.193921566f,0.25451085f),
                            new Vector2(-0.212445259f,0.268466026f),
                            new Vector2(-0.331709385f,0.100211069f),
                            new Vector2(-0.329597473f,-0.115755156f),
                            new Vector2(-0.197337821f,-0.299474418f),
                            new Vector2(-0.227679878f,-0.302608311f),
                            new Vector2(-0.229636341f,-0.414285749f),
                            new Vector2(0.228332192f,-0.414285719f),
                            new Vector2(0.227679878f,-0.302076072f),
                            new Vector2(0.200531974f,-0.299707413f)
                            });
                            BoxCollider2D BodyTrigger = Instance.gameObject.AddComponent<BoxCollider2D>();
                            BodyTrigger.offset = new Vector2(0f, 0.2872486f);
                            BodyTrigger.size = new Vector2(0.5154934f, 0.02820373f);
                        };
                        aquarium.onDeactivate = () =>
                        {
                            PolygonCollider2D collider1 = Instance.AddComponent<PolygonCollider2D>();
                            collider1.pathCount = 1;
                            collider1.SetPath(0, new Vector2[]
                            {
                            new Vector2(0.327438831f,-0.122315168f),
                            new Vector2(0.329048634f,0.108811572f),
                            new Vector2(0.209491253f,0.271408796f),
                            new Vector2(0.197898388f,0.247133747f),
                            new Vector2(0.30801487f,0.0960603058f),
                            new Vector2(0.306814671f,-0.122762188f),
                            new Vector2(0.184178829f,-0.298978627f),
                            new Vector2(-0.176177025f,-0.299287558f),
                            new Vector2(-0.306916714f,-0.11225161f),
                            new Vector2(-0.311546326f,0.0922170281f),
                            new Vector2(-0.193921566f,0.25451085f),
                            new Vector2(-0.212445259f,0.268466026f),
                            new Vector2(-0.331709385f,0.100211069f),
                            new Vector2(-0.329597473f,-0.115755156f),
                            new Vector2(-0.197337821f,-0.299474418f),
                            new Vector2(-0.227679878f,-0.302608311f),
                            new Vector2(-0.229636341f,-0.414285749f),
                            new Vector2(0.228332192f,-0.414285719f),
                            new Vector2(0.227679878f,-0.302076072f),
                            new Vector2(0.200531974f,-0.299707413f)
                            });
                        };
                    }
                }
            );
            FishManager.RegisterFish(new FishManager.FishSettings()
            {
                nameFish = "Bamboo Fish",
                spritePath = "Sprites/Fishes/Bamboo Fish.png",
                thumbPath = "Thumbnails/Bamboo.png",
                maxHealth = 7,
                speed = 7,
                attackDamage = 2,
                deathSeconds = 5,
                thinkingCooldownSeconds = 1,
                radiusVision = 8,
                type = FishBehaviour.Type.Vegetable,
                genus = "",
                targetY = -14,
                NameToOrderByOverride = "Fishes_Peaceful"
            });
            FishManager.RegisterFish(new FishManager.FishSettings()
            {
                nameFish = "Bubble Fish",
                spritePath = "Sprites/Fishes/Bubble Fish.png",
                thumbPath = "Thumbnails/Bubble.png",
                maxHealth = 6,
                speed = 6,
                attackDamage = 3,
                deathSeconds = 5,
                thinkingCooldownSeconds = 2,
                radiusVision = 6,
                type = FishBehaviour.Type.Vegetable,
                genus = "",
                targetY = -18,
                NameToOrderByOverride = "Fishes_Peaceful"
            });
            FishManager.RegisterFish(new FishManager.FishSettings()
            {
                nameFish = "Murmu Fish",
                spritePath = "Sprites/Fishes/Murmu Fish.png",
                thumbPath = "Thumbnails/Murmu.png",
                maxHealth = 5,
                speed = 5,
                attackDamage = 2,
                deathSeconds = 5,
                thinkingCooldownSeconds = 2,
                radiusVision = 5,
                type = FishBehaviour.Type.Vegetable,
                genus = "",
                targetY = -20,
                NameToOrderByOverride = "Fishes_Peaceful"
            });
            FishManager.RegisterFish(new FishManager.FishSettings()
            {
                nameFish = "Rainbow Fish",
                spritePath = "Sprites/Fishes/Rainbow Fish.png",
                thumbPath = "Thumbnails/Rainbow.png",
                maxHealth = 25,
                speed = 10,
                attackDamage = 15,
                deathSeconds = 5,
                thinkingCooldownSeconds = 0.5f,
                radiusVision = 10,
                type = FishBehaviour.Type.DefendingVegetable,
                genus = "",
                targetY = -20,
                NameToOrderByOverride = "Fishes_Peaceful"
            });
            FishManager.RegisterFish(new FishManager.FishSettings()
            {
                nameFish = "Apple Fish",
                spritePath = "Sprites/Fishes/Clowfish/Apple Fish.png",
                thumbPath = "Thumbnails/Apple.png",
                maxHealth = 2,
                speed = 4,
                attackDamage = 2,
                deathSeconds = 5,
                thinkingCooldownSeconds = 2,
                radiusVision = 3,
                type = FishBehaviour.Type.Vegetable,
                genus = "",
                targetY = -13,
                NameToOrderByOverride = "Fishes_Clowfish"
            });
            FishManager.RegisterFish(new FishManager.FishSettings()
            {
                nameFish = "Black Death Fish",
                spritePath = "Sprites/Fishes/Clowfish/Black Death Fish.png",
                thumbPath = "Thumbnails/Black Death.png",
                maxHealth = 15,
                speed = 7,
                attackDamage = 4,
                deathSeconds = 5,
                thinkingCooldownSeconds = 3,
                radiusVision = 6,
                type = FishBehaviour.Type.Predator,
                genus = "",
                targetY = -18,
                NameToOrderByOverride = "Fishes_Clowfish"
            });
            FishManager.RegisterFish(new FishManager.FishSettings()
            {
                nameFish = "Clowfish",
                spritePath = "Sprites/Fishes/Clowfish/Clowfish.png",
                thumbPath = "Thumbnails/Clowfish.png",
                maxHealth = 5,
                speed = 3,
                attackDamage = 2,
                deathSeconds = 5,
                thinkingCooldownSeconds = 2,
                radiusVision = 5,
                type = FishBehaviour.Type.Vegetable,
                genus = "",
                targetY = -15,
                NameToOrderByOverride = "Fishes_Clowfish"
            });
            FishManager.RegisterFish(new FishManager.FishSettings()
            {
                nameFish = "Pink Fish",
                spritePath = "Sprites/Fishes/Clowfish/Pink Fish.png",
                thumbPath = "Thumbnails/Pink.png",
                maxHealth = 15,
                speed = 4,
                attackDamage = 15,
                deathSeconds = 5,
                thinkingCooldownSeconds = 2,
                radiusVision = 7,
                type = FishBehaviour.Type.DefendingVegetable,
                genus = "",
                targetY = -15,
                NameToOrderByOverride = "Fishes_Clowfish"
            });
            FishManager.RegisterFish(new FishManager.FishSettings()
            {
                nameFish = "Quickness Fish",
                spritePath = "Sprites/Fishes/Clowfish/Quickness Fish.png",
                thumbPath = "Thumbnails/Qvc.png",
                maxHealth = 9,
                speed = 8,
                attackDamage = 4,
                deathSeconds = 5,
                thinkingCooldownSeconds = 2,
                radiusVision = 9,
                type = FishBehaviour.Type.Predator,
                genus = "",
                targetY = -15,
                NameToOrderByOverride = "Fishes_Clowfish"
            });
            FishManager.RegisterFish(new FishManager.FishSettings()
            {
                nameFish = "Small Orange Fish",
                spritePath = "Sprites/Fishes/Clowfish/Small Orange Fish.png",
                thumbPath = "Thumbnails/Small Orange.png",
                maxHealth = 6,
                speed = 5,
                attackDamage = 9,
                deathSeconds = 5,
                thinkingCooldownSeconds = 2,
                radiusVision = 5,
                type = FishBehaviour.Type.DefendingVegetable,
                genus = "",
                targetY = -20,
                NameToOrderByOverride = "Fishes_Clowfish"
            });
            FishManager.RegisterFish(new FishManager.FishSettings()
            {
                nameFish = "Toxic Fish",
                spritePath = "Sprites/Fishes/Clowfish/Toxic Fish.png",
                thumbPath = "Thumbnails/Toxic.png",
                maxHealth = 9,
                speed = 8,
                attackDamage = 3,
                deathSeconds = 5,
                thinkingCooldownSeconds = 3,
                radiusVision = 9,
                type = FishBehaviour.Type.Predator,
                genus = "",
                targetY = -20,
                NameToOrderByOverride = "Fishes_Clowfish"
            });
            FishManager.RegisterFish(new FishManager.FishSettings()
            {
                nameFish = "Weed Fish",
                spritePath = "Sprites/Fishes/Clowfish/Weed Fish.png",
                thumbPath = "Thumbnails/Weed.png",
                maxHealth = 3,
                speed = 4,
                attackDamage = 2,
                deathSeconds = 5,
                thinkingCooldownSeconds = 3,
                radiusVision = 5,
                type = FishBehaviour.Type.Vegetable,
                genus = "",
                targetY = -6,
                NameToOrderByOverride = "Fishes_Clowfish"
            });
            FishManager.RegisterFish(new FishManager.FishSettings()
            {
                nameFish = "Zebra Fish",
                spritePath = "Sprites/Fishes/Clowfish/Zebra Fish.png",
                thumbPath = "Thumbnails/Zebra.png",
                maxHealth = 7,
                speed = 7,
                attackDamage = 2,
                deathSeconds = 5,
                thinkingCooldownSeconds = 1,
                radiusVision = 8,
                type = FishBehaviour.Type.Vegetable,
                genus = "",
                targetY = -20,
                NameToOrderByOverride = "Fishes_Clowfish"
            });
            FishManager.RegisterFish(new FishManager.FishSettings()
            {
                nameFish = "Cod",
                spritePath = "Sprites/Fishes/Cod/Cod.png",
                thumbPath = "Thumbnails/Cod.png",
                maxHealth = 24,
                speed = 4,
                attackDamage = 5,
                deathSeconds = 5,
                thinkingCooldownSeconds = 2,
                radiusVision = 9,
                type = FishBehaviour.Type.DefendingVegetable,
                genus = "Cod",
                targetY = -9,
                NameToOrderByOverride = "Fishes_Cod"
            });
            FishManager.RegisterFish(new FishManager.FishSettings()
            {
                nameFish = "Fat Cod",
                spritePath = "Sprites/Fishes/Cod/Cod Fat.png",
                thumbPath = "Thumbnails/Cod Fat.png",
                maxHealth = 6,
                speed = 7,
                attackDamage = 5,
                deathSeconds = 5,
                thinkingCooldownSeconds = 5,
                radiusVision = 4,
                type = FishBehaviour.Type.Vegetable,
                genus = "Cod",
                targetY = -9,
                NameToOrderByOverride = "Fishes_Cod"
            });
            FishManager.RegisterFish(new FishManager.FishSettings()
            {
                nameFish = "Orange Cod",
                spritePath = "Sprites/Fishes/Cod/Cod Orange.png",
                thumbPath = "Thumbnails/Cod Orange.png",
                maxHealth = 15,
                speed = 4,
                attackDamage = 7,
                deathSeconds = 5,
                thinkingCooldownSeconds = 3,
                radiusVision = 12,
                type = FishBehaviour.Type.Predator,
                genus = "Cod",
                targetY = -9,
                NameToOrderByOverride = "Fishes_Cod"
            });
            FishManager.RegisterFish(new FishManager.FishSettings()
            {
                nameFish = "White Cod",
                spritePath = "Sprites/Fishes/Cod/Cod White.png",
                thumbPath = "Thumbnails/Cod White.png",
                maxHealth = 18,
                speed = 5,
                attackDamage = 8,
                deathSeconds = 5,
                thinkingCooldownSeconds = 2,
                radiusVision = 13,
                type = FishBehaviour.Type.Predator,
                genus = "Cod",
                targetY = -9,
                NameToOrderByOverride = "Fishes_Cod"
            });
            FishManager.RegisterFish(new FishManager.FishSettings()
            {
                nameFish = "Salmon",
                spritePath = "Sprites/Fishes/Salmon/Salmon.png",
                thumbPath = "Thumbnails/Salmon.png",
                maxHealth = 20,
                speed = 3,
                attackDamage = 8,
                deathSeconds = 5,
                thinkingCooldownSeconds = 2,
                radiusVision = 4,
                type = FishBehaviour.Type.DefendingVegetable,
                genus = "Salmon",
                targetY = -9,
                NameToOrderByOverride = "Fishes_Salmon"
            });
            FishManager.RegisterFish(new FishManager.FishSettings()
            {
                nameFish = "Medium Salmon",
                spritePath = "Sprites/Fishes/Salmon/Salmon Medium.png",
                thumbPath = "Thumbnails/Salmon Medium.png",
                maxHealth = 10,
                speed = 5,
                attackDamage = 5,
                deathSeconds = 5,
                thinkingCooldownSeconds = 2,
                radiusVision = 6,
                type = FishBehaviour.Type.Vegetable,
                genus = "Salmon",
                targetY = -9,
                NameToOrderByOverride = "Fishes_Salmon"
            });
            FishManager.RegisterFish(new FishManager.FishSettings()
            {
                nameFish = "Small Salmon",
                spritePath = "Sprites/Fishes/Salmon/Salmon Small.png",
                thumbPath = "Thumbnails/Salmon Small.png",
                maxHealth = 5,
                speed = 9,
                attackDamage = 8,
                deathSeconds = 5,
                thinkingCooldownSeconds = 2,
                radiusVision = 9,
                type = FishBehaviour.Type.Predator,
                genus = "Salmon",
                targetY = -9,
                NameToOrderByOverride = "Fishes_Salmon"
            });
            FishManager.RegisterFood("Crumb", "Sprites/Fishes/Crumb.png", "", "Thumbnails/Crumb.png", 1);
            ModAPI.Register<DescriptionRegistrator>();
            var buttonsSprites = new Sprite[]
            {
                Utility.LoadSprite("Thumbs/patreon.png"),
                Utility.LoadSprite("Thumbs/boosty.png"),
                Utility.LoadSprite("Thumbs/discord1.png"),
                Utility.LoadSprite("Thumbs/discord2.png"),
                Utility.LoadSprite("Thumbs/yt.png")
            };
            foreach (var sprite in buttonsSprites)
            {
                sprite.texture.filterMode = FilterMode.Trilinear;
            }
            Utility.AddButtonInCatalog("Patreon", "", "Underwater Things", buttonsSprites[0], 0, () => Utility.OpenLink("https://www.patreon.com/01STUDIO"));
            Utility.AddButtonInCatalog("Boosty", "", "Underwater Things", buttonsSprites[1], 1, () => Utility.OpenLink("https://boosty.to/dyadyushkadyadya"));
            Utility.AddButtonInCatalog("YouTube", "", "Underwater Things", buttonsSprites[4], 3, () => Utility.OpenLink("https://youtu.be/-8t1DgGJr2Q"));
            Utility.AddButtonInCatalog("Discord 01", "", "Underwater Things", buttonsSprites[2], 2, () => Utility.OpenLink("https://01studio.ru/discord"));
            Utility.AddButtonInCatalog("Discord INT", "", "Underwater Things", buttonsSprites[3], 4, () => Utility.OpenLink("https://discord.gg/cCQkWJ9j6W"));

            try
            {
                var clearButton = GameObject.FindObjectOfType<ClearLivingBehaviour>();
                clearButton.GetComponent<Button>().onClick.AddListener(() =>
                {
                    Debug.Log("Clear!");
                    foreach (var gameObject in toDelete)
                    {
                        gameObject.Destroy();
                    }
                });
            }
            catch
            {
                Debug.Log("Clear button not found");
            }
        }
    }
    #region AttachmentLogic
    public class AttachmentAttribute : MonoBehaviour
    {
        public string attributeName;
        private bool attached;
        public LimbClassification limbClassification;
        public Vector2 offsetPosition;
        public Vector3 offsetRotation;
        public Vector2 scale;
        public PersonBehaviour personBehaviour;
        public FixedJoint2D fixedJoint;
        public Vector2 connectedAnchor;
        private PhysicalBehaviour physicalBehaviour;
        public enum LimbClassification
        {
            NoLimb,
            Head,
            UpperBody,
            MiddleBody,
            LowerBody,
            UpperArm,
            LowerArm,
            Foot
        }
        private void Start()
        {
            physicalBehaviour = gameObject.GetComponent<PhysicalBehaviour>();
            physicalBehaviour.ContextMenuOptions.Buttons.Add(new ContextMenuButton(() => attached, "detachAttribute", "Detach " + attributeName, "Detach " + attributeName, () =>
            {
                Detach();
            }));
            AttachemntsUtils.attachmentAttributes.Add(this);
            physicalBehaviour.HoldingPositions = new Vector3[] { };
            OnInitialized();
        }
        public virtual void OnInitialized()
        {
        }
        private void OnCollisionEnter2D(Collision2D collision)
        {

            if (!collision.gameObject.IsAlreadyAttached())
            {
                if (collision.gameObject.TryGetComponent<LimbBehaviour>(out LimbBehaviour limb))
                {
                    if (limb.GetLimbClassification() == limbClassification)
                    {
                        if (!attached)
                        {
                            personBehaviour = limb.Person;
                            Attach(collision.rigidbody);
                        }
                        else
                        {
                            SelfEffect(collision);
                        }
                    }
                }
            }
        }
        private void SwitchCollision(PersonBehaviour person, bool enable = false)
        {
            foreach (var limb in personBehaviour.Limbs)
            {
                Physics2D.IgnoreCollision(limb.Collider, gameObject.GetComponent<Collider2D>(), !enable);
            }
            foreach (var attachmentAttribute in AttachemntsUtils.attachmentAttributes)
            {
                Physics2D.IgnoreCollision(attachmentAttribute.gameObject.GetComponent<Collider2D>(), gameObject.GetComponent<Collider2D>(), !enable);
            }
        }
        private void Attach(Rigidbody2D rigidbody)
        {
            SwitchCollision(personBehaviour);
            var mapScale = rigidbody.transform.root.localScale * scale * rigidbody.transform.localScale;
            gameObject.transform.position = new Vector3(rigidbody.transform.position.x + offsetPosition.x * mapScale.x, rigidbody.transform.position.y + offsetPosition.y * mapScale.y);
            var rotation = gameObject.transform.rotation;
            var rotationScale = rigidbody.transform.root.localScale.x >= 0 ? 1 : 3;
            rotation.eulerAngles = new Vector3(rigidbody.transform.rotation.eulerAngles.x + offsetRotation.x, rigidbody.transform.rotation.eulerAngles.y + offsetRotation.y, rigidbody.transform.rotation.eulerAngles.z + offsetRotation.z * rotationScale);
            gameObject.transform.rotation = rotation;
            gameObject.transform.localScale = new Vector3(mapScale.x, mapScale.y, 1);
            fixedJoint = gameObject.AddComponent<FixedJoint2D>();
            fixedJoint.connectedBody = rigidbody;
            if (connectedAnchor != new Vector2(0, 0))
            {
                fixedJoint.autoConfigureConnectedAnchor = false;
                fixedJoint.connectedAnchor = connectedAnchor ;
            }
            attached = true;
            var spriteRenderers = gameObject.transform.root.GetComponentsInChildren<SpriteRenderer>().ToList();
            spriteRenderers.Add(gameObject.GetComponent<SpriteRenderer>());
            foreach (var spriteRenderer in spriteRenderers)
            {
                var rigidBodyRenderer = rigidbody.gameObject.GetComponent<SpriteRenderer>();
                spriteRenderer.sortingLayerName = rigidBodyRenderer.sortingLayerName;
                spriteRenderer.sortingOrder = rigidBodyRenderer.sortingOrder + 1;
            }
            if (gameObject.TryGetComponent<SortingGroup>(out SortingGroup sortingGroup))
            {
                var spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
                sortingGroup.sortingLayerName = spriteRenderer.sortingLayerName;
                sortingGroup.sortingOrder = spriteRenderer.sortingOrder;
            }
            OnAttach();
        }
        public virtual void SelfEffect(Collision2D collision2D)
        {
        }
        public virtual void OnAttach()
        {
        }
        public virtual void OnDetach()
        {
        }
        public void Detach()
        {
            OnDetach();
            if (fixedJoint != null)
            {
                UnityEngine.Object.Destroy(fixedJoint);
                Task.Run(async () =>
                {
                    await Task.Delay(1000);
                    if (personBehaviour != null)
                    {
                        SwitchCollision(personBehaviour, true);
                    }
                    personBehaviour = null;
                    attached = false;
                });
            }
            fixedJoint = null;
        }
        private void OnDestroy()
        {
            Detach();
            AttachemntsUtils.attachmentAttributes.Remove(this);
        }
    }
    public static class AttachemntsUtils
    {
        public static List<AttachmentAttribute> attachmentAttributes = new List<AttachmentAttribute>();
        public static bool IsAlreadyAttached(this GameObject attachment)
        {
            bool attached = false;
            foreach (var attachmentAttribute in attachmentAttributes)
            {
                if (attachmentAttribute.fixedJoint != null)
                {
                    if (attachmentAttribute.fixedJoint.connectedBody.gameObject == attachment)
                    {
                        attached = true;
                    }
                }
            }
            return attached;
        }
        public static AttachmentAttribute.LimbClassification GetLimbClassification(this LimbBehaviour limbBehaviour)
        {
            var limbName = limbBehaviour.name;
            if (limbName.Contains("Head"))
            {
                return AttachmentAttribute.LimbClassification.Head;
            }
            else if (limbName.Contains("UpperBody"))
            {
                return AttachmentAttribute.LimbClassification.UpperBody;
            }
            else if (limbName.Contains("MiddleBody"))
            {
                return AttachmentAttribute.LimbClassification.MiddleBody;
            }
            else if (limbName.Contains("LowerBody"))
            {
                return AttachmentAttribute.LimbClassification.LowerBody;
            }
            else if (limbName.Contains("UpperArm"))
            {
                return AttachmentAttribute.LimbClassification.UpperArm;
            }
            else if (limbName.Contains("LowerArm"))
            {
                return AttachmentAttribute.LimbClassification.LowerArm;
            }
            else if (limbName.Contains("Foot"))
            {
                return AttachmentAttribute.LimbClassification.Foot;
            }
            else
            {
                return AttachmentAttribute.LimbClassification.NoLimb;
            }
        }
    }
    #endregion
    #region Attachments
    #endregion
    #region Other Components
    public class Aquarium : MonoBehaviour
    {
        private SpriteRenderer spriteRenderer;
        public Sprite[] sprites;
        public bool active = false;
        public GameObject waterObject;
        public Action onActivate;
        public Action onDeactivate;
        public PhysicalBehaviour physicalBehaviour;
        private void Start()
        {
            waterObject.transform.Find("Ambience").gameObject.SetActive(false);
            physicalBehaviour = gameObject.GetComponent<PhysicalBehaviour>();
            spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
            physicalBehaviour.rigidbody.mass = 60;
            waterObject.GetComponent<SpriteMask>().Destroy();
            UpdateActiveWater();
            UpdateCollider();
            UpdateSprite();
        }
        private void ClearCollider()
        {
            Collider2D[] components = gameObject.GetComponents<Collider2D>();
            for (int i = 0; i < components.Length; i++)
            {
                UnityEngine.Object.Destroy(components[i]);
            }
        }
        private void Use()
        {
            active = !active;
            UpdateActiveWater();
            UpdateCollider();
            UpdateSprite();
        }
        private void UpdateActiveWater()
        {
            waterObject.SetActive(active);
        }
        private void UpdateSprite()
        {
            spriteRenderer.sprite = active ? sprites[0] : sprites[1];
            physicalBehaviour.RefreshOutline();
        }
        private void UpdateCollider()
        {
            ClearCollider();
            switch (active)
            {
                case true:
                    onActivate.Invoke();
                    break;
                case false:
                    onDeactivate.Invoke();
                    break;
            }
        }
        public static GameObject GetSeaPrefab()
        {
            return MapRegistry.GetMap("35a41d94-8bc7-47a2-93de-3a297955e97c").Prefab.transform.Find("Root/Sea").gameObject;
        }
    }
    #endregion
    #region Fishes
    public static class FishManager
    {
        public static void RegisterFood(string nameFood, string spritePath, string description, string thumbPath, float foodCost)
        {
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
                    NameOverride = nameFood,
                    DescriptionOverride = description,
                    CategoryOverride = ModAPI.FindCategory("Underwater Things"),
                    ThumbnailOverride = Utility.LoadSprite(thumbPath),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.SetSprite(Utility.LoadSprite(spritePath), true, "Default", 1);
                        var fishFood = Instance.GetOrAddComponent<FishFood>();
                        fishFood.foodCost = foodCost;
                        Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindSpawnable("Plank").Prefab.GetPhysicalProperties();
                        Instance.GetComponent<PhysicalBehaviour>().BakeColliderGridPoints();
                        var physicalBehaviour = Instance.GetComponent<PhysicalBehaviour>();
                        physicalBehaviour.HoldingPositions = new Vector3[] { new Vector3(0, 0, 0) };
                    }
                }
            );
        }
        public static void RegisterFish(FishSettings fishSettings)
        {
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
                    NameOverride = fishSettings.nameFish,
                    DescriptionOverride = "",
                    NameToOrderByOverride = fishSettings.NameToOrderByOverride,
                    CategoryOverride = ModAPI.FindCategory("Underwater Things"),
                    ThumbnailOverride = Utility.LoadSprite(fishSettings.thumbPath),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.SetSprite(Utility.LoadSprite(fishSettings.spritePath), true, "Default", 1);
                        var fishBehaviour = Instance.GetOrAddComponent<FishBehaviour>();
                        fishBehaviour.attackDamage = fishSettings.attackDamage;
                        fishBehaviour.currentType = fishSettings.type;
                        fishBehaviour.deathAfterSeconds = fishSettings.deathSeconds;
                        fishBehaviour.health = fishSettings.maxHealth;
                        fishBehaviour.maxHealth = fishSettings.maxHealth;
                        fishBehaviour.speed = fishSettings.speed;
                        fishBehaviour.thinkingCooldownSeconds = fishSettings.thinkingCooldownSeconds;
                        fishBehaviour.radiusVisable = fishSettings.radiusVision;
                        fishBehaviour.targetY = fishSettings.targetY;
                        fishBehaviour.genus = fishSettings.genus;
                        Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindSpawnable("Human").Prefab.transform.Find("Head").gameObject.GetPhysicalProperties();
                        var fishStatus = Utility.CreateChildObject(FishBehaviour.FishStatusBehaviour.GetPrefab(), Instance.transform);
                        fishStatus.GetComponent<LimbStatusBehaviour>().Destroy();
                        Utility.SetPositionWithOffSet(fishStatus.transform, Instance.transform);
                        var fishStatusBehaviour = fishBehaviour.fishStatus = fishStatus.AddComponent<FishBehaviour.FishStatusBehaviour>();
                        fishStatusBehaviour.fishBehaviour = fishBehaviour;
                        fishStatusBehaviour.bar = fishStatus.transform.Find("bar").gameObject;
                        fishBehaviour.visualVisionRadius = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("Prefabs/Killzone"), Instance.transform.position, Quaternion.identity, Instance.transform);
                        fishBehaviour.visualVisionRadius.GetComponent<SpriteRenderer>().color = new Color(0, 0, 1, 0.298f);
                        fishBehaviour.visualVisionRadius.GetComponent<IgnoreParentSize>().Destroy();
                        Instance.transform.localScale = new Vector3(Math.Abs(Instance.transform.localScale.x), Instance.transform.localScale.y, Instance.transform.localScale.z);
                        var physicalBehaviour = Instance.GetComponent<PhysicalBehaviour>();
                        physicalBehaviour.HoldingPositions = new Vector3[] { new Vector3(0, 0, 0) };
                        if (fishSettings.afterSpawn != null)
                        {
                            fishSettings.afterSpawn.Invoke(Instance);
                        }
                    }
                }
            );
            DescriptionRegistrator.AddDescription(fishSettings.nameFish, fishSettings.maxHealth, fishSettings.type, fishSettings.attackDamage, fishSettings.thinkingCooldownSeconds, fishSettings.speed, fishSettings.radiusVision, fishSettings.targetY, fishSettings.genus);
        }
        public class FishSettings
        {
            public string nameFish;
            public string spritePath;
            public string thumbPath;
            public float maxHealth;
            public float speed;
            public float attackDamage;
            public float deathSeconds;
            public float thinkingCooldownSeconds;
            public float radiusVision;
            public FishBehaviour.Type type;
            public string genus = "";
            public float targetY = -5;
            public string NameToOrderByOverride = "";
            public Action<GameObject> afterSpawn = null;

            public FishSettings()
            {
            }

            public FishSettings(string nameFish, string spritePath, string thumbPath, float maxHealth, float speed, float attackDamage, float deathSeconds, float thinkingCooldownSeconds, float radiusVision, FishBehaviour.Type type, string genus = "", float targetY = -5, Action<GameObject> afterSpawn = null)
            {
                this.nameFish = nameFish;
                this.spritePath = spritePath;
                this.thumbPath = thumbPath;
                this.maxHealth = maxHealth;
                this.speed = speed;
                this.attackDamage = attackDamage;
                this.deathSeconds = deathSeconds;
                this.thinkingCooldownSeconds = thinkingCooldownSeconds;
                this.radiusVision = radiusVision;
                this.type = type;
                this.genus = genus;
                this.targetY = targetY;
                this.afterSpawn = afterSpawn;
            }
        }
    }
    public class DescriptionRegistrator : MonoBehaviour
    {
        public static List<Description> descriptions = new List<Description>();
        public static void AddDescription(string nameFish, float maxHealth, FishBehaviour.Type type, float attackDamage, float thinkingCooldownSeconds, float speed, float radiusVision, float targetY, string genus)
        {
            descriptions.Add(new Description(nameFish, maxHealth, type, attackDamage, thinkingCooldownSeconds, speed, radiusVision, targetY, genus));
        }
        public void RegisterDescriptions()
        {
            foreach (var desc in descriptions)
            {
                var button = Utility.GetItemButtonBehaviour(ModAPI.FindSpawnable(desc.nameFish));
                button.gameObject.AddComponent<DescriptionActivator>().description = desc;
            }
        }
        private void Start()
        {
            RegisterDescriptions();
        }
        public class DescriptionActivator : MonoBehaviour
        {
            public Description description;
            private void Start()
            {
                StartCoroutine(CreateButton());
            }
            private IEnumerator CreateButton()
            {
                yield return new WaitForSeconds(0);
                var button = Utility.GetItemButtonBehaviour(ModAPI.FindSpawnable(description.nameFish));
                button.gameObject.name = description.nameFish;
                button.InfoButton.SetActive(true);
                var infoButtonGameObject = button.InfoButton;
                var infoButton = infoButtonGameObject.GetComponent<Button>();
                infoButton.onClick.RemoveAllListeners();
                infoButton.onClick.SetPersistentListenerState(0, UnityEventCallState.Off);
                infoButton.onClick.AddListener(() =>
                {
                    var descriptionText = $"<align=\"left\">Health: {description.maxHealth}\nAttack Damage: {(description.type == FishBehaviour.Type.Vegetable ? "0" : description.attackDamage.ToString())}\nIQ: {(10 - description.thinkingCooldownSeconds)}\nSpeed: {description.speed}\nRadius Vision: {description.radiusVision}\nImmersion relative to sea level (in meters): {(description.targetY * Utils.UnitsToMeters)}\nType: {description.type.ToString()}\nType Information: {GetDescriptionType(description.type)}\nGEN: {(description.genus == "" ? "Unical" : description.genus)}";
                    DialogBoxManager.Notification(descriptionText);
                });
            }
        }
        public struct Description
        {
            public string nameFish;
            public float maxHealth;
            public float speed;
            public float radiusVision;
            public float targetY;
            public string genus;
            public FishBehaviour.Type type;
            public float attackDamage;
            public float thinkingCooldownSeconds;
            public Description(string nameFish, float maxHealth, FishBehaviour.Type type, float attackDamage, float thinkingCooldownSeconds, float speed, float radiusVision, float targetY, string genus)
            {
                this.nameFish = nameFish;
                this.maxHealth = maxHealth;
                this.type = type;
                this.attackDamage = attackDamage;
                this.thinkingCooldownSeconds = thinkingCooldownSeconds;
                this.speed = speed;
                this.radiusVision = radiusVision;
                this.targetY = targetY;
                this.genus = genus;
            }
        }
        public static string GetDescriptionType(FishBehaviour.Type type)
        {
            switch (type)
            {
                case FishBehaviour.Type.Vegetable: return "";
                case FishBehaviour.Type.Predator: return "";
                case FishBehaviour.Type.Hermit: return "";
                case FishBehaviour.Type.DefendingVegetable: return "";
            }
            return "";
        }
    }
    public class FishFood : MonoBehaviour
    {
        public float foodCost;
        public bool fake = false;
        private void OnDestroy()
        {
            foreach (var fishBehaviour in GameObject.FindObjectsOfType<FishBehaviour>().Where(fish => fish.targetObject == gameObject))
            {
                fishBehaviour.targetObject = null;
            }
        }
    }
    public class FishBehaviour : MonoBehaviour, Messages.IShot, Messages.IStabbed
    {
        public PhysicalBehaviour physicalBehaviour;
        public Rigidbody2D rigidbody;
        public float deathAfterSeconds = 7f;
        [SkipSerialisation]
        public float withoutWater = 0;
        public float radiusVisable = 5;
        public float speed = 1;
        public float health = 3;
        public float maxHealth = 3;
        public float attackDamage = 1;
        public float thinkingCooldownSeconds = 3;
        public float thinkingTime;
        public float targetY = -5f;
        [SkipSerialisation]
        public GameObject targetObject;
        public static float speedMultiplier = 6f;
        public float deathProgress;
        private SpriteRenderer spriteRenderer;
        [SkipSerialisation]
        private Vector2 idleDirection;
        [SkipSerialisation]
        private bool needDrowning = true;
        public string genus = "";
        [SkipSerialisation]
        public FishStatusBehaviour fishStatus;
        public GameObject visualVisionRadius;
        public float pressure;
        [SkipSerialisation]
        public bool killedByFish = false;
        [SkipSerialisation]
        public bool sleep;
        [SkipSerialisation]
        public float sleepTime;
        [SkipSerialisation]
        public float targetSleepTime;
        public enum Type
        {
            Vegetable,
            Predator,
            Hermit,
            DefendingVegetable
        }
        public enum Status
        {
            Idle,
            Attacking,
            Leaving,
            Dead
        }
        public Status currentStatus;
        public Type currentType;
        private void Start()
        {
            UnderwaterThings.Mod.toDelete.Add(gameObject);
            physicalBehaviour = gameObject.GetComponent<PhysicalBehaviour>();
            rigidbody = physicalBehaviour.rigidbody;
            spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
            physicalBehaviour.BakeColliderGridPoints();
            Think();
        }
        public bool InWater()
        {
            return physicalBehaviour.IsUnderWater;
        }
        public WaterBehaviour GetWater()
        {
            foreach (var waterBehaviour in GameObject.FindObjectsOfType<WaterBehaviour>())
            {
                if (waterBehaviour.gameObject.GetComponent<Collider2D>().InCollider().Contains(gameObject.GetComponent<Collider2D>()))
                {
                    return waterBehaviour;
                }
            }
            return null;
        }
        public FishBehaviour[] GetFishInRadius(bool onlyPredators = false)
        {
            List<FishBehaviour> fishes = new List<FishBehaviour>();
            foreach (var gameObject in Physics2D.OverlapCircleAll(gameObject.transform.position, radiusVisable * Math.Abs(transform.localScale.x)))
            {
                if (gameObject.TryGetComponent<FishBehaviour>(out FishBehaviour fishBehaviour))
                {
                    fishes.Add(fishBehaviour);
                }
            }
            fishes = fishes.Where(fish => fish != this && fish.health > 0).ToList();
            if (onlyPredators)
            {
                return fishes.Where(fish => fish.currentType == Type.Predator || fish.currentType == Type.Hermit).ToArray();
            }
            return fishes.ToArray();
        }
        public static FishBehaviour[] GetFishInRadius(Transform transform, float radius, bool onlyPredators = false)
        {
            List<FishBehaviour> fishes = new List<FishBehaviour>();
            foreach (var gameObject in Physics2D.OverlapCircleAll(transform.position, radius * Math.Abs(transform.localScale.x)))
            {
                if (gameObject.TryGetComponent<FishBehaviour>(out FishBehaviour fishBehaviour))
                {
                    fishes.Add(fishBehaviour);
                }
            }
            if (onlyPredators)
            {
                return fishes.Where(fish => fish.currentType == Type.Predator || fish.currentType == Type.Hermit).ToArray();
            }
            return fishes.ToArray();
        }
        public FishFood[] GetFishFoodsInRadius()
        {
            List<FishFood> fishFoods = new List<FishFood>();
            foreach (var gameObject in Physics2D.OverlapCircleAll(gameObject.transform.position, radiusVisable * Math.Abs(transform.localScale.x)))
            {
                if (gameObject.TryGetComponent<FishFood>(out FishFood fishFood))
                {
                    fishFoods.Add(fishFood);
                }
            }
            return fishFoods.ToArray();

        }
        public void Update()
        {
            if (!sleep && currentStatus != Status.Dead)
            {
                physicalBehaviour.Temperature = 26.6f;
                rigidbody.MoveRotation(0);
                if (!InWater())
                {
                    withoutWater += Time.deltaTime;
                    if (withoutWater > deathAfterSeconds)
                    {
                        Death();
                    }
                }
                else
                {
                    withoutWater = 0;
                    try
                    {
                        switch (currentStatus)
                        {
                            case Status.Attacking:
                                {
                                    MoveToTarget();
                                    break;
                                }
                            case Status.Leaving:
                                {
                                    var forceVector = -Utility.GetDirection(gameObject.transform.position, GetFishInRadius(true).PickRandom().gameObject.transform.position).normalized * speed * Time.deltaTime * speedMultiplier * 3 * Math.Abs(transform.localScale.x);
                                    if (needDrowning)
                                    {
                                        forceVector = new Vector2(forceVector.x, Math.Abs(forceVector.y) * -1);
                                    }
                                    rigidbody.AddForce(forceVector);
                                    break;
                                }
                            case Status.Idle:
                                {
                                    var forceVector = idleDirection * Time.deltaTime * speed * speedMultiplier * Math.Abs(transform.localScale.x);
                                    rigidbody.AddForce(forceVector);
                                    break;
                                }
                        }
                        if (needDrowning)
                        {
                            var forceVector = Vector2.down * Time.deltaTime * speed * speedMultiplier * Math.Abs(transform.localScale.x);
                            rigidbody.AddForce(forceVector);
                        }
                    }
                    catch { }
                }
                if (health <= 0)
                {
                    Death();
                }
                if (thinkingTime >= thinkingCooldownSeconds)
                {
                    thinkingTime = 0;
                    Think();
                }
                else
                {
                    thinkingTime += Time.deltaTime;
                }
            }
            else if (killedByFish)
            {
                deathProgress += Time.deltaTime;
                spriteRenderer.color = Color.Lerp(new Color(spriteRenderer.color.r, spriteRenderer.color.g, spriteRenderer.color.b, 1), new Color(spriteRenderer.color.r, spriteRenderer.color.g, spriteRenderer.color.b, 0), deathProgress);
                if (deathProgress >= 1)
                {
                    gameObject.Destroy();
                }
            }
            try
            {
                visualVisionRadius.transform.localScale = radiusVisable * 2 * new Vector2(1, 1);
            }
            catch { }
            if (sleep)
            {
                sleepTime += Time.deltaTime;
                if (sleepTime > targetSleepTime)
                {
                    sleep = false;
                }
            }
        }
        public void Stun(float targetTime = 10f)
        {
            targetSleepTime = targetTime;
            sleepTime = 0;
            sleep = true;
        }
        public void Crush()
        {
            var explosion = Instantiate(ModAPI.FindSpawnable("Human").Prefab.GetComponent<PersonBehaviour>().BloodExplosionPrefab);
            explosion.transform.position = gameObject.transform.position;
            physicalBehaviour.Disintegrate();
        }
        private void FixedUpdate()
        {
            fishStatus.gameObject.SetActive(Global.main.ShowLimbStatus);
            if (pressure > 5)
            {
                Crush();
            }
            if (currentStatus != Status.Dead)
            {
                Flip();
            }
        }
        private void MoveToTarget()
        {
            if (physicalBehaviour.IsUnderWater)
            {
                var forceVector = Utility.GetDirection(gameObject.transform.position, targetObject.transform.position).normalized * speed * Time.deltaTime * speedMultiplier * 3 * Math.Abs(transform.localScale.x);
                rigidbody.AddForce(forceVector);
            }
        }
        private void Think()
        {
            switch (currentType)
            {
                case Type.Vegetable:
                    {
                        if (targetObject == null)
                        {
                            if (GetFishInRadius(true).Length == 0)
                            {
                                if (GetFishFoodsInRadius().Length > 0)
                                {
                                    targetObject = GetFishFoodsInRadius().PickRandom().gameObject;
                                    currentStatus = Status.Attacking;
                                }
                                else
                                {
                                    idleDirection = new Vector2[] { Vector2.right, Vector2.left }.PickRandom();
                                    currentStatus = Status.Idle;
                                }
                            }
                            else
                            {
                                currentStatus = Status.Leaving;
                            }
                        }
                        break;
                    }
                case Type.Predator:
                    {
                        if (targetObject == null)
                        {
                            if (GetFishInRadius().Where(fish => !IsRelative(fish)).ToArray().Length > 0)
                            {
                                targetObject = GetFishInRadius().Where(fish => !IsRelative(fish)).ToArray().PickRandom().gameObject;
                                currentStatus = Status.Attacking;
                            }
                            else if (GetFishFoodsInRadius().Length > 0)
                            {
                                targetObject = GetFishFoodsInRadius().PickRandom().gameObject;
                                currentStatus = Status.Attacking;
                            }
                            else
                            {
                                idleDirection = new Vector2[] { Vector2.right, Vector2.left }.PickRandom();
                                currentStatus = Status.Idle;
                            }
                        }
                        break;
                    }
                case Type.Hermit:
                    {
                        if (targetObject == null)
                        {
                            if (GetFishInRadius().Length > 0)
                            {
                                targetObject = GetFishInRadius().PickRandom().gameObject;
                                currentStatus = Status.Attacking;
                            }
                            else if (GetFishFoodsInRadius().Length > 0)
                            {
                                targetObject = GetFishFoodsInRadius().PickRandom().gameObject;
                                currentStatus = Status.Attacking;
                            }
                            else
                            {
                                idleDirection = new Vector2[] { Vector2.right, Vector2.left }.PickRandom();
                                currentStatus = Status.Idle;
                            }
                        }
                        break;
                    }
                case Type.DefendingVegetable:
                    {
                        if (targetObject == null)
                        {
                            if (currentStatus == Status.Attacking && GetHealthFactor() < 0.3f)
                            {
                                currentStatus = Status.Leaving;
                            }
                            else if (GetFishInRadius().Where(fish => !IsRelative(fish) && fish.targetObject == gameObject).ToArray().Length > 0)
                            {
                                targetObject = GetFishInRadius().Where(fish => !IsRelative(fish) && fish.targetObject == gameObject).ToArray().PickRandom().gameObject;
                                currentStatus = Status.Attacking;
                            }
                            else if (GetFishFoodsInRadius().Length > 0)
                            {
                                targetObject = GetFishFoodsInRadius().PickRandom().gameObject;
                                currentStatus = Status.Attacking;
                            }
                            else
                            {
                                idleDirection = new Vector2[] { Vector2.right, Vector2.left }.PickRandom();
                                currentStatus = Status.Idle;
                            }
                        }
                        break;
                    }

            }
            if (currentStatus == Status.Leaving && GetFishInRadius().Length < 0)
            {
                currentStatus = Status.Idle;
            }
            if (InWater())
            {
                var water = GetWater();
                if (water.transform.root.GetComponent<Aquarium>())
                {
                    needDrowning = false;
                }
                else
                {
                    needDrowning = (transform.position.y > water.GetGlobalSurfaceLevel() + targetY) ? true : false;
                }
            }

        }
        private float GetHealthFactor()
        {
            float healthFactor = health / maxHealth;
            return healthFactor;
        }
        private float GetStrength()
        {
            return attackDamage * GetHealthFactor();
        }
        private bool IsRelative(FishBehaviour fishBehaviour)
        {
            if (fishBehaviour.name == gameObject.name)
            {
                return true;
            }
            if (genus != "")
            {
                if (fishBehaviour.genus == genus)
                {
                    return true;
                }
            }
            return false;
        }
        private void OnCollisionStay2D(Collision2D collision)
        {
            pressure = collision.GetAverageImpulse();
            if (currentStatus == Status.Idle)
            {
                var direction = collision.GetContact(0).normal;
                idleDirection = direction;
            }
        }
        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (InWater())
            {
                if (collision.gameObject.TryGetComponent<FishBehaviour>(out FishBehaviour fishBehaviour) && targetObject == collision.gameObject)
                {
                    switch (currentType)
                    {
                        case Type.Predator:
                            {
                                if (!IsRelative(fishBehaviour))
                                {
                                    Attack(fishBehaviour);
                                }
                                break;
                            }
                        case Type.Hermit:
                            {
                                Attack(fishBehaviour);
                                break;
                            }
                        case Type.Vegetable:
                            {
                                break;
                            }
                        case Type.DefendingVegetable:
                            {
                                if (fishBehaviour.targetObject == gameObject)
                                {
                                    Attack(fishBehaviour);
                                }
                                break;
                            }
                    }
                }
                else if (collision.gameObject.TryGetComponent<FishFood>(out FishFood fishFood))
                {
                    if (!fishFood.fake)
                    {
                        Eat(fishFood);
                    }
                }
                else if (currentStatus == Status.Idle)
                {
                    var direction = collision.GetContact(0).normal;
                    idleDirection = direction;
                }
            }
            else
            {
                if (currentStatus != Status.Dead)
                {
                    var contact = collision.GetContact(0);
                    rigidbody.AddForce((contact.normal + new Vector2[] { Vector2.right, Vector2.left }.PickRandom()) * speed * speedMultiplier * Time.deltaTime * 15);
                }
            }
        }
        private void Eat(FishFood fishFood)
        {
            health = fishFood.foodCost + health > maxHealth ? maxHealth : fishFood.foodCost + health;
            fishFood.gameObject.Destroy();
        }
        private void Flip()
        {
            spriteRenderer.flipX = rigidbody.velocity.x > 0 ? false : true;
            physicalBehaviour.RefreshOutline();
        }
        private void Death()
        {
            physicalBehaviour.Properties = physicalBehaviour.Properties.ShallowClone();
            physicalBehaviour.Properties.Buoyancy = 0.8f;
            health = 0;
            currentStatus = Status.Dead;
        }
        private void Attack(FishBehaviour fishBehaviour)
        {
            if (currentStatus == Status.Attacking)
            {
                fishBehaviour.health -= GetStrength();
                health = GetStrength() + health > maxHealth ? maxHealth : GetStrength() + health;
                fishBehaviour.rigidbody.AddForce(Utility.GetDirection(gameObject.transform.position, fishBehaviour.transform.position) / 3, ForceMode2D.Impulse);
                if (fishBehaviour.health <= 0)
                {
                    targetObject = null;
                    fishBehaviour.killedByFish = true;
                    fishBehaviour.Death();
                    currentStatus = Status.Idle;
                }
            }
        }
        public void Stabbed(Stabbing stabbing) => Death();
        public void Shot(Shot shot) => Death();

        public class FishStatusBehaviour : MonoBehaviour
        {
            public GameObject bar;
            public FishBehaviour fishBehaviour;
            private Vector2 minPosition = new Vector2(-0.125f, 0);
            private Vector2 maxPosition = new Vector2(0, 0);
            private Vector2 minScale = new Vector2(0, 0.0286f);
            private Vector2 maxScale = new Vector2(0.27f, 0.0286f);
            private void Update()
            {
                bar.transform.localPosition = Vector2.Lerp(minPosition, maxPosition, fishBehaviour.GetHealthFactor());
                bar.transform.localScale = Vector2.Lerp(minScale, maxScale, fishBehaviour.GetHealthFactor());
            }
            public static GameObject GetPrefab()
            {
                return ModAPI.FindSpawnable("Human").Prefab.transform.Find("Head").gameObject.GetComponent<LimbBehaviour>().LimbStatus;
            }
        }
    }
    #endregion
}

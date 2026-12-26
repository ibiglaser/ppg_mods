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
using Ad01;
using Utility01;
using System.Linq;
using UnityEngine.Rendering;
using UnityEditor;
using UnityEngine.UI.Extensions;

namespace Punch
{
    public class Mod
    {
        public static Sprite empty;
        public static AudioClip laser = ModAPI.LoadSound("Sounds/laser.mp3");
        public static bool newSystem = true;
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
            Utility.ModMetaCache();
            if (Utility.IsFolderExists(@"Mods\\01STUDIO\\" + "Combat Mod"))
            {
                if (PlayerPrefs.GetInt("CmUpd1", 0) <= 0)
                {
                    DialogBox shredderUpdate = (DialogBox)null;
                    shredderUpdate = DialogBoxManager.Dialog("<size=120%><align=\"center\">Combat Mod - <color=\"red\">NEW<color=\"white\"> UPDATE\n<size=100%><align=\"left\">" +
                        "\n" + Utility.GetTranslatedString("We've prepared updates, the only thing we ask is that you watch a video about it. \nThat way you can support us for future developments!", "Мы подготовили обновления, единственное что мы просим, это посмотреть видео об этом.\nТак вы сможете поддержать нас для будущих разработок!"), new DialogButton[]
                        {
                            new DialogButton("Watch video", false, () => Utility.OpenLink("https://www.youtube.com/watch?v=uP1hut1dN-4&list=PLuuCEOD0AqN6mD0ypBf-KRd0p5eHHL3kF")),
                            new DialogButton("Discord Server", false, () => Utility.OpenLink("https://discord.gg/tUvF8jmbWm")),
                            new DialogButton("Patreon and Boosty", false, () => Utility.OpenLink("https://01studio.ru/donate")),
                            new DialogButton("Close", true, () => PlayerPrefs.SetInt("CmUpd1", 1))
                        });
                }
            }
            Ad.ShowAd(new Ad.Settings("Combat Mod", "https://youtu.be/XcK95orvtks", true, Utility.GetTranslatedString("We spent a lot of time to create this mod and the trailer, so please appreciate the trailer :D", "Мы потратили кучу времени для создания этого мода и трейлера, поэтому просим вас оценить трейлер :D"), Utility.GetTranslatedString("We would be very happy if you would support us or just join the discord server and subscribe to our youtube!", "Мы были бы очень рады если бы вы поддержали нас или просто присоединились к дискорд серверу и подписались на наш ютуб!")));

            var humanPrefab = ModAPI.FindSpawnable("Human").Prefab;
            humanPrefab.transform.Find("FrontArm/LowerArmFront").gameObject.AddComponent<SmartPunchArm>();
            humanPrefab.transform.Find("BackArm/LowerArm").gameObject.AddComponent<SmartPunchArm>();

            var androidPrefab = ModAPI.FindSpawnable("Android").Prefab;
            androidPrefab.transform.Find("FrontArm/LowerArmFront").gameObject.AddComponent<SmartPunchArm>();
            androidPrefab.transform.Find("BackArm/LowerArm").gameObject.AddComponent<SmartPunchArm>();
            newSystem = PlayerPrefs.GetInt("combatModSys", 1) == 1 ? true : false;
            empty = Utility.LoadSprite("Sprites/empty.png");
        }
        public static void Main()
        {
            var categoryThumb = ModAPI.LoadSprite("Sprites/Category.png");
            categoryThumb.texture.filterMode = FilterMode.Trilinear;
            RegisterCategory("Combat Mod", "", categoryThumb);
            ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
                NameOverride = "Black Belt",
                DescriptionOverride = "Makes the holder a karate master",
                CategoryOverride = ModAPI.FindCategory("Combat Mod"),
                ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Black Belt.png"),
                AfterSpawn = (Instance) =>
                {
                    Instance.GetOrAddComponent<BlackBelt>();
                    Instance.SetSprite(ModAPI.LoadSprite("Sprites/Black Belt.png"), true, "Default", 1);
                }
            });
            ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Rod"),
                NameOverride = "Life Stealer Belt",
                DescriptionOverride = "Reference",
                CategoryOverride = ModAPI.FindCategory("Combat Mod"),
                ThumbnailOverride = ModAPI.LoadSprite("Thumbs/lifesteal0.png"),
                AfterSpawn = (Instance) =>
                {
                    var lifeSteal = Instance.GetOrAddComponent<LifeStealBelt>();
                    Instance.SetSprite(ModAPI.LoadSprite("Sprites/lifesteal0.png"), true, "Default", 1);
                    lifeSteal.sprites = new Sprite[]
                    {
                        ModAPI.LoadSprite("Sprites/lifesteal0.png"),
                        ModAPI.LoadSprite("Sprites/lifesteal1.png")
                    };
                }
            });
            ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Rod"),
                NameOverride = "Bone Breaker Belt",
                DescriptionOverride = "Allows the holder to break bones using punches",
                CategoryOverride = ModAPI.FindCategory("Combat Mod"),
                ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Bone Breaker Belt.png"),
                AfterSpawn = (Instance) =>
                {
                    Instance.GetOrAddComponent<BoneBreakerBelt>();
                    Instance.SetSprite(ModAPI.LoadSprite("Sprites/Bone Breaker Belt.png"), true, "Default", 1);
                }
            });
            ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Rod"),
                NameOverride = "Distinct Mask",
                DescriptionOverride = "MADNESS",
                CategoryOverride = ModAPI.FindCategory("Combat Mod"),
                ThumbnailOverride = ModAPI.LoadSprite("Thumbs/sleepwalker.png"),
                AfterSpawn = (Instance) =>
                {
                    var eye = Utility.CreateChildObject("eye", Instance.transform);
                    Utility.SetPositionWithOffSet(eye.transform, Instance.transform);
                    eye.SetSprite(ModAPI.LoadSprite("Sprites/sleepwalker_eye.png"), false, "Default", 2);
                    var eyeRenderer = eye.GetComponent<SpriteRenderer>();
                    eyeRenderer.material = ModAPI.FindMaterial("VeryBright");
                    var mask = Instance.GetOrAddComponent<Distinctmask>();
                    mask.eyeRenderer = eyeRenderer;
                    Instance.SetSprite(ModAPI.LoadSprite("Sprites/sleepwalker.png"), true, "Default", 1);
                }
            });
            ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
                NameOverride = "Kamikaze belt",
                DescriptionOverride = "boooom",
                CategoryOverride = ModAPI.FindCategory("Combat Mod"),
                ThumbnailOverride = ModAPI.LoadSprite("Thumbs/kamikaze.png"),
                AfterSpawn = (Instance) =>
                {
                    Instance.GetOrAddComponent<Kamikazebelt>();
                    Instance.SetSprite(ModAPI.LoadSprite("Sprites/kamikaze.png"), true, "Default", 1);
                }
            });
            ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
                NameOverride = "Healer Belt",
                DescriptionOverride = "Allows the holder to heal someone he beats",
                CategoryOverride = ModAPI.FindCategory("Combat Mod"),
                ThumbnailOverride = ModAPI.LoadSprite("Thumbs/healBelt.png"),
                AfterSpawn = (Instance) =>
                {
                    Instance.GetOrAddComponent<HealerBelt>();
                    Instance.SetSprite(ModAPI.LoadSprite("Sprites/healBelt.png"), true, "Default", 1);
                }
            });
            ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Rod"),
                NameOverride = "Decimator Glove",
                DescriptionOverride = "Allows you to disintegrate body parts if you apply force",
                CategoryOverride = ModAPI.FindCategory("Combat Mod"),
                ThumbnailOverride = ModAPI.LoadSprite("Thumbs/decimator_glove.png"),
                AfterSpawn = (Instance) =>
                {
                    Instance.SetSprite(ModAPI.LoadSprite("Sprites/decimator_glove.png"), true, "Default", 1);
                    var glow = Utility.CreateChildObject("Glow", Instance.transform);
                    glow.SetSprite(ModAPI.LoadSprite("Sprites/decimator_glow.png"), true, "Default", 2);
                    var spriteRenderer = glow.GetComponent<SpriteRenderer>();
                    spriteRenderer.material = ModAPI.FindMaterial("VeryBright");
                    spriteRenderer.color = new Color(0.0649f, 0.1292f, 0.1698f, 0.3686f);
                    Utility.SetPositionWithOffSet(glow.transform, Instance.transform);
                    var decimatorGlove = Instance.GetOrAddComponent<DecimatorGlove>();
                    decimatorGlove.glowSpriteRenderer = spriteRenderer;
                }
            });
            ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Rod"),
                NameOverride = "Stunner Glove",
                DescriptionOverride = "Allows you to disintegrate body parts if you apply force",
                CategoryOverride = ModAPI.FindCategory("Combat Mod"),
                ThumbnailOverride = ModAPI.LoadSprite("Thumbs/stunner_glove.png"),
                AfterSpawn = (Instance) =>
                {
                    Instance.SetSprite(ModAPI.LoadSprite("Sprites/stunner_glove.png"), true, "Default", 1);
                    var stunnerGlove = Instance.GetOrAddComponent<StunnerGlove>();
                }
            });
            ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
                NameOverride = "Ion Glove",
                DescriptionOverride = "",
                CategoryOverride = ModAPI.FindCategory("Combat Mod"),
                ThumbnailOverride = ModAPI.LoadSprite("Thumbs/ionglove.png"),
                AfterSpawn = (Instance) =>
                {
                    Instance.SetSprite(ModAPI.LoadSprite("Sprites/ionglove.png"), true, "Default", 1);
                    var glow = Utility.CreateChildObject("Glow", Instance.transform);
                    glow.SetSprite(ModAPI.LoadSprite("Sprites/ionglow.png"), true, "Default", 2);
                    var spriteRenderer = glow.GetComponent<SpriteRenderer>();
                    spriteRenderer.material = ModAPI.FindMaterial("VeryBright");
                    spriteRenderer.color = new Color(0.2638f, 0.9915f, 0f, 0.0196f);
                    Utility.SetPositionWithOffSet(glow.transform, Instance.transform);
                    var ionGlove = Instance.GetOrAddComponent<IonGlove>();
                    ionGlove.glowSpriteRenderer = spriteRenderer;
                }
            });
            ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Stormbaan"),
                NameOverride = "Storm Glove",
                DescriptionOverride = "",
                CategoryOverride = ModAPI.FindCategory("Combat Mod"),
                ThumbnailOverride = ModAPI.LoadSprite("Thumbs/stormglove.png"),
                AfterSpawn = (Instance) =>
                {
                    Instance.SetSprite(ModAPI.LoadSprite("Sprites/stormglove.png"), true, "Default", 1);
                    Instance.GetOrAddComponent<StormGlove>();
                }
            });
            ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Freezeray"),
                NameOverride = "Freezeray Glove",
                DescriptionOverride = "",
                CategoryOverride = ModAPI.FindCategory("Combat Mod"),
                ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Frezeglove.png"),
                AfterSpawn = (Instance) =>
                {
                    Instance.transform.Find("lichtjes").gameObject.SetActive(false);
                    var barrelPosition = Instance.transform.Find("Barrel").transform.localPosition;
                    barrelPosition.x = 0.105f;
                    barrelPosition.y = -0.0039f;
                    Instance.transform.Find("Barrel").transform.localPosition = barrelPosition;
                    Instance.transform.Find("Fire").transform.localPosition = barrelPosition;
                    Instance.SetSprite(ModAPI.LoadSprite("Sprites/Frezeglove.png"), true, "Default", 1);
                    Instance.GetOrAddComponent<FreezerayGlove>();
                    Instance.GetComponent<DamagableMachineryBehaviour>().GameObjectsToToggle = null;
                }
            });
            ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Heatray"),
                NameOverride = "Heatray Glove",
                DescriptionOverride = "",
                CategoryOverride = ModAPI.FindCategory("Combat Mod"),
                ThumbnailOverride = ModAPI.LoadSprite("Thumbs/hotglove.png"),
                AfterSpawn = (Instance) =>
                {
                    Instance.transform.Find("lichtjes").gameObject.SetActive(false);
                    var barrelPosition = Instance.transform.Find("Barrel").transform.localPosition;
                    barrelPosition.x = 0.145f;
                    barrelPosition.y = -0.026f;
                    Instance.transform.Find("Barrel").transform.localPosition = barrelPosition;
                    Instance.transform.Find("Fire").transform.localPosition = barrelPosition;
                    Instance.SetSprite(ModAPI.LoadSprite("Sprites/hotglove.png"), true, "Default", 1);

                    var glow = Utility.CreateChildObject("Glow", Instance.transform);
                    glow.SetSprite(ModAPI.LoadSprite("Sprites/hotgloveglow.png"), true, "Default", 2);
                    var spriteRenderer = glow.GetComponent<SpriteRenderer>();
                    spriteRenderer.material = ModAPI.FindMaterial("VeryBright");
                    spriteRenderer.color = new Color(1f, 0.2157f, 0f, 0.0196f);
                    Utility.SetPositionWithOffSet(glow.transform, Instance.transform);
                    Instance.GetOrAddComponent<HeatrayGlove>();
                    Instance.GetComponent<DamagableMachineryBehaviour>().GameObjectsToToggle = null;
                }
            });
            ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Pulse Drum"),
                NameOverride = "Pulse Glove",
                DescriptionOverride = "",
                CategoryOverride = ModAPI.FindCategory("Combat Mod"),
                ThumbnailOverride = ModAPI.LoadSprite("Thumbs/pulseglove.png"),
                AfterSpawn = (Instance) =>
                {
                    Instance.SetSprite(ModAPI.LoadSprite("Sprites/pulseglove.png"), true, "Default", 1);
                    Instance.GetOrAddComponent<PulseGlove>();
                }
            });
            ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Archelix Caster"),
                NameOverride = "Archelix Caster Glove",
                DescriptionOverride = "",
                CategoryOverride = ModAPI.FindCategory("Combat Mod"),
                ThumbnailOverride = ModAPI.LoadSprite("Thumbs/archelixglove.png"),
                AfterSpawn = (Instance) =>
                {
                    Instance.SetSprite(ModAPI.LoadSprite("Sprites/archelixglove.png"), true, "Default", 1);
                    var archelixCasterGlove = Instance.GetOrAddComponent<ArchelixCasterGlove>();
                }
            });
            ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Rod"),
                NameOverride = "Laser Glove",
                DescriptionOverride = "",
                CategoryOverride = ModAPI.FindCategory("Combat Mod"),
                ThumbnailOverride = ModAPI.LoadSprite("Thumbs/laser_glove.png"),
                AfterSpawn = (Instance) =>
                {
                    GameObject heatray = UnityEngine.GameObject.Instantiate<GameObject>(ModAPI.FindSpawnable("Heatray").Prefab);
                    Transform heatraytransform = heatray.transform;
                    foreach (SpriteRenderer sprite in heatray.GetComponentsInChildren<SpriteRenderer>())
                    {
                        sprite.forceRenderingOff = true;
                    }
                    foreach (BoxCollider2D box in heatray.GetComponentsInChildren<BoxCollider2D>())
                    {
                        box.size = new Vector2(0, 0);
                    }
                    foreach (ParticleSystemRenderer render in heatray.GetComponentsInChildren<ParticleSystemRenderer>())
                    {
                        render.material.color *= 0.91f;
                    }
                    foreach (LineRenderer line in heatray.GetComponentsInChildren<LineRenderer>())
                    {
                        line.SetColors(new Color(0.3f, 0, 0), new Color(0.3f, 0, 0));
                    }
                    heatray.GetComponent<Rigidbody2D>().simulated = false;
                    heatraytransform.SetParent(Instance.transform);
                    heatraytransform.localScale = new Vector3(0.15f, 0.15f, 1);
                    heatraytransform.localRotation = Quaternion.identity;
                    heatraytransform.localPosition = new Vector3(0.027f, 0.044f, 0);
                    heatray.GetOrAddComponent<LaserRayBeh>();
                    heatray.GetComponent<PhysicalBehaviour>().Selectable = false;
                    heatray.GetComponent<PhysicalBehaviour>().beingHeldByGripper = true;
                    GameObject.Destroy(heatray.GetComponent<DamagableMachineryBehaviour>());
                    FixedJoint2D fixedJoint2D = heatray.GetOrAddComponent<FixedJoint2D>();
                    fixedJoint2D.connectedBody = Instance.GetComponent<Rigidbody2D>();
                    fixedJoint2D.breakForce = float.PositiveInfinity;
                    fixedJoint2D.breakTorque = float.PositiveInfinity;
                    Instance.SetSprite(ModAPI.LoadSprite("Sprites/laser_glove.png"), true, "Default", 1);
                    Instance.GetOrAddComponent<LaserGlove>();
                }
            });
            ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Accelerator"),
                NameOverride = "Accelerator Glove",
                DescriptionOverride = "",
                CategoryOverride = ModAPI.FindCategory("Combat Mod"),
                ThumbnailOverride = ModAPI.LoadSprite("Thumbs/acceleratorglove.png"),
                AfterSpawn = (Instance) =>
                {
                    Instance.SetSprite(ModAPI.LoadSprite("Sprites/acceleratorglove.png"), true, "Default", 1);
                    var acceleratorGlove = Instance.GetOrAddComponent<AcceleratorGlove>();
                }
            });
            ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
                NameOverride = "Limb Crusher Glove",
                DescriptionOverride = "",
                CategoryOverride = ModAPI.FindCategory("Combat Mod"),
                ThumbnailOverride = ModAPI.LoadSprite("Thumbs/limbcrush.png"),
                AfterSpawn = (Instance) =>
                {
                    Instance.SetSprite(ModAPI.LoadSprite("Sprites/limbcrush.png"), true, "Default", 1);
                    var limbCrusherGlove = Instance.GetOrAddComponent<LimbCrusherGlove>();
                }
            });
            ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Rod"),
                NameOverride = "Fire Helmet",
                DescriptionOverride = "",
                CategoryOverride = ModAPI.FindCategory("Combat Mod"),
                ThumbnailOverride = ModAPI.LoadSprite("Thumbs/firehelment.png"),
                AfterSpawn = (Instance) =>
                {
                    Instance.SetSprite(ModAPI.LoadSprite("Sprites/firehelment.png"), true, "Default", 1);
                    var fireHelmet = Instance.GetOrAddComponent<FireHelmet>();
                }
            });
            ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Red Barrel"),
                NameOverride = "Jetpack",
                DescriptionOverride = "",
                CategoryOverride = ModAPI.FindCategory("Combat Mod"),
                ThumbnailOverride = ModAPI.LoadSprite("Thumbs/jetpack.png"),
                AfterSpawn = (Instance) =>
                {
                    Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.12f;
                    Instance.SetSprite(ModAPI.LoadSprite("Sprites/jetpack.png"), true, "Default", 1);
                    var jetpack = Instance.GetOrAddComponent<Jetpack>();
                    var flame = Utility.CreateChildObject(ModAPI.FindSpawnable("Ion Thruster").Prefab.transform.Find("Flame").gameObject, Instance.transform);
                    Utility.SetPositionWithOffSet(flame.transform, Instance.transform);
                    var particleSystems = Instance.GetComponentsInChildren<ParticleSystem>();
                    foreach (var particleSystem in particleSystems)
                    {
                        var mainModule = particleSystem.main;
                        mainModule.startColor = new Color(1f, 0.6676f, 0f, 1f);
                    }
                    jetpack.particleSystems = particleSystems;
                    jetpack.audioSource = Instance.AddComponent<AudioSource>();
                    jetpack.audioSource.spatialBlend = 1;
                    jetpack.audioSource.maxDistance = 100f;
                    jetpack.audioSource.minDistance = 10f;
                    jetpack.audioSource.clip = ModAPI.LoadSound("Sounds/jetpack.wav");
                    jetpack.audioSource.loop = true;
                }
            });
            ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Rod"),
                NameOverride = "Harpoon",
                DescriptionOverride = "",
                CategoryOverride = ModAPI.FindCategory("Combat Mod"),
                ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Garpun.png"),
                AfterSpawn = (Instance) =>
                {
                    var physBeh = Instance.GetComponent<PhysicalBehaviour>();
                    physBeh.TrueInitialMass = 0.5f;
                    physBeh.HoldingPositions = new Vector3[] { new Vector3(-0.2f, 0, 0) };
                    Instance.SetSprite(Utility.LoadSprite("Sprites/Garpun.png"), true, "Default", 1);
                    var arrow = Utility.CreateChildObject("arrow", Instance.transform);
                    Utility.SetPositionWithOffSet(arrow.transform, Instance.transform);
                    arrow.SetSprite(Utility.LoadSprite("Sprites/GArrow.png"), true);
                    arrow.InitializePhysicalComponent();
                    var harpoon = Instance.GetOrAddComponent<Harpoon>();
                    harpoon.arrow = arrow;
                    harpoon.FixSpriteArrow();
                    var arrowPhysicalBehaviour = arrow.GetComponent<PhysicalBehaviour>();
                    arrowPhysicalBehaviour.Properties = ModAPI.FindSpawnable("Crossbow Bolt").Prefab.GetPhysicalProperties();
                    arrowPhysicalBehaviour.TrueInitialMass = 0.2f;
                    arrowPhysicalBehaviour.RecalculateMassBasedOnSize();
                    arrowPhysicalBehaviour.MaximumStabVictims = 1;
                    arrowPhysicalBehaviour.DisplayBloodDecals = false;
                    arrow.GetOrAddComponent<AudioSourceTimeScaleBehaviour>();
                    arrow.GetOrAddComponent<StickSharp>();
                }
            });
            ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Rod"),
                NameOverride = "Oxygen Tank",
                DescriptionOverride = "",
                CategoryOverride = ModAPI.FindCategory("Combat Mod"),
                ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Oxygen Tank.png"),
                AfterSpawn = (Instance) =>
                {
                    Instance.SetSprite(Utility.LoadSprite("Sprites/Oxygen Tank.png"), true, "Default", 1);
                    var baloon = Instance.GetOrAddComponent<OxygenTank>();
                    var line = Utility.CreateChildObject("line", Instance.transform);
                    Utility.SetPositionWithOffSet(line.transform, Instance.transform);
                    line.SetSprite(Utility.LoadSprite("Sprites/Oxygen Tank Line.png"), false);
                    baloon.line = line;
                }
            });
            ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Rod"),
                NameOverride = "Advexa Glove",
                DescriptionOverride = "Sounds like a black belt in action, only customizable.",
                CategoryOverride = ModAPI.FindCategory("Combat Mod"),
                ThumbnailOverride = ModAPI.LoadSprite("Thumbs/advexa.png"),
                AfterSpawn = (Instance) =>
                {
                    Instance.SetSprite(ModAPI.LoadSprite("Sprites/advexa.png"), true, "Default", 1);
                    var advexaGlove = Instance.GetOrAddComponent<AdvexaGlove>();
                }
            });
            ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Rod"),
                NameOverride = "Alan's Gun",
                DescriptionOverride = "Weapon from the Alan Becker animation, firing paralyzing arrows.",
                CategoryOverride = ModAPI.FindCategory("Combat Mod"),
                ThumbnailOverride = ModAPI.LoadSprite("Thumbs/alan.png"),
                AfterSpawn = (Instance) =>
                {
                    Debug.Log(Utility.modPath);
                    Instance.SetSprite(Utility.LoadSprite("Sprites/alan/Weapon.png"));
                    var alanGun = Instance.GetOrAddComponent<AlanGun>();
                    alanGun.boltSprite = Utility.LoadSprite("Sprites/alan/Bolt.png");
                    alanGun.audioClip = ModAPI.LoadSound("Sounds/blaster.wav");
                }
            });
            ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Knife"),
                NameOverride = "Pseudo Destroyer Limb",
                DescriptionOverride = "Removes human limbs without consequence, people without heads, or maybe legs without a torso?",
                CategoryOverride = ModAPI.FindCategory("Combat Mod"),
                ThumbnailOverride = ModAPI.LoadSprite("Thumbs/pdlSyringe.png"),
                AfterSpawn = (Instance) =>
                {
                    var phys = Instance.GetPhysicalBehaviour();
                    var newProperties = ScriptableObject.Instantiate(ModAPI.FindSpawnable("Empty Syringe").Prefab.GetPhysicalProperties());
                    phys.Properties = newProperties;
                    phys.Properties.name = "Pseudo Destroyer Limb";
                    phys.Properties.SharpAxes[0].LowerLimit = 0.2f;
                    phys.Properties.SharpAxes[0].UpperLimit = 0.4f;
                    Instance.SetSprite(Utility.LoadSprite("Sprites/pdlSyringe.png"));
                    phys.RecalculateMassBasedOnSize();
                    phys.MaximumStabVictims = 1;
                    Instance.GetOrAddComponent<PseudoDestroyerLimb>();
                    phys.DisplayBloodDecals = false;
                }
            });
            var buttonsSprites = new Sprite[]
            {
                Utility.LoadSprite("Thumbs/patreon.png"),
                Utility.LoadSprite("Thumbs/boosty.png"),
                Utility.LoadSprite("Thumbs/discord.png"),
                Utility.LoadSprite("Thumbs/yt.png"),
                Utility.LoadSprite("Thumbs/switchsys.png")
            };
            foreach (var sprite in buttonsSprites)
            {
                sprite.texture.filterMode = FilterMode.Trilinear;
            }
            Utility.AddButtonInCatalog("Patreon", "", "Combat Mod", buttonsSprites[0], 0, () => Utility.OpenLink("https://www.patreon.com/01STUDIO"));
            Utility.AddButtonInCatalog("Boosty", "", "Combat Mod", buttonsSprites[1], 1, () => Utility.OpenLink("https://boosty.to/dyadyushkadyadya"));
            Utility.AddButtonInCatalog("Discord", "", "Combat Mod", buttonsSprites[2], 2, () => Utility.OpenLink("https://01studio.ru/discord"));
            Utility.AddButtonInCatalog("YouTube", "", "Combat Mod", buttonsSprites[3], 3, () => Utility.OpenLink("https://youtu.be/XcK95orvtks"));
            Utility.AddButtonInCatalog("Switch combat system", "", "Combat Mod", buttonsSprites[4], 4, () =>
            {
                PlayerPrefs.SetInt("combatModSys", PlayerPrefs.GetInt("combatModSys", 1) == 1 ? 0 : 1);
                newSystem = PlayerPrefs.GetInt("combatModSys", 1) == 1 ? true : false;
                ModAPI.Notify("Current combat system: " + (newSystem ? "Combat Mod" : "Original"));
            });
        }
    }
    #region AttachmentLogic
    public class OxygenTank : AttachmentAttribute
    {
        public PhysicalBehaviour physicalBehaviour;
        public GameObject line;
        public float targetOxygenStorageInSeconds = 20;
        public float oxygenStorageInSeconds;
        [Range(0, 1)]
        public float procentStorage;
        private SpriteRenderer lineOxygenRenderer;
        private SpriteRenderer balloonRenderer;
        private void Awake()
        {
            base.attributeName = "Oxygen Tank";
            base.scale = new Vector2(1.1007f, 1.1389f);
            base.connectedAnchor = new Vector2(-0.08f, -0.25f);
            base.limbClassification = LimbClassification.UpperBody;
        }
        public override void OnInitialized()
        {
            physicalBehaviour = gameObject.GetComponent<PhysicalBehaviour>();
            physicalBehaviour.ContextMenuOptions.Buttons.Add(new ContextMenuButton("setTargetSeconds", "Set target seconds", "Set target seconds", () =>
            {
                Utils.OpenFloatInputDialog<OxygenTank>(targetOxygenStorageInSeconds, this, (call, result) =>
                {
                    targetOxygenStorageInSeconds = Math.Abs(result);
                    oxygenStorageInSeconds = targetOxygenStorageInSeconds;
                }, "Set target oxygen storage (in seconds)", "Enter seconds");
            }));
            oxygenStorageInSeconds = targetOxygenStorageInSeconds;
            balloonRenderer = gameObject.GetComponent<SpriteRenderer>();
            lineOxygenRenderer = line.GetComponent<SpriteRenderer>();
        }
        public override void OnAttach()
        {
            lineOxygenRenderer.sortingOrder = balloonRenderer.sortingOrder + 1;
            lineOxygenRenderer.sortingLayerName = balloonRenderer.sortingLayerName;
        }
        public void Update()
        {
            procentStorage = oxygenStorageInSeconds / targetOxygenStorageInSeconds;
            if (physicalBehaviour.IsUnderWater && personBehaviour != null && oxygenStorageInSeconds > 0)
            {
                oxygenStorageInSeconds -= Time.deltaTime;
                personBehaviour.OxygenLevel = 1f;
            }
            if (!physicalBehaviour.IsUnderWater && oxygenStorageInSeconds < targetOxygenStorageInSeconds)
            {
                oxygenStorageInSeconds += Time.deltaTime;
            }
            UpdateLine();
        }
        public void UpdateLine()
        {
            line.transform.localScale = Vector3.Lerp(new Vector3(1, 1, 1), new Vector3(1, 0, 1), procentStorage);
            line.transform.localPosition = Vector3.Lerp(new Vector3(0, 0, 0), new Vector3(0, 0.255f, 0), procentStorage);
        }
    }
    public class AttachmentAttribute : MonoBehaviour
    {
        public string attributeName;
        [SkipSerialisation]
        public bool attached;
        public LimbClassification limbClassification;
        public Vector2 offsetPosition;
        public Vector3 offsetRotation;
        public Vector2 scale;
        public PersonBehaviour personBehaviour;
        public FixedJoint2D fixedJoint;
        public Vector2 connectedAnchor;
        private SmartPunchArm[] smartPunchArms;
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
            Debug.Log("START EBANIY");
            Debug.Log(gameObject.GetComponent<PhysicalBehaviour>());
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
            smartPunchArms = rigidbody.transform.root.GetComponentsInChildren<SmartPunchArm>();
            if (limbClassification != LimbClassification.LowerArm)
            {
                foreach (var punchedArm in smartPunchArms)
                {
                    punchedArm.Actions += Effect;
                    punchedArm.OnDestroyLimb += Detach;
                }
            }
            else
            {
                var smartPunchArm = rigidbody.gameObject.GetComponent<SmartPunchArm>();
                smartPunchArm.Actions += Effect;
                smartPunchArm.OnDestroyLimb += Detach;
            }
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
        public virtual void Effect(Collision2D collision2D)
        {
        }
        public virtual void OnAttach()
        {
        }
        public virtual void OnDetach()
        {
        }
        private void Detach()
        {
            if (personBehaviour != null)
            {
                OnDetach();
            }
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
                foreach (var punchedArm in smartPunchArms)
                {
                    if (punchedArm != null)
                    {
                        punchedArm.Actions -= Effect;
                        punchedArm.OnDestroyLimb -= Detach;
                    }
                }
            }
            fixedJoint = null;
            smartPunchArms = null;
        }
        private void OnDestroy()
        {
            AttachemntsUtils.attachmentAttributes.Remove(this);
            Detach();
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
    #region SmartPunchArm
    public class SmartPunchArm : MonoBehaviour
    {
        public float ImpactForceThreshold = 0.2f;
        private Rigidbody2D rigidbody2D;
        public bool debug = true;
        public Action<Collision2D> Actions;
        public Action OnDestroyLimb;
        private void Start()
        {
            rigidbody2D = gameObject.GetComponent<Rigidbody2D>();
        }
        private void OnDestroy()
        {
            try
            {
                OnDestroyLimb.Invoke();
            }
            catch { }
        }
        private void OnCollisionEnter2D(Collision2D coll)
        {
            ContactPoint2D[] contacts = coll.contacts;
            var averageImpact = Utils.GetAverageImpulse(contacts, contacts.Length);
            if (debug)
            {
                Debug.Log(averageImpact);
            }
            if (averageImpact > ImpactForceThreshold)
            {
                if (coll.gameObject.TryGetComponent<LimbBehaviour>(out LimbBehaviour limb))
                {
                    try
                    {
                        Actions.Invoke(coll);
                    }
                    catch { }
                    if (limb.Numbness < 0.3f && Mod.newSystem)
                    {
                        if (limb.IsAndroid)
                        {
                            averageImpact *= 2;
                        }
                        switch (limb.RoughClassification)
                        {
                            case LimbBehaviour.BodyPart.Head:
                                {
                                    if (!limb.IsAndroid)
                                    {
                                        if (averageImpact > 2.4f)
                                        {
                                            limb.Person.BrainDamaged = true;
                                        }
                                        coll.rigidbody.velocity = rigidbody2D.velocity * 4;
                                    }
                                    break;
                                }
                            case LimbBehaviour.BodyPart.Torso:
                                {
                                    if (limb.IsAndroid)
                                    {
                                        coll.rigidbody.velocity = rigidbody2D.velocity * 3;
                                    }
                                    else
                                    {
                                        coll.rigidbody.velocity = rigidbody2D.velocity * 2;
                                    }
                                    break;
                                }
                            case LimbBehaviour.BodyPart.Legs:
                                {
                                    if (!limb.IsAndroid)
                                    {
                                        if (averageImpact > 2.1f)
                                        {
                                            if (UnityEngine.Random.Range(0, 6) == 5)
                                            {
                                                limb.BreakBone();
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (averageImpact > 3.1f)
                                        {
                                            if (UnityEngine.Random.Range(0, 7) == 5)
                                            {
                                                limb.BreakBone();
                                            }
                                        }
                                    }
                                    break;
                                }
                            case LimbBehaviour.BodyPart.Arms:
                                {
                                    if (!limb.IsAndroid)
                                    {
                                        if (averageImpact > 2.4f)
                                        {
                                            if (UnityEngine.Random.Range(0, 7) == 5)
                                            {
                                                limb.BreakBone();
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (averageImpact > 3.4f)
                                        {
                                            if (UnityEngine.Random.Range(0, 8) == 5)
                                            {
                                                limb.BreakBone();
                                            }
                                        }
                                    }
                                    break;
                                }
                        }
                        limb.Health -= 5 * averageImpact;
                        if (!limb.IsAndroid)
                        {
                            limb.SkinMaterialHandler.AddDamagePoint(DamageType.Blunt, coll.GetContact(0).point, averageImpact * 20);
                        }
                        else
                        {
                            limb.SkinMaterialHandler.AddDamagePoint(DamageType.Blunt, coll.GetContact(0).point, averageImpact * 8);
                        }
                        ModAPI.CreateParticleEffect("Vapor", coll.GetContact(0).point);
                    }
                }
            }
        }
    }
    #endregion
    #region Attachments
    public class Harpoon : MonoBehaviour
    {
        public FixedJoint2D fixedJoint;
        public DistanceJoint2D distanceJoint;
        public GameObject arrow;
        public Rigidbody2D arrowRigidbody;
        public enum StatusArrow
        {
            Pushed,
            Pulling,
            Attached
        }
        [SkipSerialisation]
        public StatusArrow currentStatusArrow = StatusArrow.Attached;
        [SkipSerialisation]
        public Vector3 configureAnchor = new Vector3(-0.55f, -0.08f, 0);
        [SkipSerialisation]
        public Vector3 configureRopeAnchor = new Vector3(0.6f, 0.08f, 0);
        [SkipSerialisation]
        public Vector3 configureRopeConnectedAnchor = new Vector3(-0.3f, 0, 0);
        [SkipSerialisation]
        private RopeBehaviour ropeBehaviour;
        public float targetDistance = 15;
        public float power = 0.3f;
        private void Start()
        {
            arrowRigidbody = arrow.GetComponent<Rigidbody2D>();
            AttachArrow();
            var physicalBehaviour = gameObject.GetComponent<PhysicalBehaviour>();
            physicalBehaviour.ContextMenuOptions.Buttons.Add(new ContextMenuButton("setTargetDistance", "Set target distance", "Set target distance", () =>
            {
                Utils.OpenFloatInputDialog<Harpoon>(targetDistance, this, (call, result) =>
                {
                    targetDistance = Math.Abs(result) * Utils.MetersToUnits;
                }, "Set target distance (in meters)", "Enter meters");
            }));
        }
        private void Use()
        {
            switch (currentStatusArrow)
            {
                case StatusArrow.Attached:
                    {
                        PushArrow();
                        currentStatusArrow = StatusArrow.Pushed;
                        break;
                    }
                case StatusArrow.Pulling:
                    {
                        break;
                    }
                case StatusArrow.Pushed:
                    {
                        currentStatusArrow = StatusArrow.Pulling;
                        break;
                    }
            }
        }
        private void AttachArrow()
        {
            if (fixedJoint == null)
            {
                arrow.transform.rotation = gameObject.transform.rotation;
                fixedJoint = gameObject.AddComponent<FixedJoint2D>();
                fixedJoint.connectedBody = arrowRigidbody;
                fixedJoint.autoConfigureConnectedAnchor = false;
                fixedJoint.connectedAnchor = configureAnchor;
            }
        }
        public void FixSpriteArrow()
        {
            var harpoonSpriteRenderer = gameObject.GetComponent<SpriteRenderer>();
            var arrowSpriteRenderer = arrow.GetComponent<SpriteRenderer>();
            arrowSpriteRenderer.sortingOrder = harpoonSpriteRenderer.sortingOrder - 1;
            arrowSpriteRenderer.sortingLayerName = harpoonSpriteRenderer.sortingLayerName;
        }
        private void Update()
        {
            if (currentStatusArrow == StatusArrow.Pulling && distanceJoint.distance > 1)
            {
                distanceJoint.distance = distanceJoint.distance - Time.deltaTime * 6;
                if (distanceJoint.distance <= 1)
                {
                    distanceJoint.Destroy();
                    ropeBehaviour.Destroy();
                    currentStatusArrow = StatusArrow.Attached;
                    AttachArrow();
                }
            }
        }
        private void PushArrow()
        {
            fixedJoint.Destroy();
            Utility.IgnoreCollision(new GameObject[] { arrow, gameObject }, true);
            distanceJoint = gameObject.AddComponent<DistanceJoint2D>();
            distanceJoint.connectedBody = arrowRigidbody;
            distanceJoint.maxDistanceOnly = true;
            distanceJoint.enableCollision = true;
            distanceJoint.anchor = configureRopeAnchor;
            distanceJoint.connectedAnchor = configureRopeConnectedAnchor;
            distanceJoint.distance = targetDistance;



            ropeBehaviour = distanceJoint.gameObject.AddComponent<RopeBehaviour>();
            ropeBehaviour.WireColor = Color.white;
            ropeBehaviour.WireMaterial = Resources.Load<Material>("Materials/Rope");
            ropeBehaviour.WireWidth = 0.05f * transform.localScale.x;
            ropeBehaviour.typedJoint = distanceJoint;
            ropeBehaviour.Joint_Anchor = distanceJoint.anchor;
            ropeBehaviour.Joint_ConnectedAnchor = distanceJoint.connectedAnchor;

            arrowRigidbody.AddForce(transform.TransformDirection(Vector2.right) * targetDistance * transform.localScale.x * power, ForceMode2D.Impulse);
        }
    }
    public class BlackBelt : AttachmentAttribute
    {
        private Rigidbody2D rigidbody2D;
        private void Awake()
        {
            base.attributeName = "Black Belt";
            base.scale = new Vector2(0.85f, 1);
            base.limbClassification = LimbClassification.LowerBody;
        }
        public override void OnInitialized()
        {
            rigidbody2D = gameObject.GetComponent<Rigidbody2D>();
        }
        public override void Effect(Collision2D collision)
        {
            collision.rigidbody.velocity = rigidbody2D.velocity * 50f;
        }
    }
    public class Distinctmask : AttachmentAttribute
    {
        private Rigidbody2D rigidbody2D;
        public int deathcount = 0;
        public bool recoil;
        public SpriteRenderer eyeRenderer;
        public Color offColor = new Color(1, 0, 0, 0);
        public Color onColor = new Color(1, 0, 0, 0.3f);
        public float delta = 0;
        private void Awake()
        {
            base.attributeName = "Distinct Mask";
            base.scale = new Vector2(1.15f, 1.15f);
            base.limbClassification = LimbClassification.Head;
        }
        public void Update()
        {
            if (attached && delta < 1)
            {
                delta += Time.deltaTime;
            }
            else if (!attached && delta > 0)
            {
                delta -= Time.deltaTime;
            }
            eyeRenderer.color = Color.Lerp(offColor, onColor, delta);
        }
        private IEnumerator Globus()
        {
            bool aboba = true;
            while (aboba)
            {
                if (!recoil && !personBehaviour.IsAlive())
                {
                    deathcount++;
                    recoil = true;
                    if (deathcount > 2)
                    { Explode(); }
                    else
                    {
                        ModAPI.CreateParticleEffect("Spark", transform.position);
                        foreach (var limb in personBehaviour.Limbs)
                        {
                            limb.CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 1f);
                            limb.PhysicalBehaviour.Extinguish();
                        }
                    }
                }
                else if (recoil && personBehaviour.IsAlive())
                {
                    recoil = !recoil;
                }
                yield return new WaitForSeconds(1);
            }
        }
        private void Explode()
        {
            ExplosionCreator.Explode(new ExplosionCreator.ExplosionParameters
            {
                Position = transform.position,
                CreateParticlesAndSound = true,
                LargeExplosionParticles = false,
                DismemberChance = 1,
                FragmentForce = 15,
                FragmentationRayCount = 32,
                Range = 50
            });
            personBehaviour.Limbs[0].gameObject.AddComponent<DeleteAfterTime>().Life = 0.001f;
            this.gameObject.AddComponent<DeleteAfterTime>().Life = 0.001f;
        }
        public override void OnInitialized()
        {
            rigidbody2D = gameObject.GetComponent<Rigidbody2D>();
        }
        public override void OnAttach()
        {
            eyeRenderer.sortingOrder = 2;
            StartCoroutine(Globus());
        }
        public override void OnDetach()
        {
            StopAllCoroutines();
            deathcount = 0;
        }
    }
    public class Kamikazebelt : AttachmentAttribute
    {
        private Rigidbody2D rigidbody2D;
        private void Awake()
        {
            base.attributeName = "Kamikaze belt";
            base.scale = new Vector2(1f, 1f);
            base.limbClassification = LimbClassification.MiddleBody;
        }
        private IEnumerator Globus()
        {
            bool aboba = true;
            while (aboba)
            {
                if (!personBehaviour.IsAlive())
                {
                    Explode();
                }
                yield return new WaitForSeconds(1);
            }
        }
        private void Explode()
        {
            foreach (var limb in personBehaviour.Limbs)
            {
                ExplosionCreator.Explode(new ExplosionCreator.ExplosionParameters
                {
                    Position = limb.transform.position,
                    CreateParticlesAndSound = true,
                    LargeExplosionParticles = false,
                    DismemberChance = 1,
                    FragmentForce = 15,
                    FragmentationRayCount = 32,
                    Range = 50
                });
                limb.gameObject.AddComponent<DeleteAfterTime>().Life = 0.001f;
            }
            this.gameObject.AddComponent<DeleteAfterTime>().Life = 0.001f;
        }
        public override void OnInitialized()
        {
            rigidbody2D = gameObject.GetComponent<Rigidbody2D>();
        }
        public override void OnAttach()
        {
            StartCoroutine(Globus());
        }
        public override void OnDetach()
        {
            StopAllCoroutines();
        }
    }
    public class LifeStealBelt : AttachmentAttribute
    {
        public Sprite[] sprites;
        public bool hasLife;
        public SpriteRenderer spriteRenderer;
        private bool recoil;
        public void Awake()
        {
            base.attributeName = "Life Steal Belt";
            base.scale = new Vector2(0.85f, 1);
            base.limbClassification = LimbClassification.MiddleBody;
            spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
        }
        public override void OnInitialized()
        {
            UpdateSprite();
        }
        private void Use()
        {
            if (hasLife)
            {
                foreach (var limb in personBehaviour.Limbs)
                {
                    limb.CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 1f);
                }
                hasLife = !hasLife;
                UpdateSprite();
            }
        }
        public override void Effect(Collision2D collision)
        {
            if (!recoil)
            {
                foreach (var limb in collision.gameObject.GetComponent<LimbBehaviour>().Person.Limbs)
                {
                    if (!hasLife)
                    {
                        limb.gameObject.AddComponent<DesiccationLimb>();
                    }
                    else
                    {
                        limb.CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 1f);
                    }
                }
                hasLife = !hasLife;
                UpdateSprite();
                StartCoroutine(Recoil());
            }
        }
        private void UpdateSprite()
        {
            spriteRenderer.sprite = hasLife ? sprites[1] : sprites[0];
        }
        private IEnumerator Recoil()
        {
            recoil = true;
            yield return new WaitForSeconds(1);
            recoil = false;
        }
        public class DesiccationLimb : MonoBehaviour
        {
            private LimbBehaviour limbBehaviour;
            private void Start()
            {
                limbBehaviour = gameObject.GetComponent<LimbBehaviour>();
            }
            private void Update()
            {
                if (limbBehaviour.SkinMaterialHandler.AcidProgress < 1)
                {
                    limbBehaviour.SkinMaterialHandler.AcidProgress += 0.02f;
                    limbBehaviour.Health -= 0.02f;
                }
                else
                {
                    ModAPI.CreateParticleEffect("Vapor", limbBehaviour.transform.position);
                    limbBehaviour.PhysicalBehaviour.Disintegrate();
                }
            }

        }
    }
    public class HealerBelt : AttachmentAttribute
    {
        private void Awake()
        {
            base.attributeName = "Healing Belt";
            base.scale = new Vector2(0.85f, 1);
            base.limbClassification = LimbClassification.LowerBody;
        }
        public override void Effect(Collision2D collision)
        {
            foreach (var limb in collision.gameObject.GetComponent<LimbBehaviour>().Person.Limbs)
            {
                limb.CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 0.01f);
            }
        }
    }
    public class BoneBreakerBelt : AttachmentAttribute
    {
        private void Awake()
        {
            base.attributeName = "Bone Breaker Belt";
            base.scale = new Vector2(0.85f, 1);
            base.limbClassification = LimbClassification.LowerBody;
        }
        public override void Effect(Collision2D collision)
        {
            foreach (var limb in collision.gameObject.GetComponent<LimbBehaviour>().Person.Limbs)
            {
                limb.BreakBone();
            }

        }
    }
    public class DecimatorGlove : AttachmentAttribute
    {
        private bool active = true;
        private float t = 0;
        private float speed = 2f;
        public SpriteRenderer glowSpriteRenderer;
        private void Awake()
        {
            base.attributeName = "Decimator Glove";
            base.scale = new Vector2(1.1007f, 1.1389f);
            base.connectedAnchor = new Vector2(0.013f, -0.118f);
            base.offsetRotation = new Vector3(0, 0, -90);
            base.limbClassification = LimbClassification.LowerArm;
        }
        public override void Effect(Collision2D collision2D)
        {
            if (active)
            {
                ModAPI.CreateParticleEffect("Disintegration", collision2D.gameObject.transform.position);
                collision2D.gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();
            }
        }
        public override void SelfEffect(Collision2D collision2D) => Effect(collision2D);
        private void Use()
        {
            active = !active;
        }
        private void Update()
        {
            if (active && t <= 1)
            {
                t += speed * Time.deltaTime;
                var color = glowSpriteRenderer.color;
                color.a = Mathf.Lerp(0.012f, 0.1698f, t);
                glowSpriteRenderer.color = color;
            }
            else if (!active && t >= 0)
            {
                t -= speed * Time.deltaTime;
                var color = glowSpriteRenderer.color;
                color.a = Mathf.Lerp(0.012f, 0.1698f, t);
                glowSpriteRenderer.color = color;
            }
        }
    }
    public class StunnerGlove : AttachmentAttribute
    {
        private ProjectileLauncherBehaviour projectileBehaviour;
        private void Awake()
        {
            base.attributeName = "Stunner Glove";
            base.scale = new Vector2(1.1007f, 1.1389f);
            base.connectedAnchor = new Vector2(0.013f, -0.118f);
            base.offsetRotation = new Vector3(0, 0, -90);
            base.limbClassification = LimbClassification.LowerArm;
            projectileBehaviour = gameObject.AddComponent<ProjectileLauncherBehaviour>();
            projectileBehaviour.barrelDirection = Vector2.right;
            projectileBehaviour.barrelPosition = new Vector2(0, 0);
            var prefab = ModAPI.FindSpawnable("Stunner").Prefab.GetComponent<ProjectileLauncherBehaviour>();
            projectileBehaviour.projectilePrefab = prefab.projectilePrefab;
            projectileBehaviour.launchAudioSource = gameObject.AddComponent<AudioSource>();
            projectileBehaviour.launchSound = prefab.launchSound;
        }
    }
    public class IonGlove : AttachmentAttribute
    {
        private bool active = true;
        public SpriteRenderer glowSpriteRenderer;
        private ProjectileLauncherBehaviour projectileBehaviour;
        private void Awake()
        {
            base.attributeName = "Ion Glove";
            base.scale = new Vector2(1.1007f, 1.1389f);
            base.connectedAnchor = new Vector2(0.032f, -0.3f);
            base.offsetRotation = new Vector3(0, 0, -90);
            base.limbClassification = LimbClassification.LowerArm;
            projectileBehaviour = gameObject.AddComponent<ProjectileLauncherBehaviour>();
            var prefab = ModAPI.FindSpawnable("Ion Cannon").Prefab.GetComponent<ProjectileLauncherBehaviour>();
            projectileBehaviour.barrelDirection = prefab.barrelDirection;
            projectileBehaviour.barrelPosition = new Vector2(0.15f, 0);
            projectileBehaviour.projectilePrefab = prefab.projectilePrefab;
            projectileBehaviour.launchAudioSource = gameObject.AddComponent<AudioSource>();
            projectileBehaviour.launchSound = prefab.launchSound;
        }
        public override void Effect(Collision2D collision2D)
        {
            if (active)
            {
            }
        }
        public override void SelfEffect(Collision2D collision2D) => Effect(collision2D);
    }
    public class StormGlove : AttachmentAttribute
    {
        public SpriteRenderer glowSpriteRenderer;
        private void Awake()
        {
            base.attributeName = "Storm Glove";
            base.scale = new Vector3(1.1007f, 1.1389f, 1);
            base.connectedAnchor = new Vector2(0.032f, -0.218f);
            base.offsetRotation = new Vector3(0, 0, -90);
            base.limbClassification = LimbClassification.LowerArm;
        }
        public override void OnInitialized()
        {
            gameObject.GetComponent<PhysicalBehaviour>().InitialMass = 0.125f;
            gameObject.GetComponent<Rigidbody2D>().mass = 0.125f;
        }
    }
    public class FreezerayGlove : AttachmentAttribute
    {
        private void Awake()
        {
            base.attributeName = "Freezeray Glove";
            base.scale = new Vector2(1.1007f, 1.1389f);
            base.connectedAnchor = new Vector2(0.008f, -0.248f);
            base.offsetRotation = new Vector3(0, 0, -90);
            base.limbClassification = LimbClassification.LowerArm;
        }
    }
    public class HeatrayGlove : AttachmentAttribute
    {
        private void Awake()
        {
            base.attributeName = "Heatray Glove";
            base.scale = new Vector2(1.1007f, 1.1389f);
            base.connectedAnchor = new Vector2(0.035f, -0.248f);
            base.offsetRotation = new Vector3(0, 0, -90);
            base.limbClassification = LimbClassification.LowerArm;
        }
    }
    public class PulseGlove : AttachmentAttribute
    {
        private void Awake()
        {
            base.attributeName = "Pulse Glove";
            base.scale = new Vector2(1.1007f, 1.1389f);
            base.connectedAnchor = new Vector2(0.03f, -0.129f);
            base.offsetRotation = new Vector3(0, 0, -90);
            base.limbClassification = LimbClassification.LowerArm;
        }
    }
    public class LaserGlove : AttachmentAttribute
    {
        private Vector2 barrelPosition = new Vector2(0, 0.06f);
        private Vector2 barrelDirection = new Vector2(1, 0);
        private LineRenderer laser;
        private static readonly RaycastHit2D[] buffer = new RaycastHit2D[1024];
        public void Awake()
        {
            base.attributeName = "Laser Glove";
            base.scale = new Vector2(1.1007f, 1.1389f);
            base.connectedAnchor = new Vector2(0.013f, -0.118f);
            base.offsetRotation = new Vector3(0, 0, -90);
            base.limbClassification = LimbClassification.LowerArm;
        }
    }
    public class LaserRayBeh : MonoBehaviour, Messages.IUseContinuous
    {
        private void Start()
        {
            TemperatureRayGunBehaviour Ogray = gameObject.GetComponent<TemperatureRayGunBehaviour>();
            this.Layers = Ogray.Layers;
            this.InitialiseClip = Ogray.InitialiseClip;
            this.PhysicalBehaviour = gameObject.GetComponent<PhysicalBehaviour>();
            this.Muzzle = Ogray.Muzzle;
            this.Impact = Ogray.Impact;
            this.AudioSource = Ogray.AudioSource;
            this.LineRenderer = Ogray.LineRenderer;
            Ogray.enabled = false;
            Impact.gameObject.GetComponent<ParticleSystemRenderer>().material.color *= 0.91f;
            AudioSource.clip = Mod.laser;
        }
        public void UseContinuous(ActivationPropagation activation)
        {
            ContinuousActivationBehaviour.AssertState();
            if (!base.enabled)
            {
                return;
            }
            if (this.useHeat < 0f || !this.AudioSource.isPlaying)
            {
                this.PhysicalBehaviour.PlayClipOnce(this.InitialiseClip, 1.5f);
                this.AudioSource.Play();
            }
            this.useHeat = 0.1f;
        }
        private void Update()
        {
            if (this.LineRenderer.enabled)
            {
                this.LineRenderer.SetPosition(0, this.LineRenderer.transform.position);
            }
        }
        private void OnDisable()
        {
            this.AudioSource.Stop();
            this.LineRenderer.enabled = false;
            if (this.Impact)
            {
                this.Impact.Stop();
            }
            this.Muzzle.Stop();
            this.useHeat = 0f;
        }
        private void FixedUpdate()
        {
            if (this.useHeat > 0f)
            {
                Vector3 position = this.LineRenderer.transform.position;
                Vector3 normalized = this.LineRenderer.transform.right * transform.parent.localScale.x;
                RaycastHit2D raycastHit2D = Physics2D.Raycast(position, normalized, float.MaxValue, this.Layers);
                Vector3 vector;
                if (raycastHit2D.transform)
                {
                    vector = raycastHit2D.point;
                }
                else
                {
                    vector = position + normalized * 100000f;
                }
                this.LineRenderer.SetPosition(1, vector);
                this.Impact.transform.position = vector;
                PhysicalBehaviour physicalBehaviour;
                if (raycastHit2D.transform && Global.main.PhysicalObjectsInWorldByTransform.TryGetValue(raycastHit2D.transform, out physicalBehaviour) && physicalBehaviour.SimulateTemperature)
                {
                    physicalBehaviour.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
                }
                if (!this.Impact.isEmitting)
                {
                    this.Impact.Play();
                }
                if (!this.Muzzle.isEmitting)
                {
                    this.Muzzle.Play();
                }
            }
            else
            {
                if (this.AudioSource.isPlaying)
                {
                    this.AudioSource.Stop();
                }
                if (this.Impact.isEmitting)
                {
                    this.Impact.Stop();
                }
                if (this.Muzzle.isEmitting)
                {
                    this.Muzzle.Stop();
                }
            }
            this.LineRenderer.enabled = (this.useHeat > 0f);
            this.useHeat -= Time.deltaTime;
        }
        public LayerMask Layers;
        private float useHeat;
        [SkipSerialisation]
        public AudioClip InitialiseClip;
        [SkipSerialisation]
        public PhysicalBehaviour PhysicalBehaviour;
        [SkipSerialisation]
        public ParticleSystem Muzzle;
        [SkipSerialisation]
        public ParticleSystem Impact;
        [SkipSerialisation]
        public AudioSource AudioSource;
        [SkipSerialisation]
        public LineRenderer LineRenderer;
    }
    public class ArchelixCasterGlove : AttachmentAttribute
    {
        private void Awake()
        {
            base.attributeName = "Archelix Caster Glove";
            base.scale = new Vector2(1.1007f, 1.1389f);
            base.connectedAnchor = new Vector2(0.03f, -0.129f);
            base.offsetRotation = new Vector3(0, 0, -90);
            base.limbClassification = LimbClassification.LowerArm;
            gameObject.GetComponent<ArchelixCasterBehaviour>().LocalBarrelPosition = new Vector3(0, 0);
        }
    }
    public class AcceleratorGlove : AttachmentAttribute
    {
        private void Awake()
        {
            base.attributeName = "Accelerator Glove";
            base.scale = new Vector2(1.1007f, 1.1389f);
            base.connectedAnchor = new Vector2(0.03f, -0.129f);
            base.offsetRotation = new Vector3(0, 0, -90);
            base.limbClassification = LimbClassification.LowerArm;
            var localPosition = gameObject.transform.Find("Spark").transform.localPosition;
            localPosition.x = localPosition.x - 0.1773f;
            localPosition.y = localPosition.y - 0.074f;
            gameObject.transform.Find("Spark").transform.localPosition = localPosition;
        }
    }
    public class AlanGun : MonoBehaviour
    {
        public Sprite boltSprite;
        public Vector2 barrelPosition = new Vector2(-0.3f, 0.065f);
        public Vector2 barrelDirection;
        public float forceShot = 40f;
        public List<AlanBolt> bolts = new List<AlanBolt>();
        public float delayParalyze = 5f;
        private AlanBolt.DetachingMode detachingMode = GetDetachingMode();
        private AlanBolt.ModeJoint mode = GetModeJoint();
        private AudioSource audioSource;
        public AudioClip audioClip;
        private void Start()
        {
            var polygonCollider = gameObject.GetComponent<PolygonCollider2D>();
            polygonCollider.SetPath(0, new Vector2[]
            {
               new Vector2(0.4999866f, 0.1142563f),
               new Vector2(0.4999886f, 0.1428705f),
               new Vector2(0.4428587f, 0.1428795f),
               new Vector2(0.4427919f, 0.114219f),
               new Vector2(-0.09989071f, 0.1141891f),
               new Vector2(-0.09989071f, 0.1429573f),
               new Vector2(-0.1285973f, 0.1429615f),
               new Vector2(-0.1285906f, 0.1142491f),
               new Vector2(-0.5853586f, 0.1146037f),
               new Vector2(-0.5857238f, -0.02857549f),
               new Vector2(-0.5571426f, -0.02854605f),
               new Vector2(-0.5571451f, 1.382828E-05f),
               new Vector2(-0.5285568f, -5.602837E-06f),
               new Vector2(-0.5285606f, 0.02856803f),
               new Vector2(-0.4714108f, 0.02851892f),
               new Vector2(-0.4714136f, 0.05715668f),
               new Vector2(-0.3856993f, 0.05721128f),
               new Vector2(-0.3857574f, 0.02860725f),
               new Vector2(-0.3571205f, 0.02860081f),
               new Vector2(-0.3571663f, 9.655952E-06f),
               new Vector2(-0.3000278f, -6.902218E-05f),
               new Vector2(-0.300108f, -0.0856787f),
               new Vector2(-0.3285732f, -0.08571041f),
               new Vector2(-0.3285732f, -0.1428626f),
               new Vector2(-0.2140417f, -0.142868f),
               new Vector2(-0.2140684f, -0.0856005f),
               new Vector2(-0.1858177f, -0.08562505f),
               new Vector2(-0.1858053f, -0.05728292f),
               new Vector2(-0.1572428f, -0.05723f),
               new Vector2(-0.1570759f, -0.02858233f),
               new Vector2(0.0142889f, -0.02858651f),
               new Vector2(0.01421384f, 2.138317E-05f),
               new Vector2(0.1857357f, -4.768372E-06f),
               new Vector2(0.1857424f, -0.02858388f),
               new Vector2(0.4429054f, -0.02828879f),
               new Vector2(0.4430513f, -0.000393033f),
               new Vector2(0.5571575f, -0.0002053976f),
               new Vector2(0.5572081f, 0.02861202f),
               new Vector2(0.58568f, 0.02846754f),
               new Vector2(0.5857286f, 0.08573043f),
               new Vector2(0.5571241f, 0.08572936f),
               new Vector2(0.5571136f, 0.1142569f)
            });
            var physicalBehaviour = gameObject.GetPhysicalBehaviour();
            physicalBehaviour.ContextMenuOptions.Buttons.AddRange(new ContextMenuButton[]
            {
                new ContextMenuButton("changeParalyzeTime", "Change the paralyzing time", "Change the paralyzing time", () =>
                {
                    Utils.OpenFloatInputDialog<AlanGun>(delayParalyze, this, (s, e) =>
                    {
                        delayParalyze = e;
                    }, "Enter new paralyzing time", "time");
                }),
                new ContextMenuButton("detachLastBolt", "Detach last bolt", "Detach last bolt", () =>
                {
                    bolts.ToArray().RemoveNulls().Last().Detach();
                }),
                new ContextMenuButton("detachAllBolts", "Detach all bolts", "Detach all bolts", () =>
                {
                    foreach(var bolt in bolts)
                    {
                        if (bolt)
                        {
                            bolt.Detach();
                        }
                    }
                }),
                new ContextMenuButton("changeJointMode", "Change Joint Mode", "Change Joint Mode", () =>
                {
                    DialogBoxManager.Dialog("Change Joint Mode", new DialogButton[]
                    {
                        new DialogButton("Sticky", true, () => {
                            ChangeJointMode(AlanBolt.ModeJoint.Sticky);
                        }),
                        new DialogButton("Injecting", true, () => {
                            ChangeJointMode(AlanBolt.ModeJoint.Injecting);
                        }),
                    });
                }),
                new ContextMenuButton("changeDetachMode", "Change Detach Mode", "Change Detach Mode", () =>
                {
                    DialogBoxManager.Dialog("Change Detach Mode", new DialogButton[]
                    {
                        new DialogButton("Simple Detach", true, () => {
                            ChangeDetachMode(AlanBolt.DetachingMode.Detach);
                        }),
                        new DialogButton("Explode Detach", true, () => {
                            ChangeDetachMode(AlanBolt.DetachingMode.Explode);
                        }),
                    });
                })
            });
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.spatialBlend = 1;
            audioSource.minDistance = 10f;
            audioSource.maxDistance = 100f;
            audioSource.clip = audioClip;
            audioSource.volume = 0.2f;
            Global.main.AddAudioSource(audioSource);
        }
        private void ChangeJointMode(AlanBolt.ModeJoint modeJoint)
        {
            mode = modeJoint;
            PlayerPrefs.SetInt("modeJoint", modeJoint == AlanBolt.ModeJoint.Sticky ? 1 : 0);
        }
        private void ChangeDetachMode(AlanBolt.DetachingMode detachingMode)
        {
            this.detachingMode = detachingMode;
            PlayerPrefs.SetInt("detachingMode", detachingMode == AlanBolt.DetachingMode.Detach ? 1 : 0);
        }
        private static AlanBolt.DetachingMode GetDetachingMode()
        {
            return PlayerPrefs.GetInt("detachingMode", 0) == 1 ? AlanBolt.DetachingMode.Detach : AlanBolt.DetachingMode.Explode;
        }
        private static AlanBolt.ModeJoint GetModeJoint()
        {
            return PlayerPrefs.GetInt("modeJoint", 0) == 1 ? AlanBolt.ModeJoint.Sticky : AlanBolt.ModeJoint.Injecting;
        }
        public void Use()
        {
            Shot();
        }
        public void Shot()
        {
            audioSource.Play();
            var bolt = Utility.CreatePhysicalObject("alanBolt", boltSprite, GetBarrelPosition());
            bolt.transform.localScale = gameObject.transform.localScale;
            var physicalBehaviour = bolt.GetPhysicalBehaviour();
            Physics2D.IgnoreCollision(bolt.GetComponent<Collider2D>(), gameObject.GetComponent<Collider2D>());
            bolt.transform.rotation = gameObject.transform.rotation;
            physicalBehaviour.Properties = ModAPI.FindSpawnable("Spike Rifle").Prefab.GetComponent<ProjectileLauncherBehaviour>().projectilePrefab.GetPhysicalProperties().ShallowClone();
            physicalBehaviour.Properties.Sharp = true;
            physicalBehaviour.Properties.SharpAxes = new SharpAxis[]
            {
                new SharpAxis(Vector2.right, -0.1f, 0.2f)
            };
            Utility.InvokeOnStart(bolt, () =>
            {
                physicalBehaviour.rigidbody.mass = 0.0212f;
            });
            physicalBehaviour.MaximumStabVictims = 1;
            physicalBehaviour.rigidbody.AddForce((transform.right * transform.localScale.x) * forceShot, ForceMode2D.Impulse);
            var alanBolt = bolt.AddComponent<AlanBolt>();
            alanBolt.detachingMode = detachingMode;
            alanBolt.mode = mode;
            alanBolt.gun = this;
            bolts.Add(alanBolt);
        }
        public Vector2 GetBarrelPosition()
        {
            return base.transform.TransformPoint(barrelPosition);
        }
        public Vector2 GetBarrelDirection()
        {
            return base.transform.TransformDirection(Vector3.right) * base.transform.localScale.x;
        }
    }
    public class AlanBolt : MonoBehaviour
    {
        public FixedJoint2D fixedJoint;
        public bool sliderDeleted = false;
        private bool inHuman = false;
        private SpriteRenderer spriteRenderer;
        public AlanGun gun;
        private GameObject glowObject;
        private float t = 0;
        private PersonBehaviour personBehaviour;
        private PhysicalBehaviour physicalBehaviour;
        private float chargeForce = 10f;
        public ModeJoint mode = ModeJoint.Sticky;
        public DetachingMode detachingMode = DetachingMode.Detach;
        private bool shocking = false;
        private float localDelay = 0;
        private bool needLocalDelay = false;
        private AudioSource audioSourceImpact;
        private AudioSource audioSourceShock;
        public enum ModeJoint
        {
            Sticky,
            Injecting
        }
        public enum DetachingMode
        {
            Detach,
            Explode
        }
        private void Start()
        {
            gameObject.SendMessage("SetupChargedPrefab");
            spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
            StartCoroutine(Yellower());
            StartCoroutine(CustomUpdate());
            glowObject = Utility.CreateChildObject("glow", gameObject.transform);
            glowObject.SetSprite(Utility.LoadSprite("Sprites/alan/BoltGlow.png"), false, "Default", 5);
            var glowSpriteRenderer = glowObject.GetComponent<SpriteRenderer>();
            glowSpriteRenderer.material = ModAPI.FindMaterial("VeryBright");
            glowSpriteRenderer.color = new Color(1, 1, 0, 0.2f);
            Utility.SetPositionWithOffSet(glowObject.transform, gameObject.transform);
            glowObject.SetActive(false);
            physicalBehaviour = gameObject.GetPhysicalBehaviour();
            physicalBehaviour.ContextMenuOptions.Buttons.Add(new ContextMenuButton(() => fixedJoint != null, "detachBolt", "Detach", "Detach", () => Detach()));
            physicalBehaviour.ContextMenuOptions.Buttons.Add(new ContextMenuButton("changeLocalDelay", "Change Local Delay", "Change Local Delay", () =>
            {
                Utils.OpenFloatInputDialog<AlanBolt>(GetDelay(), this, (s, e) =>
                {
                    localDelay = e;
                    needLocalDelay = true;
                }, "Change local delay", "time");
            }));
            if (mode == ModeJoint.Sticky)
            {
                physicalBehaviour.Properties.Sharp = false;
            }
            audioSourceImpact = gameObject.AddComponent<AudioSource>();
            audioSourceImpact.spatialBlend = 1;
            audioSourceImpact.minDistance = 10f;
            audioSourceImpact.maxDistance = 100f;
            audioSourceImpact.clip = Utility.LoadSound("Sounds/blaster-rifle-0.wav");
            audioSourceImpact.volume = 0.2f;

            audioSourceShock = gameObject.AddComponent<AudioSource>();
            audioSourceShock.spatialBlend = 1;
            audioSourceShock.minDistance = 10f;
            audioSourceShock.maxDistance = 100f;
            audioSourceShock.clip = Utility.LoadSound("Sounds/shocker_sound_effect.mp3");
            audioSourceShock.volume = 0.2f;
            Global.main.AddAudioSource(audioSourceShock);
            Global.main.AddAudioSource(audioSourceImpact);
        }
        private IEnumerator Yellower()
        {
            yield return new WaitForSeconds(0.1f);
            var chargeParticles = gameObject.transform.Find("ChargedParticles(Clone)").gameObject;
            var psr = chargeParticles.GetComponent<ParticleSystemRenderer>();
            var newMaterial = psr.trailMaterial.ShallowClone();
            newMaterial.color = Color.yellow;
            psr.trailMaterial = newMaterial;
            chargeParticles.GetComponent<ParticleSystem>().startColor = Color.yellow;
        }
        private void Lodged(Stabbing stabbing)
        {
            if (mode == ModeJoint.Injecting && !fixedJoint)
            {
                if (stabbing.victim.rigidbody.gameObject.TryGetComponent<LimbBehaviour>(out LimbBehaviour limbBehaviour))
                {
                    fixedJoint = gameObject.AddComponent<FixedJoint2D>();
                    fixedJoint.connectedBody = stabbing.victim.rigidbody;
                    fixedJoint.autoConfigureConnectedAnchor = false;
                    fixedJoint.connectedAnchor = new Vector2(-0.1f, -0.1681f);
                    inHuman = true;
                    personBehaviour = limbBehaviour.Person;
                    Utility.InvokeAfterDelay(0.1f, () =>
                    {
                        var slider = gameObject.GetComponent<SliderJoint2D>();
                        slider.breakForce = -1f;
                        slider.breakTorque = -1f;
                    });
                }
                audioSourceImpact.Play();
            }
        }
        private void OnCollisionEnter2D(Collision2D collision2D)
        {
            if (mode == ModeJoint.Sticky && !fixedJoint)
            {
                fixedJoint = gameObject.AddComponent<FixedJoint2D>();
                fixedJoint.connectedBody = collision2D.rigidbody;
                fixedJoint.autoConfigureConnectedAnchor = false;
                if (collision2D.rigidbody.gameObject.TryGetComponent<LimbBehaviour>(out LimbBehaviour limbBehaviour))
                {
                    inHuman = true;
                    personBehaviour = limbBehaviour.Person;
                    fixedJoint.connectedAnchor = new Vector2(0.1624f, 0.1046f);
                }
                audioSourceImpact.Play();
            }
        }
        public void Detach()
        {
            switch (detachingMode)
            {
                case DetachingMode.Detach:
                    {
                        SimpleDetach();
                        break;
                    }
                case DetachingMode.Explode:
                    {
                        Explode();
                        break;
                    }
            }
        }
        private void SimpleDetach()
        {
            personBehaviour = null;
            fixedJoint.Destroy();
            fixedJoint = null;
        }
        private IEnumerator CustomUpdate()
        {
            yield return new WaitForSeconds(0.1f);
            if (!inHuman && !spriteRenderer.isVisible && gameObject.GetComponent<SliderJoint2D>() && detachingMode == DetachingMode.Explode)
            {
                Explode();
            }
            StartCoroutine(CustomUpdate());
        }
        private void Update()
        {
            if (personBehaviour)
            {
                if (fixedJoint && inHuman)
                {
                    var boltCollider = gameObject.GetComponent<Collider2D>();
                    foreach (var collider in fixedJoint.connectedBody.transform.root.GetComponentsInChildren<Collider2D>())
                    {
                        Physics2D.IgnoreCollision(collider, boltCollider, true);
                    }
                }
                if (inHuman && t > GetDelay())
                {
                    if (personBehaviour.IsAlive())
                    {
                        if (!shocking)
                        {
                            StartCoroutine(Shock());
                        }
                        t = 0;
                    }
                }
                if (!personBehaviour.IsAlive())
                {
                    if (detachingMode == DetachingMode.Explode)
                    {
                        Explode();
                    }
                }
            }
            else
            {
                if (t > GetDelay())
                {
                    if (detachingMode == DetachingMode.Explode)
                    {
                        Explode();
                    }
                }
            }
            if (t < GetDelay())
            {
                t += Time.deltaTime;
            }
        }
        private float GetDelay()
        {
            return needLocalDelay ? localDelay : gun.delayParalyze;
        }
        private IEnumerator Shock()
        {
            glowObject.SetActive(true);
            shocking = true;
            physicalBehaviour.charge = chargeForce;
            foreach (var limb in personBehaviour.Limbs)
            {
                limb.PhysicalBehaviour.charge = chargeForce;
                limb.Numbness = 1;
                limb.Person.Consciousness = 0;
            }
            audioSourceShock.Play();
            yield return new WaitForSeconds(GetDelay());
            audioSourceShock.Stop();
            physicalBehaviour.charge = 0;
            foreach (var limb in personBehaviour.Limbs)
            {
                limb.PhysicalBehaviour.charge = 0;
                limb.CirculationBehaviour.IsPump = limb.CirculationBehaviour.WasInitiallyPumping;
                limb.CirculationBehaviour.BloodFlow = 1;
                limb.Health = 50;
            }
            shocking = false;
            personBehaviour.Heartbeat = 90;
            personBehaviour.BrainDamaged = false;
            glowObject.SetActive(false);
        }
        private void OnDestroy()
        {
            gun.bolts.Remove(this);
        }
        private void Explode()
        {
            ExplosionCreator.CreatePulseExplosion(gameObject.transform.position, 1, 1, true, false);
            gameObject.Destroy();
        }
    }
    public class AdvexaGlove : AttachmentAttribute
    {
        private float multiplier = 10;
        private Rigidbody2D rigidbody2D;
        private void Awake()
        {
            base.attributeName = "Advexa Glove";
            base.scale = new Vector2(1.1007f, 1.1389f);
            base.connectedAnchor = new Vector2(0f, -0.105f);
            base.offsetRotation = new Vector3(0, 0, -90);
            base.limbClassification = LimbClassification.LowerArm;
        }
        public override void OnInitialized()
        {
            rigidbody2D = gameObject.GetComponent<Rigidbody2D>();
            var phys = gameObject.GetComponent<PhysicalBehaviour>();
            phys.ContextMenuOptions.Buttons.Add(new ContextMenuButton("changePowerGlove", "Change Power Glove", "Change Power Glove", () =>
            {
                Utils.OpenFloatInputDialog<AdvexaGlove>(10, this, (s, e) =>
                {
                    multiplier = e;
                }, "Enter power procent. Default is 10.", "procent");
            }));
        }
        public override void Effect(Collision2D collision)
        {
            collision.rigidbody.velocity = rigidbody2D.velocity * multiplier;
        }
        public override void SelfEffect(Collision2D collision)
        {
            collision.rigidbody.velocity = rigidbody2D.velocity * multiplier;
        }
    }
    public class LimbCrusherGlove : AttachmentAttribute
    {
        private void Awake()
        {
            base.attributeName = "Accelerator Glove";
            base.scale = new Vector2(1.1007f, 1.1389f);
            base.connectedAnchor = new Vector2(0.03f, -0.129f);
            base.offsetRotation = new Vector3(0, 0, -90);
            base.limbClassification = LimbClassification.LowerArm;
            var localPosition = gameObject.transform.Find("Spark").transform.localPosition;
            localPosition.x = localPosition.x - 0.1773f;
            localPosition.y = localPosition.y - 0.074f;
            gameObject.transform.Find("Spark").transform.localPosition = localPosition;
        }
        public override void Effect(Collision2D collision2D)
        {
            if (!personBehaviour.Limbs.Contains(collision2D.gameObject.GetComponent<LimbBehaviour>()))
            {
                collision2D.gameObject.GetComponent<LimbBehaviour>().Crush();
            }
        }
        public override void SelfEffect(Collision2D collision2D) => Effect(collision2D);
    }
    public class PseudoDestroyerLimb : MonoBehaviour
    {
        public bool FastMode = false;
        private void Start()
        {
            gameObject.GetPhysicalBehaviour().ContextMenuOptions.Buttons.Add(new ContextMenuButton("swFastMode", () => FastMode ? "Off Fast Mode" : "On Fast Mode", "Switch Fast Mode", () =>
            {
                FastMode = !FastMode;
            }));
        }
        public void Lodged(Stabbing stabbing)
        {
            if (stabbing.victim.gameObject.TryGetComponent(out LimbBehaviour limbBehaviour))
            {
                limbBehaviour.gameObject.GetOrAddComponent<LimbDisabler>().pseudoDestroyer = this;
            }
        }
    }
    public class LimbDisabler : MonoBehaviour
    {
        public PseudoDestroyerLimb pseudoDestroyer;
        public bool disabled = false;
        public LimbBehaviour limbBehaviour;
        private void Start()
        {
            limbBehaviour = gameObject.GetComponent<LimbBehaviour>();
            if (!disabled && !pseudoDestroyer.FastMode)
            {
                StartCoroutine(Disable());
            }
            else
            {
                PermanentDisable();
            }
        }
        private IEnumerator Checker()
        {
            yield return new WaitForSeconds(0.1f);
            bool needStatic = true;
            foreach (var joint in limbBehaviour.Person.Limbs.Select(l => l.Joint))
            {
                if (joint != null)
                {
                    if (joint.connectedBody != null)
                    {
                        if (joint.connectedBody.gameObject == gameObject)
                        {
                            needStatic = false;
                        }
                    }
                }
            }
            if (needStatic)
            {
                gameObject.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;
            }
            StartCoroutine(Checker());
        }
        private void PermanentDisable()
        {
            if (!disabled)
            {
                ModAPI.CreateParticleEffect("Disintegration", limbBehaviour.transform.position);
            }
            disabled = true;
            gameObject.GetComponent<Collider2D>().enabled = false;
            gameObject.GetComponent<SpriteRenderer>().enabled = false;
            ((GameObject)limbBehaviour.GetField("myStatus")).Destroy();
            foreach (var limb in limbBehaviour.Person.Limbs)
            {
                limb.HealBone();
                limb.CirculationBehaviour.HealBleeding();
            }
            if (limbBehaviour.Joint)
            {
                limbBehaviour.Joint.connectedBody = null;
                limbBehaviour.Joint.enabled = false;
            }
            limbBehaviour.PhysicalBehaviour.rigidbody.mass = 0;
            limbBehaviour.CirculationBehaviour.AddLiquid(Liquid.GetLiquid("LIFE SERUM"), 0.2f);
            StartCoroutine(Checker());
        }
        private IEnumerator Disable()
        {
            limbBehaviour.PhysicalBehaviour.spriteRenderer.material.SetTexture("_BoneTex", Mod.empty.texture);
            limbBehaviour.PhysicalBehaviour.spriteRenderer.material.SetTexture("_FleshTex", Mod.empty.texture);
            for (float i = 0; i < 1; i += 0.01f)
            {
                yield return new WaitForSeconds(0.05f);
                SetAcidProgress(i);
            }
            PermanentDisable();
        }
        private void SetAcidProgress(float progress)
        {
            limbBehaviour.SkinMaterialHandler.renderer.material.SetFloat("_AcidProgress", progress);
        }
    }
    public class StickSharp : MonoBehaviour
    {
        private void Start()
        {
            StartCoroutine(Chek());
        }
        private IEnumerator Chek()
        {
            while (this != null)
            {
                foreach (var slider in gameObject.GetComponents<SliderJoint2D>())
                {
                    if (slider.connectedBody != null && slider.connectedBody.gameObject.activeSelf)
                    {
                        FixedJoint2D joint = gameObject.GetOrAddComponent<FixedJoint2D>();
                        joint.connectedBody = slider.connectedBody.GetComponent<Rigidbody2D>();
                        joint.breakForce = 190;
                        joint.breakTorque = 190;
                    }
                    else if (gameObject.TryGetComponent<FixedJoint2D>(out FixedJoint2D joint))
                    {
                        Destroy(joint);
                    }
                }
                yield return new WaitForSeconds(0.05f);
            }
        }
    }
    public class FireHelmet : AttachmentAttribute
    {
        public float oldFlammability;
        public float oldBurnIntensity;
        public float oldDiscomfortingHeatTemperature;
        public float oldBurnate;
        public float oldBurningTemperatureThreshold;
        private void Awake()
        {
            base.attributeName = "Fire Helmet";
            base.scale = new Vector2(1.1007f, 1.1389f);
            base.connectedAnchor = new Vector2(0f, -0.06f);
            base.limbClassification = LimbClassification.Head;
        }
        public override void OnAttach()
        {
            var headLimb = personBehaviour.Limbs[0];
            oldFlammability = headLimb.PhysicalBehaviour.Properties.Flammability;
            oldBurnIntensity = headLimb.PhysicalBehaviour.burnIntensity;
            oldDiscomfortingHeatTemperature = headLimb.DiscomfortingHeatTemperature;
            oldBurnate = headLimb.PhysicalBehaviour.Properties.Burnrate;
            oldBurningTemperatureThreshold = headLimb.PhysicalBehaviour.Properties.BurningTemperatureThreshold;
            var newProperties = personBehaviour.Limbs[0].PhysicalBehaviour.Properties.ShallowClone();
            newProperties.Flammability = 0;
            newProperties.Burnrate = 0;
            newProperties.BurningTemperatureThreshold = 700;
            foreach (var limb in personBehaviour.Limbs)
            {
                limb.PhysicalBehaviour.Properties = newProperties;
                limb.PhysicalBehaviour.burnIntensity = 0;
                limb.DiscomfortingHeatTemperature = 700;
            }
        }
        public override void OnDetach()
        {
            var newProperties = personBehaviour.Limbs[0].PhysicalBehaviour.Properties.ShallowClone();
            newProperties.Flammability = oldFlammability;
            newProperties.Burnrate = oldBurnate;
            newProperties.BurningTemperatureThreshold = oldBurningTemperatureThreshold;

            foreach (var limb in personBehaviour.Limbs)
            {
                limb.PhysicalBehaviour.Properties = newProperties;
                limb.PhysicalBehaviour.burnIntensity = oldBurnIntensity;
                limb.DiscomfortingHeatTemperature = oldDiscomfortingHeatTemperature;
            }
        }
    }
    public class Jetpack : AttachmentAttribute
    {
        public ParticleSystem[] particleSystems;
        public AudioSource audioSource;
        public PhysicalBehaviour physicalBehaviour;
        public Rigidbody2D rigidbody2D;
        public float targetAngle;
        private float startY;
        public float targetY = 15;
        public float targetPower = 2;
        [SkipSerialisation]
        public bool active;
        public float targetMass;
        private PID pidY = new PID(0.5f, 0, 0.5f);
        private PID pidRotation = new PID(0.15f, 0.0f, 0.0035f);
        private void Awake()
        {
            base.attributeName = "Jetpack";
            base.scale = new Vector2(1.1007f, 1.1389f);
            base.connectedAnchor = new Vector2(-0.07f, 0.2f);
            base.limbClassification = LimbClassification.MiddleBody;
        }
        public override void OnAttach()
        {
            targetMass = 0;
            foreach (var limb in personBehaviour.Limbs)
            {
                targetMass += limb.PhysicalBehaviour.rigidbody.mass;
            }
            targetMass += physicalBehaviour.rigidbody.mass;
        }
        public override void OnDetach()
        {
            targetMass = physicalBehaviour.rigidbody.mass;
        }
        public override void OnInitialized()
        {
            var flame = gameObject.transform.Find("Flame(Clone)");
            var scaleFlame = transform.localScale.x > 0 ? 1 : -1;
            flame.localScale = flame.localScale * scaleFlame;
            flame.localPosition = new Vector3(-0.1764f, -0.4735f, 0);
            var rotation = flame.rotation;
            rotation.eulerAngles = new Vector3(0, 0, 90) + transform.rotation.eulerAngles;
            flame.rotation = rotation;
            rigidbody2D = gameObject.GetComponent<Rigidbody2D>();
            startY = transform.position.y;
            physicalBehaviour = gameObject.GetComponent<PhysicalBehaviour>();
            physicalBehaviour.ContextMenuOptions.Buttons.Add(new ContextMenuButton("setTargetY", "Set target height", "Set target height", () =>
            {
                Utils.OpenFloatInputDialog<Jetpack>(targetY, this, (call, result) =>
                {
                    targetY = result;
                }, "Set target height", "Enter height");
            }));
            physicalBehaviour.ContextMenuOptions.Buttons.Add(new ContextMenuButton("setTargetPower", "Set target power multiplier", "Set target power multiplier", () =>
            {
                Utils.OpenFloatInputDialog<Jetpack>(targetPower, this, (call, result) =>
                {
                    targetPower = result;
                }, "Set power multiplier", "Enter power multiplier");
            }));
            targetMass = physicalBehaviour.rigidbody.mass;
        }
        private void Use()
        {
            Switch(!active);
        }
        private void Switch(bool enable = true)
        {
            SwitchEffect(enable);
            active = enable;
        }
        private void SwitchEffect(bool enable = true)
        {
            foreach (var particleSystem in particleSystems)
            {
                if (enable)
                {
                    startY = gameObject.transform.position.y;
                    particleSystem.Play();
                    audioSource.Play();
                }
                else
                {
                    particleSystem.Stop();
                    audioSource.Stop();
                }
            }
        }
        private void FixedUpdate()
        {
            if (active)
            {
                rigidbody2D.AddForce(ControlForce());
                rigidbody2D.AddTorque(ControlRotate(0, 1));
                if (personBehaviour != null)
                {
                    personBehaviour.PainLevel = 0;
                }
            }
        }
        public Vector2 ControlForce()
        {
            var pidResult = pidY.Update((startY + targetY) - transform.position.y, Time.fixedDeltaTime);
            if (pidResult > 5) pidResult = 5;
            if (pidResult < -5) pidResult = -5;
            var force = pidResult * Vector2.up * targetPower * (targetMass * 2);
            return force;
        }
        public float ControlRotate(float targetAngle, float thrust)
        {
            float CO = 0f;
            float MV = 0f;
            float dt = Time.fixedDeltaTime;
            float angleError = Mathf.DeltaAngle(transform.eulerAngles.z, targetAngle);
            CO = pidRotation.Update(angleError, dt);
            MV = CO;
            if (MV > thrust) MV = thrust;
            if (MV < -thrust) MV = -thrust;

            return MV;
        }
    }
    #endregion
}

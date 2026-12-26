using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using System.Reflection;
using Utility01;

namespace Drones
{
    public static class Drones
    {
        public static void ShowDialog()
        {
            var dialog = (DialogBox)null;
            dialog = DialogBoxManager.Dialog(Utility.GetTranslatedString("<size=200%>Murder Drones <color=#6af292>Update<color=#ffffff> is here! <size=100%>\nCheck out the guide and see what new stuff has been added!", "<size=200%>Murder Drones <color=#6af292>Update<color=#ffffff> уже здесь! <size=100%>\nПосмотрите гайд и узнайте что новое было добавлено!"), new DialogButton[]
            {
                new DialogButton("Watch Guide", false, () => Utility.OpenLink("https://youtu.be/GyqA6Uk48SQ")),
                new DialogButton("Discord Server", false, () => Utility.OpenLink("https://discord.gg/tUvF8jmbWm")),
                new DialogButton("Patreon/Boosty", false, () => Utility.OpenLink("https://01studio.ru/donate")),
                new DialogButton("Close", true),
            });
        }
        public static void ShowGuideDialog2()
        {
            var dialog = (DialogBox)null;
            dialog = DialogBoxManager.Dialog(Utility.GetTranslatedString("<size=200%>Murder Drones <color=#6af292>Update<color=#ffffff> is here! <size=100%>\nCheck out the guide and see what new stuff has been added!", "<size=200%>Murder Drones <color=#6af292>Update<color=#ffffff> уже здесь! <size=100%>\nПосмотрите гайд и узнайте что новое было добавлено!"), new DialogButton[]
            {
                new DialogButton("Watch Guide", false, () => Utility.OpenLink("https://youtu.be/GyqA6Uk48SQ")),
                new DialogButton("Discord Server", false, () => Utility.OpenLink("https://discord.gg/tUvF8jmbWm")),
                new DialogButton("Patreon/Boosty", false, () => Utility.OpenLink("https://01studio.ru/donate")),
                new DialogButton("Close", true),
            });
        }
        public static void OnLoad()
        {
            Utility.ModMetaCache();
        }
        public static void Main()
        {
            Liquid.Register("Corrosive Nanite Acid", new CorrosiveNaniteAcid());
            Material material1 = null;
            material1 = UnityEngine.Object.Instantiate(Resources.Load<Material>("Materials/Cable"));
            material1.SetTexture("_MainTex", ModAPI.LoadTexture("parts/tailthing.png"));
            Material material2 = null;
            material2 = UnityEngine.Object.Instantiate(Resources.Load<Material>("Materials/Cable"));
            material2.SetTexture("_MainTex", ModAPI.LoadTexture("Uzi/tailthing.png"));
            DroneHand.BladeSprite = ModAPI.LoadSprite("parts/blade.png");
            Utility.RegisterCategory("Murder Drones", "", ModAPI.LoadSprite("Thumb.png"));
            Category category = ModAPI.FindCategory("Murder Drones");
            SpawnableAsset Android = ModAPI.FindSpawnable("Android");
            SpawnableAsset Human = ModAPI.FindSpawnable("Human");
            SpawnableAsset Knife = ModAPI.FindSpawnable("Knife");
            PhysicalProperties Metal = ModAPI.FindPhysicalProperties("Metal");
            Utility.GlobalRegister(new Modification[]
            {
                Utility.CreateModification(Android, ModAPI.LoadSprite("tj.png"), category, "Serial Designation J", "", "1", (Instance) =>
                {
                    var rm = Instance.GetOrAddComponent<RegrowthModule>();
                    rm.controller = Instance.GetOrAddComponent<DronesRegrow>();
                    Utility.DoOnce("mdrAd6", () => ShowGuideDialog2());
                    PersonBehaviour Person = Instance.GetComponent<PersonBehaviour>();
                    Person.Limbs[0].gameObject.GetOrAddComponent<DroneHead>();
                    Instance.GetOrAddComponent<Regeneration>().Person = Person;
                    SpriteRenderer renderer = Person.Limbs[0].transform.CreateSpriteObject(Vector3.zero, Vector3.one, ModAPI.LoadSprite("J/head.png"));
                    Drone Drone = Instance.GetOrAddComponent<Drone>();
                    Drone.Person = Person;
                    Drone.FaseRenderer = Person.Limbs[0].transform.CreateSpriteObject(Vector3.zero, Vector3.one, ModAPI.LoadSprite("J/Fase (1).png"), true);
                    Drone.BasedFase = ModAPI.LoadSprite("J/Fase (1).png");
                    Drone.XFase = ModAPI.LoadSprite("J/Fase (2).png");
                    Drone.Wings = Person.Limbs[1].transform.CreateSpriteObject(Vector3.zero, Vector3.one, ModAPI.LoadSprite("parts/wings.png"));
                    Drone.Wings.transform.localPosition = new Vector3(-0.8428f, 0.3429f);
                    renderer.gameObject.GetOrAddComponent<VisibilityChanger>();
                    renderer.transform.localPosition = new Vector3(-0.0857f, -0.0715f);
                    renderer.sortingOrder = 0;
                    Person.SetBodyTextures(ModAPI.LoadTexture("J/Murder Drone J.png"));
                    GameObject knife = Utility.GetPerformedMod(Knife, Person.Limbs[3].transform.position + new Vector3(0, 0.4f, 0) + new Vector3(-0.9f, 0, 0) * Person.transform.localScale.x * Person.Limbs[3].transform.localScale.x);
                    knife.GetOrAddComponent<Optout>();
                    knife.transform.SetParent(Instance.transform);
                    knife.AdvancedSpriteChange(ModAPI.LoadSprite("parts/tail.png"));
                    DroneTail DroneTail = knife.GetOrAddComponent<DroneTail>();
                    DroneTail.Person = Person;
                    DroneTail.TailMaterial = material1;
                    knife.GetOrAddComponent<AcidTail>();
                    SwitchTail SwitchTail = Person.Limbs[(int)Utility.LimbIdFromName.LowerBody].gameObject.GetOrAddComponent<SwitchTail>();
                    SwitchTail.Phys = Person.Limbs[(int)Utility.LimbIdFromName.LowerBody].PhysicalBehaviour;
                    SwitchTail.ToToggle = knife;
                    Instance.GetOrAddComponent<ObjectSerialisationHelper>().Object = knife;
                    Instance.OnlyOneTimeAction(() =>
                    {
                        Instance.transform.localScale *= 0.88f;
                    });
                    foreach (LimbBehaviour Limb in Person.Limbs)
                    {
                        Limb.VitalParts = new Bounds[] { };
                    }
                    SpriteRenderer Spriter = Person.Limbs[3].transform.CreateSpriteObject(Vector3.zero, Vector3.one, ModAPI.LoadSprite("Past J/lower body.png"));
                    Spriter.sortingLayerName = Person.Limbs[(int)Utility.LimbIdFromName.UpperLegFront].PhysicalBehaviour.spriteRenderer.sortingLayerName;
                    Spriter.sortingOrder = Person.Limbs[(int)Utility.LimbIdFromName.UpperLegFront].PhysicalBehaviour.spriteRenderer.sortingOrder + 1;
                    Spriter.gameObject.GetOrAddComponent<VisibilityChanger>();
                    var lightup = Person.Limbs[0].transform.CreateSpriteObject(Vector3.zero, Vector3.one, ModAPI.LoadSprite("J/lights.png"), true);
                    lightup.gameObject.GetOrAddComponent<FaseGlow>().Person = Person;
                    lightup.gameObject.GetOrAddComponent<VisibilityChanger>();
                    SkinChanger SkinChanger = Instance.GetOrAddComponent<SkinChanger>();
                    SkinChanger.Skins = (new List<Texture2D>()
                    {
                        ModAPI.LoadTexture("J/Murder Drone J.png"),
                        ModAPI.LoadTexture("Past J/Murder drone J.png"),
                    }, new List<(SpriteRenderer, List<Sprite>)>
                    {
                        (Spriter, new List<Sprite>()
                        {
                            null,
                            ModAPI.LoadSprite("Past J/lower body.png")
                        }),
                        (renderer, new List<Sprite>()
                        {
                            ModAPI.LoadSprite("J/head.png"),
                            ModAPI.LoadSprite("Past J/head.png")
                        }),
                        (lightup, new List<Sprite>()
                        {
                            ModAPI.LoadSprite("J/lights.png"),
                            null
                        }),
                    });
                }),
                Utility.CreateModification(Android, ModAPI.LoadSprite("tn.png"), category, "Serial Designation N", "", "2", (Instance) =>
                {
                    var rm = Instance.GetOrAddComponent<RegrowthModule>();
                    rm.controller = Instance.GetOrAddComponent<DronesRegrow>();
                    Utility.DoOnce("mdrAd6", () => ShowGuideDialog2());
                    PersonBehaviour Person = Instance.GetComponent<PersonBehaviour>();
                    Person.Limbs[0].gameObject.GetOrAddComponent<DroneHead>();
                    Instance.GetOrAddComponent<Regeneration>().Person = Person;
                    SpriteRenderer renderer = Person.Limbs[0].transform.CreateSpriteObject(Vector3.zero, Vector3.one, ModAPI.LoadSprite("N/head.png"));
                    Drone Drone = Instance.GetOrAddComponent<Drone>();
                    Drone.Person = Person;
                    Drone.FaseRenderer = Person.Limbs[0].transform.CreateSpriteObject(Vector3.zero, Vector3.one, ModAPI.LoadSprite("N/Fase (1).png"), true);
                    Drone.FaseRenderer.transform.localPosition = new Vector3(0.014f, 0.015f);
                    Drone.BasedFase = ModAPI.LoadSprite("N/Fase (1).png");
                    Drone.XFase = ModAPI.LoadSprite("N/Fase (2).png");
                    Drone.Wings = Person.Limbs[1].transform.CreateSpriteObject(Vector3.zero, Vector3.one, ModAPI.LoadSprite("parts/wings.png"));
                    Drone.Wings.transform.localPosition = new Vector3(-0.8428f, 0.3429f);
                    renderer.gameObject.GetOrAddComponent<VisibilityChanger>();
                    renderer.sortingOrder = 0;
                    Person.SetBodyTextures(ModAPI.LoadTexture("N/Murder Drone N.png"));
                    GameObject knife = Utility.GetPerformedMod(Knife, Person.Limbs[3].transform.position + new Vector3(0, 0.4f, 0) + new Vector3(-0.9f, 0, 0) * Person.transform.localScale.x * Person.Limbs[3].transform.localScale.x);
                    knife.GetOrAddComponent<Optout>();
                    knife.transform.SetParent(Instance.transform);
                    knife.AdvancedSpriteChange(ModAPI.LoadSprite("parts/tail.png"));
                    DroneTail DroneTail = knife.GetOrAddComponent<DroneTail>();
                    DroneTail.Person = Person;
                    DroneTail.TailMaterial = material1;
                    knife.GetOrAddComponent<AcidTail>();
                    SwitchTail SwitchTail = Person.Limbs[(int)Utility.LimbIdFromName.LowerBody].gameObject.GetOrAddComponent<SwitchTail>();
                    SwitchTail.Phys = Person.Limbs[(int)Utility.LimbIdFromName.LowerBody].PhysicalBehaviour;
                    SwitchTail.ToToggle = knife;
                    Instance.GetOrAddComponent<ObjectSerialisationHelper>().Object = knife;
                    Instance.OnlyOneTimeAction(() =>
                    {
                        Instance.transform.localScale *= 0.88f;
                    });
                    foreach (LimbBehaviour Limb in Person.Limbs)
                    {
                        Limb.VitalParts = new Bounds[] { };
                    }
                    Person.Limbs[3].PhysicalBehaviour.spriteRenderer.sortingLayerName = Person.Limbs[4].PhysicalBehaviour.spriteRenderer.sortingLayerName;
                    SpriteRenderer Spriter = Person.Limbs[3].transform.CreateSpriteObject(Vector3.zero, Vector3.one, ModAPI.LoadSprite("N/coat.png"));
                    Spriter.transform.localPosition = new Vector3(0, -0.3f);
                    Spriter.sortingLayerName = Person.Limbs[(int)Utility.LimbIdFromName.UpperLegFront].PhysicalBehaviour.spriteRenderer.sortingLayerName;
                    Spriter.sortingOrder = Person.Limbs[(int)Utility.LimbIdFromName.UpperLegFront].PhysicalBehaviour.spriteRenderer.sortingOrder + 1;
                    Spriter.gameObject.GetOrAddComponent<VisibilityChanger>();
                    var lightup = Person.Limbs[0].transform.CreateSpriteObject(Vector3.zero, Vector3.one, ModAPI.LoadSprite("N/lights.png"), true);
                    lightup.transform.localPosition = new Vector3(0.014f, 0.015f);
                    lightup.gameObject.GetOrAddComponent<FaseGlow>().Person = Person;
                    lightup.gameObject.GetOrAddComponent<VisibilityChanger>();
                    SkinChanger SkinChanger = Instance.GetOrAddComponent<SkinChanger>();
                    SkinChanger.Skins = (new List<Texture2D>()
                    {
                        ModAPI.LoadTexture("N/Murder Drone N.png"),
                        ModAPI.LoadTexture("Past N/skin layer.png"),
                    }, new List<(SpriteRenderer, List<Sprite>)>
                    {
                        (Spriter, new List<Sprite>()
                        {
                            ModAPI.LoadSprite("N/coat.png"),
                            null
                        }),
                        (renderer, new List<Sprite>()
                        {
                            ModAPI.LoadSprite("N/head.png"),
                            ModAPI.LoadSprite("Past N/head.png")
                        }),
                        (lightup, new List<Sprite>()
                        {
                            ModAPI.LoadSprite("N/lights.png"),
                            null
                        }),
                    });
                }),
                Utility.CreateModification(Android, ModAPI.LoadSprite("tv.png"), category, "Serial Designation V", "", "3", (Instance) =>
                {
                    var rm = Instance.GetOrAddComponent<RegrowthModule>();
                    rm.controller = Instance.GetOrAddComponent<DronesRegrow>();
                    Utility.DoOnce("mdrAd6", () => ShowDialog());
                    PersonBehaviour Person = Instance.GetComponent<PersonBehaviour>();
                    Person.Limbs[0].gameObject.GetOrAddComponent<DroneHead>();
                    Instance.GetOrAddComponent<Regeneration>().Person = Person;
                    SpriteRenderer renderer = Person.Limbs[0].transform.CreateSpriteObject(Vector3.zero, Vector3.one, ModAPI.LoadSprite("V/head.png"));
                    Drone Drone = Instance.GetOrAddComponent<Drone>();
                    Drone.Person = Person;
                    Drone.FaseRenderer = Person.Limbs[0].transform.CreateSpriteObject(Vector3.zero, Vector3.one, ModAPI.LoadSprite("V/Fase (1).png"), true);
                    Drone.BasedFase = ModAPI.LoadSprite("V/Fase (1).png");
                    Drone.XFase = ModAPI.LoadSprite("V/Fase (2).png");
                    Drone.Wings = Person.Limbs[1].transform.CreateSpriteObject(Vector3.zero, Vector3.one, ModAPI.LoadSprite("parts/wings.png"));
                    Drone.Wings.transform.localPosition = new Vector3(-0.8428f, 0.3429f);
                    renderer.gameObject.GetOrAddComponent<VisibilityChanger>();
                    renderer.sortingOrder = 0;
                    Person.SetBodyTextures(ModAPI.LoadTexture("V/Murder drone V.png"));
                    GameObject knife = Utility.GetPerformedMod(Knife, Person.Limbs[3].transform.position + new Vector3(0, 0.4f, 0) + new Vector3(-0.9f, 0, 0) * Person.transform.localScale.x * Person.Limbs[3].transform.localScale.x);
                    knife.GetOrAddComponent<Optout>();
                    knife.transform.SetParent(Instance.transform);
                    knife.AdvancedSpriteChange(ModAPI.LoadSprite("parts/tail.png"));
                    DroneTail DroneTail = knife.GetOrAddComponent<DroneTail>();
                    DroneTail.Person = Person;
                    DroneTail.TailMaterial = material1;
                    knife.GetOrAddComponent<AcidTail>();
                    SwitchTail SwitchTail = Person.Limbs[(int)Utility.LimbIdFromName.LowerBody].gameObject.GetOrAddComponent<SwitchTail>();
                    SwitchTail.Phys = Person.Limbs[(int)Utility.LimbIdFromName.LowerBody].PhysicalBehaviour;
                    SwitchTail.ToToggle = knife;
                    Instance.GetOrAddComponent<ObjectSerialisationHelper>().Object = knife;
                    Instance.OnlyOneTimeAction(() =>
                    {
                        Instance.transform.localScale *= 0.88f;
                    });
                    foreach (LimbBehaviour Limb in Person.Limbs)
                    {
                        Limb.VitalParts = new Bounds[] { };
                    }
                    SpriteRenderer Spriter = Person.Limbs[3].transform.CreateSpriteObject(Vector3.zero, Vector3.one, ModAPI.LoadSprite("Past V/lower body.png"));
                    Spriter.sortingLayerName = Person.Limbs[(int)Utility.LimbIdFromName.UpperLegFront].PhysicalBehaviour.spriteRenderer.sortingLayerName;
                    Spriter.sortingOrder = Person.Limbs[(int)Utility.LimbIdFromName.UpperLegFront].PhysicalBehaviour.spriteRenderer.sortingOrder + 1;
                    Spriter.gameObject.GetOrAddComponent<VisibilityChanger>();
                    var lightup = Person.Limbs[0].transform.CreateSpriteObject(Vector3.zero, Vector3.one, ModAPI.LoadSprite("V/lights.png"), true);
                    lightup.gameObject.GetOrAddComponent<FaseGlow>().Person = Person;
                    lightup.gameObject.GetOrAddComponent<VisibilityChanger>();
                    SkinChanger SkinChanger = Instance.GetOrAddComponent<SkinChanger>();
                    SkinChanger.Skins = (new List<Texture2D>()
                    {
                        ModAPI.LoadTexture("V/Murder Drone V.png"),
                        ModAPI.LoadTexture("Past V/Murder drone V.png"),
                    }, new List<(SpriteRenderer, List<Sprite>)>
                    {
                        (Spriter, new List<Sprite>()
                        {
                            null,
                            ModAPI.LoadSprite("Past V/lower body.png")
                        }),
                        (renderer, new List<Sprite>()
                        {
                            ModAPI.LoadSprite("V/head.png"),
                            ModAPI.LoadSprite("Past V/head.png")
                        }),
                        (lightup, new List<Sprite>()
                        {
                            ModAPI.LoadSprite("V/lights.png"),
                            null
                        }),
                    });
                }),
                Utility.CreateModification(Android, ModAPI.LoadSprite("tc.png"), category, "Cyn", "", "4", (Instance) =>
                {
                    var rm = Instance.GetOrAddComponent<RegrowthModule>();
                    rm.controller = Instance.GetOrAddComponent<DronesRegrow>();
                    Utility.DoOnce("mdrAd6", () => ShowDialog());
                    PersonBehaviour Person = Instance.GetComponent<PersonBehaviour>();
                    Person.Limbs[0].gameObject.GetOrAddComponent<DroneHead>();
                    Instance.GetOrAddComponent<Regeneration>().Person = Person;
                    SpriteRenderer renderer = Person.Limbs[0].transform.CreateSpriteObject(Vector3.zero, Vector3.one, ModAPI.LoadSprite("Cyn/head.png"));
                    renderer.gameObject.GetOrAddComponent<VisibilityChanger>();
                    renderer.sortingOrder = 0;
                    Drone Drone = Instance.GetOrAddComponent<Drone>();
                    Drone.Person = Person;
                    Drone.FaseRenderer = Person.Limbs[0].transform.CreateSpriteObject(Vector3.zero, Vector3.one, ModAPI.LoadSprite("Cyn/Fase.png"), true);
                    Drone.BasedFase = ModAPI.LoadSprite("Cyn/Fase.png");
                    Drone.XFase = ModAPI.LoadSprite("Cyn/Fase(2).png");
                    Drone.Wings = Person.Limbs[1].transform.CreateSpriteObject(Vector3.zero, Vector3.one, ModAPI.LoadSprite("parts/wings.png"));
                    Drone.Wings.transform.localPosition = new Vector3(-0.8428f, 0.3429f);
                    Person.SetBodyTextures(ModAPI.LoadTexture("Cyn/Cyn.png"));
                    GameObject knife = Utility.GetPerformedMod(Knife, Person.Limbs[3].transform.position + new Vector3(0, 0.4f, 0) + new Vector3(-0.9f, 0, 0) * Person.transform.localScale.x * Person.Limbs[3].transform.localScale.x);
                    knife.GetOrAddComponent<Optout>();
                    knife.transform.SetParent(Instance.transform);
                    knife.AdvancedSpriteChange(ModAPI.LoadSprite("parts/tail.png"));
                    DroneTail DroneTail = knife.GetOrAddComponent<DroneTail>();
                    DroneTail.Person = Person;
                    DroneTail.TailMaterial = material1;
                    knife.GetOrAddComponent<AcidTail>();
                    SwitchTail SwitchTail = Person.Limbs[(int)Utility.LimbIdFromName.LowerBody].gameObject.GetOrAddComponent<SwitchTail>();
                    SwitchTail.Phys = Person.Limbs[(int)Utility.LimbIdFromName.LowerBody].PhysicalBehaviour;
                    SwitchTail.ToToggle = knife;
                    Instance.GetOrAddComponent<ObjectSerialisationHelper>().Object = knife;
                    Instance.OnlyOneTimeAction(() =>
                    {
                        Instance.transform.localScale *= 0.88f;
                    });
                    foreach (LimbBehaviour Limb in Person.Limbs)
                    {
                        Limb.VitalParts = new Bounds[] { };
                    }
                    Person.Limbs[3].PhysicalBehaviour.spriteRenderer.sortingLayerName = Person.Limbs[4].PhysicalBehaviour.spriteRenderer.sortingLayerName;
                    SpriteRenderer Spriter = Person.Limbs[3].transform.CreateSpriteObject(Vector3.zero, Vector3.one, ModAPI.LoadSprite("Cyn/lower body.png"));
                    Spriter.sortingLayerName = Person.Limbs[(int)Utility.LimbIdFromName.UpperLegFront].PhysicalBehaviour.spriteRenderer.sortingLayerName;
                    Spriter.sortingOrder = Person.Limbs[(int)Utility.LimbIdFromName.UpperLegFront].PhysicalBehaviour.spriteRenderer.sortingOrder + 1;
                    Spriter.gameObject.GetOrAddComponent<VisibilityChanger>();
                }),
                Utility.CreateModification(Android, ModAPI.LoadSprite("tu.png"), category, "Uzi Doorman", "", "5", (Instance) =>
                {
                    Utility.DoOnce("mdrAd6", () => ShowDialog());
                    PersonBehaviour Person = Instance.GetComponent<PersonBehaviour>();
                    Instance.GetOrAddComponent<Regeneration>().Person = Person;
                    SpriteRenderer renderer = Person.Limbs[0].transform.CreateSpriteObject(Vector3.zero, Vector3.one, ModAPI.LoadSprite("Uzi/head.png"));
                    Drone Drone = Instance.GetOrAddComponent<Drone>();
                    Drone.Person = Person;
                    Drone.FaseRenderer = Person.Limbs[0].transform.CreateSpriteObject(Vector3.zero, Vector3.one, ModAPI.LoadSprite("Uzi/Fase (1).png"), true);
                    Drone.BasedFase = ModAPI.LoadSprite("Uzi/Fase (1).png");
                    Drone.XFase = ModAPI.LoadSprite("Uzi/Fase (2).png");
                    Drone.Wings = Person.Limbs[1].transform.CreateSpriteObject(Vector3.zero, Vector3.one, ModAPI.LoadSprite("Uzi/wings.png"));
                    Drone.Wings.transform.localPosition = new Vector3(-0.6857f, 0.3571f);
                    renderer.gameObject.GetOrAddComponent<VisibilityChanger>();
                    renderer.sortingOrder = 0;
                    Person.SetBodyTextures(ModAPI.LoadTexture("Uzi/Uzi.png"));
                    GameObject knife = Utility.GetPerformedMod(Knife, Person.Limbs[3].transform.position + new Vector3(0, 0.4f, 0) + new Vector3(-0.9f, 0, 0) * Person.transform.localScale.x * Person.Limbs[3].transform.localScale.x);
                    knife.GetOrAddComponent<Optout>();
                    knife.transform.SetParent(Instance.transform);
                    knife.AdvancedSpriteChange(ModAPI.LoadSprite("Uzi/tail.png"));
                    DroneTail DroneTail = knife.GetOrAddComponent<DroneTail>();
                    DroneTail.Person = Person;
                    DroneTail.TailMaterial = material2;
                    SwitchTail SwitchTail = Person.Limbs[(int)Utility.LimbIdFromName.LowerBody].gameObject.GetOrAddComponent<SwitchTail>();
                    SwitchTail.Phys = Person.Limbs[(int)Utility.LimbIdFromName.LowerBody].PhysicalBehaviour;
                    SwitchTail.ToToggle = knife;
                    Sprite sprite1 = ModAPI.LoadSprite("Uzi/tail.png");
                    Sprite sprite2 = ModAPI.LoadSprite("Uzi/tail(open).png");
                    Instance.GetOrAddComponent<ObjectSerialisationHelper>().Object = knife;
                    DroneTail.UseAction += () =>
                    {
                        if (DroneTail.FixedJoint != null)
                        {
                            knife.AdvancedSpriteChange(sprite2, true);
                        }
                        else
                        {
                            knife.AdvancedSpriteChange(sprite1, true);
                        }
                        DroneTail.BladeSharp.SharpCollider = DroneTail.Phys.colliders.Last();
                    };
                    Instance.OnlyOneTimeAction(() =>
                    {
                        Instance.transform.localScale *= 0.8f;
                    });
                    foreach (LimbBehaviour Limb in Person.Limbs)
                    {
                        Limb.VitalParts = new Bounds[] { };
                    }
                }),
                Utility.CreateModification<PersonBehaviour>(Android, ModAPI.LoadSprite("tk.png"), category, "Khan", "", "6", (Person) =>
                {
                    Utility.DoOnce("mdrAd6", () => ShowDialog());
                    Person.gameObject.OnlyOneTimeAction(() => Person.transform.localScale *= 0.8f);
                    Person.SetBodyTextures(ModAPI.LoadTexture("Khan/skin layer.png"));
                    Person.Limbs[0].transform.CreateSpriteObject(Vector3.zero, Vector3.one, ModAPI.LoadSprite("khan/head.png")).gameObject.GetOrAddComponent<VisibilityChanger>();
                    SpriteRenderer FaseRenderer = Person.Limbs[0].transform.CreateSpriteObject(Vector3.zero, Vector3.one, ModAPI.LoadSprite("khan/Fase.png"), true);
                    FaseRenderer.gameObject.GetOrAddComponent<FaseGlow>().Person = Person;
                    FaseRenderer.gameObject.GetOrAddComponent<VisibilityChanger>();
                }),
                Utility.CreateModification<PersonBehaviour>(Android, ModAPI.LoadSprite("tw.png"), category, "Worker", "", "6", (Person) =>
                {
                    Utility.DoOnce("mdrAd6", () => ShowDialog());
                    Person.gameObject.OnlyOneTimeAction(() => Person.transform.localScale *= 0.8f);
                    Person.SetBodyTextures(ModAPI.LoadTexture("worker/skin layer.png"));
                    Person.Limbs[0].transform.CreateSpriteObject(Vector3.zero, Vector3.one, ModAPI.LoadSprite("worker/head.png")).gameObject.GetOrAddComponent<VisibilityChanger>();
                    SpriteRenderer FaseRenderer = Person.Limbs[0].transform.CreateSpriteObject(Vector3.zero, Vector3.one, ModAPI.LoadSprite("worker/fase.png"), true);
                    FaseRenderer.gameObject.GetOrAddComponent<FaseGlow>().Person = Person;
                    FaseRenderer.gameObject.GetOrAddComponent<VisibilityChanger>();
                }),
                Utility.CreateModification<PersonBehaviour>(Human, ModAPI.LoadSprite("tt.png"), category, "Tessa", "", "7", (Person) =>
                {
                    Utility.DoOnce("mdrAd6", () => ShowDialog());
                    Person.SetBodyTextures(ModAPI.LoadTexture("Tessa/skin layer.png"));
                    Person.Limbs[0].transform.CreateSpriteObject(Vector3.zero, Vector3.one, ModAPI.LoadSprite("Tessa/head.png")).gameObject.GetOrAddComponent<VisibilityChanger>();
                    foreach (LimbBehaviour Limb in Person.Limbs)
                    {
                        Limb.VitalParts = new Bounds[] { };
                        Limb.PhysicalBehaviour.Properties = Metal;
                    }
                }),
                Utility.CreateModification<PersonBehaviour>(Human, ModAPI.LoadSprite("tpt.png"), category, "(Past) Tessa", "", "8", (Person) =>
                {
                    Utility.DoOnce("mdrAd6", () => ShowDialog());
                    Person.SetBodyTextures(ModAPI.LoadTexture("TessaPast/skin layer.png"));
                    Person.Limbs[0].transform.CreateSpriteObject(Vector3.zero, Vector3.one, ModAPI.LoadSprite("TessaPast/head.png"));
                    Person.Limbs[3].PhysicalBehaviour.spriteRenderer.sortingLayerName = Person.Limbs[4].PhysicalBehaviour.spriteRenderer.sortingLayerName;
                    SpriteRenderer Spriter = Person.Limbs[3].transform.CreateSpriteObject(Vector3.zero, Vector3.one, ModAPI.LoadSprite("TessaPast/lower body.png"));
                    Spriter.sortingLayerName = Person.Limbs[(int)Utility.LimbIdFromName.UpperLegFront].PhysicalBehaviour.spriteRenderer.sortingLayerName;
                    Spriter.sortingOrder = Person.Limbs[(int)Utility.LimbIdFromName.UpperLegFront].PhysicalBehaviour.spriteRenderer.sortingOrder + 1;
                    Spriter.gameObject.GetOrAddComponent<VisibilityChanger>();
                }),
                Utility.CreateModification(ModAPI.FindSpawnable("Beam Rifle"), ModAPI.LoadSprite("tr.png"), category, "Uzi Railgun", "", "91", (Instance) =>
                {
                    Utility.DoOnce("mdrAd6", () => ShowDialog());
                    BeamformerBehaviour beamformerBehaviour = Instance.GetOrAddComponent<BeamformerBehaviour>();
                    beamformerBehaviour.barrelPosition = new Vector3(-0.1f, 0.07f);
                    beamformerBehaviour.TemperatureCooldown = 5;
                    beamformerBehaviour.ExplosionForce = 25;
                    beamformerBehaviour.DirectionalForce = 25;
                    beamformerBehaviour.RecoilForce = 100;
                    beamformerBehaviour.AudioSource.clip = ModAPI.LoadSound("murder drones rail gun firing.mp3");
                    beamformerBehaviour.BeamLineRenderer.startColor = Color.green;
                    MaterialPropertyBlock propertyBlock = (MaterialPropertyBlock)beamformerBehaviour.GetField("propertyBlock");
                    propertyBlock.SetTexture("_MainTex", ModAPI.LoadTexture("Uzi/Railgun.png"));
                    PhysicalBehaviour Phys = Instance.GetOrAddComponent<PhysicalBehaviour>();
                    Phys.spriteRenderer.AdvancedSpriteChange(ModAPI.LoadSprite("Uzi/Railgun.png"));
                    Phys.spriteRenderer.material.SetTexture("_GlowMask", ModAPI.LoadTexture("Uzi/RailgunC.png"));
                    Phys.spriteRenderer.material.SetColor("_GlowColour", Color.green * 3);
                    Phys.spriteRenderer.material.SetTexture("_MainTex", ModAPI.LoadTexture("Uzi/Railgun.png"));
                    Instance.transform.GetChild(0).transform.localPosition = new Vector3(-0.1f, 0.07f);
                    beamformerBehaviour.BeamLineRenderer.transform.GetChild(0).GetComponent<SpriteRenderer>().color = Color.green;
                    Instance.transform.GetChild(3).GetChild(3).GetComponent<ParticleSystem>().startColor = Color.green;
                    Instance.transform.GetChild(3).GetChild(0).GetComponent<ParticleSystemRenderer>().material.SetColor("_Color", Color.green * 16);
                    Instance.transform.GetChild(3).GetChild(1).GetComponent<ParticleSystemRenderer>().materials[1].SetColor("_Color", Color.green * 16);
                    Instance.transform.GetChild(3).GetChild(2).GetComponent<ParticleSystemRenderer>().material.SetColor("_Color", Color.green);
                })
            });
        }
    }
    public class SkinChanger : MonoBehaviour
    {
        public int SkinIndex = 0;
        public (List<Texture2D> texture2s, List<(SpriteRenderer, List<Sprite>)> RenderObjs) Skins;
        private PersonBehaviour PersonBehaviour;
        public void Start()
        {
            PersonBehaviour = GetComponent<PersonBehaviour>();
            ChangeSkin();
            foreach (LimbBehaviour limb in PersonBehaviour.Limbs)
            {
                limb.PhysicalBehaviour.ContextMenuOptions.Buttons.Add(new ContextMenuButton("Change_Skin_Up_Dr", "Next Skin", "Change Skin", () => ChangeIndex(SkinIndex + 1)));
                limb.PhysicalBehaviour.ContextMenuOptions.Buttons.Add(new ContextMenuButton("Change_Skin_Down_Dr", "Previous Skin", "Change Skin", () => ChangeIndex(SkinIndex - 1)));
            }
        }
        private void ChangeIndex(float NewValue)
        {
            SkinIndex = NewValue > Skins.texture2s.Count - 1 ? SkinIndex = 0 : NewValue < 0 ? SkinIndex = Skins.Item1.Count - 1 : SkinIndex = (int)Mathf.Clamp(NewValue, 0, Skins.Item1.Count - 1);
            ChangeSkin();
        }
        private void ChangeSkin()
        {
            PersonBehaviour.SetBodyTextures(Skins.texture2s[SkinIndex]);
            foreach ((SpriteRenderer renderer, List<Sprite> sprites) in Skins.RenderObjs)
            {
                renderer.sprite = sprites[SkinIndex];
            }
        }
    }
    public class DronesRegrow : RegrowthModule.StandardPassiveController
    {
        public override bool DontRegrowthWithoutRoot => false;
        public override bool DisintegrationCounterSelfControl => false;
        public DisintegrationCounterBehaviour disintegrationCounter;
        public override bool createFakeLimbs => false;
        public override bool DontRegrowthDead => true;
        public override LimbDestroyType destroyType => LimbDestroyType.Custom;
        public override void AfterStart()
        {
            disintegrationCounter = regrowthModule.PersonBehaviour.gameObject.GetComponent<DisintegrationCounterBehaviour>();
            disintegrationCounter.DisintegrationCount = int.MaxValue;
        }
        public override Action<LimbBehaviour> DestroyLimbAction => (limb) =>
        {
            if (limb.gameObject.activeSelf)
            {
                ModAPI.CreateParticleEffect("Disintegration", limb.gameObject.transform.position);
                limb.PhysicalBehaviour.Disintegrate();
            }
        };
        public override void OnRegrowthLimb(LimbBehaviour limbBehaviour)
        {
            base.OnRegrowthLimb(limbBehaviour);
            if (limbBehaviour != limbBehaviour.Person.Limbs[3] || !limbBehaviour.TryGetComponent(out SwitchTail SwitchTail) || !SwitchTail.ToToggle.TryGetComponent(out DroneTail DroneTail))
            {
                return;
            }
            DroneTail.CreateJoint();
        }
    }
    public class CorrosiveNaniteAcid : TemporaryBodyLiquid
    {
        public override string GetDisplayName()
        {
            return "Corrosive Nanite Acid";
        }
        public CorrosiveNaniteAcid()
        {
            Color = Color.yellow;
        }
        public override bool ShouldCallOnEnterEveryUpdate
        {
            get
            {
                return true;
            }
        }
        public override float RemovalChancePerSecond
        {
            get
            {
                return base.RemovalChancePerSecond * 0.1f;
            }
        }
        public override void OnEnterContainer(BloodContainer container)
        {
        }
        public override void OnEnterLimb(LimbBehaviour Limb)
        {
            Limb.SkinMaterialHandler.AcidProgress += 0.003f * UnityEngine.Random.value;
            if (Limb.NodeBehaviour.IsConnectedToRoot)
            {
                foreach (LimbBehaviour limb in Limb.Person.Limbs)
                {
                    if (limb.NodeBehaviour.IsConnectedToRoot)
                    {
                        limb.SkinMaterialHandler.AcidProgress += 0.003f * UnityEngine.Random.value;
                        if (limb.SkinMaterialHandler.AcidProgress > 0.75f && !limb.Broken && UnityEngine.Random.value > 0.975f)
                        {
                            limb.BreakBone();
                        }
                        if (limb.SkinMaterialHandler.AcidProgress > 0.9f && limb.HasJoint && UnityEngine.Random.value > 0.975f)
                        {
                            limb.Slice();
                        }
                    }
                }
                Limb.Person.AddPain(UnityEngine.Random.value);
            }
        }
        public override void OnExitContainer(BloodContainer container)
        {
        }
        public const string ID = "Corrosive Nanite Acid";
    }
    public class DroneHead : MonoBehaviour
    {
        private void OnCollisionEnter2D(Collision2D Collision)
        {
            if (Utils.GetAverageImpulse(Collision.contacts, Collision.contacts.Length) > 0.6f && Collision.collider.transform.root.TryGetComponent(out PersonBehaviour person))
            {
                foreach (LimbBehaviour limb in person.Limbs)
                {
                    limb.CirculationBehaviour.RemoveLiquid(Liquid.GetLiquid("Corrosive Nanite Acid"), 1);
                }
            }
        }
    }
    public class AcidTail : MonoBehaviour
    {
        public BladeSharp BladeSharp;
        private void Start() => BladeSharp = gameObject.GetOrAddComponent<BladeSharp>();
        private void FixedUpdate()
        {
            foreach (var Value in BladeSharp.softConnections)
            {
                if (Value.Key.TryGetComponent(out CirculationBehaviour circulationBehaviour))
                {
                    circulationBehaviour.AddLiquid(Liquid.GetLiquid("Corrosive Nanite Acid"), 0.01f);
                }
            }
        }
    }
    public class SwitchTail : MonoBehaviour
    {
        public bool Enabled = true;
        public PhysicalBehaviour Phys;
        public GameObject ToToggle;
        private void Start()
        {
            Toggle();
            Phys.ContextMenuOptions.Buttons.Add(new ContextMenuButton("Toggle_Tail_Dr", "Toggle Tail", "Toggle Tail", () =>
            {
                Enabled = !Enabled;
                Toggle();
            }));
        }
        private void Toggle()
        {
            Collider2D[] componentsInChildren = ToToggle.GetComponentsInChildren<Collider2D>();
            for (int i = 0; i < componentsInChildren.Length; i++)
            {
                componentsInChildren[i].enabled = Enabled;
            }
            Renderer[] componentsInChildren2 = ToToggle.GetComponentsInChildren<Renderer>();
            for (int i = 0; i < componentsInChildren2.Length; i++)
            {
                componentsInChildren2[i].enabled = Enabled;
            }
            if (TryGetComponent<BloodTankBehaviour>(out var component))
            {
                component.enabled = Enabled;
            }
            foreach (MonoBehaviour monoBehaviour in ToToggle.GetComponents<MonoBehaviour>())
            {
                monoBehaviour.enabled = Enabled;
            }
        }
    }
    public class DroneTail : MonoBehaviour
    {
        public Material TailMaterial;
        public PhysicalBehaviour Phys;
        public BladeSharp BladeSharp;
        public PersonBehaviour Person;
        public FixedJoint2D FixedJoint;
        public Action UseAction;
        private void Start()
        {
            Phys = GetComponent<PhysicalBehaviour>();
            gameObject.BetterDestroy<CableBehaviour>();
            gameObject.BetterDestroy<DistanceJoint2D>();
            BladeSharp = gameObject.GetOrAddComponent<BladeSharp>();
            BladeSharp.PhysicalBehaviour = Phys;
            BladeSharp.SharpCollider = Phys.colliders.Last();
            CreateJoint();
        }
        public void CreateJoint()
        {
            FixedJoint = gameObject.GetOrAddComponent<FixedJoint2D>();
            FixedJoint.connectedBody = Person.Limbs[3].PhysicalBehaviour.rigidbody;
            CableBehaviour cableBehaviour = gameObject.AddComponent<CableBehaviour>();
            cableBehaviour.typedJoint = gameObject.GetOrAddComponent<DistanceJoint2D>();
            cableBehaviour.typedJoint.autoConfigureConnectedAnchor = false;
            cableBehaviour.typedJoint.autoConfigureDistance = false;
            cableBehaviour.typedJoint.maxDistanceOnly = true;
            cableBehaviour.typedJoint.distance = 2;
            cableBehaviour.typedJoint.connectedBody = Person.Limbs[3].PhysicalBehaviour.rigidbody;
            cableBehaviour.typedJoint.connectedAnchor = new Vector2(-0.1158f, -0.1004f);
            cableBehaviour.typedJoint.anchor = new Vector2(0.013f, -0.17f);
            cableBehaviour.WireColor = Color.white;
            cableBehaviour.WireMaterial = TailMaterial;
            cableBehaviour.WireWidth = 0.04f;
        }
        private void Use()
        {
            UseAction?.Invoke();
            BladeSharp.enabled = FixedJoint != null;
            if (FixedJoint != null)
            {
                Destroy(FixedJoint);
            }
            else
            {
                FixedJoint = gameObject.GetOrAddComponent<FixedJoint2D>();
                FixedJoint.connectedBody = Person.Limbs[3].PhysicalBehaviour.rigidbody;
            }
        }
    }
    public class Drone : MonoBehaviour
    {
        public PersonBehaviour Person;
        public SpriteRenderer FaseRenderer;
        public SpriteRenderer Wings;
        public Sprite BasedFase;
        public Sprite XFase;
        public bool FaseSwitched = false;
        public bool WingsSwitched = true;
        private void Start()
        {
            FaseRenderer.gameObject.GetOrAddComponent<FaseGlow>().Person = Person;
            FaseRenderer.gameObject.GetOrAddComponent<VisibilityChanger>();
            Wings.gameObject.GetOrAddComponent<VisibilityChanger>();
            Person.Limbs[0].PhysicalBehaviour.ContextMenuOptions.Buttons.Add(new ContextMenuButton("Toggle_Fase_", "Toggle Fase", "Toggle Fase", () => SwitchFase()));
            Person.Limbs[1].PhysicalBehaviour.ContextMenuOptions.Buttons.Add(new ContextMenuButton("Toggle_Wings_", "Toggle Wings", "Toggle Wings", () => SwitchWings()));
            SwitchFase(false);
            SwitchWings(false);
            foreach (LimbBehaviour Limb in Person.Limbs)
            {
                if (Limb.GripBehaviour)
                {
                    Limb.gameObject.GetOrAddComponent<DroneHand>().Limb = Limb;
                }
            }
        }
        private void SwitchFase(bool Switch = true)
        {
            if (Switch)
            {
                FaseSwitched = !FaseSwitched;
            }
            FaseRenderer.sprite = FaseSwitched ? XFase : BasedFase;
        }
        private void SwitchWings(bool Switch = true)
        {
            if (Switch)
            {
                WingsSwitched = !WingsSwitched;
            }
            Wings.gameObject.SetActive(WingsSwitched);
        }
    }
    public class DroneHand : MonoBehaviour
    {
        public int State;
        public static Sprite BladeSprite;
        [SkipSerialisation]
        public SpriteRenderer Claw;
        [SkipSerialisation]
        public SpriteRenderer Gun;
        [SkipSerialisation]
        public GameObject Blade;
        public LimbBehaviour Limb;
        private float T;
        private BlasterBehaviour BlasterBehaviour => ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>();
        private void Start()
        {
            Claw = transform.CreateSpriteObject(Vector3.zero, Vector3.one, Utility.LoadSprite("parts/claw.png"));
            Claw.transform.localPosition = new Vector3(0, -0.2996f);
            Gun = transform.CreateSpriteObject(Vector3.zero, Vector3.one, Utility.LoadSprite("parts/gun.png"));
            Gun.transform.localPosition = new Vector3(0, -0.2563f);
            Limb.PhysicalBehaviour.ContextMenuOptions.Buttons.Add(new ContextMenuButton(() => State != 0, "Change_0_", "None Weapon", "None Weapon", () => UpdateState(0)));
            Limb.PhysicalBehaviour.ContextMenuOptions.Buttons.Add(new ContextMenuButton(() => State != 1, "Change_1_", "Claw Weapon", "Claw Weapon", () => UpdateState(1)));
            Limb.PhysicalBehaviour.ContextMenuOptions.Buttons.Add(new ContextMenuButton(() => State != 2, "Change_2_", "Gun Weapon", "Gun Weapon", () => UpdateState(2)));
            Limb.PhysicalBehaviour.ContextMenuOptions.Buttons.Add(new ContextMenuButton(() => State != 3, "Change_3_", "Blade Weapon", "Blade Weapon", () => UpdateState(3)));
            Limb.PhysicalBehaviour.ContextMenuOptions.Buttons.Add(new ContextMenuButton(() => State != 3, "Change_4_", "EMP Weapon", "EMP Weapon", () => UpdateState(4)));
            UpdateState(-1);
        }
        private void Update()
        {
            if (State == 2)
            {
                if (!Limb.PhysicalBehaviour.IsBeingUsedContinuously())
                {
                    return;
                }
                T += Time.deltaTime;
                if (T > 0.135f)
                {
                    T = 0;
                    GameObject bolt = Instantiate(BlasterBehaviour.Bolt, transform.TransformPoint(new Vector3(0, -0.4f)), Quaternion.identity);
                    bolt.transform.eulerAngles = new Vector3(transform.eulerAngles.x, transform.eulerAngles.y, transform.eulerAngles.z - 90);
                    TrailRenderer TrailRenderer = bolt.GetComponent<TrailRenderer>();
                    TrailRenderer.startColor = Color.yellow;
                    TrailRenderer.endColor = Color.yellow;
                    bolt.transform.Find("glow2").GetComponent<SpriteRenderer>().color = Color.yellow;
                    Limb.PhysicalBehaviour.MainAudioSource.enabled = true;
                    Limb.PhysicalBehaviour.MainAudioSource.PlayOneShot(BlasterBehaviour.Clips.PickRandom());
                }
            }
        }
        private void Use()
        {
            if (State != 4)
            {
                return;
            }
            Instantiate(ModAPI.FindSpawnable("EMP Generator").Prefab.GetComponent<EMPBehaviour>().Effect, transform.position, Quaternion.identity).transform.localScale *= 0.15f;
            Vector3 position = transform.position;
            PhysicalBehaviour[] physicalBehaviours = Limb.Person.Limbs.Select(l => l.PhysicalBehaviour).ToArray();
            foreach (PhysicalBehaviour item in Global.main.PhysicalObjectsInWorld)
            {
                if (!(UnityEngine.Random.value < 0.25f) && (position - item.transform.position).sqrMagnitude < 100 && !physicalBehaviours.Contains(item))
                {
                    item.SendMessage("OnEMPHit", SendMessageOptions.DontRequireReceiver);
                }
            }
        }
        private void OnCollisionEnter2D(Collision2D Collision)
        {
            if (State == 1 && Collision.collider.TryGetComponent(out PhysicalBehaviour Phys) && Utils.GetAverageImpulse(Collision.contacts, Collision.contacts.Length) > 0.6f)
            {
                if (UnityEngine.Random.value > 0.35f)
                {
                    Phys.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
                }
                Utility.InvokeMultTime(UnityEngine.Random.Range(3, 5), (init) => Phys.SendMessage("Shot", new Shot((transform.position - Phys.transform.position).normalized, Collision.GetContact(0).point, UnityEngine.Random.Range(99, 125)), SendMessageOptions.DontRequireReceiver));
            }
        }
        private void UpdateState(int state)
        {
            if (state != -1)
            {
                State = state;
            }
            Claw.gameObject.SetActive(State == 1);
            Gun.gameObject.SetActive(State == 2);
            if (Blade != null)
            {
                Destroy(Blade);
            }
            if (State == 3)
            {
                Blade = Utility.GetPerformedMod(ModAPI.FindSpawnable("Crossbow Bolt"), transform.position);
                Blade.transform.SetParent(transform);
                gameObject.InvokeOnStart(() => Blade.transform.localScale = Vector3.one);
                Blade.transform.rotation = transform.rotation;
                Blade.transform.localPosition = new Vector3(0, -0.3714f);
                Blade.GetOrAddComponent<Optout>();
                PhysicalBehaviour PhysicalBehaviour = Blade.GetComponent<PhysicalBehaviour>();
                Blade.AdvancedSpriteChange(BladeSprite, true);
                BladeSharp BladeSharp = Blade.GetOrAddComponent<BladeSharp>();
                BladeSharp.PhysicalBehaviour = PhysicalBehaviour;
                BladeSharp.SharpCollider = PhysicalBehaviour.colliders.Last();
                FixedJoint2D fixedJoint2D = gameObject.GetOrAddComponent<FixedJoint2D>();
                fixedJoint2D.connectedBody = PhysicalBehaviour.rigidbody;
                fixedJoint2D.autoConfigureConnectedAnchor = false;
                fixedJoint2D.connectedAnchor = new Vector2(0, 0.3714f);
                transform.root.gameObject.NoChildCollide();
            }
        }
    }
    public class BladeSharp : MonoBehaviour, Messages.IOnBeforeSerialise, Messages.IOnAfterDeserialise
    {
        public class SoftConnection
        {
            [NonSerialized]
            public FrictionJoint2D joint;
            public PhysicalBehaviour phys;
            public Collider2D coll;
            [NonSerialized]
            public bool shouldBeDeleted;
            public SoftConnection(FrictionJoint2D joint, PhysicalBehaviour phys, Collider2D coll)
            {
                this.joint = joint;
                this.phys = phys;
                this.coll = coll;
                shouldBeDeleted = false;
            }
        }
        [SkipSerialisation]
        public PhysicalBehaviour PhysicalBehaviour;
        [SkipSerialisation]
        public Collider2D SharpCollider;
        [SkipSerialisation]
        public float ConnectionStrength = 1600f;
        [SkipSerialisation]
        public float MinSpeed = 0.01f;
        [SkipSerialisation]
        public float MinSoftness = 0f;
        [SkipSerialisation]
        public Vector2 Tip = Vector2.up;
        [SkipSerialisation]
        public LayerMask LayerMask = 10752;
        [HideInInspector]
        public Guid[] SerialisableVictims = new Guid[0];
        private readonly Collider2D[] buffer = new Collider2D[16];
        private int bufferLength;
        [SkipSerialisation]
        public readonly Dictionary<PhysicalBehaviour, SoftConnection> softConnections = new Dictionary<PhysicalBehaviour, SoftConnection>();
        private void FixedUpdate()
        {
            bool flag = PhysicalBehaviour.rigidbody.GetRelativePointVelocity(Tip).magnitude > MinSpeed;
            ProcessSoftConnections(flag, flag ? 10f : ConnectionStrength);
        }
        private void ProcessSoftConnections(bool shouldSaw = true, float connectionStrength = 2f)
        {
            bufferLength = SharpCollider.OverlapCollider(new ContactFilter2D
            {
                layerMask = LayerMask,
                useLayerMask = true
            }, buffer);
            foreach (KeyValuePair<PhysicalBehaviour, SoftConnection> softConnection in softConnections)
            {
                softConnection.Value.shouldBeDeleted = true;
            }
            for (int i = 0; i < bufferLength; i++)
            {
                Collider2D collider2D = buffer[i];
                if (!(collider2D.transform.root != transform.root) || !Global.main.PhysicalObjectsInWorldByTransform.TryGetValue(collider2D.transform, out var value))
                {
                    continue;
                }
                if (softConnections.TryGetValue(value, out var value2))
                {
                    value2.shouldBeDeleted = !value2.coll || !value2.joint || !value2.phys;
                    if (!value2.shouldBeDeleted)
                    {
                        Vector3 position = GetHitPoint(collider2D);
                        value2.joint.anchor = value2.phys.transform.InverseTransformPoint(position);
                        value2.joint.maxForce = connectionStrength;
                        value2.joint.maxTorque = connectionStrength;
                    }
                }
                else if (shouldSaw && value.Properties.Softness >= MinSoftness)
                {
                    SoftConnect(value, collider2D, connectionStrength);
                }
            }
            while (true)
            {
                KeyValuePair<PhysicalBehaviour, SoftConnection>? keyValuePair = null;
                foreach (KeyValuePair<PhysicalBehaviour, SoftConnection> softConnection2 in softConnections)
                {
                    if (softConnection2.Value.shouldBeDeleted)
                    {
                        keyValuePair = softConnection2;
                        if ((bool)softConnection2.Value.coll)
                        {
                            IgnoreCollisionStackController.IgnoreCollisionSubstituteMethod(softConnection2.Value.coll, SharpCollider, ignore: false);
                        }
                        break;
                    }
                }
                if (keyValuePair.HasValue)
                {
                    KeyValuePair<PhysicalBehaviour, SoftConnection> value3 = keyValuePair.Value;
                    if ((bool)value3.Value.joint)
                    {
                        Destroy(value3.Value.joint);
                    }
                    softConnections.Remove(value3.Key);
                    continue;
                }
                break;
            }
        }
        private void OnDisable()
        {
            OnDestroy();
        }
        private void OnDestroy()
        {
            foreach (KeyValuePair<PhysicalBehaviour, SoftConnection> softConnection in softConnections)
            {
                Destroy(softConnection.Value.joint);
            }
            softConnections.Clear();
        }
        public void OnBeforeSerialise()
        {
            SerialisableVictims = softConnections.Where(delegate (KeyValuePair<PhysicalBehaviour, SoftConnection> p)
            {
                SoftConnection value2 = p.Value;
                return !value2.shouldBeDeleted && (bool)value2.phys && (bool)value2.joint && (bool)value2.coll;
            }).Select(delegate (KeyValuePair<PhysicalBehaviour, SoftConnection> p)
            {
                SoftConnection value = p.Value;
                try
                {
                    return value.phys.GetComponent<SerialisableIdentity>().UniqueIdentity;
                }
                catch (Exception)
                {
                    return default(Guid);
                }
            }).ToArray();
        }
        public void OnAfterDeserialise(List<GameObject> gameobjects)
        {
            IEnumerable<SerialisableIdentity> source = gameobjects.SelectMany((GameObject c) => c.GetComponentsInChildren<SerialisableIdentity>());
            int i;
            for (i = 0; i < SerialisableVictims.Length; i++)
            {
                SerialisableIdentity serialisableIdentity = source.FirstOrDefault((SerialisableIdentity s) => s.UniqueIdentity == SerialisableVictims[i]);
                if (!serialisableIdentity || !serialisableIdentity.TryGetComponent<PhysicalBehaviour>(out var component))
                {
                    Debug.LogWarning($"Victim with ID {SerialisableVictims[i]} does not exist");
                }
                else if (!component || component == null)
                {
                    Debug.LogWarning("Stab victim is null");
                }
                else
                {
                    SoftConnect(component, component.GetComponent<Collider2D>(), 2f);
                }
            }
        }
        private void SoftConnect(PhysicalBehaviour otherPhys, Collider2D coll, float connectionStrength)
        {
            if ((bool)otherPhys && (bool)coll)
            {
                Vector2 hitPoint = GetHitPoint(coll);
                FrictionJoint2D frictionJoint2D = otherPhys.gameObject.AddComponent<FrictionJoint2D>();
                frictionJoint2D.autoConfigureConnectedAnchor = true;
                frictionJoint2D.enableCollision = true;
                frictionJoint2D.maxForce = connectionStrength;
                frictionJoint2D.connectedBody = PhysicalBehaviour.rigidbody;
                frictionJoint2D.maxTorque = connectionStrength;
                frictionJoint2D.anchor = otherPhys.transform.InverseTransformPoint(hitPoint);
                IgnoreCollisionStackController.IgnoreCollisionSubstituteMethod(coll, SharpCollider);
                Stabbing stabbing = new Stabbing(PhysicalBehaviour, otherPhys, (transform.position - otherPhys.transform.position).normalized, hitPoint);
                otherPhys.SendMessage("Stabbed", stabbing, SendMessageOptions.DontRequireReceiver);
                otherPhys.SendMessage("Shot", new Shot((transform.position - otherPhys.transform.position).normalized, hitPoint, 65), SendMessageOptions.DontRequireReceiver);
                otherPhys.SendMessage("Shot", new Shot((transform.position - otherPhys.transform.position).normalized, hitPoint, 75), SendMessageOptions.DontRequireReceiver);
                gameObject.SendMessage("Lodged", stabbing, SendMessageOptions.DontRequireReceiver);
                softConnections.Add(otherPhys, new SoftConnection(frictionJoint2D, otherPhys, coll));
            }
        }
        private Vector2 GetHitPoint(Collider2D coll)
        {
            Vector2 position = coll.ClosestPoint(transform.position);
            return SharpCollider.ClosestPoint(position);
        }
    }
    public class VisibilityChanger : MonoBehaviour
    {
        private SkinMaterialHandler SkinMaterialHandler;
        private SpriteRenderer SpriteRenderer;
        private void Start()
        {
            SkinMaterialHandler = transform.parent.GetComponent<SkinMaterialHandler>();
            SpriteRenderer = GetComponent<SpriteRenderer>();
            FixedUpdate();
        }
        private void FixedUpdate() => SpriteRenderer.forceRenderingOff = !SkinMaterialHandler.IsSkinVisible;
    }
    public class FaseGlow : MonoBehaviour
    {
        private float t = 0;
        private SpriteRenderer GlowSpriteRenderer;
        public PersonBehaviour Person;
        private void Start() => GlowSpriteRenderer = GetComponent<SpriteRenderer>();
        private void FixedUpdate()
        {
            if (Person.IsAlive() && t <= 1)
            {
                GlowSpriteRenderer.color = new Color(GlowSpriteRenderer.color.r, GlowSpriteRenderer.color.g, GlowSpriteRenderer.color.b, Mathf.Lerp(0.012f, 0.75f, t));
                t += 2 * Time.deltaTime;
            }
            else if (!Person.IsAlive() && t >= 0)
            {
                GlowSpriteRenderer.color = new Color(GlowSpriteRenderer.color.r, GlowSpriteRenderer.color.g, GlowSpriteRenderer.color.b, Mathf.Lerp(0.012f, 0.75f, t));
                t -= 2 * Time.deltaTime;
            }
        }
    }
    public class Regeneration : MonoBehaviour
    {
        public PersonBehaviour Person;
        private void Start() => StartCoroutine(RegenCoroutine());
        private IEnumerator RegenCoroutine()
        {
            if (Person.IsAlive())
            {
                Person.Consciousness *= 1.2f;
                Person.ShockLevel *= 0.99f;
                Person.PainLevel *= 0.99f;
                Person.Braindead = false;
                Person.BrainDamaged = false;
                foreach (LimbBehaviour Limb in Person.Limbs)
                {
                    if (!Limb.gameObject.activeSelf || !Limb.NodeBehaviour.IsConnectedToRoot)
                    {
                        break;
                    }
                    Liquid CorrosiveNaniteAcid = Liquid.GetLiquid("Corrosive Nanite Acid");
                    Limb.CirculationBehaviour.RemoveLiquid(CorrosiveNaniteAcid, Limb.CirculationBehaviour.GetAmount(CorrosiveNaniteAcid) * 0.03f);
                    Limb.HealLimb();
                }
            }
            yield return new WaitForSeconds(0.01f);
            StartCoroutine(RegenCoroutine());
        }
    }
}

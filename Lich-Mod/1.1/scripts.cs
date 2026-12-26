using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Utility01;

namespace Lich
{
    public static class Lich
    {
        public static void OnLoad()
        {
            Utility.ModMetaCache();
            var bundle = AssetBundleExtractor.LoadFromFile(Utility.modPath + "\\dissolve");
            Rott.Dissolve = AssetBundleExtractor.LoadFromBundle<Material>(bundle, "Unlit_Dissolve");
            Utility.DoOnce("0710230411", () =>
            {
                var dialog = (DialogBox)null;
                dialog = DialogBoxManager.Dialog(Utility.GetTranslatedString("<size=200%>Lich Mod Adventure Time<size=100%>\nI recommend to see the guide on how to use it!", "<size=200%>Lich Mod Adventure Time<size=100%>\nРекомендую посмотреть гайд как использовать мод!"), new DialogButton[]
                {
                new DialogButton("Watch Guide", false, () => Utility.OpenLink("https://youtu.be/zp3sLhk804w")),
                new DialogButton("Acid Sea Reloaded", false, () => Utility.OpenLink("https://youtu.be/zp3sLhk804w")),
                new DialogButton("Discord Server", false, () => Utility.OpenLink("https://discord.gg/tUvF8jmbWm")),
                new DialogButton("Patreon/Boosty", false, () => Utility.OpenLink("https://01studio.ru/donate")),
                new DialogButton("Close", true),
                });
            });
        }
        public static void Main()
        {
            Utility.Sprites = new Dictionary<string, Sprite>
            {
                ["skin"] = ModAPI.LoadSprite("Sprites/skin layer.png"),
                ["hat"] = ModAPI.LoadSprite("Sprites/hat.png", 2),
                ["lower body"] = ModAPI.LoadSprite("Sprites/lower body.png", 2),
                ["upper body"] = ModAPI.LoadSprite("Sprites/upper body.png", 2)
            };
            SpawnableAsset Human = ModAPI.FindSpawnable("Human");
            Utility.Tag = " - Lich Mod";
            Utility.GlobalRegister(new Modification[]
            {
                Utility.CreateModification<PersonBehaviour>(Human, ModAPI.LoadSprite("Thumbs/Lich.png"), Human.Category, "Lich", "", "1", (Person) =>
                {
                    var rm = Person.gameObject.GetOrAddComponent<RegrowthModule>();
                    var glight = ModAPI.CreateLight(Person.Limbs[0].transform, Color.green);
                    glight.gameObject.GetOrAddComponent<Optout>();
                    glight.SpriteRenderer.enabled = false;
                    Person.Limbs[0].gameObject.GetOrAddComponent<UseEventTrigger>().Action = () =>
                    {
                        foreach (MapLightBehaviour light in GameObject.FindObjectsOfType<MapLightBehaviour>())
                        {
                            if(light.Activated) light.Deactivate(0);
                            else light.Activate(0);

                            glight.SpriteRenderer.enabled = light.Activated;

                            if(!light.Activated) continue;
                            foreach(var pe in GameObject.FindObjectsOfType<PersonBehaviour>())
                            {
                                if(pe == Person) continue;
                                pe.Consciousness = 0;
                                foreach(var l in pe.Limbs)
                                {
                                    l.Numbness = 1f;
                                }
                            }
                        }
                    };
                    rm.controller = Person.gameObject.GetOrAddComponent<LichRegrowthController>();
                    Person.SetBodyTextures(Utility.Sprites["skin"].texture, Utility.Sprites["skin"].texture, null, 2f);
                    Person.gameObject.GetOrAddComponent<LichRegeneration>().Person = Person;
                    Person.Limbs[(int)Utility.LimbIdFromName.Head].transform.CreateSpriteObject(Vector3.zero, Vector3.one, Utility.Sprites["hat"]);
                    SpriteRenderer a = Person.Limbs[(int)Utility.LimbIdFromName.UpperBody].transform.CreateSpriteObject(Vector3.zero, Vector3.one, Utility.Sprites["upper body"]);
                    a.sortingLayerName = Person.Limbs[(int)Utility.LimbIdFromName.UpperArmFront].PhysicalBehaviour.spriteRenderer.sortingLayerName;
                    a.sortingOrder = Person.Limbs[(int)Utility.LimbIdFromName.UpperArmFront].PhysicalBehaviour.spriteRenderer.sortingOrder + 1;
                    Person.Limbs[(int)Utility.LimbIdFromName.LowerBody].PhysicalBehaviour.spriteRenderer.sortingLayerName = Person.Limbs[(int)Utility.LimbIdFromName.UpperLegFront].PhysicalBehaviour.spriteRenderer.sortingLayerName;
                    Person.Limbs[(int)Utility.LimbIdFromName.LowerBody].transform.CreateSpriteObject(Vector3.zero, Vector3.one, Utility.Sprites["lower body"]);
                    Person.gameObject.OnlyOneTimeAction(() =>
                    {
                        Person.transform.localScale *= 2.5f;
                        Person.Limbs[(int)Utility.LimbIdFromName.LowerArm].transform.localScale = new Vector3(1f, 1.5f);
                        Person.Limbs[(int)Utility.LimbIdFromName.LowerArmFront].transform.localScale = new Vector3(1f, 1.5f);
                        Person.Limbs[(int)Utility.LimbIdFromName.LowerArm].transform.localPosition = new Vector3(0.002f, -0.6291f);
                        Person.Limbs[(int)Utility.LimbIdFromName.LowerArmFront].transform.localPosition = new Vector3(0.002f, -0.6291f);
                        foreach (LimbBehaviour Limb in Person.Limbs)
                        {
                            if (new LimbBehaviour.BodyPart[] { LimbBehaviour.BodyPart.Head, LimbBehaviour.BodyPart.Arms }.Contains(Limb.RoughClassification))
                            {
                                Limb.transform.localPosition = new Vector3(0, Limb.transform.localPosition.y);
                            }
                            Limb.SkinMaterialHandler.intensityMultiplier *= 0.3f;
                            Limb.ShotDamageMultiplier *= 0.4f;
                            Limb.ImpactPainMultiplier *= 0;
                            Limb.BaseStrength *= 8;
                            Limb.Health *= 15000;
                            Limb.InitialHealth *= 15000;
                            Limb.RegenerationSpeed *= 150000;
                            Limb.PhysicalBehaviour.TrueInitialMass *= 4;
                            Limb.PhysicalBehaviour.Disintegratable = false;
                            Limb.IsZombie = true;
                        }
                    });
                    foreach (LimbBehaviour Limb in Person.Limbs)
                    {
                        Limb.SkinMaterialHandler.ShouldRot = false;
                        if (Limb.GetComponent<GripBehaviour>())
                        {
                            Limb.gameObject.GetOrAddComponent<LichHandsStuff>().Limb = Limb;
                        }
                        Limb.BloodDecal.Color = new Color(0, 0, 0, 0);
                    }
                }),
            });
        }
    }
    public class LichRegrowthController : RegrowthModule.StandardPassiveDeadpool
    {
        public override bool createFakeLimbs => false;
        public override LimbDestroyType destroyType => LimbDestroyType.Custom;
        public override void OnRegrowthLimb(LimbBehaviour limbBehaviour)
        {
            base.OnRegrowthLimb(limbBehaviour);
            limbBehaviour.PhysicalBehaviour.Disintegratable = false;
        }
        private static readonly Action<LimbBehaviour> value = (LimbBehaviour Limb) => { Limb.PhysicalBehaviour.Disintegratable = true; Limb.Crush(); };
        public override Action<LimbBehaviour> DestroyLimbAction => value;
    }
    public class LichRegeneration : MonoBehaviour
    {
        internal PersonBehaviour Person;
        private void FixedUpdate()
        {
            Person.Consciousness = 1;
            Person.ShockLevel = 0;
            Person.PainLevel = 0;
            Person.Braindead = false;
            Person.BrainDamaged = false;
            foreach (LimbBehaviour Limb in Person.Limbs)
            {
                if (!Limb.gameObject.activeSelf || !Limb.NodeBehaviour.IsConnectedToRoot)
                {
                    break;
                }
                if (Limb.TryGetComponent(out HingeJoint2D Joint))
                {
                    Joint.breakForce = float.PositiveInfinity;
                    Joint.breakTorque = float.PositiveInfinity;
                }
                Limb.BreakingThreshold = Mathf.Infinity;
                Limb.PhysicalBehaviour.Extinguish();
                Limb.HealLimb();
            }
        }
    }
    public class LichHandsStuff : MonoBehaviour
    {
        internal LimbBehaviour Limb;
        public enum Modes
        {
            None,
            Touch,
            Fire
        }
        public Modes Mode;
        private void FixedUpdate()
        {
            if (Mode != Modes.Touch)
            {
                return;
            }
            foreach ((Collider2D collider, Vector2) Contacts in Limb.PhysicalBehaviour.GetCurrentContacts())
            {
                PhysicalBehaviour physical = Contacts.collider.GetComponent<PhysicalBehaviour>();
                if (!physical)
                {
                    return;
                }
                physical.gameObject.GetOrAddComponent<Rott>().value -= 0.01f;
            }
        }
        private void Start()
        {
            Limb.PhysicalBehaviour.ContextMenuOptions.Buttons.Add(new ContextMenuButton(() => Mode != Modes.None, "Ls_None", "None Mode", "None Mode", () => Mode = Modes.None));
            Limb.PhysicalBehaviour.ContextMenuOptions.Buttons.Add(new ContextMenuButton(() => Mode != Modes.Touch, "Ls_Touch", "Touch Mode", "Touch Mode", () => Mode = Modes.Touch));
            Limb.PhysicalBehaviour.ContextMenuOptions.Buttons.Add(new ContextMenuButton(() => Mode != Modes.Fire, "Ls_Fire", "Fire Mode", "Fire Mode", () => Mode = Modes.Fire));
            var flame = Utility.CreateChildObject(ModAPI.FindSpawnable("Flamethrower").Prefab, transform);
            flame.GetOrAddComponent<AudioSourceTimeScaleBehaviour>();
            foreach (var col in flame.GetComponents<Collider2D>())
            {
                col.Destroy();
            }
            flame.GetComponent<Rigidbody2D>().Destroy();
            flame.GetComponent<PhysicalBehaviour>().Destroy();
            flame.GetComponent<SpriteRenderer>().Destroy();
            FlamethrowerBehaviour flamethrowerBehaviour = flame.GetComponent<FlamethrowerBehaviour>();
            LichFlames LichFlames = flame.GetOrAddComponent<LichFlames>();
            LichFlames.LimbStuff = this;
            LichFlames.particlePrefab = flamethrowerBehaviour.particlePrefab;
            LichFlames.Muzzle = flamethrowerBehaviour.Muzzle;
            LichFlames.IgnitionSound = flamethrowerBehaviour.IgnitionSound;
            LichFlames.IgnitionSource = flamethrowerBehaviour.IgnitionSource;
            LichFlames.LayerMask = flamethrowerBehaviour.LayerMask;
            flamethrowerBehaviour.Destroy();
            flame.GetOrAddComponent<Optout>();
            if (Limb.transform.lossyScale.x > 0)
            {
                flame.transform.localPosition = new Vector3(-0.1f, 0.3f, 0f);
                flame.transform.localRotation = new Quaternion(0, 0, 0.7071f, -0.7071f);
            }
            else
            {
                flame.transform.localPosition = new Vector3(0.1f, -0.9f, 0);
                flame.transform.localRotation = new Quaternion(0, 0, 0.7071f, 0.7071f);
            }
        }
    }
    public class LichFlames : MonoBehaviour
    {
        private void Update()
        {
            time += Time.deltaTime;
            if (LimbStuff.Mode != LichHandsStuff.Modes.Fire)
            {
                return;
            }
            if (LimbStuff.Limb.PhysicalBehaviour.StartedBeingUsedContinuously())
            {
                IgnitionSource.PlayOneShot(IgnitionSound);
                IgnitionSource.Play();
                IgnitionSource.time = UnityEngine.Random.value * IgnitionSource.clip.length;
                time = 0f;
            }
            if (LimbStuff.Limb.PhysicalBehaviour.IsBeingUsedContinuously() && LimbStuff.Limb.PhysicalBehaviour.Wetness <= 0f)
            {
                time += Time.deltaTime;
                if (time > 0.02f)
                {
                    time = 0f;
                    GameObject gameObject = PoolGenerator.Instance.RequestPrefab(particlePrefab, Muzzle.position);
                    if (gameObject)
                    {
                        gameObject.transform.right = Muzzle.right * transform.localScale.x * 0.8f;
                        gameObject.transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, 1f);
                        foreach (ParticleSystem particleSystem in gameObject.GetComponentsInChildren<ParticleSystem>())
                        {
                            particleSystem.startColor = Color.green;
                        }
                    }
                    for (int i = 0; i < 10; i++)
                    {
                        RaycastHit2D Hit = Physics2D.Raycast(LimbStuff.Limb.transform.TransformPoint(new Vector2(0, -0.2f)), (Vector2)LimbStuff.Limb.transform.TransformDirection(Vector2.down) + UnityEngine.Random.insideUnitCircle * 0.6f, 6, LayerMask.GetMask("Objects", "Debris", "CollidingDebris"));
                        if (Hit.collider != null && Hit.collider.transform.root != transform.root && Hit.collider.gameObject.activeSelf && Hit.collider.TryGetComponent(out PhysicalBehaviour physicalBehaviour))
                        {
                            Rott Rott = physicalBehaviour.gameObject.GetOrAddComponent<Rott>();
                            Rott.value -= 0.01f;
                        }
                    }
                }
            }
            if (LimbStuff.Limb.PhysicalBehaviour.StoppedBeingUsedContinuously() && IgnitionSource.isPlaying)
            {
                IgnitionSource.Stop();
            }
        }
        public GameObject particlePrefab;
        public Transform Muzzle;
        public AudioClip IgnitionSound;
        public AudioSource IgnitionSource;
        public LayerMask LayerMask;
        private float time;
        public LichHandsStuff LimbStuff;
    }
    public class Rott : MonoBehaviour
    {
        public static Material Dissolve;
        public float value = 1;
        private PhysicalBehaviour Phys;
        private void Start()
        {
            Phys = GetComponent<PhysicalBehaviour>();
            if (gameObject.layer == 11 || !Phys || !Phys.Disintegratable)
            {
                Destroy(this);
                return;
            }
            Phys.spriteRenderer.material = Dissolve;
        }
        private void FixedUpdate()
        {
            value -= Time.fixedDeltaTime * 0.025f;
            Phys.spriteRenderer.material.SetFloat("_Visibility", value);
            if (value < 0)
            {
                Phys.Disintegrate();
            }
        }
    }
}

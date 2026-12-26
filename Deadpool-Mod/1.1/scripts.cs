using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Threading.Tasks;
using System.Linq;
using System.Reflection;
using Utility01;

namespace Deadpool01
{
    public class Mod
    {
        public static void OnLoad()
        {
            Utility.ModMetaCache();
            Utility.DoOnce("0710230121", () =>
            {
                var dialog = (DialogBox)null;
                dialog = DialogBoxManager.Dialog(Utility.GetTranslatedString("<size=200%>Deadpool Mod<size=100%>\nI recommend to see the guide on how to use it", "<size=200%>Deadpool Mod<size=100%>\nРекомендую посмотреть гайд как использовать мод"), new DialogButton[]
                {
                new DialogButton("Watch Guide", false, () => Utility.OpenLink("https://youtu.be/A9BNYh5EICI?t=82")),
                new DialogButton("Discord Server", false, () => Utility.OpenLink("https://discord.gg/tUvF8jmbWm")),
                new DialogButton("Patreon/Boosty", false, () => Utility.OpenLink("https://01studio.ru/donate")),
                new DialogButton("Close", true),
                });
            });
        }
        public static void Main()
        {
            ModAPI.Register(new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Human"),
                NameOverride = "Deadpool",
                DescriptionOverride = "Try to destroy",
                CategoryOverride = ModAPI.FindSpawnable("Human").Category,
                ThumbnailOverride = ModAPI.LoadSprite("Thumbdp.png"),
                AfterSpawn = (Instance) =>
                {
                    var person = Instance.GetComponent<PersonBehaviour>();
                    person.SetBodyTextures(ModAPI.LoadTexture("deadpool.png"));
                    foreach (var limb in person.Limbs)
                    {
                        limb.gameObject.GetOrAddComponent<StrongLimb>();
                    }
                    foreach (var grip in Instance.GetComponentsInChildren<GripBehaviour>())
                    {
                        grip.gameObject.GetOrAddComponent<DeadpoolArm>();
                    }
                    var rm = Instance.GetOrAddComponent<RegrowthModule>();
                    rm.controller = Instance.GetOrAddComponent<DeadpoolController>();
                }
            });
            ModAPI.Register(new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
                NameOverride = "Deadpool Scabbard",
                DescriptionOverride = "There's 2 of them",
                CategoryOverride = ModAPI.FindCategory("Melee"),
                ThumbnailOverride = ModAPI.LoadSprite("Thumbsb.png"),
                AfterSpawn = (Instance) =>
                {
                    Instance.SetSprite(ModAPI.LoadSprite("nojn2.png"));
                    Instance.GetOrAddComponent<DeadpoolKnives>();
                    Instance.GetPhysicalBehaviour().DisplayBloodDecals = false;
                }
            });
            ModAPI.Register(new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Rod"),
                NameOverride = "Deadpool Katana",
                DescriptionOverride = "If you have accidentally lost or need a new",
                CategoryOverride = ModAPI.FindCategory("Melee"),
                ThumbnailOverride = ModAPI.LoadSprite("Thumbkt.png"),
                AfterSpawn = (Instance) =>
                {
                    Instance.SetSprite(ModAPI.LoadSprite("sword.png"));
                    var stabberFixer = Instance.GetOrAddComponent<StabberFixer>();
                    stabberFixer.SharpAxis = new SharpAxis(Vector2.up, -0.18f, 0.6f);
                    var slicer = Instance.GetOrAddComponent<DeadpoolArm.DeadpoolKatanaSlicer>();
                    stabberFixer.OnFixed = (collider) =>
                    {
                        var phys = Instance.GetComponent<PhysicalBehaviour>();
                        phys.Properties.SharpForceThresholdMultiplier = 0.02f;
                        phys.MaximumStabVictims = 128;
                        slicer.collider2D = collider;
                    };
                    var trail = new GameObject("trail");
                    trail.transform.parent = Instance.transform;
                    trail.transform.position = Instance.transform.position;
                    trail.transform.localScale = new Vector3(1f, 46.1982f, 1f);
                    trail.transform.rotation = Instance.transform.rotation;
                    trail.transform.localPosition = new Vector3(0, 0.26f, 0);
                    var trailRenderer = trail.AddComponent<TrailRenderer>();
                    trailRenderer.endWidth = 0.02f;
                    trailRenderer.startWidth = 0.02f;
                    trailRenderer.alignment = LineAlignment.Local;
                    trailRenderer.material = ModAPI.FindMaterial("Sprites-Default");
                    trailRenderer.time = 0.1f;
                    trailRenderer.minVertexDistance = 0.01f;
                    trailRenderer.colorGradient = new Gradient()
                    {
                        colorKeys = new GradientColorKey[] { new GradientColorKey(new Color(0.5608f, 0, 0), 0), new GradientColorKey(new Color(1, 0, 0, 0.3f), 0.6f) },
                        alphaKeys = new GradientAlphaKey[] { new GradientAlphaKey(0, 0), new GradientAlphaKey(0.3f, 0.6f) },
                        mode = GradientMode.Blend
                    };
                    trail.GetOrAddComponent<Optout>();
                }
            });
        }
        public class DeadpoolKnives : AttachmentAttribute
        {
            public float countKnives = 2;
            private SpriteRenderer spriteRenderer;
            private Sprite[] sprites = new Sprite[2] { Utility.LoadSprite("nojn1.png"), Utility.LoadSprite("nojn2.png") };
            private void Awake()
            {
                attributeName = "Deadpool Scabbard";
                limbClassification = LimbClassification.UpperBody;
                connectedAnchor = new Vector2(-0.15f, -0.3f);
                scale = new Vector2(1, 1);
            }
            public override void OnInitialized()
            {
                spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
            }
            private void Update()
            {
                if (spriteRenderer == null) return;
                spriteRenderer.sprite = countKnives > 0 ? sprites[1] : sprites[0];
            }
            public bool Take()
            {
                if (countKnives > 0)
                {
                    countKnives--;
                    return true;
                }
                else
                {
                    return false;
                }
            }
            public bool Push()
            {
                if (countKnives < 2)
                {
                    countKnives++;
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }
        public class DeadpoolArm : MonoBehaviour
        {
            public GripBehaviour gripBehaviour;
            public static float angle = -90;
            private void Start()
            {
                gripBehaviour = gameObject.GetComponent<GripBehaviour>();
            }
            private void Update()
            {
                if (Input.GetKeyDown(KeyCode.H) && SelectionController.Main.SelectedObjects.Contains(gripBehaviour.PhysicalBehaviour))
                {
                    GetDropKatana();
                }
            }
            private void GetDropKatana()
            {
                var colliders = Physics2D.OverlapCircleAll(gameObject.transform.position, 0.3f);
                foreach (var col2 in colliders)
                {
                    Debug.Log(col2.gameObject.name);
                }
                var filterColliders = colliders.Where(col => col.gameObject.GetComponent<DeadpoolKnives>());
                if (filterColliders.ToArray().Length > 0)
                {
                    var randomKnives = filterColliders.ToArray().PickRandom();
                    if (gripBehaviour.CurrentlyHolding == null)
                    {
                        Debug.Log("grip take");
                        Debug.Log($"grip take item {gripBehaviour.CurrentlyHolding}");
                        if (randomKnives.gameObject.GetComponent<DeadpoolKnives>().Take())
                        {
                            Debug.Log("grip take suc");
                            var katana = Utility.GetPerformedMod(ModAPI.FindSpawnable("Deadpool Katana"), gameObject.transform.position);
                            gripBehaviour.DropObject();
                            var direction = gripBehaviour.transform.root.localScale.x > 0 ? 1 : -1;
                            var rotation = gripBehaviour.gameObject.transform.rotation;
                            rotation.eulerAngles = new Vector3(rotation.eulerAngles.x, rotation.eulerAngles.y, rotation.eulerAngles.z + (angle * direction));
                            katana.transform.rotation = rotation;
                            katana.transform.localScale = katana.transform.GetLocalScale(randomKnives.transform.lossyScale);
                            katana.gameObject.layer = 10;
                            Utility.InvokeAfterDelay(0.02f, () =>
                            {
                                katana.gameObject.layer = 9;
                                katana.transform.rotation = rotation;
                                Physics2D.IgnoreCollision(randomKnives, katana.gameObject.GetComponent<Collider2D>());
                                GripAttach(gripBehaviour, katana.GetComponent<PhysicalBehaviour>(), new Vector2(0, -0.4f));
                                katana.GetOrAddComponent<DeadpoolKatanaNoCollide>().root = gameObject.transform.root;
                            });
                        }
                    }
                    else if (gripBehaviour.CurrentlyHolding.name == "Deadpool Katana")
                    {
                        if (randomKnives.gameObject.GetComponent<DeadpoolKnives>().Push())
                        {
                            var katana = gripBehaviour.CurrentlyHolding;
                            gripBehaviour.DropObject();
                            katana.Disintegrate();
                        }
                    }
                }
            }
            public class DeadpoolKatanaSlicer : MonoBehaviour, Messages.IOnGripped, Messages.IOnDrop
            {
                private float t = 0;
                private float targetT = 0.1f;
                private GripBehaviour gripBehaviour;
                public Collider2D collider2D;
                private void Start()
                {
                    collider2D = gameObject.GetComponent<Collider2D>();
                }
                public void OnDrop(GripBehaviour formerGripper)
                {
                    gripBehaviour = null;
                }

                public void OnGripped(GripBehaviour gripper)
                {
                    gripBehaviour = gripper;
                }

                private void Update()
                {
                    if (t > targetT)
                    {
                        t = 0;
                        if (gripBehaviour != null)
                        {
                            if (gameObject.layer == 10)
                            {
                                var inCollider = collider2D.InCollider();
                                var filtedColliders = inCollider.Where(c => !gripBehaviour.gameObject.transform.root.gameObject.GetComponentsInChildren<Collider2D>().Contains(c)).Where(c => c.gameObject.GetComponent<LimbBehaviour>());
                                foreach (var filterCollider in filtedColliders)
                                {
                                    if (filterCollider.gameObject.TryGetComponent(out LimbBehaviour limbBehaviour))
                                    {
                                        limbBehaviour.Slice();
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        t += Time.deltaTime;
                    }
                }
            }
            public class DeadpoolKatanaNoCollide : MonoBehaviour, Messages.IOnGripped, Messages.IOnDrop
            {
                public Transform root;
                private GripBehaviour[] gripBehaviours;
                private List<Collider2D> ignored = new List<Collider2D>();
                public void OnCollisionEnter2D(Collision2D collision2D)
                {
                    if (root != null)
                    {
                        gripBehaviours = root.gameObject.GetComponentsInChildren<GripBehaviour>().ToArray();
                        var currentlyHoldings = gripBehaviours.Select(a => a.CurrentlyHolding);
                        var filterCurrentlyHolding = currentlyHoldings.Where(a => a != null);
                        if (filterCurrentlyHolding.Select(a => a.gameObject).Contains(collision2D.gameObject))
                        {
                            Physics2D.IgnoreCollision(gameObject.GetComponent<Collider2D>(), collision2D.collider, true);
                            ignored.Add(collision2D.collider);
                        }
                        if (root.gameObject.GetComponentsInChildren<Collider2D>().Contains(collision2D.collider))
                        {
                            Physics2D.IgnoreCollision(collision2D.otherCollider, collision2D.collider, true);
                            ignored.Add(collision2D.collider);
                        }
                    }
                }
                public void OnDrop(GripBehaviour formerGripper)
                {
                    root = null;
                    for (int i = 0; i < ignored.Count; i++)
                    {
                        if (ignored[i] != null)
                        {
                            Physics2D.IgnoreCollision(gameObject.GetComponent<Collider2D>(), ignored[i], false);
                        }
                    }
                    ignored.Clear();
                }
                public void OnGripped(GripBehaviour gripper)
                {
                    root = gripper.PhysicalBehaviour.transform.root;
                }

            }
            public static void GripAttach(GripBehaviour gripBehaviour, PhysicalBehaviour physicalBehaviour, Vector2 holdingPos)
            {
                typeof(GripBehaviour).GetMethod("Attach", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance).Invoke(gripBehaviour, new object[] { physicalBehaviour, holdingPos });
            }
        }
        public class DeadpoolController : RegrowthModule.StandardPassiveDeadpool
        {
            public override bool createFakeLimbs => true;
            public override LimbDestroyType destroyType => LimbDestroyType.Disintegrate;
            public override void OnRegrowthLimb(LimbBehaviour limbBehaviour)
            {
                base.OnRegrowthLimb(limbBehaviour);
            }
            public override void AfterCreateFakeLimbs(PersonBehaviour fakePerson)
            {
                foreach (var limb in fakePerson.Limbs)
                {
                    if (limb.gameObject.TryGetComponent(out StrongLimb strongLimb))
                    {
                        strongLimb.Destroy();
                    }
                    if (fakePerson.TryGetComponent(out DeadpoolArm deadpoolBehaviour))
                    {
                        deadpoolBehaviour.Destroy();
                    }
                }
            }
        }
        [SkipSerialisation]
        public class StrongLimb : MonoBehaviour
        {
            public LimbBehaviour limb;
            private void Start()
            {
                limb = gameObject.GetComponent<LimbBehaviour>();
            }
            private void Update()
            {
                limb.HealLimb();
                limb.Person.BrainDamaged = false;
                limb.Person.Braindead = false;
            }
        }
    }
}

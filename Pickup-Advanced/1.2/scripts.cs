using System;
using System.Collections;
using System.Linq;
using UnityEngine;

namespace Mod
{

    public class Mod
    {
        public const string GrabKey = "PickupAdvanced_Grab";
        public static bool GrabAll;
        private static int lastToggleFrame = -1;

        public static void OnLoad()
        {
            if (!InputSystem.Has(GrabKey))
            {
                ModAPI.RegisterInput("Pickup Advanced: Grab / Drop", GrabKey, KeyCode.F);
            }
        }

        public static void Main()
        {
            GrabAll = PlayerPrefs.GetInt("PA_GrabAll", 0) == 1;

            if (!InputSystem.Has(GrabKey))
            {
                ModAPI.RegisterInput("Pickup Advanced: Grab / Drop", GrabKey, KeyCode.F);
                InputSystem.Actions[GrabKey] = new InputAction("Pickup Advanced: Grab / Drop", ActionCategory.Modded, KeyCode.F);
            }

            ModAPI.OnItemSpawned -= OnItemSpawned;
            ModAPI.OnItemSpawned += OnItemSpawned;

            if (PlayerPrefs.GetInt("PA_Discord", 0) == 0)
            {
                ModAPI.Register(new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "01 Studio Discord",
                    DescriptionOverride = "Join 01 Studio Discord",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("Discord.png", 1f, false),
                    NameToOrderByOverride = "&&&!#!!#",
                    AfterSpawn = (obj) =>
                    {
                        UnityEngine.Object.Destroy(obj);
                        ShowDiscord();
                    }
                });
                ModAPI.Register<DiscordLinkHook>();
            }
        }

        public static void ToggleGrabMode()
        {
            if (Time.frameCount == lastToggleFrame)
            {
                return;
            }
            lastToggleFrame = Time.frameCount;

            GrabAll = !GrabAll;
            PlayerPrefs.SetInt("PA_GrabAll", GrabAll ? 1 : 0);
            PlayerPrefs.Save();
            ModAPI.Notify(GrabAll ? "Pickup Advanced: All Objects" : "Pickup Advanced: Entities Only");
        }

        public static void ShowDiscord()
        {
            if (PlayerPrefs.GetInt("PA_Discord", 0) == 1)
            {
                return;
            }
            PlayerPrefs.SetInt("PA_Discord", 1);
            PlayerPrefs.Save();

            SpawnableAsset asset = ModAPI.FindSpawnable("01 Studio Discord");
            if (asset != null)
            {
                asset.VisibleInCatalog = false;
            }

            foreach (ItemButtonBehaviour btn in CatalogBehaviour.Main.Items.ToList())
            {
                if (btn != null && btn.Item != null && btn.Item.name == "01 Studio Discord")
                {
                    UnityEngine.Object.Destroy(btn.gameObject);
                }
            }

            DialogBox box = DialogBoxManager.Dialog(
                "<size=130%><color=#7289DA>01 Studio Discord</color></size>\n\nJoin our Discord server for more mods and updates!",
                new DialogButton("<color=#8891EA>Open Discord</color>", true, () => Application.OpenURL("https://discord.gg/tUvF8jmbWm")),
                new DialogButton("Close", true)
            );
            box.SetHeight(260f);
        }

        private static void OnItemSpawned(object sender, UserSpawnEventArgs e)
        {
            if (e.Instance.TryGetComponent<PersonBehaviour>(out var person))
            {
                foreach (LimbBehaviour limb in person.Limbs)
                {
                    if (limb.RoughClassification == LimbBehaviour.BodyPart.Arms)
                    {
                        limb.gameObject.GetOrAddComponent<ArmToucherHuman>();
                    }
                }
            }
        }
    }

    [SkipSerialisation]
    public class DiscordLinkHook : MonoBehaviour
    {
        private SpawnableAsset prevItem;

        private IEnumerator Start()
        {
            yield return null;
            prevItem = CatalogBehaviour.Main.SelectedItem;
            CatalogBehaviour.Main.SelectionChanged += OnSelect;
        }

        private void OnDestroy()
        {
            if (CatalogBehaviour.Main)
            {
                CatalogBehaviour.Main.SelectionChanged -= OnSelect;
            }
        }

        private void OnSelect(object sender, EventArgs e)
        {
            SpawnableAsset item = CatalogBehaviour.Main.SelectedItem;

            if (item != null && item.name == "01 Studio Discord")
            {
                CatalogBehaviour.Main.SetItem(prevItem ?? ModAPI.FindSpawnable("Human"));
                Mod.ShowDiscord();
                Destroy(this);
            }
            else if (item != null)
            {
                prevItem = item;
            }
        }
    }

    [SkipSerialisation]
    public class ArmToucherHuman : MonoBehaviour
    {
        private DragTool dragTool;
        private HingeJoint2D hingeJoint;
        private Collider2D connectedCollider;
        private PersonBehaviour person;
        private float regrabTime;
        private float dropLockTime;

        private void Awake()
        {
            person = GetComponent<LimbBehaviour>().Person;
            dragTool = FindObjectOfType<DragTool>();
        }

        private void Start()
        {
            var buttons = GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons;
            if (!buttons.Any(b => b.Identity == "PA_GrabMode"))
            {
                buttons.Add(new ContextMenuButton(
                    "PA_GrabMode",
                    () => Mod.GrabAll ? "Pickup Mode: All Objects" : "Pickup Mode: Entities Only",
                    "Global Pickup Advanced grab mode",
                    Mod.ToggleGrabMode
                ));
            }
        }

        private void Update()
        {
            bool holding = hingeJoint != null;
            bool activeArm = (dragTool.ActiveSingleSelected && dragTool.ActiveSingleSelected.gameObject == gameObject) || (SelectionController.Main.CurrentlyUnderMouse && SelectionController.Main.CurrentlyUnderMouse.gameObject == gameObject);

            if (InputSystem.Up(Mod.GrabKey) && (activeArm || holding))
            {
                regrabTime = Time.unscaledTime + 0.5f;
            }

            if (holding && (!person.IsAlive() || !connectedCollider))
            {
                Drop();
            }
            else if (holding && activeArm && Time.unscaledTime >= dropLockTime && InputSystem.Down(Mod.GrabKey))
            {
                Drop();
            }
        }

        private void Drop()
        {
            if (!hingeJoint)
            {
                return;
            }

            Destroy(hingeJoint);
            hingeJoint = null;

            if (connectedCollider)
            {
                Physics2D.IgnoreCollision(GetComponent<Collider2D>(), connectedCollider, false);
            }
            connectedCollider = null;
            regrabTime = Time.unscaledTime + 0.5f;
        }

        private void OnCollisionEnter2D(Collision2D col)
        {
            if (hingeJoint || Time.unscaledTime < regrabTime || !InputSystem.Held(Mod.GrabKey))
            {
                return;
            }
            if (!dragTool.ActiveSingleSelected || dragTool.ActiveSingleSelected.gameObject != gameObject)
            {
                return;
            }
            if (TryGetComponent<GripBehaviour>(out var grip) && grip.isHolding)
            {
                return;
            }
            if (col.contactCount == 0 || !col.rigidbody || col.transform.root == transform.root)
            {
                return;
            }

            bool validTarget = Mod.GrabAll ? col.gameObject.TryGetComponent<PhysicalBehaviour>(out _) : col.gameObject.TryGetComponent<LimbBehaviour>(out _);
            if (!validTarget)
            {
                return;
            }

            hingeJoint = gameObject.AddComponent<HingeJoint2D>();
            hingeJoint.connectedBody = col.rigidbody;
            hingeJoint.anchor = transform.InverseTransformPoint(col.contacts[0].point);
            connectedCollider = col.collider;
            Physics2D.IgnoreCollision(GetComponent<Collider2D>(), connectedCollider, true);
            dropLockTime = Time.unscaledTime + 0.15f;
        }
    }
}

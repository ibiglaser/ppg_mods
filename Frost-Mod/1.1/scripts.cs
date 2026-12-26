using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Utility01;

namespace Frost
{
    public static class Frost
    {
        public static void Main()
        {
            Utility.Sprites = new Dictionary<string, Sprite>
            {
                ["skin"] = ModAPI.LoadSprite("Sprites/frost/skin.png"),
                ["flash"] = ModAPI.LoadSprite("Sprites/frost/flash.png"),
                ["bone"] = ModAPI.LoadSprite("Sprites/frost/bone.png"),
                ["damage"] = ModAPI.LoadSprite("Sprites/frost/damage.png"),
                ["trapClosed"] = ModAPI.LoadSprite("Sprites/trap/trap1.png"),
                ["trapOpen"] = ModAPI.LoadSprite("Sprites/trap/trap2.png"),
                ["caseClosed"] = ModAPI.LoadSprite("Sprites/trap/case1.png"),
                ["caseOpened"] = ModAPI.LoadSprite("Sprites/trap/case2.png"),
                ["caseEmpty"] = ModAPI.LoadSprite("Sprites/trap/case3.png"),
            };
            Case.CatchSound = ModAPI.LoadSound("operator-step-in-frost-mat-sound-effect.mp3");
            PhysicalProperties Metal = ModAPI.FindPhysicalProperties("Metal");
            PhysicalProperties Insulator = ModAPI.FindPhysicalProperties("Insulator");
            SpawnableAsset Human = ModAPI.FindSpawnable("Human");
            SpawnableAsset Rod = ModAPI.FindSpawnable("Rod");
            Utility.LerpTextureWithColor(Utility.Sprites["bone"].texture, new Color32(78, 35, 15, 255), 0.85f, new Vector2(0.1f, 0.3f), new Vector2(0.9f, 0.99f));
            Utility.Tag = " - Frost Mod";
            Utility.GlobalRegister(new Modification[]
            {
                Utility.CreateModification<PersonBehaviour>(Human, ModAPI.LoadSprite("Thumbs/Frost.png"), ModAPI.FindCategory("Entities"), "Frost", "", "1", (Person) =>
                {
                    Utility.InvokeMultTime(Person.Limbs.Length, (i) =>
                    {
                        switch (i)
						{
                            case (int)Utility.LimbIdFromName.Head:
                                Person.Limbs[i].SkinMaterialHandler.renderer.sprite = Utility.GetSlicedSprite(Utility.Sprites["flash"].texture, new Rect(0, 0, 11, 13));
                                break;
                            case (int)Utility.LimbIdFromName.UpperBody:
                                Person.Limbs[i].SkinMaterialHandler.renderer.sprite = Utility.GetSlicedSprite(Utility.Sprites["flash"].texture, new Rect(12, 0, 13, 25));
                                break;
                            case (int)Utility.LimbIdFromName.MiddleBody:
                                Person.Limbs[i].SkinMaterialHandler.renderer.sprite = Utility.GetSlicedSprite(Utility.Sprites["flash"].texture, new Rect(24, 0, 11, 9));
                                break;
                            case (int)Utility.LimbIdFromName.LowerBody:
                                Person.Limbs[i].SkinMaterialHandler.renderer.sprite = Utility.GetSlicedSprite(Utility.Sprites["flash"].texture, new Rect(36, 0, 11, 12));
                                break;
                            case (int)Utility.LimbIdFromName.UpperArmFront:
                                goto case (int)Utility.LimbIdFromName.UpperArm;
                            case (int)Utility.LimbIdFromName.UpperArm:
                                Person.Limbs[i].SkinMaterialHandler.renderer.sprite = Utility.GetSlicedSprite(Utility.Sprites["flash"].texture, new Rect(48, 0, 5, 13));
                                break;
                            case (int)Utility.LimbIdFromName.LowerArmFront:
                                goto case (int)Utility.LimbIdFromName.LowerArm;
                            case (int)Utility.LimbIdFromName.LowerArm:
                                Person.Limbs[i].SkinMaterialHandler.renderer.sprite = Utility.GetSlicedSprite(Utility.Sprites["flash"].texture, new Rect(54, 0, 5, 16));
                                break;
                            case (int)Utility.LimbIdFromName.UpperLegFront:
                                goto case (int)Utility.LimbIdFromName.UpperLeg;
                            case (int)Utility.LimbIdFromName.UpperLeg:
                                Person.Limbs[i].SkinMaterialHandler.renderer.sprite = Utility.GetSlicedSprite(Utility.Sprites["flash"].texture, new Rect(59, 0, 9, 16));
                                break;
                            case (int)Utility.LimbIdFromName.LowerLegFront:
                                goto case (int)Utility.LimbIdFromName.LowerLeg;
                            case (int)Utility.LimbIdFromName.LowerLeg:
                                Person.Limbs[i].SkinMaterialHandler.renderer.sprite = Utility.GetSlicedSprite(Utility.Sprites["flash"].texture, new Rect(68, 0, 9, 14));
                                break;
                            case (int)Utility.LimbIdFromName.FootFront:
                                goto case (int)Utility.LimbIdFromName.Foot;
                            case (int)Utility.LimbIdFromName.Foot:
                                Person.Limbs[i].SkinMaterialHandler.renderer.sprite = Utility.GetSlicedSprite(Utility.Sprites["flash"].texture, new Rect(78, 0, 9, 3));
                                break;
                        }
                    });
                    Person.SetPersonTextures(Utility.Sprites["skin"].texture, Utility.Sprites["flash"].texture, Utility.Sprites["bone"].texture, Utility.Sprites["damage"].texture);
					Person.Limbs[(int)Utility.LimbIdFromName.Head].SkinMaterialHandler.renderer.sortingLayerID = Person.Limbs[(int) Utility.LimbIdFromName.UpperBody].SkinMaterialHandler.renderer.sortingLayerID;
                    Person.Limbs[(int)Utility.LimbIdFromName.Head].SkinMaterialHandler.renderer.sortingOrder = Person.Limbs[(int) Utility.LimbIdFromName.UpperBody].SkinMaterialHandler.renderer.sortingOrder - 1;
                    Person.SetThirdBruiseColor(200, 40, 40);
                    Person.gameObject.OnlyOneTimeAction(() =>
                    {
                        foreach (LimbBehaviour Limb in Person.Limbs)
                        {
                            if (new LimbBehaviour.BodyPart[] { LimbBehaviour.BodyPart.Head, LimbBehaviour.BodyPart.Arms }.Contains(Limb.RoughClassification))
                            {
                                Limb.transform.localPosition = new Vector3(0, Limb.transform.localPosition.y);
                            }
                            Limb.SkinMaterialHandler.intensityMultiplier *= 0.88f;
                            Limb.ShotDamageMultiplier *= 0.8f;
                            Limb.ImpactPainMultiplier *= 0.3f;
                            Limb.BaseStrength *= 1.1f;
                            Limb.Health *= 3;
                            Limb.InitialHealth *= 3;
                            Limb.RegenerationSpeed *= 15;
                            Limb.BreakingThreshold *= 1.5f;
                        }
                    });
                    foreach (LimbBehaviour Limb in Person.Limbs)
                    {
                        if (Limb.RoughClassification != LimbBehaviour.BodyPart.Head)
                        {
                            if (Limb.RoughClassification == LimbBehaviour.BodyPart.Torso && !Limb.name.Contains("Lower"))
                            {
                                Limb.PhysicalBehaviour.Properties = Metal;
                            }
                            else
                            {
                                Limb.PhysicalBehaviour.Properties = Insulator;
                            }
                            Limb.VitalParts = new Bounds[] { };
                        }
                    }
                }),
                Utility.CreateModification<PhysicalBehaviour>(Rod, ModAPI.LoadSprite("Thumbs/Trap.png"), ModAPI.FindCategory("Machinery"), "Sterling MK2 LHT", "", "2", (PhysicalBehaviour) =>
                {
                    PhysicalBehaviour.gameObject.GetOrAddComponent<Case>().Phys = PhysicalBehaviour;
                })
            });
        }
    }
    public class TrapPart : MonoBehaviour
    {
        public PhysicalBehaviour Phys;
        public FixedJoint2D Joint;
        private void Start()
        {
            Phys = GetComponent<PhysicalBehaviour>();
            UpdateSprite();
        }
        private void Use()
        {
            if (Joint != null)
            {
                DestroyImmediate(Joint);
                gameObject.layer = 9;
            }
            UpdateSprite();
        }
        private void UpdateSprite()
        {
            if (Joint != null)
            {
                Phys.spriteRenderer.AdvancedSpriteChange(Utility.Sprites["trapClosed"]);
                return;
            }
            Phys.spriteRenderer.AdvancedSpriteChange(Utility.Sprites["trapOpen"]);
        }
    }
    public class Case : MonoBehaviour
    {
        public enum State
        {
            Empty,
            Opened,
            Closed
        }
        public State CurrentState = State.Closed;
        public Bounds Bound = new Bounds(new Vector3(0, -0.10f, 0), new Vector3(0.9f, 0.14f, 0));
        public PhysicalBehaviour Phys;
        public static AudioClip CatchSound;
        private static SpawnableAsset rod = ModAPI.FindSpawnable("Rod");
        private void Start() => UpdateSprite();
        private void Use()
        {
            if (CurrentState == State.Closed)
            {
                CurrentState = State.Opened;
                UpdateSprite();
            }
            else if (CurrentState == State.Opened)
            {
                CurrentState = State.Closed;
                UpdateSprite();
            }
        }
        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (!IsWorldPointInBound(collision.GetContact(0).point) || !collision.collider.TryGetComponent(out PhysicalBehaviour physicalBehaviour) || collision.gameObject.layer == 11)
            {
                return;
            }
            if (CurrentState == State.Opened)
            {
                Phys.MainAudioSource.enabled = true;
                Phys.MainAudioSource.PlayOneShot(CatchSound);
                physicalBehaviour.SendMessage("Shot", new Shot((transform.position - physicalBehaviour.transform.position).normalized, collision.GetContact(0).point, 80), SendMessageOptions.DontRequireReceiver);
                physicalBehaviour.SendMessage("Shot", new Shot((transform.position - physicalBehaviour.transform.position).normalized, collision.GetContact(0).point, 75), SendMessageOptions.DontRequireReceiver);
                physicalBehaviour.gameObject.SendMessage("Break", SendMessageOptions.DontRequireReceiver);
                physicalBehaviour.gameObject.SendMessage("BreakBone", SendMessageOptions.DontRequireReceiver);
                GameObject Obj = Utility.GetPerformedMod(rod, collision.GetContact(0).point);
                CatalogBehaviour.SpawnedGameObjects.Add(Obj);
                UndoControllerBehaviour.RegisterAction(new ObjectCreationAction(Obj));
                Obj.GetOrAddComponent<DeregisterBehaviour>();
                Obj.transform.right = (Vector3)collision.GetContact(0).normal;
                Obj.layer = 10;
                TrapPart trapPart = Obj.GetOrAddComponent<TrapPart>();
                trapPart.Joint = Obj.AddComponent<FixedJoint2D>();
                trapPart.Joint.connectedBody = physicalBehaviour.rigidbody;
                CurrentState = State.Empty;
                UpdateSprite();
            }
            else if (CurrentState == State.Empty && physicalBehaviour.gameObject.TryGetComponent(out TrapPart TrapPart) && TrapPart.Joint == null)
            {
                physicalBehaviour.Disintegrate();
                CurrentState = State.Opened;
                UpdateSprite();
            }
        }
        public bool IsWorldPointInBound(Vector2 worldPoint, float mindistance = 0.02f)
        {
            Vector3 vector = transform.InverseTransformPoint(worldPoint);
            if ((Bound.ClosestPoint(vector) - vector).sqrMagnitude <= mindistance * mindistance)
            {
                return true;
            }
            return false;
        }
        private void UpdateSprite()
        {
            Phys.spriteRenderer.AdvancedSpriteChange(Utility.Sprites.ElementAt(Utility.Sprites.Count - 1 - (int)CurrentState).Value);
        }
    }
}

using System.Collections;
using System.Linq;
using UnityEngine;
using Utility01;

namespace Fuze
{
    public class Fuze
    {
        public static Sprite FuzeBomb;
        public static void OnLoad()
        {
            FuzeBomb = ModAPI.LoadSprite("Sprites/Cluster charge/bomb.png");
            Utility.DoOnce("FuzeAd3", () =>
            {
                var dialog = (DialogBox)null;
                dialog = DialogBoxManager.Dialog(Utility.GetTranslatedString("<size=200%>Fuze Mod<size=100%>\nI recommend to see the guide on how to use cluster charge", "<size=200%>Fuze Mod<size=100%>\nРекомендую посмотреть гайд как использовать cluster charge"), new DialogButton[]
                {
                new DialogButton("Watch Guide", false, () => Utility.OpenLink("https://youtu.be/gTLDujRtz3o")),
                new DialogButton("Discord Server", false, () => Utility.OpenLink("https://discord.gg/tUvF8jmbWm")),
                new DialogButton("Patreon/Boosty", false, () => Utility.OpenLink("https://01studio.ru/donate")),
                new DialogButton("Close", true),
                });
            });
        }
        public static void Main()
        {
            PhysicalProperties Metal = ModAPI.FindPhysicalProperties("Metal");
            PhysicalProperties Insulator = ModAPI.FindPhysicalProperties("Insulator");
            Utility.Tag = " - Fuze Mod";
            SpawnableAsset Human = ModAPI.FindSpawnable("Human");
            SpawnableAsset Knife = ModAPI.FindSpawnable("Knife");
            Utility.GlobalRegister(new Modification[]
            {
                Utility.CreateModification<PersonBehaviour>(Human, ModAPI.LoadSprite("Thumbs/Fuze.png"), Human.Category, "Fuze", "", "1", (Person) =>
                {
                    Person.SetBodyTextures(ModAPI.LoadTexture("Sprites/fuze/skin layer.png"));
                    Person.Limbs[(int)Utility.PersonLimbArrayIdFromName.Head].transform.CreateSpriteObject(Vector3.zero, Vector3.one, ModAPI.LoadSprite("Sprites/fuze/head.png"));
                    Person.Limbs[(int)Utility.PersonLimbArrayIdFromName.UpperBody].transform.CreateSpriteObject(Vector3.zero, Vector3.one, ModAPI.LoadSprite("Sprites/fuze/upper body.png"));
                    Person.Limbs[(int)Utility.PersonLimbArrayIdFromName.MiddleBody].transform.CreateSpriteObject(Vector3.zero, Vector3.one, ModAPI.LoadSprite("Sprites/fuze/middle body.png"));
                    Person.Limbs[(int)Utility.PersonLimbArrayIdFromName.LowerBody].transform.CreateSpriteObject(Vector3.zero, Vector3.one, ModAPI.LoadSprite("Sprites/fuze/lower body.png"));
                    Person.gameObject.OnlyOneTimeAction(() =>
                    {
                        foreach (LimbBehaviour Limb in Person.Limbs)
                        {
                            Limb.SkinMaterialHandler.intensityMultiplier *= 0.8f;
                            Limb.PhysicalBehaviour.TrueInitialMass *= 1.2f;
                            Limb.ShotDamageMultiplier *= 0.7f;
                            Limb.ImpactPainMultiplier *= 0.01f;
                            Limb.BaseStrength *= 1.2f;
                            Limb.Health *= 5;
                            Limb.InitialHealth *= 5;
                            Limb.RegenerationSpeed *= 25;
                            Limb.BreakingThreshold *= 2;
                        }
                    });
                    foreach (LimbBehaviour Limb in Person.Limbs)
                    {
                        if (Limb.RoughClassification == LimbBehaviour.BodyPart.Head || Limb.RoughClassification == LimbBehaviour.BodyPart.Torso)
                        {
                            Limb.PhysicalBehaviour.Properties = Metal;
                        }
                        else
                        {
                            Limb.PhysicalBehaviour.Properties = Insulator;
                        }
                        Limb.VitalParts = new Bounds[] { };
                    }
                }),
                Utility.CreateModification<PhysicalBehaviour>(Knife, ModAPI.LoadSprite("Thumbs/FuzeBomb.png"), ModAPI.FindCategory("Explosives"), "K3-6 Cluster Charge", "", "1", (Phys) =>
                {
                    Phys.spriteRenderer.AdvancedSpriteChange(ModAPI.LoadSprite("Sprites/Cluster charge/cluster.png"));
                    Phys.gameObject.GetOrAddComponent<ClusterCharge>().Phys = Phys;
                    Phys.gameObject.GetOrAddComponent<StabberFixer>();
                }),
            });
        }
    }
    public class ClusterCharge : MonoBehaviour
    {
        public bool HasCharge = true;
        public static GameObject grenade = ModAPI.FindSpawnable("Grenade Launcher").Prefab.GetComponent<ProjectileLauncherBehaviour>().projectilePrefab;
        public PhysicalBehaviour Phys;
        private FixedJoint2D ConnectedJoint;
        private void Start()
        {

        }
        private void Use()
        {
            if (Phys.penetrations.First().Victim != null)
            {
                if (!ConnectedJoint)
                {
                    ConnectedJoint = gameObject.AddComponent<FixedJoint2D>();
                    ConnectedJoint.connectedBody = Phys.penetrations.First().Victim.rigidbody;
                }
                else if (HasCharge)
                {
                    HasCharge = false;
                    StartCoroutine(Shoot());
                }
            }
        }
        private IEnumerator Shoot()
        {
            for (int i = 1; i <= 5; i++)
            {
                yield return new WaitForSeconds(1.2f);
                PhysicalBehaviour PhysicalBehaviour = Instantiate(grenade, transform.TransformPoint(new Vector2(0, 0.2f)), Quaternion.identity).GetComponent<PhysicalBehaviour>();
                PhysicalBehaviour.spriteRenderer.AdvancedSpriteChange(Fuze.FuzeBomb);
                PhysicalBehaviour.rigidbody.rotation = Phys.rigidbody.rotation;
                PhysicalBehaviour.rigidbody.velocity = Phys.rigidbody.velocity;
                PhysicalBehaviour.rigidbody.angularVelocity = Phys.rigidbody.angularVelocity;
                PhysicalBehaviour.rigidbody.AddForce(transform.TransformVector(new Vector2(0, 0.3f) * Mathf.Clamp(30 * Random.value, 14, 30)) + Random.insideUnitSphere * 0.05f);
                PhysicalBehaviour.transform.rotation = transform.rotation;
                ExplosiveBehaviour ExplosiveBehaviour = PhysicalBehaviour.gameObject.GetComponent<ExplosiveBehaviour>();
                ExplosiveBehaviour.Delay = 1f;
                ExplosiveBehaviour.Activate();
                NoCollide NoCollide = PhysicalBehaviour.gameObject.GetOrAddComponent<NoCollide>();
                NoCollide.NoCollideSetA = PhysicalBehaviour.colliders;
                NoCollide.NoCollideSetB = Phys.colliders;
                PhysicalBehaviour.gameObject.layer = 9;
                Utils.DelayCoroutine(0.1f, () => PhysicalBehaviour.gameObject.layer = 9);
            }
        }
    }
}

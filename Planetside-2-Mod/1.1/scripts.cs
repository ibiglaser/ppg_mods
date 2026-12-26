using UnityEngine;
using Utility01;

namespace Planetside2
{
    public class Planetside2
    {
        public static Sprite[] SpritesForJetPack;
        public static Sprite[] SpritesForMedic;
        public static void OnLoad()
        {
            SpritesForMedic = new Sprite[]
            {
                ModAPI.LoadSprite("Sprites/Combat_Medic_1_Backpack.png"),
                ModAPI.LoadSprite("Sprites/Combat_Medic_2_Backpack.png")
            };
            SpritesForJetPack = new Sprite[]
            {
                ModAPI.LoadSprite("Sprites/Light_Assault_1_Jetpack.png"),
                ModAPI.LoadSprite("Sprites/Light_Assault_2_Jetpack.png"),
                ModAPI.LoadSprite("Sprites/Light_Assault_3_Jetpack.png")
            };
            Utility.DoOnce("PS2AD1", () =>
            {
                var dialog = (DialogBox)null;
                dialog = DialogBoxManager.Dialog(Utility.GetTranslatedString("<size=150%>PlanetSide 2<size=100%>\nI recommend to see the guide", "<size=150%>PlanetSide 2<size=100%>\nРекомендую посмотреть гайд"), new DialogButton[]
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
            Utility.Tag = " - PS 2";
            SpawnableAsset Human = ModAPI.FindSpawnable("Human");
            SpawnableAsset Rod = ModAPI.FindSpawnable("Rod");
            Category category = Utility.GetNewCategory(ModAPI.LoadSprite("Thumbs/Category.png"), "PlanetSide 2", "The mod was ordered by Dr.Morgen");
            Utility.GlobalRegister(new Modification[]
            {
                Utility.CreateModification<PersonBehaviour>(Human, ModAPI.LoadSprite("Thumbs/CM1.png"), category, "Combat_Medic_1", "", "1", (Person) =>
                {
                    Person.SetBodyTextures(ModAPI.LoadTexture("Sprites/Combat_Medic_1.png"));
                    Person.gameObject.OnlyOneTimeAction(() =>
                    {
                        var Obj = Utility.GetPerformedMod(Rod, Person.Limbs[(int)Utility.LimbIdFromName.UpperBody].transform.position);
                        Obj.GetOrAddComponent<MedicPack>().Id = 0;
                        CatalogBehaviour.SpawnedGameObjects.Add(Obj);
                        UndoControllerBehaviour.RegisterAction(new ObjectCreationAction(Obj));
                    });
                }),
                Utility.CreateModification<PersonBehaviour>(Human, ModAPI.LoadSprite("Thumbs/CM2.png"), category, "Combat_Medic_2", "", "1", (Person) =>
                {
                    Person.SetBodyTextures(ModAPI.LoadTexture("Sprites/Combat_Medic_2.png"));
                    Person.gameObject.OnlyOneTimeAction(() =>
                    {
                        var Obj = Utility.GetPerformedMod(Rod, Person.Limbs[(int)Utility.LimbIdFromName.UpperBody].transform.position);
                        Obj.GetOrAddComponent<MedicPack>().Id = 1;
                        CatalogBehaviour.SpawnedGameObjects.Add(Obj);
                        UndoControllerBehaviour.RegisterAction(new ObjectCreationAction(Obj));
                    });
                }),
                Utility.CreateModification<PersonBehaviour>(Human, ModAPI.LoadSprite("Thumbs/Eng.png"), category, "Engineer", "", "1", (Person) =>
                {
                    Person.SetBodyTextures(ModAPI.LoadTexture("Sprites/Engineer.png"));
                    Person.Limbs[(int)Utility.LimbIdFromName.UpperBody].transform.CreateSpriteObject(Vector3.zero, Vector3.one, ModAPI.LoadSprite("Sprites/Engineer_Backpack.png"));
                }),
                Utility.CreateModification<PersonBehaviour>(Human, ModAPI.LoadSprite("Thumbs/HA1.png"), category, "Heavy_Assault_1", "", "1", (Person) =>
                {
                    Person.SetBodyTextures(ModAPI.LoadTexture("Sprites/ha1/skin layer.png"));
                    Person.Limbs[(int)Utility.LimbIdFromName.LowerLeg].PhysicalBehaviour.CreateBurnableSpriteObject(ModAPI.LoadSprite("Sprites/ha1/lower leg.png"));
                    Person.Limbs[(int)Utility.LimbIdFromName.LowerLegFront].PhysicalBehaviour.CreateBurnableSpriteObject(ModAPI.LoadSprite("Sprites/ha1/lower leg.png"));
                    Person.Limbs[(int)Utility.LimbIdFromName.LowerArm].PhysicalBehaviour.CreateBurnableSpriteObject(ModAPI.LoadSprite("Sprites/ha1/lower arm.png"));
                    Person.Limbs[(int)Utility.LimbIdFromName.LowerArmFront].PhysicalBehaviour.CreateBurnableSpriteObject(ModAPI.LoadSprite("Sprites/ha1/lower arm.png"));
                    Person.Limbs[(int)Utility.LimbIdFromName.Head].PhysicalBehaviour.CreateBurnableSpriteObject(ModAPI.LoadSprite("Sprites/ha1/hat.png"));
                    Person.Limbs[(int)Utility.LimbIdFromName.UpperArm].PhysicalBehaviour.CreateBurnableSpriteObject(ModAPI.LoadSprite("Sprites/ha1/upper arm.png"));
                    Person.Limbs[(int)Utility.LimbIdFromName.UpperArmFront].PhysicalBehaviour.CreateBurnableSpriteObject(ModAPI.LoadSprite("Sprites/ha1/upper arm.png"));
                    Person.Limbs[(int)Utility.LimbIdFromName.UpperBody].PhysicalBehaviour.CreateBurnableSpriteObject(ModAPI.LoadSprite("Sprites/ha1/upper body.png"));
                    Person.Limbs[(int)Utility.LimbIdFromName.UpperLeg].PhysicalBehaviour.CreateBurnableSpriteObject(ModAPI.LoadSprite("Sprites/ha1/upper leg.png"));
                    Person.Limbs[(int)Utility.LimbIdFromName.UpperLegFront].PhysicalBehaviour.CreateBurnableSpriteObject(ModAPI.LoadSprite("Sprites/ha1/upper leg.png"));
                    Person.Limbs[(int)Utility.LimbIdFromName.UpperBody].gameObject.GetOrAddComponent<HeavyStuff>();
                }),
                Utility.CreateModification<PersonBehaviour>(Human, ModAPI.LoadSprite("Thumbs/HA2.png"), category, "Heavy_Assault_2", "", "1", (Person) =>
                {
                    Person.SetBodyTextures(ModAPI.LoadTexture("Sprites/Heavy_Assault_2.png"));
                    Person.Limbs[(int)Utility.LimbIdFromName.UpperBody].gameObject.GetOrAddComponent<HeavyStuff>();
                }),
                Utility.CreateModification<PersonBehaviour>(Human, ModAPI.LoadSprite("Thumbs/HA3.png"), category, "Heavy_Assault_3", "", "1", (Person) =>
                {
                    Person.SetBodyTextures(ModAPI.LoadTexture("Sprites/ha/skin layer1.png"));
                    Person.Limbs[(int)Utility.LimbIdFromName.UpperBody].gameObject.GetOrAddComponent<HeavyStuff>();
                    Person.Limbs[(int)Utility.LimbIdFromName.Head].PhysicalBehaviour.CreateBurnableSpriteObject(ModAPI.LoadSprite("Sprites/ha/hat.png"));
                    Person.Limbs[(int)Utility.LimbIdFromName.LowerArm].PhysicalBehaviour.CreateBurnableSpriteObject(ModAPI.LoadSprite("Sprites/ha/lower arm.png"));
                    Person.Limbs[(int)Utility.LimbIdFromName.LowerArmFront].PhysicalBehaviour.CreateBurnableSpriteObject(ModAPI.LoadSprite("Sprites/ha/lower arm.png"));
                    Person.Limbs[(int)Utility.LimbIdFromName.LowerLeg].PhysicalBehaviour.CreateBurnableSpriteObject(ModAPI.LoadSprite("Sprites/ha/lower leg.png"));
                    Person.Limbs[(int)Utility.LimbIdFromName.LowerLegFront].PhysicalBehaviour.CreateBurnableSpriteObject(ModAPI.LoadSprite("Sprites/ha/lower leg.png"));
                    Person.Limbs[(int)Utility.LimbIdFromName.MiddleBody].PhysicalBehaviour.CreateBurnableSpriteObject(ModAPI.LoadSprite("Sprites/ha/middle body.png"));
                    Person.Limbs[(int)Utility.LimbIdFromName.UpperArm].PhysicalBehaviour.CreateBurnableSpriteObject(ModAPI.LoadSprite("Sprites/ha/upper arm.png"));
                    Person.Limbs[(int)Utility.LimbIdFromName.UpperArmFront].PhysicalBehaviour.CreateBurnableSpriteObject(ModAPI.LoadSprite("Sprites/ha/upper arm.png"));
                    Person.Limbs[(int)Utility.LimbIdFromName.UpperBody].PhysicalBehaviour.CreateBurnableSpriteObject(ModAPI.LoadSprite("Sprites/ha/upper body.png"));
                    Person.Limbs[(int)Utility.LimbIdFromName.UpperLeg].PhysicalBehaviour.CreateBurnableSpriteObject(ModAPI.LoadSprite("Sprites/ha/upper leg.png"));
                    Person.Limbs[(int)Utility.LimbIdFromName.UpperLegFront].PhysicalBehaviour.CreateBurnableSpriteObject(ModAPI.LoadSprite("Sprites/ha/upper leg.png"));
                }),
                Utility.CreateModification<PersonBehaviour>(Human, ModAPI.LoadSprite("Thumbs/HA4.png"), category, "Heavy_Assault_4", "", "1", (Person) =>
                {
                    Person.SetBodyTextures(ModAPI.LoadTexture("Sprites/ha/skin layer1.png"));
                    Person.Limbs[(int)Utility.LimbIdFromName.UpperBody].gameObject.GetOrAddComponent<HeavyStuff>();
                    Person.Limbs[(int)Utility.LimbIdFromName.Head].PhysicalBehaviour.CreateBurnableSpriteObject(ModAPI.LoadSprite("Sprites/ha/hat1.png"));
                    Person.Limbs[(int)Utility.LimbIdFromName.LowerArm].PhysicalBehaviour.CreateBurnableSpriteObject(ModAPI.LoadSprite("Sprites/ha/lower arm.png"));
                    Person.Limbs[(int)Utility.LimbIdFromName.LowerArmFront].PhysicalBehaviour.CreateBurnableSpriteObject(ModAPI.LoadSprite("Sprites/ha/lower arm.png"));
                    Person.Limbs[(int)Utility.LimbIdFromName.LowerLeg].PhysicalBehaviour.CreateBurnableSpriteObject(ModAPI.LoadSprite("Sprites/ha/lower leg.png"));
                    Person.Limbs[(int)Utility.LimbIdFromName.LowerLegFront].PhysicalBehaviour.CreateBurnableSpriteObject(ModAPI.LoadSprite("Sprites/ha/lower leg.png"));
                    Person.Limbs[(int)Utility.LimbIdFromName.MiddleBody].PhysicalBehaviour.CreateBurnableSpriteObject(ModAPI.LoadSprite("Sprites/ha/middle body.png"));
                    Person.Limbs[(int)Utility.LimbIdFromName.UpperArm].PhysicalBehaviour.CreateBurnableSpriteObject(ModAPI.LoadSprite("Sprites/ha/upper arm.png"));
                    Person.Limbs[(int)Utility.LimbIdFromName.UpperArmFront].PhysicalBehaviour.CreateBurnableSpriteObject(ModAPI.LoadSprite("Sprites/ha/upper arm.png"));
                    Person.Limbs[(int)Utility.LimbIdFromName.UpperBody].PhysicalBehaviour.CreateBurnableSpriteObject(ModAPI.LoadSprite("Sprites/ha/upper body.png"));
                    Person.Limbs[(int)Utility.LimbIdFromName.UpperLeg].PhysicalBehaviour.CreateBurnableSpriteObject(ModAPI.LoadSprite("Sprites/ha/upper leg.png"));
                    Person.Limbs[(int)Utility.LimbIdFromName.UpperLegFront].PhysicalBehaviour.CreateBurnableSpriteObject(ModAPI.LoadSprite("Sprites/ha/upper leg.png"));
                }),
                Utility.CreateModification<PersonBehaviour>(Human, ModAPI.LoadSprite("Thumbs/Inf.png"), category, "Infiltrator", "", "1", (Person) =>
                {
                    Person.SetBodyTextures(ModAPI.LoadTexture("Sprites/Infiltrator.png"));
                    Person.Limbs[(int)Utility.LimbIdFromName.UpperBody].gameObject.GetOrAddComponent<InfiltratorStuff>();
                }),
                Utility.CreateModification<PersonBehaviour>(Human, ModAPI.LoadSprite("Thumbs/LA1.png"), category, "Light_Assault_1", "", "1", (Person) =>
                {
                    Person.SetBodyTextures(ModAPI.LoadTexture("Sprites/Light_Assault_1.png"));
                    Person.gameObject.OnlyOneTimeAction(() =>
                    {
                        var Obj = Utility.GetPerformedMod(Rod, Person.Limbs[(int)Utility.LimbIdFromName.UpperBody].transform.position);
                        Obj.GetOrAddComponent<Jetpack>().Id = 0;
                        CatalogBehaviour.SpawnedGameObjects.Add(Obj);
                        UndoControllerBehaviour.RegisterAction(new ObjectCreationAction(Obj));
                    });
                }),
                Utility.CreateModification<PersonBehaviour>(Human, ModAPI.LoadSprite("Thumbs/LA2.png"), category, "Light_Assault_2", "", "1", (Person) =>
                {
                    Person.SetBodyTextures(ModAPI.LoadTexture("Sprites/Light_Assault_2.png"));
                    Person.gameObject.OnlyOneTimeAction(() =>
                    {
                        var Obj = Utility.GetPerformedMod(Rod, Person.Limbs[(int)Utility.LimbIdFromName.UpperBody].transform.position);
                        Obj.GetOrAddComponent<Jetpack>().Id = 1;
                        CatalogBehaviour.SpawnedGameObjects.Add(Obj);
                        UndoControllerBehaviour.RegisterAction(new ObjectCreationAction(Obj));
                    });
                }),
                Utility.CreateModification<PersonBehaviour>(Human, ModAPI.LoadSprite("Thumbs/LA3.png"), category, "Light_Assault_3", "", "1", (Person) =>
                {
                    Person.SetBodyTextures(ModAPI.LoadTexture("Sprites/Light_Assault_3.png"));
                    Person.gameObject.OnlyOneTimeAction(() =>
                    {
                        var Obj = Utility.GetPerformedMod(Rod, Person.Limbs[(int)Utility.LimbIdFromName.UpperBody].transform.position);
                        Obj.GetOrAddComponent<Jetpack>().Id = 2;
                        CatalogBehaviour.SpawnedGameObjects.Add(Obj);
                        UndoControllerBehaviour.RegisterAction(new ObjectCreationAction(Obj));
                    });
                }),
                Utility.CreateModification<PersonBehaviour>(Human, ModAPI.LoadSprite("Thumbs/Max.png"), category, "Max", "", "1", (Person) =>
                {
                    Person.SetBodyTextures(ModAPI.LoadTexture("Sprites/MAX/skin layer.png"));
                    Person.Limbs[0].PhysicalBehaviour.spriteRenderer.sortingLayerName = Person.Limbs[1].PhysicalBehaviour.spriteRenderer.sortingLayerName;
                    Person.Limbs[0].PhysicalBehaviour.spriteRenderer.sortingOrder = Person.Limbs[1].PhysicalBehaviour.spriteRenderer.sortingOrder - 1;
                    Person.Limbs[(int)Utility.LimbIdFromName.Head].transform.CreateSpriteObject(Vector3.zero, Vector3.one, ModAPI.LoadSprite("Sprites/MAX/head.png"));
                    Person.Limbs[(int)Utility.LimbIdFromName.UpperBody].transform.CreateSpriteObject(Vector3.zero, Vector3.one, ModAPI.LoadSprite("Sprites/MAX/upper body.png"));
                    Person.Limbs[(int)Utility.LimbIdFromName.MiddleBody].transform.CreateSpriteObject(Vector3.zero, Vector3.one, ModAPI.LoadSprite("Sprites/MAX/middle body.png"));
                    Person.Limbs[(int)Utility.LimbIdFromName.UpperArm].transform.CreateSpriteObject(Vector3.zero, Vector3.one, ModAPI.LoadSprite("Sprites/MAX/upper arm.png"));
                    Person.Limbs[(int)Utility.LimbIdFromName.UpperArmFront].transform.CreateSpriteObject(Vector3.zero, Vector3.one, ModAPI.LoadSprite("Sprites/MAX/upper arm.png"));
                    Person.Limbs[(int)Utility.LimbIdFromName.LowerArm].transform.CreateSpriteObject(Vector3.zero, Vector3.one, ModAPI.LoadSprite("Sprites/MAX/lower arm.png"));
                    Person.Limbs[(int)Utility.LimbIdFromName.LowerArmFront].transform.CreateSpriteObject(Vector3.zero, Vector3.one, ModAPI.LoadSprite("Sprites/MAX/lower arm.png"));
                    Person.Limbs[(int)Utility.LimbIdFromName.LowerLeg].transform.CreateSpriteObject(Vector3.zero, Vector3.one, ModAPI.LoadSprite("Sprites/MAX/lower leg.png"));
                    Person.Limbs[(int)Utility.LimbIdFromName.LowerLegFront].transform.CreateSpriteObject(Vector3.zero, Vector3.one, ModAPI.LoadSprite("Sprites/MAX/lower leg.png"));
                    Person.Limbs[(int)Utility.LimbIdFromName.UpperLeg].transform.CreateSpriteObject(Vector3.zero, Vector3.one, ModAPI.LoadSprite("Sprites/MAX/upper leg.png"));
                    Person.Limbs[(int)Utility.LimbIdFromName.UpperLegFront].transform.CreateSpriteObject(Vector3.zero, Vector3.one, ModAPI.LoadSprite("Sprites/MAX/upper leg.png"));
                    Person.gameObject.OnlyOneTimeAction(() =>
                    {
                        float f = 1.3f;
                        foreach (LimbBehaviour Limb in Person.Limbs)
                        {
                            if (Limb.RoughClassification == LimbBehaviour.BodyPart.Torso)
                            {
                                Limb.transform.localScale *= f;
                                f *= 0.935f;
                            }
                            else if (Limb.RoughClassification == LimbBehaviour.BodyPart.Arms)
                            {
                                Limb.transform.localScale *= 1.25f;
                            }
                            else if (Limb.RoughClassification == LimbBehaviour.BodyPart.Legs)
                            {
                                Limb.transform.localScale *= 1.25f;
                            }
                            Limb.gameObject.AddComponent<JointFixer>();
                            Limb.transform.root.localScale *= 1.02f;
                            Limb.PhysicalBehaviour.TrueInitialMass *= 7;
                            Limb.BaseStrength *= 3;
                            Limb.Health *= 444;
                            Limb.InitialHealth *= 444;
                            Limb.RegenerationSpeed *= 44444;
                            Limb.BreakingThreshold *= 25;
                            Limb.CirculationBehaviour.BloodRegenerationPerSecond *= 244;
                            Limb.ImpactPainMultiplier = 0;
                            Limb.SkinMaterialHandler.intensityMultiplier = 0.37f;
                            Limb.IsLethalToBreak = false;
                            Limb.IsAndroid = true;
                            Limb.IsZombie = true;
                            Limb.HasBrain = false;
                            Limb.HasLungs = false;
                        }
                    });
                    foreach (LimbBehaviour Limb in Person.Limbs)
                    {
                        if (Limb.GetComponent<GripBehaviour>())
                        {
                            Limb.gameObject.GetOrAddComponent<MAXArm>().Limb = Limb;
                        }
                        Limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Metal");
                        if (Limb.IsZombie) { Limb.SkinMaterialHandler.ShouldRot = false; }
                    }
                }),
            });
        }
    }
    public class MAXArm : MonoBehaviour
    {
        public LimbBehaviour Limb;
        public BallisticsEmitter BallisticsEmitter;
        public AudioClip[] Clips = ModAPI.FindSpawnable("Rifle").Prefab.GetComponent<FirearmBehaviour>().ShotSounds;
        private Transform muzzleTransform;
        private ParticleSystem flash;
        private float T;
        private void FixedUpdate()
        {
            if (Limb.IsConsideredAlive && Limb.PhysicalBehaviour.IsBeingUsedContinuously())
            {
                T += Time.deltaTime;
                if (T > 0.07f)
                {
                    T = 0;
                    Vector2 point = Vector2.zero;
                    if (Random.Range(0, 2) == 1)
                    {
                        point = transform.TransformPoint(-0.1435f, -0.3283f, 0);
                    }
                    else
                    {
                        point = transform.TransformPoint(-0.2f, -0.3283f, 0);
                    }
                    Limb.PhysicalBehaviour.MainAudioSource.enabled = true;
                    Limb.PhysicalBehaviour.MainAudioSource.PlayOneShot(Clips.PickRandom());
                    muzzleTransform.localScale = Vector3.one * Mathf.Clamp(Mathf.Pow(BallisticsEmitter.Cartridge.Damage, 0.6f) / 4f, 0.5f, 2.5f);
                    muzzleTransform.localScale = new Vector3(((transform.lossyScale.x > 0f) ? 1 : (-1)) * muzzleTransform.localScale.x, muzzleTransform.localScale.y, muzzleTransform.localScale.z);
                    flash.Play(withChildren: true);
                    muzzleTransform.right = transform.GetDirection(Vector2.down);
                    muzzleTransform.position = transform.TransformPoint(-0.1435f, -0.3283f, 0);
                    BallisticsEmitter.Emit(point, transform.GetDirection(Vector2.down) + Random.insideUnitCircle * 0.025f);
                    ExplosionCreator.CreatePulseExplosion(transform.TransformPoint(-0.1435f, -0.3283f, 0), BallisticsEmitter.Cartridge.Recoil / 25f, BallisticsEmitter.Cartridge.Recoil / 3f, soundAndEffects: false, breakObjects: false);
                    CameraShakeBehaviour.main.Shake(BallisticsEmitter.Cartridge.ImpactForce * 0.8f / 0.9f, transform.position);
                }
            }
        }
        private void Start()
        {
            BallisticsEmitter = new BallisticsEmitter(this, ModAPI.FindCartridge("30-06"));
            BallisticsEmitter.LayersToHit = 10752;
            BallisticsEmitter.WaterLayer = 10768;
            BallisticsEmitter.MaxRange = Mathf.Clamp(BallisticsEmitter.Cartridge.StartSpeed / 4f, 4f, 8f);
            BallisticsEmitter.DoTraversal = true;
            BallisticsEmitter.BulletRicochetCallback = OnRicochet;
            muzzleTransform = Instantiate(Resources.Load<GameObject>("Prefabs/MuzzleSmoke"), base.transform).transform;
            flash = muzzleTransform.GetComponentInChildren<ParticleSystem>();
        }
        private void OnRicochet(BallisticsEmitter.CallbackParams args)
        {
            Instantiate(Resources.Load<GameObject>("Prefabs/Ricochet"), args.Position, Quaternion.identity);
        }
    }
    public class JointFixer : MonoBehaviour
    {
        private LimbBehaviour LimbBehaviour;
        private Vector2 AnchorPos;
        private void Awake()
        {
            LimbBehaviour = GetComponent<LimbBehaviour>();
            if (LimbBehaviour.HasJoint)
                AnchorPos = LimbBehaviour.Joint.connectedAnchor;
        }
        private void Start()
        {
            if (LimbBehaviour.HasJoint)
                transform.position = transform.position + LimbBehaviour.Joint.connectedBody.gameObject.transform.TransformPoint(AnchorPos) - LimbBehaviour.Joint.connectedBody.gameObject.transform.TransformPoint(LimbBehaviour.Joint.connectedAnchor);
            Destroy(this);
        }
    }
    public class MedicPack : AttachmentAttribute
    {
        public int Id;
        private void Awake()
        {
            attributeName = "Medic Pack";
            limbClassification = LimbClassification.UpperBody;
        }
        private void FixedUpdate()
        {
            if (!personBehaviour)
            {
                foreach ((Collider2D, Vector2) Contact in physicalBehaviour.GetCurrentContacts())
                {
                    if (Contact.Item1.transform.TryGetComponent(out LimbBehaviour Limb))
                    {
                        Limb.HealLimb();
                    }
                }
            }
        }
        public override bool CanAttach(Collision2D collision2D)
        {
            if (collision2D.transform.root.name.Contains("Medic") && collision2D.transform.root.name.Contains(Utility.Tag))
            {
                return true;
            }
            return false;
        }
        public override void OnInitialized()
        {
            physicalBehaviour.spriteRenderer.AdvancedSpriteChange(Planetside2.SpritesForMedic[Id]);
        }
    }
    public class Jetpack : AttachmentAttribute
    {
        public ParticleSystem[] particleSystems;
        public AudioSource audioSource;
        public Rigidbody2D rigidbody2D;
        public float targetAngle;
        private float startY;
        public float targetY = 10;
        public float targetPower = 2;
        public bool active;
        public float targetMass;
        public int Id;
        private PID pidY = new PID(0.5f, 0, 0.5f);
        private PID pidRotation = new PID(0.15f, 0.0f, 0.0035f);
        private void Awake()
        {
            attributeName = "Jetpack";
            limbClassification = LimbClassification.UpperBody;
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
            physicalBehaviour.TrueInitialMass = 0.25f;
            physicalBehaviour.RecalculateMassBasedOnSize();
            physicalBehaviour.spriteRenderer.AdvancedSpriteChange(Planetside2.SpritesForJetPack[Id]);
            var jetpack = gameObject.GetOrAddComponent<Jetpack>();
            var flame2 = Utility.CreateChildObject(ModAPI.FindSpawnable("Ion Thruster").Prefab.transform.Find("Flame").gameObject, gameObject.transform);
            Utility.SetPositionWithOffSet(flame2.transform, gameObject.transform);
            flame2.transform.rotation = transform.rotation;
            var particleSystems = gameObject.transform.Find("Flame(Clone)").GetComponentsInChildren<ParticleSystem>();
            foreach (var particleSystem in particleSystems)
            {
                var mainModule = particleSystem.main;
                mainModule.startColor = Color.yellow * 0.7f + Color.red * 0.3f;
            }
            jetpack.particleSystems = particleSystems;
            jetpack.audioSource = gameObject.CreateAudioSource();
            jetpack.audioSource.loop = true;
            jetpack.audioSource.clip = Utility.LoadSound("jetpack.wav");

            var flame = gameObject.transform.Find("Flame(Clone)");
            var scaleFlame = transform.localScale.x > 0 ? 1 : -1;
            flame.localScale = flame.localScale * scaleFlame;
            flame.localPosition = new Vector3(-0.2164f, -0.2f, 0);
            var rotation = flame.rotation;
            rotation.eulerAngles = new Vector3(0, 0, 90);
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
            Switch(active);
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
                if (particleSystem != null)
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
    public class HeavyStuff : MonoBehaviour
    {
        public LimbBehaviour Limb;
        public static Material Immunity = Utility.GetMaterial("Forcefield");
        public static PhysicalProperties ShieldProperties = ModAPI.FindPhysicalProperties("Metal");
        public static PhysicalProperties HumanProperties = ModAPI.FindPhysicalProperties("Human");
        public bool Toogled;
        private void Start()
        {
            Limb = GetComponent<LimbBehaviour>();
            Toggle(false);
        }
        private void Use() => Toggle();
        private void FixedUpdate()
        {
            if (!Limb.Person.IsAlive() && Toogled)
            {
                Toogled = false;
                Toggle(false);
            }
        }
        private void Toggle(bool toggle = true)
        {
            if (toggle)
            {
                Toogled = !Toogled;
                ModAPI.CreateParticleEffect("Spark", transform.position);
            }
            if (Toogled)
            {
                if (toggle)
                {
                    foreach (LimbBehaviour Limb in Limb.Person.Limbs)
                    {
                        Limb.BreakingThreshold *= 10000;
                        Limb.InitialHealth *= 10000;
                        Limb.Health *= 10000;
                    }
                }
                foreach (LimbBehaviour Limb in Limb.Person.Limbs)
                {
                    Limb.ImmuneToDamage = true;
                    Limb.CirculationBehaviour.ImmuneToDamage = true;
                    Limb.PhysicalBehaviour.Properties = ShieldProperties;
                    Limb.PhysicalBehaviour.BulletPenetration = false;
                    var selectionOutlineObject = new GameObject("Outline2");
                    selectionOutlineObject.AddComponent<Optout>();
                    selectionOutlineObject.layer = 16;
                    SpriteRenderer obj = selectionOutlineObject.AddComponent<SpriteRenderer>();
                    obj.sortingLayerName = "Top";
                    obj.sortingOrder = int.MaxValue;
                    obj.transform.SetParent(Limb.transform, worldPositionStays: false);
                    obj.sharedMaterial = Immunity;
                    obj.sharedMaterial.SetColor("_Left", Color.yellow * 2);
                    obj.sharedMaterial.SetColor("_Right", Color.yellow * 2);
                    var outlineSpriteRenderer = obj;
                    outlineSpriteRenderer.sprite = Limb.PhysicalBehaviour.spriteRenderer.sprite;
                }
            }
            else
            {
                if (toggle)
                {
                    foreach (LimbBehaviour Limb in Limb.Person.Limbs)
                    {
                        Limb.BreakingThreshold /= 10000;
                        Limb.InitialHealth /= 10000;
                        Limb.Health /= 10000;
                    }
                }
                foreach (LimbBehaviour Limb in Limb.Person.Limbs)
                {
                    Limb.ImmuneToDamage = false;
                    Limb.CirculationBehaviour.ImmuneToDamage = false;
                    Limb.PhysicalBehaviour.Properties = HumanProperties;
                    Limb.PhysicalBehaviour.BulletPenetration = true;
                    var Thing = Limb.transform.Find("Outline2");
                    if (Thing != null) Destroy(Thing.gameObject);
                }
            }
        }
    }
    public class InfiltratorStuff : MonoBehaviour
    {
        public LimbBehaviour Limb;
        public bool Toogled;
        private void Start()
        {
            Limb = GetComponent<LimbBehaviour>();
            Toggle(false);
        }
        private void Use() => Toggle();
        private void FixedUpdate()
        {
            if (!Limb.Person.IsAlive() && Toogled)
            {
                Toogled = false;
                Toggle(false);
            }
        }
        private void Toggle(bool toggle = true)
        {
            if (toggle) Toogled = !Toogled;
            if (Toogled)
            {
                foreach (LimbBehaviour Limb in Limb.Person.Limbs)
                {
                    Limb.Color = Color.white / 2;
                    Limb.gameObject.SetLayer(10);
                    if (Limb.TryGetComponent(out GripBehaviour GripBehaviour) && GripBehaviour.CurrentlyHolding)
                    {
                        GripBehaviour.CurrentlyHolding.gameObject.SetLayer(10);
                        GripBehaviour.CurrentlyHolding.spriteRenderer.color = Color.white / 2;
                    }
                }
            }
            else
            {
                foreach (LimbBehaviour Limb in Limb.Person.Limbs)
                {
                    Limb.Color = Color.white;
                    Limb.gameObject.SetLayer(9);
                    if (Limb.TryGetComponent(out GripBehaviour GripBehaviour) && GripBehaviour.CurrentlyHolding)
                    {
                        GripBehaviour.CurrentlyHolding.gameObject.SetLayer(9);
                        GripBehaviour.CurrentlyHolding.spriteRenderer.color = Color.white;
                    }
                }
            }
        }
    }
}

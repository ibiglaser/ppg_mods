using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Random;
using static ZaeBaloUtility;
using Utility01;
using UnityEngine.UI;
using System.IO;
using System.Reflection;
using System.Text;
using System.Net;

namespace script
{
    internal struct UniversalMain
    {
        internal static Sprite[] IconBoss1 = new Sprite[] { ModAPI.LoadSprite("Icons/B1F1.png"), ModAPI.LoadSprite("Icons/B1F2.png"), ModAPI.LoadSprite("Icons/B1F3.png") };
        internal static Sprite[] IconServant1 = new Sprite[] { ModAPI.LoadSprite("Icons/SOC1.png"), ModAPI.LoadSprite("Icons/SOC2.png") };
        internal static Sprite[] EyeBossFS = new Sprite[] { ModAPI.LoadSprite("Sprites/B1F1.png"), ModAPI.LoadSprite("Sprites/B1F2.png"), ModAPI.LoadSprite("Sprites/B1F3.png") };
        internal static Sprite[] EyeBossSS = new Sprite[] { ModAPI.LoadSprite("Sprites/B1S1.png"), ModAPI.LoadSprite("Sprites/B1S2.png"), ModAPI.LoadSprite("Sprites/B1S3.png") };
        internal static Sprite[] EyeBossServant = new Sprite[] { ModAPI.LoadSprite("Sprites/SOC1.png"), ModAPI.LoadSprite("Sprites/SOC2.png") };
        internal static Sprite[] DeathDecals = new Sprite[] { ModAPI.LoadSprite("Sprites/DDB1.png"), ModAPI.LoadSprite("Sprites/DDB2.png"), ModAPI.LoadSprite("Sprites/DDB3.png"), ModAPI.LoadSprite("Sprites/SOCD1.png"), ModAPI.LoadSprite("Sprites/SOCD2.png") };
        internal static Sprite[] UsualSlime = new Sprite[] { Utility.LoadSprite("Sprites/Slimes/Usual/1.png"), Utility.LoadSprite("Sprites/Slimes/Usual/2.png") };
        internal static Sprite[] UsualSlimeIcon = new Sprite[] { Utility.LoadSprite("Sprites/Slimes/Usual/Thumbs/1.png"), Utility.LoadSprite("Sprites/Slimes/Usual/Thumbs/2.png") };
        internal static AudioClip Boss1MusicClip = ModAPI.LoadSound("UnExported/Music-Boss_1.wav");
        internal static AudioClip DeathClip = ModAPI.LoadSound("UnExported/NPC_Killed_1.wav");
        internal static AudioClip DamageHitClip = ModAPI.LoadSound("UnExported/NPC_Hit_1.wav");
        internal static AudioClip RoarFClip = ModAPI.LoadSound("UnExported/Roar_0.wav");
        internal static AudioClip RoarSClip = ModAPI.LoadSound("UnExported/EoC_Expert_Roar.wav");
        internal static AudioClip TeleportClip = ModAPI.LoadSound("UnExported/tp.wav");
        internal static SpawnableAsset[] AssetsStuff = new SpawnableAsset[] { ModAPI.FindSpawnable("Worm Staff"), ModAPI.FindSpawnable("Human"), ModAPI.FindSpawnable("Brick"), };
        internal static PhysicsMaterial2D[] PhysicsMaterials = new PhysicsMaterial2D[]
        {
            new PhysicsMaterial2D("Slime")
            {
                bounciness = 0.5f,
                friction = 0.7f
            }
        };
    }
    internal class script
    {
        internal static bool[] Settings = new bool[] { false, true, true, true, true };
        internal static GameObject Status;
        public static void OnLoad()
        {
            Utility.ModMetaCache();
            ModAPI.RegisterInput("Open Terraria Mod Settings", "Open_TSettings", KeyCode.J);
            ModAPI.RegisterInput("Terraria Controlled Boss Up", "TCB_Up", KeyCode.W);
            ModAPI.RegisterInput("Terraria Controlled Boss Down", "TCB_Down", KeyCode.S);
            ModAPI.RegisterInput("Terraria Controlled Boss Right", "TCB_Right", KeyCode.D);
            ModAPI.RegisterInput("Terraria Controlled Boss Left", "TCB_Left", KeyCode.A);
            ModAPI.RegisterInput("Terraria Controlled Boss Attack", "TCB_Attack", KeyCode.Mouse0);
            SlimeUpdate();
        }
        private static void SlimeUpdate()
        {
            if (PlayerPrefs.GetInt("TerUpd1", 0) <= 0)
            {
                DialogBox shredderUpdate = (DialogBox)null;
                shredderUpdate = DialogBoxManager.Dialog("<size=120%><align=\"center\">Terraria AI - <color=\"red\">SLIMES<color=\"white\"> UPDATE ALREADY HERE!\n<size=100%><align=\"left\">" +
                    "\n" + Utility.GetTranslatedString("We've prepared updates, the only thing we ask is that you watch a video about it. \nThat way you can support us for future developments!", "Мы подготовили обновление, единственное что мы просим, это посмотреть видео об этом.\nТак вы сможете поддержать нас для будущих разработок!"), new DialogButton[]
                    {
                            new DialogButton("Watch video", false, () => Utility.OpenLink("https://www.youtube.com/watch?v=QL0vjqY1BAU&list=PLuuCEOD0AqN6mD0ypBf-KRd0p5eHHL3kF")),
                            new DialogButton("Discord Server", false, () => Utility.OpenLink("https://discord.gg/tUvF8jmbWm")),
                            new DialogButton("Patreon and Boosty", false, () => Utility.OpenLink("https://01studio.ru/donate")),
                            new DialogButton("Close", true, () => PlayerPrefs.SetInt("TerUpd1", 1))
                    });
            }
        }
        public static void Main()
        {
            ModAPI.RegisterCategory("Terraria AI", Utility.GetTranslatedString("Updates of this mod will depend on your activity\nAlso updates will be released earlier on Patreon and Boosty", "Обновления данного мода будут зависеть от вашей активности\nТакже обновления будут выходить раньше на Patreon и Boosty"), Utility.LoadSprite("Category.png", false, FilterMode.Trilinear));
            var category = ModAPI.FindCategory("Terraria AI");
            Status = UnityEngine.Object.Instantiate(UniversalMain.AssetsStuff[1].Prefab.GetComponentInChildren<LimbBehaviour>().LimbStatus.gameObject);
            Status.BetterDestroy<LimbStatusBehaviour>();
            GlobalRegister(new Modification[]
            {
                CreateModification(UniversalMain.AssetsStuff[0], "[Terraria AI] Eye of Cthulhu", "Big Eye", "!!Eye of Cthulhu", UniversalMain.IconBoss1[0], category, (Instance) =>
                {
                    if (Settings[0])
                    {
                        LimbBehaviour Target = null;
                        foreach (LimbBehaviour Targets in LimbBehaviourManager.Limbs)
                        {
                            if (Target == null && Targets.isActiveAndEnabled && Targets.gameObject.activeSelf && Targets.IsConsideredAlive && Targets.Person && Targets.Person.IsAlive())
                            {
                                Target = Targets;
                            }
                        }
                        if (!Target)
                        {
                            ModAPI.Notify("Eye of Cthulhu requires enemies to spawn!");
                            UnityEngine.Object.Destroy(Instance);
                            return;
                        }
                    }
                    ModAPI.Notify("<color=#B200FF>Eye of Cthulhu has awoken!");
                    Instance.GetOrAddComponent<Boss1AI>();
                    Instance.transform.localScale = UniversalMain.AssetsStuff[2].Prefab.transform.localScale * 1.5f;
                    foreach (LineRenderer Line in Instance.GetComponentsInChildren<LineRenderer>())
                    {
                        Line.gameObject.SetActive(false);
                    }
                    Instance.BetterDestroy<WormStaffBehaviour>();
                }),
                CreateModification(UniversalMain.AssetsStuff[0], "[Terraria AI] Servant of Cthulhu", "Small Eye", "!!Eye of Cthulhu", UniversalMain.IconServant1[0], category, (Instance) =>
                {
                    if (Settings[0])
                    {
                        LimbBehaviour Target = null;
                        foreach (LimbBehaviour Targets in LimbBehaviourManager.Limbs)
                        {
                            if (Target == null && Targets.isActiveAndEnabled && Targets.gameObject.activeSelf && Targets.IsConsideredAlive && Targets.Person && Targets.Person.IsAlive())
                            {
                                Target = Targets;
                            }
                        }
                        if (!Target)
                        {
                            ModAPI.Notify("Servant of Cthulhu requires enemies to spawn!");
                            UnityEngine.Object.Destroy(Instance);
                            return;
                        }
                    }
                    Instance.GetOrAddComponent<Servant1AI>();
                    Instance.transform.localScale = UniversalMain.AssetsStuff[2].Prefab.transform.localScale * 1.5f;
                    foreach (LineRenderer Line in Instance.GetComponentsInChildren<LineRenderer>())
                    {
                        Line.gameObject.SetActive(false);
                    }
                    Instance.BetterDestroy<WormStaffBehaviour>();
                }),
                CreateModification(UniversalMain.AssetsStuff[2], "[Terraria AI] Slime", "Usual Slime", "Slimes", UniversalMain.UsualSlimeIcon[0], category, (Instance) =>
                {
                    var physicalBehaviour = Instance.GetPhysicalBehaviour();
                    physicalBehaviour.Properties = ScriptableObject.Instantiate(ModAPI.FindPhysicalProperties("Human"));
                    Instance.SetSprite(UniversalMain.UsualSlime[0]);
                    Instance.GetOrAddComponent<UsualSlime>();
                }),
                CreateModification(UniversalMain.AssetsStuff[2], "[Terraria AI] Spiked Slime", "Servant of King Slime", "Slimes", SpikedSlime.icons[0], category, (Instance) =>
                {
                    var physicalBehaviour = Instance.GetPhysicalBehaviour();
                    physicalBehaviour.Properties = ScriptableObject.Instantiate(ModAPI.FindPhysicalProperties("Human"));
                    Instance.SetSprite(SpikedSlime.sprites[0], false);
                    Instance.GetOrAddComponent<SpikedSlime>();
                }),
                CreateModification(UniversalMain.AssetsStuff[2], "[Terraria AI] King of Slimes", "Adam Smasher 2.0?", "Slimes", KingSlime.icons[0], category, (Instance) =>
                {
                    var physicalBehaviour = Instance.GetPhysicalBehaviour();
                    physicalBehaviour.Properties = ScriptableObject.Instantiate(ModAPI.FindPhysicalProperties("Human"));
                    Instance.SetSprite(KingSlime.sprites[0], false);
                    Instance.GetOrAddComponent<KingSlime>();
                })

            });
            ModAPI.Register<BackScript>();
            Utility.AddButtonInCatalog("Patreon / Boosty", Utility.GetTranslatedString("To support and get early access to updates", "Для поддержки и получения раннего доступа к обновлениям"), "Terraria AI", Utility.LoadSprite("patreon.png", false, FilterMode.Trilinear), 0, () => Utility.OpenLink("https://01studio.ru/donate"));
            Utility.AddButtonInCatalog("Discord", Utility.GetTranslatedString("Our discord server", "Наш Дискорд Сервер"), "Terraria AI", Utility.LoadSprite("discord.png", false, FilterMode.Trilinear), 1, () => Utility.OpenLink("https://discord.gg/tUvF8jmbWm"));
            Utility.AddButtonInCatalog("YouTube", Utility.GetTranslatedString("Our YouTube channel", "Наш Ютуб Канал"), "Terraria AI", Utility.LoadSprite("guide.png", false, FilterMode.Trilinear), 2, () => Utility.OpenLink("https://youtu.be/i3wSUplIT1s"));
        }
    }
    [RequireComponent(typeof(PhysicalBehaviour))]
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(AnimatedSprite))]
    internal abstract class EnemyAI : MonoBehaviour, Messages.IShot, Messages.IOnFragmentHit, Messages.IStabbed
    {
        protected AudioSource AudioSource;
        protected Rigidbody2D Rigidbody;
        protected PhysicalBehaviour PhysicalBehaviour;
        protected Transform Target;
        protected Vector4 DamagePointLimits;
        protected float FireTime = 0;
        internal float MaxHealth = 10000;
        internal float Health = 10000;
        protected abstract void ActOnDamage(bool Condition = true, float damage = 0);
        protected abstract IEnumerator MainModule();
        protected abstract IEnumerator TargetModule();
        protected void CreateHealthBar(float Size)
        {
            GameObject Status = Instantiate(script.Status);
            Status.transform.localScale *= Size;
            Status.SetActive(true);
            AIStatusBehaviour AIStatusBehaviour = Status.AddComponent<AIStatusBehaviour>();
            AIStatusBehaviour.name = "Terraria Health Status";
            AIStatusBehaviour.Bar = Status.GetComponentsInChildren<SpriteRenderer>().Where(Sprite => Sprite.name == "bar").First().transform;
            AIStatusBehaviour.AI = this;
            Status.AddComponent<ExistIf>().Obj = gameObject;
            Status.AddComponent<ExistInDetailView>();
        }
        protected void CreateDamageNumbers(string Naming, Color Color, float Scale, Vector2 Position)
        {
            GameObject DamageText = new GameObject(Naming);
            TerratiaDamageRecreator TextMeshP = DamageText.AddComponent<TerratiaDamageRecreator>();
            TextMeshP.Naming = Naming;
            TextMeshP.Color = Color;
            DamageText.transform.localScale *= Scale;
            DamageText.transform.position = Position;
            DamageText.AddComponent<DeleteAfterTime>().Life = 1.3f;
        }
        protected void CreateDebris(Sprite[] Sprites, float PositionalVelocityStrength = 5, float RotationalVelocityStrength = 5, float EffectSize = 1)
        {
            foreach (Sprite Sprite in Sprites)
            {
                GameObject NewDebris = Instantiate(UniversalMain.AssetsStuff[0].Prefab, transform.position, Quaternion.identity);
                NewDebris.transform.localScale = UniversalMain.AssetsStuff[2].Prefab.transform.localScale * 1.5f;
                NewDebris.layer = 10;
                NewDebris.name = "Terraria Decal";
                NewDebris.AddMultipleComponents(new Type[] { typeof(DebrisComponent), typeof(Optout), typeof(SlowGoOFF) });
                RandomForceAtStart RandomForce = NewDebris.GetOrAddComponent<RandomForceAtStart>();
                NewDebris.GetOrAddComponent<GibEffet>().Size = EffectSize;
                RandomForce.PositionalVelocityStrength = PositionalVelocityStrength;
                RandomForce.RotationalVelocityStrength = RotationalVelocityStrength;
                foreach (LineRenderer Line in NewDebris.GetComponentsInChildren<LineRenderer>())
                {
                    Destroy(Line.gameObject);
                }
                NewDebris.BetterDestroy<WormStaffBehaviour>();
                NewDebris.AdvancedSpriteChange(Sprite, true);
            }
        }
        protected void RemoveCollision(bool collideWithMap = false)
        {
            foreach (PhysicalBehaviour PhysicalBehaviour in Global.main.PhysicalObjectsInWorld)
            {
                if (IsEnemy(PhysicalBehaviour.gameObject) || PhysicalBehaviour.GetComponent(typeof(TerrariaObject)) || (collideWithMap ? false : PhysicalBehaviour.GetComponent<Undraggable>()) || (collideWithMap ? false : PhysicalBehaviour.gameObject.layer == 11))
                {
                    foreach (Collider2D Collider2D in PhysicalBehaviour.GetComponents<Collider2D>())
                    {
                        foreach (Collider2D Collider2D2 in GetComponents<Collider2D>())
                        {
                            Physics2D.IgnoreCollision(Collider2D2, Collider2D);
                        }
                    }
                }
            }
        }
        public static bool IsEnemy(GameObject obj)
        {
            if (obj.GetComponent(typeof(EnemyAI)))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public void Shot(Shot shot)
        {
            int Damage = (int)Math.Round(Mathf.Clamp(shot.damage * 0.3f, 1, int.MaxValue));
            Health -= Damage;
            if (script.Settings[2])
                CreateDamageNumbers(Damage.ToString(), Color.Lerp(new Color(1, 0.42f, 0), Color.red, Mathf.Clamp(Damage / 300, 0f, 1)), Range(0.06f, 0.1f) * Mathf.Clamp(Damage / 150, 1f, 2), new Vector2(shot.point.x + Range(0.4f, 0.75f) * Mathf.Clamp(Damage / 150, 1f, 2), shot.point.y + Range(-0.3f, 0.3f) * Mathf.Clamp(Damage / 150, 1f, 2)));
            ActOnDamage(true, Damage);
        }
        public void OnFragmentHit(float force)
        {
            int Damage = (int)Math.Round(Mathf.Clamp(force * 1.2f, 1, int.MaxValue));
            Health -= Damage;
            if (script.Settings[2])
                CreateDamageNumbers(Damage.ToString(), Color.Lerp(new Color(1, 0.42f, 0), Color.red, Mathf.Clamp(Damage / 300, 0f, 1)), Range(0.06f, 0.1f) * Mathf.Clamp(Damage / 150, 1f, 2), new Vector2(transform.position.x + Range(DamagePointLimits[0], DamagePointLimits[1]) * Mathf.Clamp(Damage / 150, 1f, 2), transform.position.y + Range(DamagePointLimits[2], DamagePointLimits[3]) * Mathf.Clamp(Damage / 150, 1f, 2)));
            ActOnDamage(true, Damage);
        }
        public void Stabbed(Stabbing Stab)
        {
            int Damage = (int)Math.Round(Mathf.Clamp(Mathf.Clamp(Rigidbody.velocity.magnitude, 1, float.MaxValue) * (Stab.stabber.StabCausesWound ? 1 : 0) * Stab.stabber.rigidbody.mass * 3 * Mathf.Clamp(Stab.stabber.rigidbody.velocity.magnitude, 1, float.MaxValue), 1, int.MaxValue));
            Health -= Damage;
            if (script.Settings[2])
                CreateDamageNumbers(Damage.ToString(), Color.Lerp(new Color(1, 0.42f, 0), Color.red, Mathf.Clamp(Damage / 300, 0f, 1)), Range(0.06f, 0.1f) * Mathf.Clamp(Damage / 150, 1f, 2), new Vector2(Stab.point.x + Range(0.4f, 0.75f), Stab.point.y + Range(-0.3f, 0.3f)));
            ActOnDamage(true, Damage);
        }
    }
    internal class TerrariaObject : MonoBehaviour
    {
        protected void RemoveCollision(bool collideWithMap = false)
        {
            foreach (PhysicalBehaviour PhysicalBehaviour in Global.main.PhysicalObjectsInWorld)
            {
                if (EnemyAI.IsEnemy(PhysicalBehaviour.gameObject) || PhysicalBehaviour.GetComponent(typeof(TerrariaObject)) || (collideWithMap ? false : PhysicalBehaviour.GetComponent<Undraggable>()) || (collideWithMap ? false : PhysicalBehaviour.gameObject.layer == 11))
                {
                    foreach (Collider2D Collider2D in PhysicalBehaviour.GetComponents<Collider2D>())
                    {
                        foreach (Collider2D Collider2D2 in GetComponents<Collider2D>())
                        {
                            Physics2D.IgnoreCollision(Collider2D2, Collider2D);
                        }
                    }
                }
            }
        }
    }
    internal class KingSlime : Slime
    {
        internal static Sprite[] sprites = new Sprite[] { Utility.LoadSprite("Sprites/Slimes/King/1.png"), Utility.LoadSprite("Sprites/Slimes/King/2.png"), Utility.LoadSprite("Sprites/Slimes/King/3.png"), Utility.LoadSprite("Sprites/Slimes/King/4.png") };
        internal static Sprite[] icons = new Sprite[] { Utility.LoadSprite("Sprites/Slimes/King/Thumbs/1.png"), Utility.LoadSprite("Sprites/Slimes/King/Thumbs/2.png"), Utility.LoadSprite("Sprites/Slimes/King/Thumbs/3.png"), Utility.LoadSprite("Sprites/Slimes/King/Thumbs/4.png") };
        internal static Sprite crown = Utility.LoadSprite("Sprites/Slimes/King/crown.png");
        private ParticleSystem particleSystem;
        private Vector3 maxScale = new Vector3(1.7f, 1.7f);
        private Vector3 minScale = new Vector3(1f, 1f);
        private Color startColor;
        private Color endColor;
        private Color particleColor = new Color(0, 0.76f, 1, 1);
        private Vector2 crownPosition = new Vector2(0, 1.5f);

        private float teleportationRecoil = 5f;
        private float teleportationRecoil_t = 0;
        private bool teleportation = false;
        private bool initialized = false;
        private float startRadius = 30;
        private float endRadius = 50;

        private float needDamage;
        private float damage;
        private bool Controlled;

        private AudioSource audioSource;
        private Vector3 currentScale
        {
            get
            {
                return Vector3.Lerp(minScale, maxScale, Health / MaxHealth);
            }
        }

        public static SpawnableAsset[] slimes;
        private void Awake()
        {
            AnimatedSprites = sprites;
        }
        public override void AfterInit()
        {
            MaxHealth = 3000;
            Health = MaxHealth;
            var debris = Utility.CreateChildObject(ModAPI.FindSpawnable("Human").Prefab.transform.Find("Head/brain matter particles").gameObject, gameObject.transform);
            Utility.SetPositionWithOffSet(debris.transform, gameObject.transform);
            var debrisParticleSystem = debris.GetComponent<ParticleSystem>();
            var debrisMain = debrisParticleSystem.main;
            debrisMain.loop = true;
            var debrisShape = debrisParticleSystem.shape;
            debrisShape.arc = 360;
            debrisMain.startLifetime = 1;
            var debrisStartColor = debrisMain.startColor;
            debrisStartColor.mode = ParticleSystemGradientMode.Color;
            debrisStartColor.color = particleColor;
            debrisMain.startColor = debrisStartColor;
            var debrisEmission = debrisParticleSystem.emission;
            debrisEmission.rateOverTime = 555;
            var collision = debrisParticleSystem.collision;
            collision.enabled = false;
            particleSystem = debrisParticleSystem;
            Rigidbody.mass = 1000f;
            gameObject.GetOrAddComponent<PseudoBloodImpactHelper>().Color = debrisStartColor.color;
            startColor = spriteRenderer.color;
            endColor = new Color(startColor.r, startColor.g, startColor.b, 0);
            needDamage = MaxHealth / 10;
            PhysicalBehaviour.ContextMenuOptions.Buttons.Add(new ContextMenuButton("Controll Boss", "Toggle Boss Controll", "Toggle Boss Controll", () =>
            {
                Controlled = !Controlled;
                ModAPI.Notify("Boss Controll " + (Controlled ? "Enabled" : "Disabled"));
            }));
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.spatialBlend = 1;
            audioSource.minDistance = 10;
            audioSource.maxDistance = 100;
            Global.main.AddAudioSource(audioSource, false);
            initialized = true;
        }
        private void Update()
        {
            Rigidbody.MoveRotation(0);
            if (teleportationRecoil_t > 0)
            {
                teleportationRecoil_t -= Time.deltaTime;
            }
            if (!teleportation)
            {
                transform.localScale = currentScale;
                radius = Mathf.Lerp(endRadius, startRadius, Health / MaxHealth);
            }

            if (Controlled)
            {
                if (Controlled) Global.main.CameraControlBehaviour.CurrentlyFollowing = new List<PhysicalBehaviour> { PhysicalBehaviour };
                if (gameObject.GetComponent<Collider2D>().IsTouchingLayers())
                {
                    if (InputSystem.Down("TCB_Attack"))
                    {
                        if (Vector2.Distance(gameObject.transform.position, Global.main.MousePosition) < radius && !teleportation)
                        {
                            var force = Utility.BallisticVel(Global.main.MousePosition, Rigidbody.transform.position, 50, Rigidbody.gravityScale);
                            Debug.Log(force);
                            Rigidbody.AddForce(force * Rigidbody.mass, ForceMode2D.Impulse);
                        }
                        else if (teleportationRecoil_t <= 0)
                        {
                            Teleport(Global.main.MousePosition);
                        }
                        else
                        {
                            ModAPI.Notify("Teleport is not possible, wait for ability recovery!");
                        }
                    }
                }
            }
        }
        private void DropCrown()
        {
            var crownObj = Utility.CreatePhysicalObject("Crown", crown, transform.TransformPoint(crownPosition));
            crownObj.transform.localScale = transform.localScale;
            crownObj.AddComponent<Crown>();
        }
        public void Teleport(Vector3 position)
        {
            if (script.Settings[1])
            {
                audioSource.clip = UniversalMain.TeleportClip;
                audioSource.Play();
            }
            StartCoroutine(TeleportCoroutine(position));
        }
        private IEnumerator TeleportCoroutine(Vector3 position)
        {
            if (!teleportation)
            {
                teleportation = true;
                particleSystem.Play();
                DropCrown();
                for (float i = 0; i < 1; i += 0.01f)
                {
                    yield return new WaitForSeconds(0.01f);
                    transform.localScale = Vector3.Lerp(currentScale, minScale, i);
                    spriteRenderer.color = Color.Lerp(startColor, endColor, i);
                }
                transform.position = position;
                for (float i = 0; i < 1; i += 0.01f)
                {
                    yield return new WaitForSeconds(0.01f);
                    transform.localScale = Vector3.Lerp(minScale, currentScale, i);
                    spriteRenderer.color = Color.Lerp(endColor, startColor, i);
                }
                yield return new WaitForSeconds(1f);
                particleSystem.Stop();
                teleportationRecoil_t = teleportationRecoil;
                teleportation = false;
            }
        }
        private void SummonSlimes()
        {
            int random = UnityEngine.Random.Range(0, 5);
            switch (random)
            {
                case 0:
                    SummonSlime(slimes[1]);
                    break;
                default:
                    SummonSlime(slimes[0]);
                    break;
            }
        }
        private void SummonSlime(SpawnableAsset spawnableAsset)
        {
            GetPerformedMod(spawnableAsset, gameObject.transform.position).AddComponent<RandomForceAtStart>().PositionalVelocityStrength = 400f;
        }
        public override void Think()
        {
            if (!Controlled)
            {
                if (Target && gameObject.GetComponent<Collider2D>().IsTouchingLayers())
                {
                    Vector2 force = Utility.BallisticVel(Target.transform.position, Rigidbody.transform.position, Mathf.Lerp(50, 30, Health / MaxHealth), Rigidbody.gravityScale);
                    Rigidbody.AddForce(force * Rigidbody.mass, ForceMode2D.Impulse);
                }
                if (Target == null)
                {
                    if (initialized)
                    {
                        var persons = LimbBehaviourManager.Limbs.Select(limb => limb.Person).Where(person => person.IsAlive()).Distinct();
                        if (persons.Count() > 0 && teleportationRecoil_t <= 0)
                        {
                            var randomPerson = persons.ToList().PickRandom();
                            var teleportPosition = randomPerson.Limbs[0].transform.position;
                            teleportPosition.y += 10f;
                            Teleport(teleportPosition);
                            Target = randomPerson.Limbs[0].transform;

                        }
                    }
                    if (gameObject.GetComponent<Collider2D>().IsTouchingLayers())
                    {
                        Rigidbody.AddForce(new Vector2(new float[] { -13f, 13f }.PickRandom(), 10) * Rigidbody.mass, ForceMode2D.Impulse);
                    }
                }
            }
            if (PhysicalBehaviour.OnFire)
            {
                FireTime++;
                if (FireTime > 1)
                {
                    OnFragmentHit(Mathf.Clamp(Health / 3, 5, 999));
                    FireTime = 0;
                }
            }
        }
        protected override void ActOnDamage(bool Condition = true, float damage = 0)
        {
            if (Condition) AudioSource.PlayOneShot(UniversalMain.DamageHitClip, 1);
            if (Health <= 0)
            {
                GameObject explosion = Instantiate(ModAPI.FindSpawnable("Human").Prefab.GetComponent<PersonBehaviour>().BloodExplosionPrefab);
                explosion.transform.position = gameObject.transform.position;
                foreach (var fancy in explosion.GetComponentsInChildren<FancyBloodSplatController>())
                {
                    fancy.DecalColourMultiplier = particleColor;
                }
                foreach (var particleSystem in explosion.GetComponentsInChildren<ParticleSystem>())
                {
                    particleSystem.startColor = particleColor;
                }
                StopAllCoroutines();
                Destroy(gameObject);
            }
            else
            {
                this.damage += damage;
                if (this.damage > needDamage)
                {
                    this.damage -= needDamage;
                    SummonSlimes();
                }
            }
        }
        internal class Crown : TerrariaObject
        {
            private void Start()
            {
                RemoveCollision(true);
                StartCoroutine(Disappear());
            }
            private IEnumerator Disappear()
            {
                SpriteRenderer spriteRenderer = gameObject.GetSpriteRenderer();
                Color startColor = spriteRenderer.color;
                Color endColor = new Color(spriteRenderer.color.r, spriteRenderer.color.g, spriteRenderer.color.b, 0);
                for (float i = 0; i < 1; i += 0.01f)
                {
                    yield return new WaitForSeconds(0.01f);
                    spriteRenderer.color = Color.Lerp(startColor, endColor, i);
                }
                gameObject.Destroy();
            }
        }
    }
    internal class SpikedSlime : Slime
    {
        internal static Sprite[] sprites = new Sprite[] { Utility.LoadSprite("Sprites/Slimes/Spiked/1.png"), Utility.LoadSprite("Sprites/Slimes/Spiked/2.png") };
        internal static Sprite[] icons = new Sprite[] { Utility.LoadSprite("Sprites/Slimes/Spiked/Thumbs/1.png"), Utility.LoadSprite("Sprites/Slimes/Spiked/Thumbs/2.png") };
        internal static Sprite spike = Utility.LoadSprite("Sprites/Slimes/Spiked/spike.png");
        private void Awake()
        {
            AnimatedSprites = sprites;
        }
        public override void AfterInit()
        {
            foreach (Collider2D collider in gameObject.GetComponents<Collider2D>())
            {
                collider.Destroy();
            }
            BoxCollider2D boxCollider2D = gameObject.AddComponent<BoxCollider2D>();
            boxCollider2D.size = new Vector2(0.9f, 0.9f);
            RemoveCollision(true);
            gameObject.GetOrAddComponent<PseudoBloodImpactHelper>().Color = Color.blue;
            MaxHealth = 70;
            Health = MaxHealth;
        }
        public override void Think()
        {
            if (Target && gameObject.GetComponent<Collider2D>().IsTouchingLayers())
            {
                GameObject spikeObject = Utility.CreatePhysicalObject("Spike", spike, transform.position);
                Physics2D.IgnoreCollision(spikeObject.GetComponent<Collider2D>(), gameObject.GetComponent<Collider2D>());
                spikeObject.GetComponent<Rigidbody2D>().AddForce(Utility.BallisticVel(Target.transform.position, gameObject.transform.position, 45), ForceMode2D.Impulse);
                spikeObject.AddComponent<Spike>().target = Target;
            }
            if (Target == null)
            {
                if (gameObject.GetComponent<Collider2D>().IsTouchingLayers())
                {
                    Rigidbody.AddForce(new Vector2(new float[] { -13f, 13f }.PickRandom(), 10) * Rigidbody.mass, ForceMode2D.Impulse);
                }
            }
            if (PhysicalBehaviour.OnFire)
            {
                FireTime++;
                if (FireTime > 1)
                {
                    OnFragmentHit(Mathf.Clamp(Health / 3, 5, 999));
                    FireTime = 0;
                }
            }
        }
        protected override void ActOnDamage(bool Condition = true, float damage = 0)
        {
            if (Condition) AudioSource.PlayOneShot(UniversalMain.DamageHitClip, 1);
            if (Health <= 0)
            {
                GameObject explosion = Instantiate(ModAPI.FindSpawnable("Human").Prefab.GetComponent<PersonBehaviour>().BloodExplosionPrefab);
                explosion.transform.position = gameObject.transform.position;
                foreach (var fancy in explosion.GetComponentsInChildren<FancyBloodSplatController>())
                {
                    fancy.DecalColourMultiplier = Color.blue;
                }
                foreach (var particleSystem in explosion.GetComponentsInChildren<ParticleSystem>())
                {
                    particleSystem.startColor = Color.blue;
                }
                StopAllCoroutines();
                Destroy(gameObject);
            }
        }
        public class Spike : TerrariaObject
        {
            public Transform target;
            private Rigidbody2D rb;
            public Vector2 startVelocity;
            private bool dissapeared = false;
            private GameObject particle;
            private void Start()
            {
                rb = GetComponent<Rigidbody2D>();
                RemoveCollision(true);
                GameObject particles = Utility.CreateChildObject(ModAPI.FindSpawnable("Gorse").Prefab.transform.Find("body/attack system").GetComponent<GorseDroolingBehaviour>().Projectile, gameObject.transform);
                foreach (var collider in particles.GetComponents<Collider2D>())
                {
                    collider.Destroy();
                }
                particles.gameObject.GetComponent<Rigidbody2D>().Destroy();
                particles.GetComponent<ParticleSystem>().startColor = Color.blue;
                particles.gameObject.transform.Find("GameObject").gameObject.SetActive(false);
                particles.GetComponent<GorseProjectileBehaviour>().Destroy();
                particle = particles;
                gameObject.transform.rotation = gameObject.transform.RotateTo(target.transform.position);
                Utility.SetPositionWithOffSet(particles.transform, gameObject.transform, -0.0229f, 0.0208f);
            }
            private void Update()
            {
                particle.transform.localPosition = new Vector3(-0.0229f, 0.0208f, 0);
            }
            private void OnCollisionEnter2D(Collision2D collision)
            {
                if (!EnemyAI.IsEnemy(collision.gameObject))
                {
                    if (!dissapeared)
                    {
                        dissapeared = true;
                        StartCoroutine(Disappear());
                        if (collision.gameObject.TryGetComponent(out Rigidbody2D rigidbody))
                        {
                            rigidbody.AddForce(rb.velocity, ForceMode2D.Impulse);
                        }
                    }
                }
                else
                {
                    Physics2D.IgnoreCollision(gameObject.GetComponent<Collider2D>(), collision.gameObject.GetComponent<Collider2D>());
                }
            }
            private IEnumerator Disappear()
            {
                SpriteRenderer spriteRenderer = gameObject.GetSpriteRenderer();
                Color startColor = spriteRenderer.color;
                Color endColor = new Color(spriteRenderer.color.r, spriteRenderer.color.g, spriteRenderer.color.b, 0);
                for (float i = 0; i < 1; i += 0.05f)
                {
                    yield return new WaitForSeconds(0.01f);
                    spriteRenderer.color = Color.Lerp(startColor, endColor, i);
                }
                gameObject.Destroy();
            }
        }
    }
    internal class UsualSlime : Slime
    {
        private void Awake()
        {
            AnimatedSprites = UniversalMain.UsualSlime;
        }
        public override void AfterInit()
        {
            float procent = UnityEngine.Random.Range(0, 1000);
            if (procent > 20)
            {
                spriteRenderer.color = new Color((float)UnityEngine.Random.Range(1, 255) / 255, (float)UnityEngine.Random.Range(1, 255) / 255, (float)UnityEngine.Random.Range(1, 255) / 255, 0.9f);
                gameObject.GetOrAddComponent<PseudoBloodImpactHelper>().Color = spriteRenderer.color;
            }
            MaxHealth = 50;
            Health = MaxHealth;
        }
        public override void Think()
        {
            if (Target && gameObject.GetComponent<Collider2D>().IsTouchingLayers())
            {
                Vector2 force = Utility.BallisticVel(Target.transform.position, Rigidbody.transform.position, 45, Rigidbody.gravityScale);
                var correctedForce = force.Limit(new Vector2(-5, 10), new Vector2(13.5f, 13.5f));
                Rigidbody.AddForce(force * Rigidbody.mass, ForceMode2D.Impulse);
            }
            if (Target == null)
            {
                if (gameObject.GetComponent<Collider2D>().IsTouchingLayers())
                {
                    Rigidbody.AddForce(new Vector2(new float[] { -13f, 13f }.PickRandom(), 10) * Rigidbody.mass, ForceMode2D.Impulse);
                }
            }
            if (PhysicalBehaviour.OnFire)
            {
                FireTime++;
                if (FireTime > 1)
                {
                    OnFragmentHit(Mathf.Clamp(Health / 3, 5, 999));
                    FireTime = 0;
                }
            }
        }
    }
    internal class Slime : EnemyAI
    {
        internal Sprite[] AnimatedSprites;
        internal SpriteRenderer spriteRenderer;
        public float radius = 20f;
        public float thinkingTime = 2f;
        private void Start()
        {
            DamagePointLimits = new Vector4(0.4f, 1, -0.3f, 0.3f);
            if (MaxHealth == 10000)
            {
                MaxHealth = 300;
                Health = MaxHealth;
            }
            gameObject.AdvancedSpriteChange(AnimatedSprites[0], true);
            gameObject.GetOrAddComponent<AnimatedSprite>().sprites = AnimatedSprites;
            PhysicalBehaviour = GetComponent<PhysicalBehaviour>();
            PhysicalBehaviour.rigidbody.sharedMaterial = UniversalMain.PhysicsMaterials[0];
            PhysicalBehaviour.Resizable = false;
            PhysicalBehaviour.SimulateTemperature = false;
            PhysicalBehaviour.ForceNoCharge = true;
            PhysicalBehaviour.ForceNoChargeParticles = true;
            PhysicalBehaviour.DisplayBloodDecals = false;
            Rigidbody = PhysicalBehaviour.rigidbody;
            Rigidbody.gravityScale = 2;
            Rigidbody.mass = 25;
            AudioSource = gameObject.AddComponent<AudioSource>();
            AudioSource.spatialBlend = 1;
            AudioSource.minDistance = 10;
            AudioSource.maxDistance = 100;
            Global.main.AddAudioSource(AudioSource, false);
            ActOnDamage(false);
            CreateHealthBar(2);
            RemoveCollision(true);
            StartCoroutine(TargetModule());
            StartCoroutine(MainModule());
            spriteRenderer = gameObject.GetSpriteRenderer();
            AfterInit();
        }
        public virtual void AfterInit()
        {

        }
        private void Update()
        {
            Rigidbody.MoveRotation(0);
        }
        protected override IEnumerator MainModule()
        {
            Think();
            yield return new WaitForSeconds(thinkingTime);
            StartCoroutine(MainModule());
        }
        public virtual void Think()
        {

        }
        protected override IEnumerator TargetModule()
        {
            Transform target = null;
            if (Target != null)
            {
                if (Vector2.Distance(gameObject.transform.position, Target.transform.position) > radius * 1.5f)
                {
                    Target = null;
                }
                else if (!Target.GetComponent<LimbBehaviour>().Person.IsAlive())
                {
                    Target = null;
                }
            }
            if (Target == null)
            {
                var targets = Physics2D.OverlapCircleAll(gameObject.transform.position, radius).Where(collider => collider.gameObject.GetComponent<LimbBehaviour>() != null).Where(collider => collider.gameObject.GetComponent<LimbBehaviour>().Person.IsAlive()).Select(collider => collider.gameObject.GetComponent<LimbBehaviour>()).ToArray();
                if (targets.Length > 0)
                {
                    target = targets.PickRandom().Person.Limbs[0].transform;
                }
                Target = target;
            }
            yield return new WaitForSeconds(0.1f);
            StartCoroutine(TargetModule());
        }
        protected override void ActOnDamage(bool Condition = true, float damage = 0)
        {
            if (Condition) AudioSource.PlayOneShot(UniversalMain.DamageHitClip, 1);
            if (Health <= 0)
            {
                GameObject explosion = Instantiate(ModAPI.FindSpawnable("Human").Prefab.GetComponent<PersonBehaviour>().BloodExplosionPrefab);
                explosion.transform.position = gameObject.transform.position;
                foreach (var fancy in explosion.GetComponentsInChildren<FancyBloodSplatController>())
                {
                    fancy.DecalColourMultiplier = spriteRenderer.color;
                }
                foreach (var particleSystem in explosion.GetComponentsInChildren<ParticleSystem>())
                {
                    particleSystem.startColor = spriteRenderer.color;
                }
                StopAllCoroutines();
                Destroy(gameObject);
            }
        }
        private void OnCollisionEnter2D(Collision2D collision2D)
        {
        }
    }
    internal class Servant1AI : EnemyAI
    {
        private float Speed = Range(60, 70);
        private void Start()
        {
            DamagePointLimits = new Vector4(0.4f, 1, -0.3f, 0.3f);
            if (MaxHealth == 10000)
            {
                MaxHealth = 100;
                Health = MaxHealth;
            }
            gameObject.AdvancedSpriteChange(UniversalMain.EyeBossServant[0], true);
            gameObject.GetOrAddComponent<AnimatedSprite>().sprites = UniversalMain.EyeBossServant;
            PhysicalBehaviour = GetComponent<PhysicalBehaviour>();
            PhysicalBehaviour.Resizable = false;
            PhysicalBehaviour.SimulateTemperature = false;
            PhysicalBehaviour.ForceNoCharge = true;
            PhysicalBehaviour.ForceNoChargeParticles = true;
            Rigidbody = PhysicalBehaviour.rigidbody;
            Rigidbody.gravityScale = 0;
            Rigidbody.mass = 5;
            AudioSource = gameObject.AddComponent<AudioSource>();
            AudioSource.spatialBlend = 1;
            AudioSource.minDistance = 10;
            AudioSource.maxDistance = 100;
            Global.main.AddAudioSource(AudioSource, false);
            ActOnDamage(false);
            CreateHealthBar(2);
            RemoveCollision();
            StartCoroutine(TargetModule());
            StartCoroutine(MainModule());
        }
        protected override IEnumerator MainModule()
        {
            if (PhysicalBehaviour.BurnProgress != 0)
            {
                OnFragmentHit(PhysicalBehaviour.BurnProgress * 200);
                PhysicalBehaviour.BurnProgress = 0;
                ActOnDamage();
            }
            if (Rigidbody.bodyType == RigidbodyType2D.Dynamic)
            {
                Rigidbody.velocity *= 0.9f;
                Rigidbody.angularVelocity *= 0.9f;
                if (Target != null && Target.gameObject.activeSelf)
                {
                    Vector2 PowerVector = ((Target.position - transform.position).normalized + (Target.position - transform.position) * 0.02f) * Rigidbody.mass * Speed;
                    Rigidbody.AddForce(new Vector2(Mathf.Clamp(PowerVector.x, -300000, 300000), Mathf.Clamp(PowerVector.y, -300000, 300000)));
                    Rigidbody.MoveRotation(transform.RotateTo(Target.position));
                }
                else if (script.Settings[0])
                {
                    Rigidbody.AddForce(new Vector2(0, 7.5f * (4.25f + Mathf.Abs(Rigidbody.velocity.y * 7.5f))));
                }
            }
            if (PhysicalBehaviour.OnFire)
            {
                FireTime++;
                if (FireTime > 15)
                {
                    OnFragmentHit(Range(1, 2));
                    FireTime = 0;
                }
            }
            yield return new WaitForSeconds(0.01f);
            StartCoroutine(MainModule());
        }
        protected override IEnumerator TargetModule()
        {
            float ClosestDest = Mathf.Infinity;
            Transform target = null;
            foreach (LimbBehaviour targets in LimbBehaviourManager.Limbs)
            {
                if (targets.isActiveAndEnabled && targets.gameObject.activeSelf && targets.IsConsideredAlive && targets.Person && targets.Person.IsAlive())
                {
                    float distanceToEnemy = (targets.transform.position - transform.position).sqrMagnitude;
                    if (distanceToEnemy < ClosestDest)
                    {
                        ClosestDest = distanceToEnemy;
                        target = targets.transform;
                    }
                }
            }
            Target = target;
            yield return new WaitForSeconds(0.1f);
            StartCoroutine(TargetModule());
        }
        protected override void ActOnDamage(bool Condition = true, float damage = 0)
        {
            if (Condition) AudioSource.PlayOneShot(UniversalMain.DamageHitClip, 1);
            if (Health <= 0)
            {
                StopAllCoroutines();
                if (script.Settings[4])
                {
                    ModAPI.CreateParticleEffect("BloodExplosion", transform.position).transform.localScale *= 2;
                    CreateDebris(new Sprite[] { UniversalMain.DeathDecals[3], UniversalMain.DeathDecals[4] }, 5, 1, 0.2f);
                }
                Destroy(gameObject);
            }
        }
    }
    internal class Boss1AI : EnemyAI
    {
        internal bool SecondPhase = false;
        private bool ICutscene = false;
        private bool Controlled;
        private bool Condition
        {
            get
            {
                return Target != null && !ICutscene && Target.gameObject.activeSelf && Rigidbody.bodyType == RigidbodyType2D.Dynamic;
            }
        }
        private void Start()
        {
            if (MaxHealth == 10000)
            {
                MaxHealth = 6300;
                Health = MaxHealth;
            }
            if (SecondPhase)
            {
                gameObject.AdvancedSpriteChange(UniversalMain.EyeBossSS[0], true);
                gameObject.GetOrAddComponent<AnimatedSprite>().sprites = UniversalMain.EyeBossSS;
            }
            else
            {
                gameObject.AdvancedSpriteChange(UniversalMain.EyeBossFS[0], true);
                gameObject.GetOrAddComponent<AnimatedSprite>().sprites = UniversalMain.EyeBossFS;
            }
            DamagePointLimits = new Vector4(-1, 2.4f, -1.2f, 1.2f);
            PhysicalBehaviour = GetComponent<PhysicalBehaviour>();
            PhysicalBehaviour.Disintegratable = false;
            PhysicalBehaviour.Resizable = false;
            PhysicalBehaviour.SimulateTemperature = false;
            PhysicalBehaviour.ForceNoCharge = true;
            PhysicalBehaviour.ForceNoChargeParticles = true;
            PhysicalBehaviour.ContextMenuOptions.Buttons.Add(new ContextMenuButton(() => { return Health > MaxHealth * 0.65f; }, "Toggle Second Phase", "Toggle Second Phase", "Toggle Second Phase", () =>
            {
                Health = MaxHealth * 0.64f;
                ActOnDamage(false);
            }));
            PhysicalBehaviour.ContextMenuOptions.Buttons.Add(new ContextMenuButton(() => { return Health > MaxHealth * 0.25f; }, "Toggle Last Phase", "Toggle Last Phase", "Toggle Last Phase", () =>
            {
                Health = MaxHealth * 0.24f;
                ActOnDamage(false);
            }));
            PhysicalBehaviour.ContextMenuOptions.Buttons.Add(new ContextMenuButton("Controll Boss", "Toggle Boss Controll", "Toggle Boss Controll", () =>
            {
                Controlled = !Controlled;
                ModAPI.Notify("Boss Controll " + (Controlled ? "Enabled" : "Disabled"));
            }));
            Rigidbody = PhysicalBehaviour.rigidbody;
            Rigidbody.gravityScale = 0;
            Rigidbody.mass = 1000;
            AudioSource = gameObject.AddComponent<AudioSource>();
            AudioSource.spatialBlend = 1;
            AudioSource.minDistance = 10;
            AudioSource.maxDistance = 100;
            AudioSource.clip = UniversalMain.Boss1MusicClip;
            AudioSource.loop = true;
            Global.main.AddAudioSource(AudioSource, false);
            Boss1AI NonMe = null;
            foreach (Boss1AI AIs in FindObjectsOfType<Boss1AI>()) { if (AIs != this) NonMe = AIs; }
            if (script.Settings[1] && !NonMe)
            {
                AudioSource.Play();
            }
            ActOnDamage(false);
            CreateHealthBar(7);
            RemoveCollision();
            StartCoroutine(TargetModule());
            StartCoroutine(MainModule());
            StartCoroutine(AttackModule());
        }

        private IEnumerator AttackModule()
        {
            if (Controlled)
            {
                if (InputSystem.Held("TCB_Attack"))
                {
                    if (!SecondPhase)
                    {
                        DashModule(2000, UniversalMain.RoarFClip);
                        yield return new WaitForSeconds(0.8f);
                    }
                    else
                    {
                        if (Health > MaxHealth * 0.25f)
                        {
                            DashModule(4000, UniversalMain.RoarFClip);
                            yield return new WaitForSeconds(0.65f);
                        }
                        else
                        {
                            DashModule(8000, UniversalMain.RoarSClip);
                            yield return new WaitForSeconds(0.5f);
                        }
                    }
                }
            }
            else if (Condition)
            {
                if (!SecondPhase)
                {
                    for (int i = 0; i < 2; i++)
                    {
                        DashModule(2000, UniversalMain.RoarFClip);
                        yield return new WaitForSeconds(0.8f);
                    }
                    DashModule(2500, UniversalMain.RoarFClip);
                    yield return new WaitForSeconds(1f);
                    if (Condition && script.Settings[3])
                    {
                        for (int i = 0; i < 2; i++)
                        {
                            GetPerformedMod(ModAPI.FindSpawnable("[Terraria AI] Servant of Cthulhu"), transform.position).AddComponent<RandomForceAtStart>().PositionalVelocityStrength = 400;
                            yield return new WaitForSeconds(0.4f);
                        }
                    }
                    yield return new WaitForSeconds(0.6f);
                }
                else
                {
                    if (Health > MaxHealth * 0.25f)
                    {
                        for (int i = 0; i < 4; i++)
                        {
                            DashModule(4000, UniversalMain.RoarFClip);
                            yield return new WaitForSeconds(0.65f);
                        }
                        yield return new WaitForSeconds(2f);
                        for (int i = 0; i < 4; i++)
                        {
                            DashModule(6000, UniversalMain.RoarSClip);
                            yield return new WaitForSeconds(0.5f);
                        }
                        DashModule(7000, UniversalMain.RoarSClip);
                        yield return new WaitForSeconds(1.5f);
                    }
                    else
                    {
                        for (int i = 0; i < 5; i++)
                        {
                            DashModule(8000, UniversalMain.RoarSClip);
                            yield return new WaitForSeconds(0.5f);
                        }
                        DashModule(10000, UniversalMain.RoarSClip);
                        yield return new WaitForSeconds(0.9f);
                    }
                }
            }
            yield return new WaitForSeconds(0.1f);
            StartCoroutine(AttackModule());
        }
        private void DashModule(float force, AudioClip Clip = null)
        {
            if (Controlled)
            {
                Rigidbody.AddForce(((Global.main.MousePosition - transform.position).normalized + (Global.main.MousePosition - transform.position) * 0.01f) * Rigidbody.mass * force);
                if (Clip != null) AudioSource.PlayOneShot(Clip);
            }
            else if (Condition)
            {
                Rigidbody.AddForce(((Target.position - transform.position).normalized + (Target.position - transform.position) * 0.01f) * Rigidbody.mass * force);
                if (Clip != null) AudioSource.PlayOneShot(Clip);
            }
        }
        protected override IEnumerator MainModule()
        {
            if (PhysicalBehaviour.BurnProgress != 0)
            {
                OnFragmentHit(PhysicalBehaviour.BurnProgress * 200);
                PhysicalBehaviour.BurnProgress = 0;
                ActOnDamage();
            }
            if (Rigidbody.bodyType == RigidbodyType2D.Dynamic)
            {
                if (!ICutscene)
                {
                    Rigidbody.angularVelocity *= 0.9f;
                    if (Controlled)
                    {
                        if (Controlled) Global.main.CameraControlBehaviour.CurrentlyFollowing = new List<PhysicalBehaviour> { PhysicalBehaviour };
                        Rigidbody.MoveRotation(transform.RotateTo(Global.main.MousePosition));
                        if (InputSystem.Held("TCB_Up"))
                            Rigidbody.AddForce(new Vector2(0, 65000 * (SecondPhase ? 1.6f : 1)));
                        else if (InputSystem.Held("TCB_Down"))
                            Rigidbody.AddForce(new Vector2(0, -65000 * (SecondPhase ? 1.6f : 1)));
                        if (InputSystem.Held("TCB_Left"))
                            Rigidbody.AddForce(new Vector2(-65000 * (SecondPhase ? 1.6f : 1), 0));
                        else if (InputSystem.Held("TCB_Right"))
                            Rigidbody.AddForce(new Vector2(65000 * (SecondPhase ? 1.6f : 1), 0));
                    }
                    else if (!Controlled && Target != null && Target.gameObject.activeSelf)
                    {
                        Vector2 PowerVector = ((Target.position - transform.position).normalized + (Target.position - transform.position) * 0.02f) * Rigidbody.mass * 50;
                        Rigidbody.AddForce(new Vector2(Mathf.Clamp(PowerVector.x, -300000, 300000), Mathf.Clamp(PowerVector.y, -300000, 300000)));
                        Rigidbody.MoveRotation(transform.RotateTo(Target.position));
                    }
                    else if (script.Settings[0])
                    {
                        Rigidbody.AddForce(new Vector2(0, 75 * (425 + Mathf.Abs(Rigidbody.velocity.y * 75))));
                    }
                }
                Rigidbody.velocity *= 0.9f;
            }
            if (PhysicalBehaviour.OnFire)
            {
                FireTime++;
                if (FireTime > 15)
                {
                    OnFragmentHit(Range(1, 2));
                    FireTime = 0;
                }
            }
            yield return new WaitForSeconds(0.01f);
            StartCoroutine(MainModule());
        }
        protected override IEnumerator TargetModule()
        {
            float ClosestDest = Mathf.Infinity;
            Transform target = null;
            foreach (LimbBehaviour targets in LimbBehaviourManager.Limbs)
            {
                if (targets.isActiveAndEnabled && targets.gameObject.activeSelf && targets.IsConsideredAlive && targets.Person && targets.Person.IsAlive())
                {
                    float distanceToEnemy = (targets.transform.position - transform.position).sqrMagnitude;
                    if (distanceToEnemy < ClosestDest)
                    {
                        ClosestDest = distanceToEnemy;
                        target = targets.transform;
                    }
                }
            }
            Target = target;
            yield return new WaitForSeconds(0.1f);
            StartCoroutine(TargetModule());
        }
        private IEnumerator Cutscene()
        {
            ICutscene = true;
            for (int i = 0; i < 20; i++)
            {
                yield return new WaitForSeconds(0.1f);
                Rigidbody.AddTorque(Rigidbody.mass * 250);
            }
            if (script.Settings[4])
            {
                ModAPI.CreateParticleEffect("BloodExplosion", transform.position).transform.localScale *= 6.5f;
                CreateDebris(new Sprite[] { UniversalMain.DeathDecals[1], UniversalMain.DeathDecals[1] });
            }
            gameObject.GetOrAddComponent<AnimatedSprite>().sprites = UniversalMain.EyeBossSS;
            RemoveCollision();
            if (script.Settings[3])
                for (int i = 0; i < 4; i++)
                {
                    GetPerformedMod(ModAPI.FindSpawnable("[Terraria AI] Servant of Cthulhu"), transform.position).AddComponent<RandomForceAtStart>().PositionalVelocityStrength = 400;
                }
            SecondPhase = true;
            ICutscene = false;
        }
        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (Rigidbody.velocity.magnitude > 20)
            {
                collision.transform.SendMessage("Break", Vector2.zero, SendMessageOptions.DontRequireReceiver);
                collision.transform.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
                collision.transform.SendMessage("Crush", SendMessageOptions.DontRequireReceiver);
            }
        }
        protected override void ActOnDamage(bool Condition = true, float damage = 0)
        {
            if (Condition) AudioSource.PlayOneShot(UniversalMain.DamageHitClip, 1);
            if (!SecondPhase && !ICutscene && Health < MaxHealth * 0.65f) StartCoroutine(Cutscene());
            if (Health <= 0)
            {
                StopAllCoroutines();
                ModAPI.Notify("<color=#B200FF>Eye of Cthulhu has been defeated!");
                AudioSource.PlayOneShot(UniversalMain.DeathClip, 2);
                if (script.Settings[4])
                {
                    ModAPI.CreateParticleEffect("BloodExplosion", transform.position).transform.localScale *= 9;
                    ModAPI.CreateParticleEffect("BloodExplosion", transform.position).transform.localScale *= 10;
                    ModAPI.CreateParticleEffect("BloodExplosion", transform.position).transform.localScale *= 11;
                    if (SecondPhase) CreateDebris(new Sprite[] { UniversalMain.DeathDecals[0], UniversalMain.DeathDecals[0], UniversalMain.DeathDecals[2], UniversalMain.DeathDecals[2] });
                    else CreateDebris(new Sprite[] { UniversalMain.DeathDecals[0], UniversalMain.DeathDecals[0], UniversalMain.DeathDecals[1], UniversalMain.DeathDecals[1] });
                }
                Destroy(gameObject);
            }
        }
    }
    internal class BackScript : MonoBehaviour
    {
        private readonly List<Image> rgbImages = new List<Image>();
        private void Start()
        {
            List<ItemButtonBehaviour> ItemButtonBehaviour = (List<ItemButtonBehaviour>)typeof(CatalogBehaviour).GetField("items", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(GameObject.FindObjectOfType<CatalogBehaviour>());
            Utility.GetItemButtonBehaviour(ModAPI.FindSpawnable("[Terraria AI] Eye of Cthulhu")).gameObject.AddComponent<AnimatedImage>().Sprites = UniversalMain.IconBoss1;
            Utility.GetItemButtonBehaviour(ModAPI.FindSpawnable("[Terraria AI] Servant of Cthulhu")).gameObject.AddComponent<AnimatedImage>().Sprites = UniversalMain.IconServant1;
            Utility.GetItemButtonBehaviour(ModAPI.FindSpawnable("[Terraria AI] Spiked Slime")).gameObject.AddComponent<AnimatedImage>().Sprites = SpikedSlime.icons;
            Utility.GetItemButtonBehaviour(ModAPI.FindSpawnable("[Terraria AI] King of Slimes")).gameObject.AddComponent<AnimatedImage>().Sprites = KingSlime.icons;
            Action showDialog = () =>
            {
                DialogBoxManager.Dialog(Utility.GetTranslatedString("We took the time to develop this mod for you.\nThe only thing we ask in return is that you watch the trailer\nwe prepared so that you can contribute to new updates of this mod", "Мы потратили время на разработку этого мода для вас.\nЕдинственное что мы просим от вас взамен это посмотреть трейлер который мы вам подготовили,\nтак вы сможете поспособствовать новым обновлениям этого мода"), new DialogButton[]
                {
                    new DialogButton(Utility.GetTranslatedString("Watch", "Посмотреть"), true, () => Utility.OpenLink("https://youtu.be/i3wSUplIT1s")),
                    new DialogButton(Utility.GetTranslatedString("Close", "Закрыть"), true, () => {})
                });
            };
            Utility.GetItemButtonBehaviour(ModAPI.FindSpawnable("[Terraria AI] Eye of Cthulhu")).gameObject.GetComponent<Button>().onClick.AddListener(() => Utility.DoOnce("openYTTer1", () =>
            {
                showDialog.Invoke();
            }));
            Utility.GetItemButtonBehaviour(ModAPI.FindSpawnable("[Terraria AI] Servant of Cthulhu")).gameObject.GetComponent<Button>().onClick.AddListener(() => Utility.DoOnce("openYTTer1", () =>
            {
                showDialog.Invoke();
            }));
            var usualSlime = Utility.GetItemButtonBehaviour(ModAPI.FindSpawnable("[Terraria AI] Slime")).gameObject.GetComponent<Image>();
            usualSlime.gameObject.AddComponent<AnimatedImage>().Sprites = UniversalMain.UsualSlimeIcon;
            rgbImages.Add(usualSlime);
            KingSlime.slimes = new SpawnableAsset[] { ModAPI.FindSpawnable("[Terraria AI] Slime"), ModAPI.FindSpawnable("[Terraria AI] Spiked Slime") };
            StartCoroutine(CustomUpdate());
        }
        private IEnumerator CustomUpdate()
        {
            foreach (var image in rgbImages)
            {
                image.color = new Color((float)Range(10, 255) / 255f, (float)Range(10, 255) / 255f, (float)Range(10, 255) / 255f);
            }
            yield return new WaitForSeconds(0.5f);
            StartCoroutine(CustomUpdate());
        }
        private void Update()
        {
            if (!Global.main.UILock && InputSystem.Down("Open_TSettings"))
            {
                DialogBoxManager.Dialog("Funny Terraria Mod Settings (Enable / Disable Some Global Stuff)", new DialogButton[]
                {
                    new DialogButton("Switch Despawn", false, () => { script.Settings[0] = !script.Settings[0]; ModAPI.Notify($"Despawn Currently {(script.Settings[0] ? "Enabled" : "Disabled")}"); }),
                    new DialogButton("Switch Music", false, () => { script.Settings[1] = !script.Settings[1]; ModAPI.Notify($"Music Currently {(script.Settings[1] ? "Enabled" : "Disabled")}"); }),
                    new DialogButton("Switch Damage Numbers", false, () => { script.Settings[2] = !script.Settings[2]; ModAPI.Notify($"Damage Numbers Currently {(script.Settings[2] ? "Enabled" : "Disabled")}"); }),
                    new DialogButton("Switch Summon Minions", false, () => { script.Settings[3] = !script.Settings[3]; ModAPI.Notify($"Summon Minions Currently {(script.Settings[3] ? "Enabled" : "Disabled")}"); }),
                    new DialogButton("Switch Gibs/Gore/Blood", false, () => { script.Settings[4] = !script.Settings[4]; ModAPI.Notify($"Gibs/Gore/Blood Currently {(script.Settings[4] ? "Enabled" : "Disabled")}"); }),
                    new DialogButton("Close", true)
                });
            }
        }
    }
    [SkipSerialisation]
    [RequireComponent(typeof(SpriteRenderer))]
    internal class AnimatedSprite : MonoBehaviour
    {
        internal Sprite[] sprites;
        private int Local = 0;
        private float T = 0;
        private void FixedUpdate()
        {
            T += Time.fixedDeltaTime;
            if (T > 0.125f)
            {
                Local += Local >= sprites.Count() - 1 ? -Local : 1;
                gameObject.AdvancedSpriteChange(sprites[Local], true, false);
                T = 0;
            }
        }
    }
    [SkipSerialisation]
    [RequireComponent(typeof(UnityEngine.UI.Image))]
    internal class AnimatedImage : MonoBehaviour
    {
        internal Sprite[] Sprites;
        internal UnityEngine.UI.Image Image;
        private int Local = 0;
        private float T = 0;
        private void Start() { Image = gameObject.GetComponent<UnityEngine.UI.Image>(); }
        private void FixedUpdate()
        {
            T += Time.fixedDeltaTime;
            if (T > 0.125f)
            {
                Local += Local >= Sprites.Count() - 1 ? -Local : 1;
                Image.sprite = Sprites[Local];
                T = 0;
            }
        }
    }
    [SkipSerialisation]
    [RequireComponent(typeof(TMPro.TextMeshPro))]
    internal class TerratiaDamageRecreator : MonoBehaviour
    {
        private TMPro.TextMeshPro TextMeshP;
        private float T = Range(-0.02f, 0.02f);
        internal Color Color;
        internal string Naming;
        private void Start()
        {
            TextMeshP = gameObject.GetComponent<TMPro.TextMeshPro>();
            TextMeshP.text = Naming;
        }
        private void FixedUpdate()
        {
            T += Time.fixedDeltaTime;
            if (0.76f > T)
            {
                TextMeshP.color = Color.Lerp(Color * 0.7f, Color, T * 1.25f);
                transform.localScale *= 1.0025f;
            }
            else
            {
                TextMeshP.color *= 0.9f;
                transform.localScale *= 0.998f;
            }
        }
    }
    [SkipSerialisation]
    internal class SlowGoOFF : MonoBehaviour
    {
        private float T = Range(-0.1f, 0.1f);
        private void FixedUpdate()
        {
            T += Time.fixedDeltaTime;
            if (T > 8)
            {
                transform.localScale *= 0.992f;
            }
            if (T > 15)
            {
                Destroy(gameObject);
            }
        }
    }
    [SkipSerialisation]
    [RequireComponent(typeof(Rigidbody2D))]
    internal class GibEffet : MonoBehaviour
    {
        internal float Size;
        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (Utils.GetAverageImpulse(collision.contacts, collision.contacts.Length) > 2.4f)
            {
                ModAPI.CreateParticleEffect("BloodExplosion", transform.position).transform.localScale = transform.localScale * Size;
            }
        }
    }
    [SkipSerialisation]
    internal class AIStatusBehaviour : MonoBehaviour
    {
        private void Awake()
        {
            transform.localPosition = Vector3.zero;
            transform.rotation = Quaternion.identity;
            transform.SetParent(null);
        }
        private void Start()
        {
            ParentConstraint = gameObject.GetComponent<UnityEngine.Animations.ParentConstraint>();
            ParentConstraint.AddSource(new UnityEngine.Animations.ConstraintSource
            {
                sourceTransform = AI.transform,
                weight = 1f
            });
            ParentConstraint.rotationAxis = UnityEngine.Animations.Axis.None;
            ParentConstraint.locked = true;
            ParentConstraint.constraintActive = true;
        }
        private void Update()
        {
            float num = Mathf.Clamp01(AI.Health / AI.MaxHealth) * 9f / 35f;
            Bar.localScale = new Vector3(num, 0.028571429f);
            Bar.localPosition = new Vector3((num - 9f / 35f) / 2f, 0f);
        }
        internal EnemyAI AI;
        internal Transform Bar;
        [Space]
        private UnityEngine.Animations.ParentConstraint ParentConstraint;
    }
    [SkipSerialisation]
    internal class ExistIf : MonoBehaviour
    {
        internal UnityEngine.Object Obj;
        private void Update()
        {
            if (!Obj)
            {
                Destroy(this.gameObject);
            }
        }
    }
}
internal static class ZaeBaloUtility
{
    internal static Vector2 GetDirection(this Transform Transform, Vector2 BarrelDirection)
    {
        return Transform.TransformDirection(BarrelDirection.x * Transform.localScale.x, BarrelDirection.y, Transform.localPosition.z);
    }
    internal static Quaternion RotateTo(this Transform Transform, Vector3 Target)
    {
        Vector3 direct = Target - Transform.position;
        return Quaternion.Euler(0, 0, Mathf.Atan2(direct.y, direct.x) * Mathf.Rad2Deg);
    }
    internal static void GlobalRegister(Modification[] Modifications)
    {
        foreach (Modification modification in Modifications)
        {
            ModAPI.Register(modification);
        }
    }
    internal static void GlobalSpriteSwitch(SpriteRenderer[] Objetcs, bool Condition)
    {
        foreach (SpriteRenderer Sprite in Objetcs)
        {
            Sprite.enabled = Condition;
        }
    }
    internal static void BetterDestroy<T>(this GameObject Instance) where T : Component
    {
        foreach (Component component in Instance.GetComponents<T>())
        {
            UnityEngine.Object.Destroy(component);
        }
    }
    internal static void AddMultipleComponents(this GameObject Instance, Type[] Types)
    {
        foreach (Type component in Types)
        {
            if (!Instance.GetComponent(component))
            {
                Instance.AddComponent(component);
            }
        }
    }
    internal static GameObject GetPerformedMod(SpawnableAsset Asset, Vector3 Position)
    {
        GameObject Prefab = UnityEngine.Object.Instantiate(Asset.Prefab, Position, Quaternion.identity);
        Prefab.AddComponent<AudioSourceTimeScaleBehaviour>();
        Prefab.name = Asset.name;
        Prefab.GetOrAddComponent<SerialiseInstructions>().OriginalSpawnableAsset = Asset;
        CatalogBehaviour.PerformMod(Asset, Prefab);
        return Prefab;
    }
    internal static IEnumerator StartStun(this LimbBehaviour Limb, Color Color, float Stuntime)
    {
        Color ogcolor = Limb.Color;
        bool should = !Limb.Frozen;
        if (should) Limb.Frozen = true;
        Limb.Color = Color;
        yield return new WaitForSeconds(Stuntime);
        Limb.Color = ogcolor;
        if (should) Limb.Frozen = false;
    }
    internal static void NoChildCollide(this GameObject Instance)
    {
        Collider2D[] componentsInChildren = Instance.GetComponentsInChildren<Collider2D>();
        foreach (Collider2D collider2D in componentsInChildren)
        {
            foreach (Collider2D collider2D2 in componentsInChildren)
            {
                if (collider2D && collider2D2 && collider2D != collider2D2)
                {
                    Physics2D.IgnoreCollision(collider2D, collider2D2);
                }
            }
        }
    }
    internal static void AdvancedSpriteChange(this GameObject Instance, Sprite Sprite, bool Refresh = false, bool Fixcoll = true)
    {
        SpriteRenderer spriterender = Instance.GetComponent<SpriteRenderer>();
        spriterender.sprite = Sprite;
        if (Instance.transform.parent && Instance.transform.parent.TryGetComponent(out SpriteRenderer Pspriterender))
        {
            spriterender.sortingLayerName = Pspriterender.sortingLayerName;
            spriterender.sortingOrder = Pspriterender.sortingOrder + 1;
        }
        if (Refresh) Instance.GetComponent<PhysicalBehaviour>().RefreshOutline();
        if (Fixcoll) Instance.FixColliders();
    }
    internal static Modification CreateModification(SpawnableAsset OriginalItem, string NameOverride, string DescriptionOverride, string NameToOrderByOverride, Sprite ThumbnailOverride, Category CategoryOverride, Action<GameObject> AfterSpawn)
    {
        return new Modification()
        {
            OriginalItem = OriginalItem,
            NameOverride = NameOverride,
            DescriptionOverride = DescriptionOverride,
            CategoryOverride = CategoryOverride,
            NameToOrderByOverride = NameToOrderByOverride,
            ThumbnailOverride = ThumbnailOverride,
            AfterSpawn = AfterSpawn
        };
    }
    internal static SpriteRenderer CreateSpriteObject(this Transform Parent, Vector3 LocalPosition, Vector3 LocalScale, Sprite Sprite, Color Color, Material SharedMaterial = null)
    {
        GameObject spriteObject = new GameObject($"SpriteObject-{Parent.name}-{Range(-99999, 99999)}");
        spriteObject.transform.SetParent(Parent);
        spriteObject.transform.localPosition = LocalPosition;
        spriteObject.transform.rotation = spriteObject.transform.parent.rotation;
        spriteObject.transform.localScale = LocalScale;
        GameObject parentObject = Parent.gameObject;
        SpriteRenderer spriteObjectRenderer = spriteObject.GetOrAddComponent<SpriteRenderer>();
        AdvancedSpriteChange(spriteObject, Sprite);
        if (SharedMaterial)
        {
            spriteObjectRenderer.sharedMaterial = SharedMaterial;
            spriteObjectRenderer.color = Color;
        }
        return spriteObjectRenderer;
    }
    internal static void HealLimb(this LimbBehaviour Limb)
    {
        Limb.PhysicalBehaviour.BurnProgress -= Limb.PhysicalBehaviour.BurnProgress * 0.01f;
        Limb.SkinMaterialHandler.AcidProgress -= Limb.SkinMaterialHandler.AcidProgress * 0.01f;
        if (!Limb.IsZombie) Limb.SkinMaterialHandler.RottenProgress -= Limb.SkinMaterialHandler.RottenProgress * 0.01f;
        for (int i = 0; i < Limb.SkinMaterialHandler.damagePoints.Length; i++)
        {
            Vector4[] damagePoints = Limb.SkinMaterialHandler.damagePoints;
            int num = i;
            damagePoints[num].z = damagePoints[num].z * 0.998f;
        }
        Limb.SkinMaterialHandler.Sync();
        Limb.HealBone();
        Limb.CirculationBehaviour.HealBleeding();
        Limb.LungsPunctured = false;
        Limb.CirculationBehaviour.IsPump = Limb.CirculationBehaviour.WasInitiallyPumping;
        Limb.Health = Mathf.Clamp(Limb.Health += Limb.InitialHealth * 0.998f * 0.006f, Limb.InitialHealth * -0.1f, Limb.InitialHealth * 2);
        Limb.CirculationBehaviour.AddLiquid(Limb.GetOriginalBloodType(), (Limb.CirculationBehaviour.Limits.y - Limb.CirculationBehaviour.GetAmountOfBlood()) * 0.01f);
        Limb.CirculationBehaviour.BloodFlow = 1;
        Limb.InternalTemperature = Limb.BodyTemperature;
    }
}

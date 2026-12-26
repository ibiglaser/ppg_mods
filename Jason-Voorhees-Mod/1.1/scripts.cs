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

namespace JasonVoorheesMod
{
    public class Mod
    {
        public static void OnLoad()
        {
            Utility.ModMetaCache();
        }
        public static void Main()
        {
            ModAPI.Register(new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Human"),
                NameOverride = "Jason Voorhees",
                DescriptionOverride = "",
                CategoryOverride = ModAPI.FindSpawnable("Human").Category,
                ThumbnailOverride = ModAPI.LoadSprite("jasont.png"),
                AfterSpawn = (Instance) =>
                {
                    var person = Instance.GetComponent<PersonBehaviour>();
                    person.SetBodyTextures(ModAPI.LoadTexture("jason.png"));
                    var rm = Instance.GetOrAddComponent<RegrowthModule>();
                    rm.controller = Instance.GetOrAddComponent<JasonRegrowthControler>();
                }
            });
            ModAPI.Register(new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Knife"),
                NameOverride = "Jason's Machete",
                DescriptionOverride = "",
                CategoryOverride = ModAPI.FindCategory("Melee"),
                ThumbnailOverride = ModAPI.LoadSprite("jason_machetet.png"),
                AfterSpawn = (Instance) =>
                {
                    var spriteRenderer = Instance.GetComponent<SpriteRenderer>();
                    Instance.SetSprite(ModAPI.LoadSprite("jason_machete.png"), false, spriteRenderer.sortingLayerName, spriteRenderer.sortingOrder);
                    var stabberFixer = Instance.GetOrAddComponent<StabberFixer>();
                    stabberFixer.SharpAxis = new SharpAxis(Vector2.up, -0.17f, 0.35f, true, false);
                    Instance.GetOrAddComponent<Machete>();
                }
            });
        }
        public class Machete : MonoBehaviour, Messages.ILodged
        {
            public float Chance
            {
                get
                {
                    return 100 - (m_chance * 100);
                }
                set
                {
                    m_chance = Mathf.Clamp(1 - (value / 100), 0f, 1f);
                }
            }
            [Range(0f, 1f)]
            public float m_chance = 0.87f;
            public void Start()
            {
                var phys = gameObject.GetComponent<PhysicalBehaviour>();
                phys.ContextMenuOptions.Buttons.Add(new ContextMenuButton("changeChanceSlice", "Change Slice Chance", "Change Slice Chance", () =>
                {
                    Utils.OpenFloatInputDialog<Machete>(Chance, this, (s, e) =>
                    {
                        Chance = e;
                    }, "Set slice chance", $"default: 13%");
                }));
            }
            public void Lodged(Stabbing stabbing)
            {
                if (stabbing.victim.gameObject.TryGetComponent(out LimbBehaviour limbBehaviour))
                {
                    if (UnityEngine.Random.value > m_chance)
                    {
                        limbBehaviour.Slice();
                    }
                }
            }
        }
        public class JasonRegrowthControler : RegrowthModule.StandardPassiveController
        {
            public float reviveTime = 10;
            private float t = 0;
            public override bool DontRegrowthDead => true;
            public void Update()
            {
                var charge = 0f;
                foreach (var phys in regrowthModule.PersonBehaviour.Limbs.Where(l => !regrowthModule.DestroyedLimbs.Contains(l)).Select(l => l.PhysicalBehaviour))
                {
                    charge += phys.Charge;
                }
                if (charge > 2)
                {
                    Revive();
                }
                if (!regrowthModule.PersonBehaviour.IsAlive())
                {
                    if (t > reviveTime)
                    {
                        t = 0;
                        Revive();
                    }
                    else
                    {
                        t += Time.deltaTime;
                    }
                }
            }
            public override void AfterStart()
            {
                regrowthModule.PersonBehaviour.Limbs[0].PhysicalBehaviour.ContextMenuOptions.Buttons.Add(new ContextMenuButton("chngeReviveTime", "Change Revive Time", "Change Revive Time", () =>
                {
                    Utils.OpenFloatInputDialog<JasonRegrowthControler>(reviveTime, this, (s, e) =>
                    {
                        reviveTime = e;
                    }, "Enter revive time", $"default: 10");
                }));
            }
            private void Revive()
            {
                foreach (var limb in regrowthModule.PersonBehaviour.Limbs.Where(l => !regrowthModule.DestroyedLimbs.Contains(l)))
                {
                    Heal(limb);
                }
            }
            public override void AfterCreateFakeLimbs(PersonBehaviour fakePerson)
            {
                if (fakePerson.TryGetComponent(out JasonRegrowthControler jasonRegrowthControler))
                {
                    jasonRegrowthControler.Destroy();
                }
            }
            private void Heal(LimbBehaviour limb)
            {
                limb.HealBone();
                limb.Health = limb.InitialHealth;
                limb.Numbness = 0f;
                limb.CirculationBehaviour.HealBleeding();
                limb.CirculationBehaviour.IsPump = limb.CirculationBehaviour.WasInitiallyPumping;
                limb.CirculationBehaviour.BloodFlow = 1f;
                limb.CirculationBehaviour.AddLiquid(limb.GetOriginalBloodType(), Mathf.Max(0f, 1f - limb.CirculationBehaviour.GetAmount(limb.GetOriginalBloodType())));
                limb.BruiseCount = 0;
                limb.CirculationBehaviour.GunshotWoundCount = 0;
                limb.CirculationBehaviour.StabWoundCount = 0;
                if (limb.RoughClassification == LimbBehaviour.BodyPart.Head)
                {
                    limb.Person.Consciousness = 1f;
                    limb.Person.ShockLevel = 0f;
                    limb.Person.PainLevel = 0f;
                    limb.Person.OxygenLevel = 1f;
                    limb.Person.AdrenalineLevel = 1f;
                }
                limb.Person.Braindead = false;
                limb.Person.BrainDamaged = false;
                limb.Person.BrainDamagedTime = 0f;
                limb.Person.SeizureTime = 0f;
                limb.LungsPunctured = false;
            }
        }
    }
}

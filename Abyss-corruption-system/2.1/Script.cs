using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace Mod
{
    public class Mod
    {
        public static bool toggled = true;
        public static void OnLoad()
        {
            ModAPI.RegisterInput("[Abyss Corruption] Toggle script", "toggleAbyssScript", KeyCode.I);
        }
        public static void Main()
        {
            ModAPI.Register<Toggler>();
            ModAPI.OnItemSpawned += ModAPI_OnItemSpawned;
            ModAPI.RegisterLiquid(Nothings.Nothing.ID, new Nothings.Nothing());
            ModAPI.RegisterLiquid(OLDNothings.OLDNothing.ID, new OLDNothings.OLDNothing());
            ModAPI.RegisterLiquid(NothingCures.NothingCure.ID, new NothingCures.NothingCure());
            ModAPI.Notify("<size=20><color=red><b>" + "ABYSS   ENTERED   IN   TO   THIS   WORLD" + "</b></color>");
            ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Acid Syringe"),
                NameOverride = "Forgotten syringe",
                NameToOrderByOverride = "OLDNothings",
                DescriptionOverride = "Contains the oldest part of the abyss. Can't be cured",
                CategoryOverride = ModAPI.FindCategory("Biohazard"),
                AfterSpawn = (Instance) =>
                {
                    UnityEngine.Object.Destroy(Instance.GetComponent<SyringeBehaviour>());
                    Instance.GetOrAddComponent<OLDNothings>();
                }
            }
            );
            ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Acid Syringe"),
                NameOverride = "Syringe with an unknown substance",
                NameToOrderByOverride = "Nothings",
                DescriptionOverride = "Contains something similar to a part of the void",
                CategoryOverride = ModAPI.FindCategory("Biohazard"),
                AfterSpawn = (Instance) =>
                {
                    UnityEngine.Object.Destroy(Instance.GetComponent<SyringeBehaviour>());
                    Instance.GetOrAddComponent<Nothings>();
                }
            }
            );
            ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Freeze Syringe"),
                NameOverride = "Abyss corruption Cure",
                NameToOrderByOverride = "NothingCures",
                DescriptionOverride = "This cure was synthesized by scientists in an attempt to prevent the end of the world. Guarantees immunity to corruption, and also keep most improvements from infection",
                CategoryOverride = ModAPI.FindCategory("Biohazard"),
                AfterSpawn = (Instance) =>
                {
                    UnityEngine.Object.Destroy(Instance.GetComponent<SyringeBehaviour>());
                    Instance.GetOrAddComponent<NothingCures>();
                }
            }
            );
        }
        public class Toggler : MonoBehaviour
        {
            private void Update()
            {
                if (InputSystem.Down("toggleAbyssScript"))
                {
                    Mod.toggled = !Mod.toggled;
                    string status = Mod.toggled ? " <color=#00E70E>on" : " <color=#E5000B>off";
                    ModAPI.Notify("[Abyss corruption] resurrecting dead creatures" + status);
                    if (!Mod.toggled)
                    {
                        foreach (var shitClass in GameObject.FindObjectsOfType<VoidDeadChecker>())
                        {
                            if (shitClass.VmerJ != false)
                            {
                                shitClass.VmerJ = false;
                            }
                        }
                    }
                    else
                    {
                        foreach (var shitClass in GameObject.FindObjectsOfType<VoidDeadChecker>())
                        {
                            if (shitClass.VmerJ != true)
                            {
                                shitClass.VmerJ = true;
                            }
                        }
                    }
                }
            }
        }
        private static void ModAPI_OnItemSpawned(object sender, UserSpawnEventArgs Void)
        {
            if (toggled)
            {
                try
                {
                    if (Void.Instance.GetComponent<PersonBehaviour>() != null && Void.Instance.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<VoidDeadChecker>() == null)
                    {
                        Void.Instance.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<VoidDeadChecker>().VmerJ = true;
                    }
                }
                catch { }
            }
            else
            {
                try
                {
                    if (Void.Instance.GetComponent<PersonBehaviour>() != null)
                    {
                        Void.Instance.GetComponent<PersonBehaviour>().Limbs[0].gameObject.AddComponent<VoidDeadChecker>().VmerJ = false;
                    }
                }
                catch { }
            }
        }
    }
    public class VoidDeadChecker : MonoBehaviour
    {
        private LimbBehaviour VoidheadLimb;
        public bool VmerJ = true;
        private void Start()
        {
            VoidheadLimb = gameObject.GetComponent<LimbBehaviour>();
            var contextComponent = gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions;
            var Voidenable = new ContextMenuButton("Corrupt Entity", "Corrupt Entity", "Corrupt Entity", new UnityAction[] { new UnityAction(Enable) });
            contextComponent.Buttons.Add(Voidenable);
            var Voiddisable = new ContextMenuButton("Cure Corrupted Entity", "Cure Corrupted Entity", "Cure Corrupted Entity", new UnityAction[] { new UnityAction(Disable) });
            contextComponent.Buttons.Add(Voiddisable);
        }
        private void Update()
        {
            if (!VoidheadLimb.gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().IsAlive() && VoidheadLimb.gameObject.GetComponent<Voidbehavior>() == null && VmerJ == true)
            {
                if (StartCoroutine(Void(VoidheadLimb)) == null)
                {
                    StartCoroutine(Void(VoidheadLimb));
                }
            }
            else
            {
                StopAllCoroutines();
            }
        }
        public void Disable()
        {
            foreach (var Void in this.transform.root.GetComponentsInChildren<LimbBehaviour>())
            {
                Void.gameObject.GetComponent<CirculationBehaviour>().AddLiquid(Liquid.GetLiquid("Nothing Cure"), 0.1f);
            }
        }
        public void Enable()
        {
            foreach (var Void in this.transform.root.GetComponentsInChildren<LimbBehaviour>())
            {
                Void.gameObject.GetComponent<CirculationBehaviour>().AddLiquid(Liquid.GetLiquid("Nothing"), 0.1f);
            }
        }
        private IEnumerator Void(LimbBehaviour voidlimb)
        {
            yield return new WaitForSeconds(UnityEngine.Random.Range(25f, 47f));
            voidlimb.CirculationBehaviour.AddLiquid(Liquid.GetLiquid("Nothing"), 0.1f);
            foreach (var Void in this.transform.root.GetComponentsInChildren<LimbBehaviour>())
            {
                Void.gameObject.GetComponent<CirculationBehaviour>().AddLiquid(Liquid.GetLiquid("Nothing"), 0.1f);
            }
            voidlimb.Person.SetRottenColour(1, 1, 1);
            yield return new WaitForSeconds(9000);
        }
    }
    public class Nothings : SyringeBehaviour
    {
        public override string GetLiquidID() => Nothing.ID;
        public class Nothing : Liquid
        {
            public Nothing()
            {
                this.Color = new Color32(40, 40, 40, 235);
            }
            public const string ID = "Nothing";
            public override void OnEnterLimb(LimbBehaviour voidlimb)
            {
                voidlimb.CirculationBehaviour.RemoveLiquid(Liquid.GetLiquid("ACID"), voidlimb.CirculationBehaviour.GetAmount(GetLiquid("ACID")));
                voidlimb.CirculationBehaviour.RemoveLiquid(Liquid.GetLiquid("GORSE BLOOD"), voidlimb.CirculationBehaviour.GetAmount(GetLiquid("GORSE BLOOD")));
                if (voidlimb.gameObject.GetComponent<Voidbehavior>() == null)
                {
                    voidlimb.gameObject.AddComponent<Voidbehavior>();
                    voidlimb.gameObject.AddComponent<Revive>();
                    voidlimb.Person.Braindead = false;
                }
            }
            public override void OnUpdate(BloodContainer container)
            {
                if (container is CirculationBehaviour Void)
                {
                    Void.Limb.CirculationBehaviour.RemoveLiquid(Liquid.GetLiquid("ACID"), Void.Limb.CirculationBehaviour.GetAmount(GetLiquid("ACID")));
                    Void.Limb.CirculationBehaviour.RemoveLiquid(Liquid.GetLiquid("GORSE BLOOD"), Void.Limb.CirculationBehaviour.GetAmount(GetLiquid("GORSE BLOOD")));
                }
            }
            public override void OnEnterContainer(BloodContainer container)
            {
            }
            public override void OnExitContainer(BloodContainer container)
            {
            }
        }
    }
    public class OLDNothings : SyringeBehaviour
    {
        public override string GetLiquidID() => OLDNothing.ID;
        public class OLDNothing : Liquid
        {
            public OLDNothing()
            {
                this.Color = new Color32(20, 20, 20, 215);
            }
            public const string ID = "OLD Nothing";
            public override void OnEnterLimb(LimbBehaviour voidlimb)
            {
                voidlimb.CirculationBehaviour.RemoveLiquid(Liquid.GetLiquid("ACID"), voidlimb.CirculationBehaviour.GetAmount(GetLiquid("ACID")));
                voidlimb.CirculationBehaviour.RemoveLiquid(Liquid.GetLiquid("GORSE BLOOD"), voidlimb.CirculationBehaviour.GetAmount(GetLiquid("GORSE BLOOD")));
                voidlimb.CirculationBehaviour.RemoveLiquid(Liquid.GetLiquid("Nothing Cure"), voidlimb.CirculationBehaviour.GetAmount(GetLiquid("Nothing Cure")));
                if (voidlimb.gameObject.GetComponent<OLDVoidbehavior>() == null)
                {
                    voidlimb.gameObject.AddComponent<OLDVoidbehavior>();
                }
                foreach (var Void in voidlimb.transform.root.GetComponentsInChildren<LimbBehaviour>())
                {
                    Void.gameObject.GetComponent<CirculationBehaviour>().AddLiquid(Liquid.GetLiquid("OLD Nothing"), 0.1f);
                }
            }
            public override void OnUpdate(BloodContainer container)
            {
                if (container is CirculationBehaviour Void)
                {
                    Void.Limb.CirculationBehaviour.RemoveLiquid(Liquid.GetLiquid("ACID"), Void.Limb.CirculationBehaviour.GetAmount(GetLiquid("ACID")));
                    Void.Limb.gameObject.GetComponent<Voidbehavior>().enabled = false;
                    Void.Limb.CirculationBehaviour.RemoveLiquid(Liquid.GetLiquid("GORSE BLOOD"), Void.Limb.CirculationBehaviour.GetAmount(GetLiquid("GORSE BLOOD")));
                    Void.Limb.CirculationBehaviour.RemoveLiquid(Liquid.GetLiquid("Nothing Cure"), Void.Limb.CirculationBehaviour.GetAmount(GetLiquid("Nothing Cure")));
                }
            }
            public override void OnEnterContainer(BloodContainer container)
            {
            }
            public override void OnExitContainer(BloodContainer container)
            {
            }
        }
    }
    public class NothingCures : SyringeBehaviour
    {
        public override string GetLiquidID() => NothingCure.ID;
        public class NothingCure : Liquid
        {
            public NothingCure()
            {
                this.Color = new Color(0.8f, 1f, 1f, 1f);
            }
            public const string ID = "Nothing Cure";
            public override void OnEnterLimb(LimbBehaviour voidlimb)
            {
                voidlimb.CirculationBehaviour.RemoveLiquid(Liquid.GetLiquid("Nothing"), voidlimb.CirculationBehaviour.GetAmount(GetLiquid("Nothing")));
                voidlimb.gameObject.GetComponent<Voidbehavior>().VmerJ = false;
                voidlimb.gameObject.GetComponent<Voidbehavior>().enabled = false;
                Destroy(voidlimb.gameObject.GetComponent<VoidShooter>());
                Destroy(voidlimb.gameObject.GetComponent<VoidHandBehaviour>());
                voidlimb.IsZombie = false;
                voidlimb.SkinMaterialHandler.RottenProgress = 0f;
                if (voidlimb.SpeciesIdentity == "Human")
                {
                    voidlimb.BloodLiquidType = "BLOOD";
                }
                if (voidlimb.SpeciesIdentity == "Gorse")
                {
                    voidlimb.BloodLiquidType = "GORSE BLOOD";
                }
                if (voidlimb.SpeciesIdentity == "Android")
                {
                    voidlimb.BloodLiquidType = "OIL";
                }
                if (voidlimb.SpeciesIdentity == "Gorse" && voidlimb.transform.root.GetChild(0).GetChild(0).gameObject.TryGetComponent<GorseDroolingBehaviour>(out GorseDroolingBehaviour gdrool) && voidlimb.transform.root.GetChild(0).GetChild(0).gameObject.TryGetComponent<VoidDroolingBehaviour>(out VoidDroolingBehaviour drool))
                {
                    Destroy(drool);
                    gdrool.enabled = true;
                    return;
                }
            }
            public override void OnUpdate(BloodContainer container)
            {
                if (container is CirculationBehaviour Void)
                {
                    Void.Limb.CirculationBehaviour.RemoveLiquid(Liquid.GetLiquid("Nothing"), Void.Limb.CirculationBehaviour.GetAmount(GetLiquid("Nothing")));
                    Void.Limb.gameObject.GetComponent<Voidbehavior>().VmerJ = false;
                    Void.Limb.gameObject.GetComponent<Voidbehavior>().enabled = false;
                    Destroy(Void.Limb.gameObject.GetComponent<VoidShooter>());
                    Destroy(Void.Limb.gameObject.GetComponent<VoidHandBehaviour>());
                    Void.Limb.IsZombie = false;
                    Void.Limb.SkinMaterialHandler.RottenProgress = 0f;
                    if (Void.Limb.SpeciesIdentity == "Human")
                    {
                        Void.Limb.BloodLiquidType = "BLOOD";
                    }
                    if (Void.Limb.SpeciesIdentity == "Gorse")
                    {
                        Void.Limb.BloodLiquidType = "GORSE BLOOD";
                    }
                    if (Void.Limb.SpeciesIdentity == "Android")
                    {
                        Void.Limb.BloodLiquidType = "OIL";
                    }
                    if (Void.Limb.SpeciesIdentity == "Gorse" && Void.Limb.transform.root.GetChild(0).GetChild(0).gameObject.TryGetComponent<GorseDroolingBehaviour>(out GorseDroolingBehaviour gdrool) && Void.Limb.transform.root.GetChild(0).GetChild(0).gameObject.TryGetComponent<VoidDroolingBehaviour>(out VoidDroolingBehaviour drool))
                    {
                        Destroy(drool);
                        gdrool.enabled = true;
                        return;
                    }
                }
            }
            public override void OnEnterContainer(BloodContainer container)
            {
            }
            public override void OnExitContainer(BloodContainer container)
            {
            }
        }
    }
    public class Revive : MonoBehaviour
    {
        private LimbBehaviour voidlimb;
        private void Start()
        {
            Destroy(this, 2);
        }
        private void Update()
        {
            voidlimb.HealBone();
            voidlimb.LungsPunctured = false;
            voidlimb.CirculationBehaviour.IsPump = true;
            voidlimb.NodeBehaviour.IsRoot = true;
            voidlimb.NodeBehaviour.RootPropagation();
            voidlimb.GetComponent<CirculationBehaviour>().HealBleeding();
            voidlimb.PhysicalBehaviour.BurnProgress = 0f;
            voidlimb.InitialHealth = float.MaxValue;
            voidlimb.Vitality = 0f;
            voidlimb.Health = float.PositiveInfinity;
            voidlimb.Numbness = float.NegativeInfinity;
            voidlimb.Person.ShockLevel = 0f;
            voidlimb.GetComponent<CirculationBehaviour>().AddLiquid(voidlimb.GetOriginalBloodType(), 1f);
            voidlimb.GetComponent<CirculationBehaviour>().ForceSetAllLiquid(1f);
            voidlimb.Person.PainLevel = 0f;
            voidlimb.Person.Braindead = false;
            voidlimb.Frozen = false;
            voidlimb.PhysicalBehaviour.Charge = 0f;
            voidlimb.Person.AdrenalineLevel = float.PositiveInfinity;
            voidlimb.PhysicalBehaviour.Disintegratable = false;
            voidlimb.PhysicalBehaviour.Deletable = false;
            voidlimb.Person.Consciousness = float.PositiveInfinity;
            voidlimb.Person.OxygenLevel = float.PositiveInfinity;
            voidlimb.ExplodeLiquidAmount = float.PositiveInfinity;
            voidlimb.ImpactPainMultiplier *= 0f;
            voidlimb.ShotDamageMultiplier *= 0f;
            voidlimb.PhysicalBehaviour.ForceNoChargeParticles = true;
            voidlimb.SkinMaterialHandler.AcidProgress = 0f;
            voidlimb.SkinMaterialHandler.RottenProgress = 0f;
            voidlimb.FreezingTemperature = float.NegativeInfinity;
            voidlimb.DiscomfortingHeatTemperature = float.PositiveInfinity;
            voidlimb.BreakingThreshold = float.PositiveInfinity;
            voidlimb.IsDismembered = false;
            voidlimb.CirculationBehaviour.IsDisconnected = false;
            voidlimb.IsLethalToBreak = false;
            voidlimb.GetComponent<PhysicalBehaviour>().Extinguish();
            voidlimb.GetComponent<CirculationBehaviour>().IsPump = voidlimb.GetComponent<CirculationBehaviour>().WasInitiallyPumping;
            voidlimb.GetComponent<CirculationBehaviour>().BloodFlow = 1f;
        }
    }
    public class Voidbehavior : MonoBehaviour
    {
        private LimbBehaviour voidlimb;
        private float Nothing = UnityEngine.Random.Range(0.42f, 0.65f);
        public bool VmerJ = true;
        private GameObject Voidgorseball;
        private VoidDroolingBehaviour Voiddrool;
        private string VoidSpecies;
        private LimbBehaviour.BodyPart VoidPart;
        private void Start()
        {
            if (VmerJ == true)
            {
                voidlimb = GetComponent<LimbBehaviour>();
                voidlimb.enabled = true;
                voidlimb.Person.SetRottenColour(1, 1, 1);
                voidlimb.BloodLiquidType = "Nothing";
                VoidSpecies = voidlimb.SpeciesIdentity;
                VoidPart = voidlimb.RoughClassification;
                if (VoidSpecies == "Gorse" && VoidPart == LimbBehaviour.BodyPart.Head)
                {
                    Voidgorseball = voidlimb.transform.root.GetChild(0).GetChild(0).gameObject.GetComponent<GorseDroolingBehaviour>().Projectile;
                    Voiddrool = voidlimb.transform.root.GetChild(0).GetChild(0).gameObject.AddComponent<VoidDroolingBehaviour>();
                    Voiddrool.LimbBehaviour = voidlimb.transform.root.GetChild(0).GetChild(0).gameObject.GetComponent<GorseDroolingBehaviour>().LimbBehaviour;
                    Voiddrool.CanSee = voidlimb.transform.root.GetChild(0).GetChild(0).gameObject.GetComponent<GorseDroolingBehaviour>().CanSee;
                    Voiddrool.Projectile = Voidgorseball;
                    Voiddrool.Range = voidlimb.transform.root.GetChild(0).GetChild(0).gameObject.GetComponent<GorseDroolingBehaviour>().Range;
                    Voiddrool.Force = voidlimb.transform.root.GetChild(0).GetChild(0).gameObject.GetComponent<GorseDroolingBehaviour>().Force;
                    voidlimb.transform.root.GetChild(0).GetChild(0).gameObject.GetComponent<GorseDroolingBehaviour>().enabled = false;
                }
            }
        }
        public void OnCollisionEnter2D(Collision2D Void)
        {
            if (Void.gameObject.GetComponent<DamagableMachineryBehaviour>().Destroyed == false)
            {
                Void.gameObject.GetComponent<DamagableMachineryBehaviour>().Indestructible = false;
                Void.gameObject.GetComponent<DamagableMachineryBehaviour>().BreakPermanently();
            }
        }
        private void Update()
        {
            if (VmerJ == true)
            {
                voidlimb.BloodLiquidType = "Nothing";
                voidlimb.PhysicalBehaviour.BurnProgress = 0f;
                voidlimb.SkinMaterialHandler.AcidProgress = 0f;
                if (voidlimb.IsConsideredAlive)
                {
                    voidlimb.SkinMaterialHandler.RottenProgress = Nothing;
                }
                voidlimb.Person.BrainDamaged = false;
                if (voidlimb.gameObject.name == "LowerArmFront" || voidlimb.gameObject.name == "LowerArm")
                {
                    if (voidlimb.gameObject.GetComponent<VoidHandBehaviour>() == null)
                    {
                        voidlimb.gameObject.AddComponent<VoidHandBehaviour>();
                    }
                }
                voidlimb.IsZombie = true;
                if (voidlimb.gameObject.GetComponent<Revive>() == true)
                {
                    voidlimb.Person.Braindead = false;
                    voidlimb.GetComponent<CirculationBehaviour>().AddLiquid(voidlimb.GetOriginalBloodType(), 1f);
                    voidlimb.GetComponent<CirculationBehaviour>().ForceSetAllLiquid(1f);
                    voidlimb.GetComponent<CirculationBehaviour>().BloodFlow = 1f;
                }
                voidlimb.HealBone();
                voidlimb.LungsPunctured = false;
                voidlimb.CirculationBehaviour.IsPump = true;
                if (VoidPart == LimbBehaviour.BodyPart.Head && voidlimb.gameObject.GetComponent<VoidShooter>() == null)
                {
                    voidlimb.gameObject.AddComponent<VoidShooter>();
                }
                voidlimb.NodeBehaviour.IsRoot = true;
                voidlimb.NodeBehaviour.RootPropagation();
                voidlimb.GetComponent<CirculationBehaviour>().HealBleeding();
                voidlimb.SkinMaterialHandler.ShouldRot = false;
                voidlimb.InitialHealth = float.MaxValue;
                voidlimb.Vitality = 0f;
                voidlimb.Health = float.PositiveInfinity;
                voidlimb.Numbness = float.NegativeInfinity;
                voidlimb.Person.ShockLevel = 0f;
                voidlimb.Person.PainLevel = 0f;
                voidlimb.GetComponent<LimbBehaviour>().Frozen = false;
                voidlimb.PhysicalBehaviour.Charge = 0f;
                voidlimb.Person.AdrenalineLevel = float.PositiveInfinity;
                voidlimb.PhysicalBehaviour.Disintegratable = false;
                voidlimb.Person.Consciousness = float.PositiveInfinity;
                voidlimb.Person.OxygenLevel = float.PositiveInfinity;
                voidlimb.ExplodeLiquidAmount = float.PositiveInfinity;
                voidlimb.ImpactPainMultiplier *= 0f;
                voidlimb.ShotDamageMultiplier *= 0f;
                voidlimb.PhysicalBehaviour.ForceNoChargeParticles = true;
                voidlimb.FreezingTemperature = float.NegativeInfinity;
                voidlimb.DiscomfortingHeatTemperature = float.PositiveInfinity;
                voidlimb.BreakingThreshold = float.PositiveInfinity;
                voidlimb.IsDismembered = false;
                voidlimb.CirculationBehaviour.IsDisconnected = false;
                voidlimb.IsLethalToBreak = false;
                voidlimb.GetComponent<PhysicalBehaviour>().Extinguish();
                voidlimb.GetComponent<CirculationBehaviour>().IsPump = voidlimb.GetComponent<CirculationBehaviour>().WasInitiallyPumping;
                if (voidlimb.TryGetComponent(out HingeJoint2D Joint))
                {
                    Joint.breakForce = float.PositiveInfinity;
                    Joint.breakTorque = float.PositiveInfinity;
                }
            }
        }
        private void FixedUpdate()
        {
            voidlimb.PhysicalBehaviour.Wetness = Mathf.Clamp(voidlimb.PhysicalBehaviour.Wetness, 0f, 0.2f);
        }
        private void OnDestroy()
        {
            voidlimb.gameObject.AddComponent<Voidbehavior>();
        }
        private void OnDisable()
        {
        }
    }
    public class OLDVoidbehavior : MonoBehaviour
    {
        private LimbBehaviour voidlimb;
        private float Nothing = UnityEngine.Random.Range(0.48f, 0.65f);
        private GameObject Voidgorseball;
        private OLDVoidDroolingBehaviour Voiddrool;
        private string VoidSpecies;
        private LimbBehaviour.BodyPart VoidPart;

        private void Start()
        {
            voidlimb = GetComponent<LimbBehaviour>();
            voidlimb.enabled = true;
            voidlimb.Person.SetRottenColour(1, 1, 1);
            voidlimb.BloodLiquidType = "OLD Nothing";
            voidlimb.LungsPunctured = false;
            VoidSpecies = voidlimb.SpeciesIdentity;
            VoidPart = voidlimb.RoughClassification;
            if (VoidSpecies == "Gorse" && VoidPart == LimbBehaviour.BodyPart.Head)
            {
                Voidgorseball = voidlimb.transform.root.GetChild(0).GetChild(0).gameObject.GetComponent<GorseDroolingBehaviour>().Projectile;
                Voiddrool = voidlimb.transform.root.GetChild(0).GetChild(0).gameObject.AddComponent<OLDVoidDroolingBehaviour>();
                Voiddrool.LimbBehaviour = voidlimb.transform.root.GetChild(0).GetChild(0).gameObject.GetComponent<GorseDroolingBehaviour>().LimbBehaviour;
                Voiddrool.CanSee = voidlimb.transform.root.GetChild(0).GetChild(0).gameObject.GetComponent<GorseDroolingBehaviour>().CanSee;
                Voiddrool.Projectile = Voidgorseball;
                Voiddrool.Range = voidlimb.transform.root.GetChild(0).GetChild(0).gameObject.GetComponent<GorseDroolingBehaviour>().Range;
                Voiddrool.Force = voidlimb.transform.root.GetChild(0).GetChild(0).gameObject.GetComponent<GorseDroolingBehaviour>().Force;
                voidlimb.transform.root.GetChild(0).GetChild(0).gameObject.GetComponent<GorseDroolingBehaviour>().enabled = false;
            }

        }
        public void OnCollisionEnter2D(Collision2D Void)
        {
            if (Void.gameObject.GetComponent<DamagableMachineryBehaviour>().Destroyed == false)
            {
                Void.gameObject.GetComponent<DamagableMachineryBehaviour>().Indestructible = false;
                Void.gameObject.GetComponent<DamagableMachineryBehaviour>().BreakPermanently();
            }
        }
        private void Update()
        {
            voidlimb.BloodLiquidType = "OLD Nothing";
            voidlimb.PhysicalBehaviour.BurnProgress = 0f;
            voidlimb.SkinMaterialHandler.AcidProgress = 0f;
            if (voidlimb.IsConsideredAlive)
            {
                voidlimb.SkinMaterialHandler.RottenProgress = Nothing;
            }
            voidlimb.Person.BrainDamaged = false;
            if (voidlimb.gameObject.name == "LowerArmFront" || voidlimb.gameObject.name == "LowerArm")
            {
                if (voidlimb.gameObject.GetComponent<VoidHandBehaviour>() == null)
                {
                    voidlimb.gameObject.AddComponent<VoidHandBehaviour>();
                }
            }
            voidlimb.IsZombie = true;
            voidlimb.Person.Braindead = false;
            voidlimb.GetComponent<CirculationBehaviour>().AddLiquid(voidlimb.GetOriginalBloodType(), 1f);
            voidlimb.GetComponent<CirculationBehaviour>().ForceSetAllLiquid(1f);
            voidlimb.GetComponent<CirculationBehaviour>().BloodFlow = 1f;
            voidlimb.HealBone();
            voidlimb.LungsPunctured = false;
            voidlimb.CirculationBehaviour.IsPump = true;
            if (VoidPart == LimbBehaviour.BodyPart.Head && voidlimb.gameObject.GetComponent<OLDVoidShooter>() == null)
            {
                voidlimb.gameObject.AddComponent<OLDVoidShooter>();
            }
            voidlimb.NodeBehaviour.IsRoot = true;
            voidlimb.NodeBehaviour.RootPropagation();
            voidlimb.GetComponent<CirculationBehaviour>().HealBleeding();
            voidlimb.SkinMaterialHandler.ShouldRot = false;
            voidlimb.HasBrain = false;
            voidlimb.InitialHealth = float.MaxValue;
            voidlimb.Vitality = 0f;
            voidlimb.Health = float.PositiveInfinity;
            voidlimb.Numbness = float.NegativeInfinity;
            voidlimb.Person.ShockLevel = 0f;
            voidlimb.Person.PainLevel = 0f;
            voidlimb.GetComponent<LimbBehaviour>().Frozen = false;
            voidlimb.PhysicalBehaviour.Charge = 0f;
            voidlimb.Person.AdrenalineLevel = float.PositiveInfinity;
            voidlimb.PhysicalBehaviour.Disintegratable = false;
            voidlimb.PhysicalBehaviour.Deletable = false;
            voidlimb.Person.Consciousness = float.PositiveInfinity;
            voidlimb.Person.OxygenLevel = float.PositiveInfinity;
            voidlimb.ExplodeLiquidAmount = float.PositiveInfinity;
            voidlimb.ImpactPainMultiplier *= 0f;
            voidlimb.ShotDamageMultiplier *= 0f;
            voidlimb.PhysicalBehaviour.ForceNoChargeParticles = true;
            voidlimb.FreezingTemperature = float.NegativeInfinity;
            voidlimb.DiscomfortingHeatTemperature = float.PositiveInfinity;
            voidlimb.BreakingThreshold = float.PositiveInfinity;
            voidlimb.IsDismembered = false;
            voidlimb.CirculationBehaviour.IsDisconnected = false;
            voidlimb.IsLethalToBreak = false;
            voidlimb.GetComponent<PhysicalBehaviour>().Extinguish();
            voidlimb.GetComponent<CirculationBehaviour>().IsPump = voidlimb.GetComponent<CirculationBehaviour>().WasInitiallyPumping;
            if (voidlimb.TryGetComponent(out HingeJoint2D Joint))
            {
                Joint.breakForce = float.PositiveInfinity;
                Joint.breakTorque = float.PositiveInfinity;
            }
        }
        private void LateUpdate()
        {
            if (!voidlimb.IsConsideredAlive)
            {
                Destroy(this);
            }
            if (!voidlimb.IsCapable)
            {
                Destroy(this);
            }
        }
        private void FixedUpdate()
        {
            voidlimb.PhysicalBehaviour.Wetness = Mathf.Clamp(voidlimb.PhysicalBehaviour.Wetness, 0f, 0.2f);
        }
        private void OnDestroy()
        {
            voidlimb.gameObject.AddComponent<OLDVoidbehavior>();
        }
        private void OnDisable()
        {
            this.gameObject.SetActive(true);
            GetComponent<OLDVoidbehavior>().enabled = true;
        }
    }
    public class VoidShooter : MonoBehaviour
    {
        public Vector2 barrelPosition = new Vector2(0.2f, 0.08f);
        public Vector2 barrelDirection = new Vector2(0.5f, 0f);
        public AudioClip[] audioClips = new AudioClip[0];
        public void ShootAcid(Vector3 direction, float force, Vector3 pos)
        {
            var project = ModAPI.FindSpawnable("Gorse").Prefab.GetComponentInChildren<GorseDroolingBehaviour>();
            GameObject Void = UnityEngine.Object.Instantiate<GameObject>(project.Projectile, pos, Quaternion.identity);
            Void.GetComponent<Rigidbody2D>().AddForce(direction * force * 0.6f, ForceMode2D.Impulse);
            Void.GetComponent<Rigidbody2D>().gravityScale = 0.75f;
            Void.GetComponent<Rigidbody2D>().simulated = true;
            Void.GetComponent<ParticleSystem>().startColor = new Vector4(0f, 0f, 0f, 1f);
            Void.GetComponentInChildren<SpriteRenderer>().color = new Vector4(0f, 0f, 0f, 1f);
            Destroy(Void.GetComponent<GorseProjectileBehaviour>());
            Void.AddComponent<VoidProjectileBehaviour>();
            AudioSource.PlayClipAtPoint(project.FireClip[0], pos, 2.5f);
            Physics2D.IgnoreCollision(gameObject.GetComponent<Collider2D>(), Void.GetComponent<Collider2D>());
            NoCollide noCollide = Void.AddComponent<NoCollide>();
            noCollide.NoCollideSetA = gameObject.transform.root.GetComponentsInChildren<Collider2D>();
            noCollide.NoCollideSetB = Void.GetComponents<Collider2D>();
        }
        public Vector2 BarrelDirection
        {
            get
            {
                return transform.TransformDirection((barrelDirection.x) * transform.localScale.x, (barrelDirection.y), transform.localPosition.z);
            }
        }
        void Awake()
        {
            if (this.gameObject.GetComponent<AudioSource>() == null)
            {
                this.gameObject.AddComponent<AudioSource>();
            }
        }
        private float t = 0;
        private void UseContinuous()
        {
            t += Time.deltaTime;
            if (t > Mathf.Max(0.05f, 0.2f / Mathf.Clamp(gameObject.GetComponent<PhysicalBehaviour>().Charge * 0.1f, 1f, 8f)))
            {
                t = 0f;
                Shoot();
            }
        }
        void Shoot()
        {
            ShootAcid(BarrelDirection, 5f, gameObject.transform.position);
        }
        private void OnDisable()
        {
            this.gameObject.SetActive(true);
            GetComponent<VoidShooter>().enabled = true;
        }
    }
    public class VoidProjectileBehaviour : MonoBehaviour
    {
        public float Damage = 25f;
        public Rigidbody2D Rigidbody2D;
        private void OnCollisionEnter2D(Collision2D Voidcollision)
        {
            LimbBehaviour Voidcomponent;
            if ((bool)(UnityEngine.Object)Voidcollision.transform && Voidcollision.transform.TryGetComponent<LimbBehaviour>(out Voidcomponent) && Voidcomponent.BloodLiquidType != "Nothing")
            {
                Voidcomponent.Wince(this.Damage);
                Voidcomponent.Damage(this.Damage);
                double num = (double)Voidcomponent.CirculationBehaviour.AddLiquid(Liquid.GetLiquid("Nothing"), 25f);
                if (Voidcomponent.NodeBehaviour.IsConnectedToRoot)
                    Voidcomponent.Person.AddPain(50f);
            }
            if (Voidcollision.gameObject.GetComponent<DamagableMachineryBehaviour>() != null)
            {
                if (Voidcollision.gameObject.GetComponent<DamagableMachineryBehaviour>().Destroyed == false)
                {
                    Voidcollision.gameObject.GetComponent<DamagableMachineryBehaviour>().Indestructible = false;
                    Voidcollision.gameObject.GetComponent<DamagableMachineryBehaviour>().BreakPermanently();
                }
            }
            UnityEngine.Object.Destroy((UnityEngine.Object)this.gameObject);
        }
    }
    public class VoidHandBehaviour : MonoBehaviour
    {
        public void Awake()
        {
            var Voidcomponent = gameObject.GetComponent<PhysicalBehaviour>();
            if (this.gameObject.GetComponent<LimbBehaviour>().IsAndroid == false)
            {
                var HumanPropertiesIg = ModAPI.FindPhysicalProperties("Human");
                HumanPropertiesIg.Sharp = true;
                HumanPropertiesIg.SharpAxes = new[]
                {
                new SharpAxis(Vector2.down, 0.0f, 0.4f, false, true),
            };
                Voidcomponent.Properties = HumanPropertiesIg;
            }
            else
            {
                var AndroidPropertiesIg = ModAPI.FindPhysicalProperties("AndroidArmour");
                AndroidPropertiesIg.Sharp = true;
                AndroidPropertiesIg.SharpAxes = new[]
                {
                new SharpAxis(Vector2.down, 0.0f, 0.4f, false, true),
            };
                Voidcomponent.Properties = AndroidPropertiesIg;
            }
        }
        private void Lodged(Stabbing stabbing)
        {
            if (stabbing.victim.GetComponent<LimbBehaviour>() != null)
            {
                var voidlimb = stabbing.victim.GetComponent<LimbBehaviour>();
                voidlimb.BreakingThreshold = -100000f;
                voidlimb.transform.SendMessage("Break", SendMessageOptions.DontRequireReceiver);
            }
        }
        private void OnDisable()
        {
            this.gameObject.SetActive(true);
            GetComponent<VoidHandBehaviour>().enabled = true;
        }
    }
    public class VoidDroolingBehaviour : MonoBehaviour
    {
        public ParticleSystem ParticleSystem;
        public LimbBehaviour LimbBehaviour;
        private ParticleSystem.EmissionModule emission;
        public LayerMask CanSee;
        private int step;
        private bool isAlive;
        public GameObject Projectile;
        public float Range;
        public float Force;
        private static readonly Collider2D[] buffer = new Collider2D[32];
        private void Start()
        {
            this.ParticleSystem = this.gameObject.GetOrAddComponent<ParticleSystem>();
            this.emission = this.ParticleSystem.emission;
        }
        private void FixedUpdate()
        {
            ++this.step;
            if (this.step <= 30)
                return;
            this.isAlive = this.LimbBehaviour.Person.IsAlive();
            if (!this.isAlive)
                return;
            this.AttackNearby();
        }
        private void AttackNearby()
        {
            this.step = 0;
            int maxExclusive = Physics2D.OverlapCircleNonAlloc((Vector2)this.transform.position, this.Range, VoidDroolingBehaviour.buffer, (int)this.CanSee);
            if (maxExclusive == 0)
                return;
            Collider2D collider2D = VoidDroolingBehaviour.buffer[UnityEngine.Random.Range(0, maxExclusive)];
            AliveBehaviour aliveBehaviour;
            if (!AliveBehaviour.AliveByTransform.TryGetValue(collider2D.transform.root, out aliveBehaviour) || aliveBehaviour.transform.root.name == this.transform.root.name || !aliveBehaviour.IsAlive())
                return;
            Vector3 vector3 = this.transform.position - collider2D.transform.position;
            RaycastHit2D laserHit = Physics2D.Raycast((Vector2)collider2D.transform.position, (Vector2)vector3, this.Range, this.CanSee);
            if (!(bool)(UnityEngine.Object)laserHit.collider)
                return;
            Debug.DrawLine(this.transform.position, collider2D.transform.position);
            this.LimbBehaviour.Person.Wince(15f);
            this.Fire(-vector3.normalized, vector3.magnitude * this.Force);
        }
        private void Fire(Vector3 direction, float force)
        {
            GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.Projectile, this.transform.position, Quaternion.identity);
            gameObject.GetComponent<Rigidbody2D>().AddForce((Vector2)(direction * force), ForceMode2D.Impulse);
            foreach (Collider2D componentsInChild in this.transform.root.GetComponentsInChildren<Collider2D>())
                IgnoreCollisionStackController.IgnoreCollisionSubstituteMethod(gameObject.GetComponent<Collider2D>(), componentsInChild);
            var main = gameObject.GetComponent<ParticleSystem>().main;
            main.startColor = new Color(0f, 0f, 0f);
            var main1 = gameObject.GetComponentInChildren<ParticleSystem>().main;
            main1.startColor = new Color(0f, 0f, 0f);
            gameObject.GetComponent<GorseProjectileBehaviour>().enabled = false;
            Destroy(gameObject.GetComponent<GorseProjectileBehaviour>());
            gameObject.AddComponent<VoidProjectileBehaviour>();
        }
    }
    public class OLDVoidDroolingBehaviour : MonoBehaviour
    {
        public ParticleSystem ParticleSystem;
        public LimbBehaviour LimbBehaviour;
        private ParticleSystem.EmissionModule emission;
        public LayerMask CanSee;
        private int step;
        private bool isAlive;
        public GameObject Projectile;
        public float Range;
        public float Force;
        private static readonly Collider2D[] buffer = new Collider2D[32];
        private void Start()
        {
            this.ParticleSystem = this.gameObject.GetOrAddComponent<ParticleSystem>();
            this.emission = this.ParticleSystem.emission;
        }
        private void FixedUpdate()
        {
            ++this.step;
            if (this.step <= 30)
                return;
            this.isAlive = this.LimbBehaviour.Person.IsAlive();
            if (!this.isAlive)
                return;
            this.AttackNearby();
        }
        private void AttackNearby()
        {
            this.step = 0;
            int maxExclusive = Physics2D.OverlapCircleNonAlloc((Vector2)this.transform.position, this.Range, OLDVoidDroolingBehaviour.buffer, (int)this.CanSee);
            if (maxExclusive == 0)
                return;
            Collider2D collider2D = OLDVoidDroolingBehaviour.buffer[UnityEngine.Random.Range(0, maxExclusive)];
            AliveBehaviour aliveBehaviour;
            if (!AliveBehaviour.AliveByTransform.TryGetValue(collider2D.transform.root, out aliveBehaviour) || aliveBehaviour.transform.root.name == this.transform.root.name || !aliveBehaviour.IsAlive())
                return;
            Vector3 vector3 = this.transform.position - collider2D.transform.position;
            RaycastHit2D laserHit = Physics2D.Raycast((Vector2)collider2D.transform.position, (Vector2)vector3, this.Range, this.CanSee);
            if (!(bool)(UnityEngine.Object)laserHit.collider)
                return;
            Debug.DrawLine(this.transform.position, collider2D.transform.position);
            this.LimbBehaviour.Person.Wince(15f);
            this.Fire(-vector3.normalized, vector3.magnitude * this.Force);
        }
        private void Fire(Vector3 direction, float force)
        {
            GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.Projectile, this.transform.position, Quaternion.identity);
            gameObject.GetComponent<Rigidbody2D>().AddForce((Vector2)(direction * force), ForceMode2D.Impulse);
            foreach (Collider2D componentsInChild in this.transform.root.GetComponentsInChildren<Collider2D>())
                IgnoreCollisionStackController.IgnoreCollisionSubstituteMethod(gameObject.GetComponent<Collider2D>(), componentsInChild);
            var main = gameObject.GetComponent<ParticleSystem>().main;
            main.startColor = new Color(0f, 0f, 0f);
            var main1 = gameObject.GetComponentInChildren<ParticleSystem>().main;
            main1.startColor = new Color(0f, 0f, 0f);
            gameObject.GetComponent<GorseProjectileBehaviour>().enabled = false;
            Destroy(gameObject.GetComponent<GorseProjectileBehaviour>());
            gameObject.AddComponent<OLDVoidProjectileBehaviour>();
        }
    }
    public class OLDVoidProjectileBehaviour : MonoBehaviour
    {
        public float Damage = 25f;
        public Rigidbody2D Rigidbody2D;
        private void OnCollisionEnter2D(Collision2D Voidcollision)
        {
            LimbBehaviour Voidcomponent;
            if ((bool)(UnityEngine.Object)Voidcollision.transform && Voidcollision.transform.TryGetComponent<LimbBehaviour>(out Voidcomponent) && Voidcomponent.BloodLiquidType != "Nothing")
            {
                Voidcomponent.Wince(this.Damage);
                Voidcomponent.Damage(this.Damage);
                double num = (double)Voidcomponent.CirculationBehaviour.AddLiquid(Liquid.GetLiquid("OLD Nothing"), 25f);
                if (Voidcomponent.NodeBehaviour.IsConnectedToRoot)
                    Voidcomponent.Person.AddPain(50f);
            }
            if (Voidcollision.gameObject.GetComponent<DamagableMachineryBehaviour>() != null)
            {
                if (Voidcollision.gameObject.GetComponent<DamagableMachineryBehaviour>().Destroyed == false)
                {
                    Voidcollision.gameObject.GetComponent<DamagableMachineryBehaviour>().Indestructible = false;
                    Voidcollision.gameObject.GetComponent<DamagableMachineryBehaviour>().BreakPermanently();
                }
            }
            UnityEngine.Object.Destroy((UnityEngine.Object)this.gameObject);
        }
    }
    public class OLDVoidShooter : MonoBehaviour
    {
        public Vector2 barrelPosition = new Vector2(0.2f, 0.08f);
        public Vector2 barrelDirection = new Vector2(0.5f, 0f);
        public AudioClip[] audioClips = new AudioClip[0];
        public void ShootAcid(Vector3 direction, float force, Vector3 pos)
        {
            var project = ModAPI.FindSpawnable("Gorse").Prefab.GetComponentInChildren<GorseDroolingBehaviour>();
            GameObject Void = UnityEngine.Object.Instantiate<GameObject>(project.Projectile, pos, Quaternion.identity);
            Void.GetComponent<Rigidbody2D>().AddForce(direction * force * 0.6f, ForceMode2D.Impulse);
            Void.GetComponent<Rigidbody2D>().gravityScale = 0.75f;
            Void.GetComponent<Rigidbody2D>().simulated = true;
            Void.GetComponent<ParticleSystem>().startColor = new Vector4(0f, 0f, 0f, 1f);
            Void.GetComponentInChildren<SpriteRenderer>().color = new Vector4(0f, 0f, 0f, 1f);
            Destroy(Void.GetComponent<GorseProjectileBehaviour>());
            Void.AddComponent<OLDVoidProjectileBehaviour>();
            AudioSource.PlayClipAtPoint(project.FireClip[0], pos, 2.5f);
            Physics2D.IgnoreCollision(gameObject.GetComponent<Collider2D>(), Void.GetComponent<Collider2D>());
            NoCollide noCollide = Void.AddComponent<NoCollide>();
            noCollide.NoCollideSetA = gameObject.transform.root.GetComponentsInChildren<Collider2D>();
            noCollide.NoCollideSetB = Void.GetComponents<Collider2D>();
        }
        public Vector2 BarrelDirection
        {
            get
            {
                return transform.TransformDirection((barrelDirection.x) * transform.localScale.x, (barrelDirection.y), transform.localPosition.z);
            }
        }
        void Awake()
        {
            if (this.gameObject.GetComponent<AudioSource>() == null)
            {
                this.gameObject.AddComponent<AudioSource>();
            }
        }
        private float t = 0;
        private void UseContinuous()
        {
            t += Time.deltaTime;
            if (t > Mathf.Max(0.05f, 0.2f / Mathf.Clamp(gameObject.GetComponent<PhysicalBehaviour>().Charge * 0.1f, 1f, 8f)))
            {
                t = 0f;
                Shoot();
            }
        }
        void Shoot()
        {
            ShootAcid(BarrelDirection, 5f, gameObject.transform.position);
        }
        private void OnDisable()
        {
            this.gameObject.SetActive(true);
            GetComponent<VoidShooter>().enabled = true;
        }
    }
}

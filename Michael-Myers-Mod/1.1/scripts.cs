using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Events;
using System.Linq;
using UnityEngine.SceneManagement;
using Utility01;

namespace MichaelMyersMod
{
    public static class MichaelMyersMod
    {
        public static void OnLoad()
        {
            Utility.ModMetaCache();
            Utility.DoOnce("071023012", () =>
            {
                var dialog = (DialogBox)null;
                dialog = DialogBoxManager.Dialog(Utility.GetTranslatedString("<size=200%>Michael Myers Mod<size=100%>\nI recommend to see the guide on how to use it", "<size=200%>Michael Myers Mod<size=100%>\nРекомендую посмотреть гайд как использовать мод"), new DialogButton[]
                {
                new DialogButton("Watch Guide", false, () => Utility.OpenLink("https://youtu.be/zp3sLhk804w")),
                new DialogButton("Discord Server", false, () => Utility.OpenLink("https://discord.gg/tUvF8jmbWm")),
                new DialogButton("Patreon/Boosty", false, () => Utility.OpenLink("https://01studio.ru/donate")),
                new DialogButton("Close", true),
                });
            });
        }
        public static void Main()
        {
            Utility.Tag = " [MyersMod]";
            Utility.GlobalRegister(new Modification[]
            {
                Utility.CreateModification<PersonBehaviour>(ModAPI.FindSpawnable("Human"), ModAPI.LoadSprite("Thumbs/young.png"), ModAPI.FindCategory("Entities"), "Michael Myers Young", "", "", (person) =>
                {
                    person.SetBodyTextures(person.gameObject.transform.localScale.x > 0 ? ModAPI.LoadTexture("Sprites/skin layer 1.png") : ModAPI.LoadTexture("Sprites/skin layer.png"));
                    person.Limbs[(int)Utility.LimbIdFromName.LowerArm].PhysicalBehaviour.CreateBurnableSpriteObject(ModAPI.LoadSprite("Sprites/lower arm.png"));
                    person.Limbs[(int)Utility.LimbIdFromName.LowerArmFront].PhysicalBehaviour.CreateBurnableSpriteObject(ModAPI.LoadSprite("Sprites/lower arm.png"));
                    person.Limbs[(int)Utility.LimbIdFromName.UpperArm].PhysicalBehaviour.CreateBurnableSpriteObject(ModAPI.LoadSprite("Sprites/upper arm.png"));
                    person.Limbs[(int)Utility.LimbIdFromName.UpperArmFront].PhysicalBehaviour.CreateBurnableSpriteObject(ModAPI.LoadSprite("Sprites/upper arm.png"));
                    person.Limbs[(int)Utility.LimbIdFromName.UpperBody].PhysicalBehaviour.CreateBurnableSpriteObject(ModAPI.LoadSprite("Sprites/upper body.png"));
                    person.gameObject.OnlyOneTimeAction(() =>
                    {
                        person.gameObject.transform.localScale *= 0.7f;
                        foreach (var limb in person.Limbs)
                        {
                            limb.DiscomfortingHeatTemperature *= 10;
                            limb.BreakingThreshold *= 5;
                            limb.InitialHealth *= 10;
                            limb.Health = limb.InitialHealth;
                            limb.RegenerationSpeed *= 50f;
                            limb.BaseStrength *= 2;
                            limb.PhysicalBehaviour.TrueInitialMass *= 10f;
                            limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                            limb.IsAndroid = true;
                        }
                    });
                    person.gameObject.GetOrAddComponent<MichaelMyersBehaviour>();
                }),
                Utility.CreateModification<PersonBehaviour>(ModAPI.FindSpawnable("Human"), ModAPI.LoadSprite("Thumbs/old.png"), ModAPI.FindCategory("Entities"), "Michael Myers 78", "", "", (person) =>
                {
                    person.SetBodyTextures(person.gameObject.transform.localScale.x > 0 ? ModAPI.LoadTexture("Sprites/skin layer2.png") : ModAPI.LoadTexture("Sprites/skin layer21.png"));
                    person.gameObject.OnlyOneTimeAction(() =>
                    {
                        foreach (var limb in person.Limbs)
                        {
                            limb.DiscomfortingHeatTemperature *= 10;
                            limb.BreakingThreshold *= 5;
                            limb.InitialHealth *= 10;
                            limb.Health = limb.InitialHealth;
                            limb.RegenerationSpeed *= 50f;
                            limb.BaseStrength *= 2;
                            limb.PhysicalBehaviour.TrueInitialMass *= 10f;
                            limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                            limb.IsAndroid = true;
                        }
                    });
                    person.gameObject.GetOrAddComponent<MichaelMyersBehaviour>();
                }),
                Utility.CreateModification(ModAPI.FindSpawnable("Knife"), ModAPI.LoadSprite("Thumbs/knife.png"), ModAPI.FindCategory("Melee"), "Michael Myers Knife", "", "", (gameObject) =>
                {
                    gameObject.SetSprite(ModAPI.LoadSprite("Sprites/knife.png"), true, "Background", -1);
                    gameObject.RecreateBoxCollider();
                    var stabberFixer = gameObject.GetOrAddComponent<StabberFixer>();
                }),
                Utility.CreateModification(ModAPI.FindSpawnable("Insulator"), ModAPI.LoadSprite("Thumbs/mask.png"), ModAPI.FindCategory("Misc."), "Michael Myers Mask", "", "", (gameObject) =>
                {
                    gameObject.SetSprite(ModAPI.LoadSprite("Sprites/mask.png"), false);
                    var box = gameObject.RecreateBoxCollider();
                    box.size = new Vector2(0.3f, 0.3f);
                    gameObject.GetOrAddComponent<MaskMichaelMyersingBehaviour>();
                    gameObject.GetOrAddComponent<RandomSpriteBehaviour>().sprites = new Sprite[] { ModAPI.LoadSprite("Sprites/mask.png"), ModAPI.LoadSprite("Sprites/mask2.png") };
                }),
            });
        }
        public class MichaelMyersBehaviour : MonoBehaviour
        {
            public PersonBehaviour personBehaviour;
            public RepeatInvoker repeatInvoker;
            private void Start()
            {
                personBehaviour = gameObject.GetComponent<PersonBehaviour>();
                repeatInvoker = gameObject.AddComponent<RepeatInvoker>();
                repeatInvoker.targetTime = 0.5f;
                repeatInvoker.timeType = RepeatInvoker.TimeType.scaled;
                repeatInvoker.onInvoke.AddListener(() => Heal());
            }
            public void Heal()
            {
                if (!personBehaviour) return;
                if (!personBehaviour.IsAlive()) return;
                if (personBehaviour.Limbs[0].Health < personBehaviour.Limbs[0].InitialHealth * 0.4f) return;

                personBehaviour.ShockLevel = 0;
                personBehaviour.PainLevel = 0;
                personBehaviour.Consciousness = 1;
                foreach (var limb in personBehaviour.Limbs)
                {
                    limb.Numbness = 0;
                    limb.CirculationBehaviour.HealBleeding();
                    limb.Health = Mathf.Clamp(limb.Health * 1.05f, float.MinValue, limb.InitialHealth);
                    limb.CirculationBehaviour.AddLiquid(limb.GetOriginalBloodType(), Mathf.Max(0f, 1f - limb.CirculationBehaviour.GetAmount(limb.GetOriginalBloodType())));
                    limb.CirculationBehaviour.IsPump = limb.CirculationBehaviour.WasInitiallyPumping;
                    limb.HealBone();
                }
            }
            public void HealWounds()
            {
                if (!personBehaviour) return;
                if (!personBehaviour.IsAlive()) return;
                if (personBehaviour.Limbs[0].Health < personBehaviour.Limbs[0].InitialHealth * 0.4f) return;

                float factor = Mathf.Pow(0.9f, Time.deltaTime);
                foreach (var limb in personBehaviour.Limbs)
                {
                    for (int i = 0; i < limb.SkinMaterialHandler.damagePoints.Length; i++)
                    {
                        Vector4[] damagePoints = limb.SkinMaterialHandler.damagePoints;
                        int num = i;
                        damagePoints[num].z = damagePoints[num].z * factor;
                    }
                    limb.SkinMaterialHandler.Sync();
                }
            }
            public void Update()
            {
                HealWounds();
            }
        }
        public class MaskMichaelMyersingBehaviour : AttachmentAttribute
        {
            public bool facticalAttached = false;
            public RepeatInvoker repeatInvoker;
            private void Awake()
            {
                limbClassification = LimbClassification.Head;
                attributeName = "Myers Mask";
                repeatInvoker = gameObject.AddComponent<RepeatInvoker>();
                repeatInvoker.targetTime = 0.5f;
                repeatInvoker.timeType = RepeatInvoker.TimeType.scaled;
                repeatInvoker.onInvoke.AddListener(() => Heal());
            }
            public void Heal()
            {
                if (!personBehaviour) return;
                if (!personBehaviour.IsAlive()) return;
                if (personBehaviour.gameObject.name.Contains("[MyersMod]")) return;
                if (personBehaviour.Limbs[0].Health < personBehaviour.Limbs[0].InitialHealth * 0.4f) return;

                personBehaviour.ShockLevel = 0;
                personBehaviour.PainLevel = 0;
                personBehaviour.Consciousness = 1;
                foreach (var limb in personBehaviour.Limbs)
                {
                    limb.Numbness = 0;
                    limb.CirculationBehaviour.HealBleeding();
                    limb.Health = Mathf.Clamp(limb.Health * 1.05f, float.MinValue, limb.InitialHealth);
                    limb.CirculationBehaviour.AddLiquid(limb.GetOriginalBloodType(), Mathf.Max(0f, 1f - limb.CirculationBehaviour.GetAmount(limb.GetOriginalBloodType())));
                    limb.CirculationBehaviour.IsPump = limb.CirculationBehaviour.WasInitiallyPumping;
                    limb.HealBone();
                }
            }
            public void HealWounds()
            {
                if (!personBehaviour) return;
                if (!personBehaviour.IsAlive()) return;
                if (personBehaviour.gameObject.name.Contains("[MyersMod]")) return;
                if (personBehaviour.Limbs[0].Health < personBehaviour.Limbs[0].InitialHealth * 0.4f) return;

                float factor = Mathf.Pow(0.9f, Time.deltaTime);
                foreach (var limb in personBehaviour.Limbs)
                {
                    for (int i = 0; i < limb.SkinMaterialHandler.damagePoints.Length; i++)
                    {
                        Vector4[] damagePoints = limb.SkinMaterialHandler.damagePoints;
                        int num = i;
                        damagePoints[num].z = damagePoints[num].z * factor;
                    }
                    limb.SkinMaterialHandler.Sync();
                }
            }
            public void Update()
            {
                HealWounds();
            }
            public override void OnInitialized()
            {
            }
            public override void OnAttach()
            {
                if (!facticalAttached)
                {
                    if (!personBehaviour.gameObject.name.Contains("[MyersMod]")) Effect();
                }
                facticalAttached = true;
            }
            public override void OnDetach()
            {
                try
                {
                    if (!personBehaviour.gameObject.name.Contains("[MyersMod]")) Deffect();
                    facticalAttached = false;
                }
                catch { }
            }
            public void Effect()
            {
                foreach (var limb in personBehaviour.Limbs)
                {
                    limb.DiscomfortingHeatTemperature *= 10;
                    limb.BreakingThreshold *= 5;
                    limb.InitialHealth *= 10;
                    limb.Health = limb.InitialHealth;
                    limb.RegenerationSpeed *= 50f;
                    limb.BaseStrength *= 2;
                    limb.PhysicalBehaviour.TrueInitialMass *= 10f;
                    limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                    limb.IsAndroid = true;
                }
            }
            public void Deffect()
            {
                foreach (var limb in personBehaviour.Limbs)
                {
                    limb.DiscomfortingHeatTemperature /= 10;
                    limb.BreakingThreshold /= 5;
                    limb.InitialHealth /= 10;
                    limb.Health = limb.InitialHealth;
                    limb.RegenerationSpeed /= 50f;
                    limb.BaseStrength /= 2;
                    limb.PhysicalBehaviour.TrueInitialMass /= 10f;
                    limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                    limb.IsAndroid = false;
                }
            }
        }
    }
}

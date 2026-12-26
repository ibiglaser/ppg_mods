using System;
using System.Collections.Generic;
using UnityEngine;
using System.Reflection;
using System.Collections;
using System.Linq;
using Utility01;


namespace AttackTitans
{
    public class Mod
    {
        public static GameObject femaleTitan_boob;
        public static void LoadUnity2D()
        {
            var director = Type.GetType("System.IO.Directory, mscorlib");
            string[] files = (string[])director.GetMethod("GetFiles", new[] { typeof(string) }).Invoke(null, new object[] { Utility.modPath + "\\Unity2D" });
            foreach (var file in files)
            {
                Debug.Log(file);
                AssHelper.Load(file);
            }
        }
        public static void InitAssets()
        {
            var bundle = AssetBundleExtractor.LoadFromFile(Utility.modPath + "\\boob");
            femaleTitan_boob = AssetBundleExtractor.LoadFromBundle<GameObject>(bundle, "femaleTitan_boob");
            femaleTitan_boob.layer = 9;
            var bounceSfx = Utility.LoadSound("bounce.wav");
            var boobProperties = UnityEngine.Object.Instantiate(ModAPI.FindPhysicalProperties("Human"));
            boobProperties.StabSound = new AudioClip[] { bounceSfx };
            boobProperties.Softness = 1;
            boobProperties.ShotImpact = null;
            boobProperties.Flammability = 0;
            for (int i = 0; i < femaleTitan_boob.transform.childCount; i++)
            {
                var bone = femaleTitan_boob.transform.GetChild(i);
                bone.gameObject.AddComponent<SpriteRenderer>();
                bone.gameObject.layer = 9;
                var bonePhys = bone.gameObject.GetOrAddComponent<PhysicalBehaviour>();
                bonePhys.HasOutline = false;
                bonePhys.ShowOutline = false;
                bonePhys.Properties = boobProperties;
                bonePhys.SpawnSpawnParticles = false;
                bonePhys.DisplayBloodDecals = false;
                bonePhys.OverrideShotSounds = Array.Empty<AudioClip>();
                bonePhys.OverrideImpactSounds = Array.Empty<AudioClip>();
            }
        }
        public static void OnLoad()
        {
            Utility.ModMetaCache();
            Utility.DoOnce("AttackUpd2", () => ShowGuideDialog2());
            if (PlayerPrefs.GetInt("AttackUpd2", 0) == 1)
            {
                Utility.DoOnce("AttackUpd3", () => ShowGuideDialog3());
            }
            LoadUnity2D();
            InitAssets();
            var beastSound = Utility.LoadSound("Sounds/beast.mp3");

            AttackTitanSystem2.RegisterUniquieTitan(new UniqueTitan("Attack Titan", 7.5f, ModAPI.LoadTexture("Sprites/11.png"), ModAPI.LoadTexture("Sprites/12.png"),
                (phys) =>
                {
                    Debug.Log("onArmUsedContinuously");
                },
                (phys) =>
                {
                    Debug.Log("onArmUse");
                },
                (person) =>
                {
                    Debug.Log("aftermorph");
                    person.gameObject.AddComponent<PoseFixer>();
                    foreach (var limb in person.Limbs)
                    {
                        limb.PhysicalBehaviour.TrueInitialMass = 20f;
                        limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                        limb.BaseStrength = 2100f;
                        limb.ImpactDamageMultiplier = 0.0f;
                        limb.FakeUprightForce = 0.0011f;
                        limb.StrengthMultipliers = new float[] { 4 };
                        limb.VitalParts = new Bounds[] { };
                        limb.Vitality = 0;
                        limb.BreakingThreshold = 60000f;
                        limb.SkinMaterialHandler.intensityMultiplier = 0.01f;
                        limb.IsAndroid = true;
                        limb.RegenerationSpeed *= 100f;
                        limb.ImpactPainMultiplier *= 0.01f;
                        limb.InitialHealth *= 100000f;
                        limb.Health = limb.InitialHealth;
                    }
                    foreach (var limb in new LimbBehaviour[] { person.Limbs[7], person.Limbs[4] })
                    {
                        limb.FakeUprightForce = 0.002f;
                    }
                    foreach (var limb in new LimbBehaviour[] { person.Limbs[9], person.Limbs[6] })
                    {
                        limb.BaseStrength = 300f;
                    }
                    var notForceLimbs = person.Limbs.Where(limb => limb.RoughClassification == LimbBehaviour.BodyPart.Arms).ToList();
                    foreach (var limb in notForceLimbs)
                    {
                        limb.FakeUprightForce = 0;
                        limb.BaseStrength = 0;
                    }
                    var steelArmSprite = Utility.LoadSprite("Sprites/13.png");
                    foreach (var armLimb in new LimbBehaviour[] { person.Limbs[11], person.Limbs[13] })
                    {
                        var steelArm = Utility.CreateChildObject("steelArm", armLimb.transform);
                        var steelArmSpriteRenderer = steelArm.GetOrAddComponent<SpriteRenderer>();
                        steelArmSpriteRenderer.sprite = steelArmSprite;
                        var armSpriteRenderer = armLimb.GetComponent<SpriteRenderer>();
                        steelArmSpriteRenderer.sortingLayerName = armSpriteRenderer.sortingLayerName;
                        steelArmSpriteRenderer.sortingOrder = armSpriteRenderer.sortingOrder + 1;
                        Utility.SetPositionWithOffSet(steelArm.transform, armLimb.transform);
                        var attackTitanArm = steelArm.GetOrAddComponent<AttackTitanArm>();
                        attackTitanArm.person = person;
                    }
                }, null, 18
            ));
            AttackTitanSystem2.RegisterUniquieTitan(new UniqueTitan("War Hammer Titan", 7.5f, ModAPI.LoadTexture("Sprites/31.png"), ModAPI.LoadTexture("Sprites/32.png"),
                (phys) =>
                {
                    Debug.Log("onArmUsedContinuously");
                },
                (phys) =>
                {
                    Debug.Log("onArmUse");
                },
                (person) =>
                {
                    Debug.Log("aftermorph");
                    person.gameObject.AddComponent<PoseFixer>();
                    foreach (var limb in person.Limbs)
                    {
                        limb.PhysicalBehaviour.TrueInitialMass = 20f;
                        limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                        limb.BaseStrength = 2100f;
                        limb.ImpactDamageMultiplier = 0.0f;
                        limb.FakeUprightForce = 0.0011f;
                        limb.StrengthMultipliers = new float[] { 4 };
                        limb.VitalParts = new Bounds[] { };
                        limb.Vitality = 0;
                        limb.BreakingThreshold = 60000f;
                        limb.SkinMaterialHandler.intensityMultiplier = 0.01f;
                        limb.IsAndroid = true;
                        limb.RegenerationSpeed *= 100f;
                        limb.ImpactPainMultiplier *= 0.01f;
                        limb.InitialHealth *= 100000f;
                        limb.Health = limb.InitialHealth;
                    }
                    foreach (var limb in new LimbBehaviour[] { person.Limbs[7], person.Limbs[4] })
                    {
                        limb.FakeUprightForce = 0.002f;
                    }
                    foreach (var limb in new LimbBehaviour[] { person.Limbs[9], person.Limbs[6] })
                    {
                        limb.BaseStrength = 300f;
                    }
                    var notForceLimbs = person.Limbs.Where(limb => limb.RoughClassification == LimbBehaviour.BodyPart.Arms).ToList();
                    foreach (var limb in notForceLimbs)
                    {
                        limb.FakeUprightForce = 0;
                        limb.BaseStrength = 0;
                    }
                    var arms = new LimbBehaviour[] { person.Limbs[11], person.Limbs[13] };
                    var warHammerArm = arms[0].gameObject.GetOrAddComponent<WarHammerArm>();
                    warHammerArm.titan = person.gameObject.GetComponent<Titan>();
                }, null, 10
            ));
            var armoredTitan = new UniqueTitan("Armored Titan", 7.5f, ModAPI.LoadTexture("Sprites/21.png"), ModAPI.LoadTexture("Sprites/22.png"),
                (phys) =>
                {
                    Debug.Log("onArmUsedContinuously");
                },
                (phys) =>
                {
                    Debug.Log("onArmUse");
                },
                (person) =>
                {
                    Debug.Log("aftermorph");
                    person.gameObject.AddComponent<PoseFixer>();

                    var simpleArmoredLimbs = person.Limbs.Where(limb => limb != person.Limbs[1]);
                    PhysicalProperties armor = ModAPI.FindPhysicalProperties("AndroidArmour");
                    foreach (var limb in simpleArmoredLimbs)
                    {
                        limb.PhysicalBehaviour.Properties = armor;
                    }
                    var upperBodyTransform = person.Limbs[1].transform;
                    var upperBodyArmor = Utility.CreateChildObject("upperBodyArmor", upperBodyTransform);
                    upperBodyArmor.SetSprite(Utility.LoadSprite("Sprites/23.png", false, FilterMode.Point, 1750));
                    upperBodyArmor.layer = LayerMask.NameToLayer("Objects");
                    var upperBodyArmorRb = upperBodyArmor.AddComponent<Rigidbody2D>();
                    PhysicalBehaviour physicalBehaviour = upperBodyArmor.AddComponent<PhysicalBehaviour>();
                    physicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Metal");
                    physicalBehaviour.SpawnSpawnParticles = false;
                    upperBodyArmor.AddComponent<AudioSourceTimeScaleBehaviour>();
                    physicalBehaviour.OverrideShotSounds = Array.Empty<AudioClip>();
                    physicalBehaviour.OverrideImpactSounds = Array.Empty<AudioClip>();
                    physicalBehaviour.Selectable = false;
                    upperBodyArmor.GetOrAddComponent<Undraggable>();
                    upperBodyArmor.transform.localScale = upperBodyArmor.transform.GetLocalScale(upperBodyTransform.lossyScale);
                    Utility.SetPositionWithOffSet(upperBodyArmor.transform, upperBodyTransform);
                    var upperBodyArmorJoint = upperBodyArmor.GetOrAddComponent<FixedJoint2D>();
                    upperBodyArmorJoint.connectedBody = upperBodyTransform.gameObject.GetComponent<Rigidbody2D>();
                    upperBodyArmorRb.gravityScale = 0;
                    upperBodyArmor.SetSprite(null, false);
                    upperBodyTransform.gameObject.GetComponent<BoxCollider2D>().size *= 0.8f;
                    upperBodyArmorRb.mass = 10000f;

                    foreach (var limb in person.Limbs)
                    {
                        limb.PhysicalBehaviour.TrueInitialMass = 20f;
                        limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                        limb.BaseStrength = 2100f;
                        limb.ImpactDamageMultiplier = 0.0f;
                        limb.FakeUprightForce = 0.0011f;
                        limb.StrengthMultipliers = new float[] { 4 };
                        limb.VitalParts = new Bounds[] { };
                        limb.Vitality = 0;
                        limb.BreakingThreshold = 60000f;
                        limb.SkinMaterialHandler.intensityMultiplier = 0.01f;
                        limb.IsAndroid = true;
                        limb.RegenerationSpeed *= 100f;
                        limb.ImpactPainMultiplier *= 0.01f;
                        limb.InitialHealth *= 100000f;
                        limb.Health = limb.InitialHealth;
                    }
                    foreach (var limb in new LimbBehaviour[] { person.Limbs[7], person.Limbs[4] })
                    {
                        limb.FakeUprightForce = 0.002f;
                    }
                    foreach (var limb in new LimbBehaviour[] { person.Limbs[9], person.Limbs[6] })
                    {
                        limb.BaseStrength = 300f;
                    }
                    var notForceLimbs = person.Limbs.Where(limb => limb.RoughClassification == LimbBehaviour.BodyPart.Arms).ToList();
                    foreach (var limb in notForceLimbs)
                    {
                        limb.FakeUprightForce = 0;
                        limb.BaseStrength = 0;
                    }
                    person.gameObject.NoChildCollide();
                }, null, 15
            );
            armoredTitan.onDemorph = (person) =>
            {
                try
                {
                    person.Limbs[1].transform.Find("upperBodyArmor").gameObject.layer = 10;
                }
                catch { }
            };
            AttackTitanSystem2.RegisterUniquieTitan(armoredTitan);
            AttackTitanSystem2.RegisterUniquieTitan(new UniqueTitan("Jaw Titan", 3.5f, ModAPI.LoadTexture("Sprites/41.png"), ModAPI.LoadTexture("Sprites/42.png"),
                (phys) =>
                {
                    Debug.Log("onArmUsedContinuously");
                },
                (phys) =>
                {
                    Debug.Log("onArmUse");
                },
                (person) =>
                {
                    Debug.Log("aftermorph");
                    person.gameObject.AddComponent<PoseFixer>();
                    foreach (var limb in person.Limbs)
                    {
                        limb.PhysicalBehaviour.TrueInitialMass = 5f;
                        limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                        limb.BaseStrength = 100f;
                        limb.ImpactDamageMultiplier = 0.0f;
                        limb.FakeUprightForce = 0.0011f;
                        limb.StrengthMultipliers = new float[] { 4 };
                        limb.VitalParts = new Bounds[] { };
                        limb.Vitality = 0;
                        limb.BreakingThreshold = 60000f;
                        limb.SkinMaterialHandler.intensityMultiplier = 0.01f;
                        limb.IsAndroid = true;
                        limb.RegenerationSpeed *= 100f;
                        limb.ImpactPainMultiplier *= 0.01f;
                        limb.InitialHealth *= 50000f;
                        limb.Health = limb.InitialHealth;
                    }
                    foreach (var limb in new LimbBehaviour[] { person.Limbs[7], person.Limbs[4] })
                    {
                        limb.FakeUprightForce = 0.002f;
                    }
                    foreach (var limb in new LimbBehaviour[] { person.Limbs[9], person.Limbs[6] })
                    {
                        limb.BaseStrength = 50f;
                    }
                    var notForceLimbs = person.Limbs.Where(limb => limb.RoughClassification == LimbBehaviour.BodyPart.Arms).ToList();
                    foreach (var limb in notForceLimbs)
                    {
                        limb.FakeUprightForce = 0;
                        limb.BaseStrength = 0;
                    }
                },
                (col) =>
                {
                    if (col.gameObject.TryGetComponent(out LimbBehaviour limbBehaviour))
                    {
                        if (AttackTitanSystem2.IsTitan(limbBehaviour.Person))
                        {
                            float rand = UnityEngine.Random.Range(0f, 1f);
                            Debug.Log(rand);
                            if (rand > 0.7f && limbBehaviour.Health <= 0)
                            {
                                Debug.Log("Slice");
                                if (limbBehaviour.HasJoint)
                                {
                                    limbBehaviour.BreakingThreshold = 0f;
                                    typeof(LimbBehaviour).GetMethod("ActOnImpact", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(limbBehaviour, new object[] { 1500f, limbBehaviour.transform.TransformPoint(limbBehaviour.Joint.anchor) });
                                }
                            }
                            else
                            {
                                limbBehaviour.Health -= UnityEngine.Random.Range(limbBehaviour.InitialHealth * 0.02f, limbBehaviour.InitialHealth * 0.1f);
                                limbBehaviour.SkinMaterialHandler.AddDamagePoint(DamageType.Stab, col.contacts[0].point, 100000f);
                            }
                        }
                    }
                }, 6
            ));
            var cartHeadSprites = new Sprite[] { ModAPI.LoadSprite("Sprites/511.png"), ModAPI.LoadSprite("Sprites/512.png"), ModAPI.LoadSprite("Sprites/513.png"), ModAPI.LoadSprite("Sprites/514.png"), ModAPI.LoadSprite("Sprites/515.png"), };
            var cartTitan = new UniqueTitan("Cart Titan", 3.5f, ModAPI.LoadTexture("Sprites/41.png"), ModAPI.LoadTexture("Sprites/42.png"),
                (phys) =>
                {
                    Debug.Log("onArmUsedContinuously");
                },
                (phys) =>
                {
                    Debug.Log("onArmUse");
                },
                (person) =>
                {
                    Debug.Log("aftermorph");
                    person.Limbs[0].PhysicalBehaviour.spriteRenderer.AdvancedSpriteChange(cartHeadSprites[0]);
                    person.Limbs[0].ChangeSpecificLimbSprite(cartHeadSprites[0], cartHeadSprites[2], cartHeadSprites[3], cartHeadSprites[4]);
                    Utility.InvokeAfterDelay(0.1f, () =>
                    {
                        if (person.Limbs[0].Joint != null)
                        {
                            Utility.InvokeOnStart(person.Limbs[0].gameObject, () =>
                            {
                                person.Limbs[0].Joint.autoConfigureConnectedAnchor = false;
                                person.Limbs[0].Joint.anchor = new Vector2(-0.3f, 0);
                                person.Limbs[0].Joint.connectedAnchor = new Vector2(-0.06f, 0.1f);
                            });
                        }
                        person.Limbs[1].gameObject.GetOrAddComponent<ForceAngle>().Setup(0, person.Limbs[2]);
                        person.Limbs[3].gameObject.GetOrAddComponent<ForceAngle>().Setup(0, person.Limbs[2]);
                        person.Limbs[0].gameObject.GetOrAddComponent<ForceAngle>().Setup(45, person.Limbs[1]);
                        person.Limbs[4].gameObject.GetOrAddComponent<ForceAngle>().Setup(50, person.Limbs[3]);
                        person.Limbs[7].gameObject.GetOrAddComponent<ForceAngle>().Setup(50, person.Limbs[3]);
                        person.Limbs[5].gameObject.GetOrAddComponent<ForceAngle>().Setup(-50, person.Limbs[4]);
                        person.Limbs[8].gameObject.GetOrAddComponent<ForceAngle>().Setup(-50, person.Limbs[7]);
                        person.Limbs[10].gameObject.GetOrAddComponent<ForceAngle>().Setup(50, person.Limbs[1]);
                        person.Limbs[12].gameObject.GetOrAddComponent<ForceAngle>().Setup(50, person.Limbs[1]);
                        person.Limbs[11].gameObject.GetOrAddComponent<ForceAngle>().Setup(50, person.Limbs[10]);
                        person.Limbs[13].gameObject.GetOrAddComponent<ForceAngle>().Setup(50, person.Limbs[12]);
                    });
                    person.gameObject.AddComponent<PoseFixer>();
                    foreach (var limb in person.Limbs)
                    {
                        limb.PhysicalBehaviour.TrueInitialMass = 5f;
                        limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                        limb.BaseStrength = 100f;
                        limb.ImpactDamageMultiplier = 0.0f;
                        limb.FakeUprightForce = 0;
                        limb.StrengthMultipliers = new float[] { 4 };
                        limb.VitalParts = new Bounds[] { };
                        limb.Vitality = 0;
                        limb.BreakingThreshold = 60000f;
                        limb.SkinMaterialHandler.intensityMultiplier = 0.01f;
                        limb.IsAndroid = true;
                        limb.RegenerationSpeed *= 100f;
                        limb.ImpactPainMultiplier *= 0.01f;
                        limb.InitialHealth *= 50000f;
                        limb.Health = limb.InitialHealth;
                    }
                    foreach (var limb in new LimbBehaviour[] { person.Limbs[7], person.Limbs[4] })
                    {
                        limb.FakeUprightForce = 0.002f;
                    }
                    foreach (var limb in new LimbBehaviour[] { person.Limbs[9], person.Limbs[6] })
                    {
                        limb.BaseStrength = 50f;
                    }
                    person.gameObject.NoChildCollide();
                    var pose = person.LinkedPoses[PoseState.Walking];
                    pose.AnimationSpeedMultiplier = -13f;
                    pose.DragInfluence = 0;
                    pose.ForceMultiplier = 2;
                    pose.Rigidity = 10;
                    pose.UprightForceMultiplier = 0;
                    person.Limbs[0].gameObject.GetComponent<Titan.Bite>().radiusFind = 0.3f;
                },
                (col) =>
                {
                }, 3
            );
            cartTitan.changeTextures = false;
            cartTitan.onBite2 = (person) =>
            {
                person.Limbs[0].ChangeSpecificLimbSprite(cartHeadSprites[1], cartHeadSprites[2], cartHeadSprites[3], cartHeadSprites[4]);
                Utility.InvokeAfterDelay(0.1f, () =>
                {
                    person.Limbs[0].ChangeSpecificLimbSprite(cartHeadSprites[0], cartHeadSprites[2], cartHeadSprites[3], cartHeadSprites[4]);
                });
            };
            AttackTitanSystem2.RegisterUniquieTitan(cartTitan);
            AttackTitanSystem2.RegisterUniquieTitan(new UniqueTitan("Beast Titan", 9, ModAPI.LoadTexture("Sprites/beast titan2.png"), ModAPI.LoadTexture("Sprites/beast titan.png"),
                (phys) =>
                {
                    Debug.Log("onArmUsedContinuously");
                },
                (phys) =>
                {
                    Debug.Log("onArmUse");
                },
                (person) =>
                {
                    Debug.Log("aftermorph");
                    person.gameObject.AddComponent<PoseFixer>();
                    person.Limbs[0].transform.CreateSpriteObject(new Vector3(0, -0.0286f, 0), Vector3.one, Utility.LoadSprite("Sprites/beast titan3.png"));
                    var roar = person.Limbs[0].gameObject.GetOrAddComponent<BeastTianRoar>();
                    roar.roar = beastSound;
                    person.gameObject.OnlyOneTimeAction(() =>
                    {
                        Transform LowerBody = person.transform.Find("Body").Find("LowerBody");
                        LowerBody.localScale = new Vector3(LowerBody.localScale.x * 1.1f, LowerBody.localScale.y, LowerBody.localScale.z);
                        Transform MiddleBody = person.transform.Find("Body").Find("MiddleBody");
                        MiddleBody.localScale = new Vector3(MiddleBody.localScale.x * 0.9f, MiddleBody.localScale.y, MiddleBody.localScale.z);
                        Transform UpperArmFront = person.transform.Find("FrontArm").Find("UpperArmFront");
                        UpperArmFront.localScale = new Vector3(UpperArmFront.localScale.x * 1.1f, UpperArmFront.localScale.y * 1.35f, UpperArmFront.localScale.z);
                        Transform LowerArmFront = person.transform.Find("FrontArm").Find("LowerArmFront");
                        LowerArmFront.localScale = new Vector3(LowerArmFront.localScale.x * 1.1f, LowerArmFront.localScale.y * 1.35f, LowerArmFront.localScale.z);
                        Transform UpperArm = person.transform.Find("BackArm").Find("UpperArm");
                        UpperArm.localScale = new Vector3(UpperArm.localScale.x * 1.1f, UpperArm.localScale.y * 1.35f, UpperArm.localScale.z);
                        Transform LowerArm = person.transform.Find("BackArm").Find("LowerArm");
                        LowerArm.localScale = new Vector3(LowerArm.localScale.x * 1.1f, LowerArm.localScale.y * 1.35f, LowerArm.localScale.z);
                    });
                    foreach (var limb in person.Limbs)
                    {
                        limb.PhysicalBehaviour.TrueInitialMass = 5f;
                        limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                        limb.BaseStrength = 100f;
                        limb.ImpactDamageMultiplier = 0.0f;
                        limb.FakeUprightForce = 0.0011f;
                        limb.StrengthMultipliers = new float[] { 4 };
                        limb.VitalParts = new Bounds[] { };
                        limb.Vitality = 0;
                        limb.BreakingThreshold = 60000f;
                        limb.SkinMaterialHandler.intensityMultiplier = 0.01f;
                        limb.IsAndroid = true;
                        limb.RegenerationSpeed *= 100f;
                        limb.ImpactPainMultiplier *= 0.01f;
                        limb.InitialHealth *= 100000f;
                        limb.Health = limb.InitialHealth;
                    }
                    foreach (var limb in new LimbBehaviour[] { person.Limbs[7], person.Limbs[4] })
                    {
                        limb.FakeUprightForce = 0.002f;
                    }
                    foreach (var limb in new LimbBehaviour[] { person.Limbs[9], person.Limbs[6] })
                    {
                        limb.BaseStrength = 400;
                    }
                    var notForceLimbs = person.Limbs.Where(limb => limb.RoughClassification == LimbBehaviour.BodyPart.Arms).ToList();
                    foreach (var limb in notForceLimbs)
                    {
                        limb.FakeUprightForce = 0;
                        limb.BaseStrength = 0;
                    }
                },
                null, 9
            ));
            AttackTitanSystem2.RegisterUniquieTitan(new UniqueTitan("Female Titan", 7, ModAPI.LoadTexture("Sprites/female titan2.png"), ModAPI.LoadTexture("Sprites/female titan.png"),
                (phys) =>
                {
                    Debug.Log("onArmUsedContinuously");
                },
                (phys) =>
                {
                    Debug.Log("onArmUse");
                },
                (person) =>
                {
                    Debug.Log("aftermorph");
                    person.gameObject.AddComponent<PoseFixer>();
                    person.gameObject.OnlyOneTimeAction(() =>
                    {
                        foreach (LimbBehaviour Limb in person.Limbs)
                        {
                            if (Limb.name.Contains("Head"))
                                Limb.transform.localScale = new Vector3(Limb.transform.localScale.x * 0.95f, Limb.transform.localScale.y, Limb.transform.localScale.z);
                        }
                    });
                    foreach (var limb in person.Limbs)
                    {
                        limb.PhysicalBehaviour.TrueInitialMass = 5f;
                        limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                        limb.BaseStrength = 100f;
                        limb.ImpactDamageMultiplier = 0.0f;
                        limb.FakeUprightForce = 0.0011f;
                        limb.StrengthMultipliers = new float[] { 4 };
                        limb.VitalParts = new Bounds[] { };
                        limb.Vitality = 0;
                        limb.BreakingThreshold = 60000f;
                        limb.SkinMaterialHandler.intensityMultiplier = 0.01f;
                        limb.IsAndroid = true;
                        limb.RegenerationSpeed *= 100f;
                        limb.ImpactPainMultiplier *= 0.01f;
                        limb.InitialHealth *= 80000f;
                        limb.Health = limb.InitialHealth;
                    }
                    foreach (var limb in new LimbBehaviour[] { person.Limbs[7], person.Limbs[4] })
                    {
                        limb.FakeUprightForce = 0.002f;
                    }
                    foreach (var limb in new LimbBehaviour[] { person.Limbs[9], person.Limbs[6] })
                    {
                        limb.BaseStrength = 300;
                    }
                    var notForceLimbs = person.Limbs.Where(limb => limb.RoughClassification == LimbBehaviour.BodyPart.Arms).ToList();
                    foreach (var limb in notForceLimbs)
                    {
                        limb.FakeUprightForce = 0;
                        limb.BaseStrength = 0;
                    }
                    var upperBody = person.Limbs[1];
                    var boob = UnityEngine.Object.Instantiate(femaleTitan_boob);
                    boob.transform.localScale = boob.transform.GetLocalScale(upperBody.transform.lossyScale * 0.32571428571f);
                    boob.transform.rotation = upperBody.transform.rotation;
                    var OldBone1Positiion = boob.transform.GetChild(0).position;
                    var NewBone1Position = upperBody.transform.TransformPoint(0.1436f, 0.0858f, 0);
                    var Offfcet = OldBone1Positiion - NewBone1Position;
                    boob.transform.GetChild(0).position = NewBone1Position;
                    for (int i = 1; i < boob.transform.childCount; i++)
                    {
                        boob.transform.GetChild(i).position -= Offfcet;
                    }
                    boob.transform.GetChild(0).gameObject.AddComponent<FixedJoint2D>().connectedBody = upperBody.PhysicalBehaviour.rigidbody;
                    boob.transform.GetChild(6).gameObject.AddComponent<FixedJoint2D>().connectedBody = upperBody.PhysicalBehaviour.rigidbody;
                    boob.transform.GetChild(7).gameObject.AddComponent<FixedJoint2D>().connectedBody = upperBody.PhysicalBehaviour.rigidbody;
                    boob.transform.GetChild(8).gameObject.AddComponent<FixedJoint2D>().connectedBody = upperBody.PhysicalBehaviour.rigidbody;
                    boob.transform.GetChild(9).gameObject.AddComponent<FixedJoint2D>().connectedBody = upperBody.PhysicalBehaviour.rigidbody;
                    for (int i = 0; i < boob.transform.childCount; i++)
                    {
                        var boneCollider = boob.transform.GetChild(i).gameObject.GetComponent<Collider2D>();
                        foreach (var limb in person.Limbs)
                        {
                            Physics2D.IgnoreCollision(boneCollider, limb.gameObject.GetComponent<Collider2D>());
                        }
                    }
                    foreach (SpringJoint2D Joint in UnityEngine.Object.FindObjectsOfType<SpringJoint2D>())
                    {
                        Joint.frequency = 35;
                        Joint.dampingRatio = 1;
                    }
                    boob.NoChildCollide();
                    var softBodyLimb = boob.AddComponent<SoftBodyLimb>();
                    softBodyLimb.referenceLimb = upperBody;
                    softBodyLimb.boneSprite = Utility.LoadSprite("Sprites/female_titanBoobBone.png").texture;
                    softBodyLimb.fleshSprite = Utility.LoadSprite("Sprites/female_titanBoobFlash.png").texture;
                    softBodyLimb.damageSprite = Utility.LoadSprite("Sprites/female_titanBoobDamage.png").texture;

                },
                null, 7
            ));
            AttackTitanSystem2.RegisterUniquieTitan(new UniqueTitan("Collosal Titan", 30, ModAPI.LoadTexture("Sprites/colossal titan2.png"), ModAPI.LoadTexture("Sprites/colossal titan.png"),
                (phys) =>
                {
                    Debug.Log("onArmUsedContinuously");
                },
                (phys) =>
                {
                    Debug.Log("onArmUse");
                },
                (person) =>
                {
                    Debug.Log("aftermorph");
                    person.gameObject.AddComponent<PoseFixer>();
                    person.gameObject.OnlyOneTimeAction(() =>
                    {
                        foreach (LimbBehaviour Limb in person.Limbs)
                        {
                            if (Limb.name.Contains("Arm"))
                                Limb.transform.localScale = new Vector3(Limb.transform.localScale.x * 0.85f, Limb.transform.localScale.y * 1.25f, Limb.transform.localScale.z);
                        }
                    });
                    foreach (var limb in person.Limbs)
                    {
                        limb.PhysicalBehaviour.TrueInitialMass = 6f;
                        limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                        limb.BaseStrength = 150f;
                        limb.ImpactDamageMultiplier = 0.0f;
                        limb.FakeUprightForce = 0.0011f;
                        limb.StrengthMultipliers = new float[] { 4 };
                        limb.VitalParts = new Bounds[] { };
                        limb.Vitality = 0;
                        limb.BreakingThreshold = 60000f;
                        limb.SkinMaterialHandler.intensityMultiplier = 0.01f;
                        limb.IsAndroid = true;
                        limb.RegenerationSpeed *= 100f;
                        limb.ImpactPainMultiplier *= 0.01f;
                        limb.InitialHealth *= 280000f;
                        limb.Health = limb.InitialHealth;
                    }
                    foreach (var limb in new LimbBehaviour[] { person.Limbs[7], person.Limbs[4] })
                    {
                        limb.FakeUprightForce = 0.002f;
                    }
                    foreach (var limb in new LimbBehaviour[] { person.Limbs[9], person.Limbs[6] })
                    {
                        limb.BaseStrength = 350f;
                    }
                    var notForceLimbs = person.Limbs.Where(limb => limb.RoughClassification == LimbBehaviour.BodyPart.Arms).ToList();
                    foreach (var limb in notForceLimbs)
                    {
                        limb.FakeUprightForce = 0;
                        limb.BaseStrength = 0;
                    }
                    person.gameObject.GetOrAddComponent<ColossalSmokeController>();
                    bool atomCreated = false;
                    var button = new ContextMenuButton(() => !atomCreated, "explodeAtom", "Create Explosion", "CreateExplosion", () =>
                    {
                        atomCreated = true;
                        Debug.Log("Atom Created");
                        ExplodeThing.CreateExplode(person.Limbs[0].transform.position, 1, 1, 980, 2500, person.Limbs.Select(limb => limb.gameObject.GetComponent<Collider2D>()).ToArray());
                    });
                    person.Limbs[0].PhysicalBehaviour.ContextMenuOptions.Buttons.Add(button);
                    Utility.InvokeAfterDelay(1, () => person.Limbs[0].PhysicalBehaviour.ContextMenuOptions.Buttons.Remove(button));

                },
                null, 30
            ));
            AttackTitanSystem2.RegisterUniquieTitan(new UniqueTitan("Founder Titan", 120, ModAPI.LoadTexture("Sprites/founder/skin layer.png"), ModAPI.LoadTexture("Sprites/founder/skin layer 1.png"),
                (phys) =>
                {
                    Debug.Log("onArmUsedContinuously");
                },
                (phys) =>
                {
                    Debug.Log("onArmUse");
                },
                (person) =>
                {
                    Debug.Log("aftermorph");
                    person.Limbs[1].transform.CreateSpriteObject(new Vector3(0, 0, 0), Vector3.one, Utility.LoadSprite("Sprites/founder/upper body.png"));
                    person.Limbs[2].transform.CreateSpriteObject(new Vector3(0, 0, 0), Vector3.one, Utility.LoadSprite("Sprites/founder/middle body.png"));
                    person.Limbs[3].transform.CreateSpriteObject(new Vector3(0, 0, 0), Vector3.one, Utility.LoadSprite("Sprites/founder/lower body.png"));
                    person.gameObject.AddComponent<PoseFixer>();
                    person.gameObject.OnlyOneTimeAction(() =>
                    {
                        foreach (LimbBehaviour Limb in person.Limbs)
                        {
                            if (Limb.name.Contains("Arm"))
                                Limb.transform.localScale = new Vector3(Limb.transform.localScale.x * 0.85f, Limb.transform.localScale.y * 1.25f, Limb.transform.localScale.z);
                        }
                    });
                    var roar = person.Limbs[0].gameObject.GetOrAddComponent<BeastTianRoar>();
                    roar.roar = beastSound;
                    roar.isFounder = true;
                    roar.distanceScale = 30;
                    foreach (var limb in person.Limbs)
                    {
                        limb.PhysicalBehaviour.TrueInitialMass = 6f;
                        limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                        limb.BaseStrength = 150f;
                        limb.ImpactDamageMultiplier = 0.0f;
                        limb.FakeUprightForce = 0.0011f;
                        limb.StrengthMultipliers = new float[] { 4 };
                        limb.VitalParts = new Bounds[] { };
                        limb.Vitality = 0;
                        limb.BreakingThreshold = 60000f;
                        limb.SkinMaterialHandler.intensityMultiplier = 0.01f;
                        limb.IsAndroid = true;
                        limb.RegenerationSpeed *= 100f;
                        limb.ImpactPainMultiplier *= 0.01f;
                        limb.InitialHealth *= 280000f;
                        limb.Health = limb.InitialHealth;
                        limb.PhysicalBehaviour.Properties = ScriptableObject.Instantiate(limb.PhysicalBehaviour.Properties);
                        limb.PhysicalBehaviour.Properties.Flammability = 0;
                    }
                    foreach (var limb in new LimbBehaviour[] { person.Limbs[7], person.Limbs[4] })
                    {
                        limb.FakeUprightForce = 0.002f;
                    }
                    foreach (var limb in new LimbBehaviour[] { person.Limbs[9], person.Limbs[6] })
                    {
                        limb.BaseStrength = 350f;
                    }
                    var notForceLimbs = person.Limbs.Where(limb => limb.RoughClassification == LimbBehaviour.BodyPart.Arms).ToList();
                    foreach (var limb in notForceLimbs)
                    {
                        limb.FakeUprightForce = 0;
                        limb.BaseStrength = 0;
                    }
                    bool atomCreated = false;
                    var button = new ContextMenuButton(() => !atomCreated, "explodeAtom", "Create Explosion", "CreateExplosion", () =>
                    {
                        atomCreated = true;
                        Debug.Log("Atom Created");
                        ExplodeThing.CreateExplode(person.Limbs[0].transform.position, 1, 1, 2980, 6000, person.Limbs.Select(limb => limb.gameObject.GetComponent<Collider2D>()).ToArray());
                    });
                    person.Limbs[0].PhysicalBehaviour.ContextMenuOptions.Buttons.Add(button);
                    Utility.InvokeAfterDelay(1, () => person.Limbs[0].PhysicalBehaviour.ContextMenuOptions.Buttons.Remove(button));

                },
                (col) =>
                {
                    if (col.gameObject.TryGetComponent(out LimbBehaviour limbBehaviour))
                    {
                        if (AttackTitanSystem2.IsTitan(limbBehaviour.Person))
                        {
                            float rand = UnityEngine.Random.Range(0f, 1f);
                            Debug.Log(rand);
                            if (rand > 0.7f && limbBehaviour.Health <= 0)
                            {
                                Debug.Log("Slice");
                                if (limbBehaviour.HasJoint)
                                {
                                    limbBehaviour.BreakingThreshold = 0f;
                                    typeof(LimbBehaviour).GetMethod("ActOnImpact", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(limbBehaviour, new object[] { 1500f, limbBehaviour.transform.TransformPoint(limbBehaviour.Joint.anchor) });
                                }
                            }
                            else
                            {
                                limbBehaviour.Health -= UnityEngine.Random.Range(limbBehaviour.InitialHealth * 0.02f, limbBehaviour.InitialHealth * 0.1f);
                                limbBehaviour.SkinMaterialHandler.AddDamagePoint(DamageType.Stab, col.contacts[0].point, 100000f);
                            }
                        }
                    }
                }, 80
            ));
            AttackTitanSystem2.RegisterUniquieTitan(new UniqueTitan("Rod Reiss", 120, ModAPI.LoadTexture("Sprites/rodriess.png"), ModAPI.LoadTexture("Sprites/rodriess.png"),
                (phys) =>
                {
                    Debug.Log("onArmUsedContinuously");
                },
                (phys) =>
                {
                    Debug.Log("onArmUse");
                },
                (person) =>
                {
                    Debug.Log("aftermorph");
                    foreach (var limb in person.Limbs)
                    {
                        limb.PhysicalBehaviour.TrueInitialMass = 20f;
                        limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                        limb.BaseStrength = 20f;
                        limb.ImpactDamageMultiplier = 0.0f;
                        limb.FakeUprightForce = 0.0011f;
                        limb.StrengthMultipliers = new float[] { 4 };
                        limb.VitalParts = new Bounds[] { };
                        limb.Vitality = 0;
                        limb.BreakingThreshold = 60000f;
                        limb.SkinMaterialHandler.intensityMultiplier = 0.01f;
                        limb.IsAndroid = true;
                        limb.RegenerationSpeed *= 100f;
                        limb.ImpactPainMultiplier *= 0.01f;
                        limb.InitialHealth *= 280000f;
                        limb.Health = limb.InitialHealth;
                        limb.PhysicalBehaviour.Properties = ScriptableObject.Instantiate(limb.PhysicalBehaviour.Properties);
                        limb.PhysicalBehaviour.Properties.Flammability = 0;
                    }
                    foreach (var limb in new LimbBehaviour[] { person.Limbs[7], person.Limbs[4] })
                    {
                        limb.FakeUprightForce = 0.002f;
                    }
                    foreach (var limb in new LimbBehaviour[] { person.Limbs[9], person.Limbs[6] })
                    {
                        limb.BaseStrength = 40f;
                    }
                    var notForceLimbs = person.Limbs.Where(limb => limb.RoughClassification == LimbBehaviour.BodyPart.Arms).ToList();
                    foreach (var limb in notForceLimbs)
                    {
                        limb.FakeUprightForce = 0;
                        limb.BaseStrength = 0;
                    }

                },
                (col) =>
                {
                }, 70
            ));
            AttackTitanSystem2.RegisterRegularTitan((person) =>
            {
                person.transform.localScale *= UnityEngine.Random.Range(0.9f, 1.4f);
                float f = 1.1f;
                foreach (LimbBehaviour Limb in person.Limbs)
                {
                    if (Limb.RoughClassification == LimbBehaviour.BodyPart.Torso)
                    {
                        Limb.transform.localScale *= f;
                        f *= 1.05f;
                    }
                    Limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                }
            });
            AttackTitanSystem2.RegisterRegularTitan((person) =>
            {
                person.transform.localScale *= UnityEngine.Random.Range(0.9f, 1.2f);
                float f = 0.95f;
                foreach (LimbBehaviour Limb in person.Limbs)
                {
                    if (Limb.RoughClassification == LimbBehaviour.BodyPart.Torso)
                    {
                        Limb.transform.localScale *= f;
                        f *= 0.95f;
                    }
                    else if (Limb.RoughClassification == LimbBehaviour.BodyPart.Arms)
                    {
                        Limb.transform.localScale = new Vector3(Limb.transform.localScale.x * 1.05f, Limb.transform.localScale.y * 1.15f, Limb.transform.localScale.z);
                    }
                    Limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                }
            });
            AttackTitanSystem2.RegisterRegularTitan((person) =>
            {
                person.transform.localScale *= UnityEngine.Random.Range(0.9f, 1.1f);
                float f = 0.96f;
                person.Limbs[0].transform.localScale = new Vector3(person.Limbs[0].transform.localScale.x * 1.3f, person.Limbs[0].transform.localScale.y * 0.9f, person.Limbs[0].transform.localScale.z);
                foreach (LimbBehaviour Limb in person.Limbs)
                {
                    if (Limb.RoughClassification == LimbBehaviour.BodyPart.Torso)
                    {
                        Limb.transform.localScale *= f;
                        f *= 0.97f;
                    }
                    Limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                }
            });
            AttackTitanSystem2.RegisterRegularTitan((person) =>
            {
                person.transform.localScale *= UnityEngine.Random.Range(0.9f, 1.1f);
                float f = 1.1f;
                person.Limbs[0].transform.localScale = new Vector3(person.Limbs[0].transform.localScale.x * 0.9f, person.Limbs[0].transform.localScale.y * 1.3f, person.Limbs[0].transform.localScale.z);
                foreach (LimbBehaviour Limb in person.Limbs)
                {
                    if (Limb.RoughClassification == LimbBehaviour.BodyPart.Torso)
                    {
                        Limb.transform.localScale *= f;
                        f *= 0.97f;
                    }
                    Limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                }
            });
            AttackTitanSystem2.RegisterRegularTitan((person) =>
            {
                person.transform.localScale *= UnityEngine.Random.Range(0.9f, 1.1f);
                float f = 1.08f;
                person.Limbs[0].transform.localScale = new Vector3(person.Limbs[0].transform.localScale.x * 1.2f, person.Limbs[0].transform.localScale.y * 1.3f, person.Limbs[0].transform.localScale.z);
                foreach (LimbBehaviour Limb in person.Limbs)
                {
                    if (Limb.RoughClassification == LimbBehaviour.BodyPart.Torso)
                    {
                        Limb.transform.localScale *= f;
                        f *= 0.98f;
                    }
                    Limb.transform.localScale *= 0.7f;
                    Limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                }
            });
            AttackTitanSystem2.RegisterRegularTitan((person) =>
            {
                person.transform.localScale *= UnityEngine.Random.Range(0.9f, 1.1f);
                float f = 1.08f;
                person.Limbs[0].transform.localScale = new Vector3(person.Limbs[0].transform.localScale.x * 1.2f, person.Limbs[0].transform.localScale.y * 1.3f, person.Limbs[0].transform.localScale.z);
                foreach (LimbBehaviour Limb in person.Limbs)
                {
                    if (Limb.RoughClassification == LimbBehaviour.BodyPart.Torso)
                    {
                        Limb.transform.localScale *= f;
                        f *= 0.98f;
                    }
                    else if (Limb.RoughClassification == LimbBehaviour.BodyPart.Legs || Limb.RoughClassification == LimbBehaviour.BodyPart.Arms)
                    {
                        Limb.transform.localScale *= 0.7f;
                    }
                    Limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                }
            });
            AttackTitanSystem2.RegisterRegularTitan((person) =>
            {
                person.transform.localScale *= UnityEngine.Random.Range(0.9f, 1.1f);
                foreach (LimbBehaviour Limb in person.Limbs)
                {
                    if (Limb.RoughClassification == LimbBehaviour.BodyPart.Legs)
                    {
                        Limb.transform.localScale = new Vector3(Limb.transform.localScale.x * 0.85f, Limb.transform.localScale.y * 1.15f, Limb.transform.localScale.z);
                    }
                    else if (Limb.RoughClassification == LimbBehaviour.BodyPart.Arms)
                    {
                        Limb.transform.localScale = new Vector3(Limb.transform.localScale.x * 0.9f, Limb.transform.localScale.y * 1.15f, Limb.transform.localScale.z);
                    }
                    Limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                }
            });
            AttackTitanSystem2.RegisterRegularTitan((person) =>
            {
                person.transform.localScale *= UnityEngine.Random.Range(0.9f, 1.1f);
                foreach (LimbBehaviour Limb in person.Limbs)
                {
                    if (Limb.RoughClassification == LimbBehaviour.BodyPart.Legs)
                    {
                        Limb.transform.localScale = new Vector3(Limb.transform.localScale.x * 0.9f, Limb.transform.localScale.y * 1.15f, Limb.transform.localScale.z);
                    }
                    else if (Limb.RoughClassification == LimbBehaviour.BodyPart.Arms)
                    {
                        Limb.transform.localScale = new Vector3(Limb.transform.localScale.x * 0.93f, Limb.transform.localScale.y * 1.15f, Limb.transform.localScale.z);
                    }
                    else if (Limb.RoughClassification == LimbBehaviour.BodyPart.Torso)
                    {
                        Limb.transform.localScale = new Vector3(Limb.transform.localScale.x * 1.2f, Limb.transform.localScale.y, Limb.transform.localScale.z);
                    }
                    Limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                }
            });
            AttackTitanSystem2.RegisterRegularTitan((person) =>
            {
                person.transform.localScale *= UnityEngine.Random.Range(0.9f, 1.3f);
                foreach (LimbBehaviour Limb in person.Limbs)
                {
                    if (Limb.RoughClassification != LimbBehaviour.BodyPart.Head)
                    {
                        Limb.transform.localScale = new Vector3(Limb.transform.localScale.x * 0.93f, Limb.transform.localScale.y, Limb.transform.localScale.z);
                    }
                    Limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                }
            });
            AttackTitanSystem2.RegisterRegularTitan((person) =>
            {
                person.transform.localScale *= UnityEngine.Random.Range(0.9f, 1.2f);
                foreach (LimbBehaviour Limb in person.Limbs)
                {
                    if (Limb.RoughClassification != LimbBehaviour.BodyPart.Head)
                    {
                        Limb.transform.localScale = new Vector3(Limb.transform.localScale.x * 1.25f, Limb.transform.localScale.y * 0.95f, Limb.transform.localScale.z);
                    }
                    Limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                }
            });
            AttackTitanSystem2.RegisterRegularTitan((person) =>
            {
                person.transform.localScale *= UnityEngine.Random.Range(0.9f, 1.1f);
                float f = 0.95f;
                foreach (LimbBehaviour Limb in person.Limbs)
                {
                    if (Limb.RoughClassification == LimbBehaviour.BodyPart.Torso)
                    {
                        Limb.transform.localScale *= f;
                        f *= 1.05f;
                    }
                    Limb.transform.localScale = new Vector3(Limb.transform.localScale.x * 0.94f, Limb.transform.localScale.y * 1.08f, Limb.transform.localScale.z);
                    Limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                }
            });
            AttackTitanSystem2.RegisterRegularTitan((person) =>
            {
                person.transform.localScale *= UnityEngine.Random.Range(0.9f, 1.15f);
                float f = 1.1f;
                foreach (LimbBehaviour Limb in person.Limbs)
                {
                    if (Limb.RoughClassification == LimbBehaviour.BodyPart.Torso)
                    {
                        Limb.transform.localScale *= f;
                        f *= 1.05f;
                    }
                    else if (Limb.RoughClassification == LimbBehaviour.BodyPart.Legs)
                    {
                        Limb.transform.localScale = new Vector3(Limb.transform.localScale.x * 1.4f, Limb.transform.localScale.y * 0.8f, Limb.transform.localScale.z);
                    }
                    Limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                }
            });
            AttackTitanSystem2.RegisterRegularTitan((person) =>
            {
                person.transform.localScale *= UnityEngine.Random.Range(0.9f, 1.4f);
                float f = 1.2f;
                foreach (LimbBehaviour Limb in person.Limbs)
                {
                    if (Limb.RoughClassification == LimbBehaviour.BodyPart.Torso)
                    {
                        Limb.transform.localScale *= f;
                        f *= 0.925f;
                    }
                    else if (Limb.RoughClassification == LimbBehaviour.BodyPart.Arms)
                    {
                        Limb.transform.localScale = new Vector3(Limb.transform.localScale.x * 1.3f, Limb.transform.localScale.y * 1.2f, Limb.transform.localScale.z);
                    }
                    Limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                }
            });
            AttackTitanSystem2.RegisterRegularTitan((person) =>
            {
                person.transform.localScale *= UnityEngine.Random.Range(0.9f, 1.3f);
                float f = 1.125f;
                foreach (LimbBehaviour Limb in person.Limbs)
                {
                    if (Limb.RoughClassification == LimbBehaviour.BodyPart.Torso)
                    {
                        Limb.transform.localScale *= f;
                        f *= 0.975f;
                    }
                    else if (Limb.RoughClassification == LimbBehaviour.BodyPart.Arms)
                    {
                        Limb.transform.localScale = new Vector3(Limb.transform.localScale.x * 0.9f, Limb.transform.localScale.y * 1.25f, Limb.transform.localScale.z);
                    }
                    Limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                }
            });
            AttackTitanSystem2.RegisterRegularTitan((person) =>
            {
                person.transform.localScale *= UnityEngine.Random.Range(0.9f, 1.2f);
                foreach (LimbBehaviour Limb in person.Limbs)
                {
                    Limb.transform.localScale = new Vector3(Limb.transform.localScale.x * 1.05f, Limb.transform.localScale.y * 1.1f, Limb.transform.localScale.z);
                    Limb.BaseStrength *= 1.2f;
                    Limb.InitialHealth *= 1.4f;
                    Limb.Health *= 1.4f;
                    Limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
                }
            });
        }
        public static void Main()
        {
            ModAPI.Register<SmokeCreator>();
            CustomLightningBehaviour.Init();
            ModAPI.OnDeath += AttackTitanSystem2.ModAPI_OnDeath;
            ModAPI.RegisterLiquid(SpinalSyringe.SpinalLiquid.ID, new SpinalSyringe.SpinalLiquid());
            ModAPI.RegisterLiquid(SpinalSyringe.DrinkingSpinalLiquid.ID, new SpinalSyringe.DrinkingSpinalLiquid());
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Acid Syringe"),
                    NameOverride = "Spinal Syringe",
                    DescriptionOverride = "",
                    NameToOrderByOverride = "aotSyringe",
                    CategoryOverride = ModAPI.FindCategory("Chemistry"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Syringe.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Utility.DoOnce("AttackTitanVid1", () => ShowGuideDialog());
                        Instance.SetSprite(Utility.LoadSprite("Sprites/syringe.png"), true, "Background", -3);
                        foreach (var syringebehaviour in Instance.GetComponents<SyringeBehaviour>())
                        {
                            syringebehaviour.Destroy();
                        }
                        SpinalSyringe spinalSyringe = Instance.AddComponent<SpinalSyringe>();
                        spinalSyringe.Finite = true;
                        spinalSyringe.CanToggleInfinite = false;
                        var spriteRenderer = Instance.GetComponent<SpriteRenderer>();
                        spriteRenderer.material.SetFloat("_CutoffA", 0.69f);
                        spriteRenderer.material.SetFloat("_CutoffB", 0.31f);
                        Instance.GetOrAddComponent<StabberFixer>().SharpAxis = new SharpAxis(new Vector2(1, 0), 0.25f, 0.3f);
                        var phys = Instance.GetPhysicalBehaviour();
                        phys.ContextMenuOptions.Buttons.Add(new ContextMenuButton("swUniqueTitanization", () => SpinalSyringe.canGiveFreeUniqueTitan ? "Disable Unique Titanization" : "Enable Unique Titanization", "Switch Unique Titanization", () =>
                        {
                            SpinalSyringe.canGiveFreeUniqueTitan = !SpinalSyringe.canGiveFreeUniqueTitan;
                        }));
                        phys.ContextMenuOptions.Buttons.Add(new ContextMenuButton("showGuide", "Guide", "Guide", () =>
                        {
                            ShowGuideDialog();
                        }));
                        foreach (var uniqueTitan in AttackTitanSystem2.uniqueTitans)
                        {
                            phys.ContextMenuOptions.Buttons.Add(new ContextMenuButton("setPriorTitan" + uniqueTitan.name, () => SpinalSyringe.priorityTitan == uniqueTitan.name ? $"Reset priority {uniqueTitan.name}" : $"Set priority {uniqueTitan.name}", $"Set priority {uniqueTitan.name}", () =>
                            {
                                SpinalSyringe.priorityTitan = SpinalSyringe.priorityTitan == uniqueTitan.name ? "none" : uniqueTitan.name;
                            }));
                        }
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Bottle"),
                    NameOverride = "[AOH] Wine",
                    DescriptionOverride = "",
                    NameToOrderByOverride = "aotSyringe",
                    CategoryOverride = ModAPI.FindCategory("Chemistry"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Wine.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Utility.DoOnce("AttackTitanVid1", () => ShowGuideDialog());
                        Instance.GetComponent<RandomSpriteBehaviour>().Destroy();
                        Instance.GetComponent<SpriteRenderer>().sprite = Utility.LoadSprite("Sprites/wine.png");
                        var phys = Instance.GetPhysicalBehaviour();
                        var flask = Instance.GetComponent<FlaskBehaviour>();
                        flask.ClearLiquid();
                        flask.AddLiquid(Liquid.GetLiquid(SpinalSyringe.DrinkingSpinalLiquid.ID), 0.1f);
                        flask.AddLiquid(Liquid.GetLiquid("BLOOD"), 0.9f);
                        phys.ContextMenuOptions.Buttons.Add(new ContextMenuButton("showGuide", "Guide", "Guide", () =>
                        {
                            ShowGuideDialog();
                        }));
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "[AOH] ODM Gear",
                    DescriptionOverride = "",
                    NameToOrderByOverride = "aotSyringe",
                    CategoryOverride = ModAPI.FindCategory("Machinery"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/odm.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.SetSprite(ModAPI.LoadSprite("Sprites/opm1.png"), true, "Foreground", 0);
                        var odm = Instance.GetOrAddComponent<ODMGear>();
                        var phys = Instance.GetPhysicalBehaviour();
                        phys.ContextMenuOptions.Buttons.Add(new ContextMenuButton("showGuide2", "Guide", "Guide", () =>
                        {
                            ShowGuideDialog2();
                        }));
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Sword"),
                    NameOverride = "[AOH] Sword",
                    DescriptionOverride = "",
                    NameToOrderByOverride = "aotSyringe",
                    CategoryOverride = ModAPI.FindCategory("Melee"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Sword.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.SetSprite(ModAPI.LoadSprite("Sprites/sword.png"));
                        Instance.GetOrAddComponent<StabberFixer>();
                        var phys = Instance.GetPhysicalBehaviour();
                        phys.ContextMenuOptions.Buttons.Add(new ContextMenuButton("showGuide2", "Guide", "Guide", () =>
                        {
                            ShowGuideDialog2();
                        }));
                    }
                }
            );
        }
        public class ODMGear : AttachmentAttribute
        {
            public float countKnives = 2;
            private AudioClip[] audioClip = new AudioClip[2];
            [SkipSerialisation]
            public bool hooked = false;
            private AudioSource audioSource;
            private Vector2 offsetHook = new Vector2(0.3f, 0.15f);
            public float rayDistance = 40f;
            public float powerWire = 2f;
            private SpringJoint2D hookJoint;
            private DistanceJoint2D hookJoint2;
            private GameObject hook;
            private GameObject hookedObject;
            public LineRenderer wireRenderer;
            [SkipSerialisation]
            public int vertexCount = 12;
            public float hookSpeed = 70f;
            [SkipSerialisation]
            public bool steamEmission = false;
            private PhysicalBehaviour physicalBehaviour;
            public float force = 1.5f;
            public ParticleSystem smoke;
            private Sprite hookSprite;
            private bool needHookObj = false;
            private GameObject fakeObj;
            public bool canConnectToBackground = false;
            public override void OnInitialized()
            {
                physicalBehaviour = gameObject.GetComponent<PhysicalBehaviour>();
                physicalBehaviour.ContextMenuOptions.Buttons.Add(new ContextMenuButton("changePowerWireOdm", "Change Wire Tension", "Change Wire Tension", () =>
                {
                    Utils.OpenFloatInputDialog(powerWire, this, (s, e) =>
                    {
                        powerWire = e;
                    }, "Enter Wire Tension", $"default: 2.0");
                }));
                physicalBehaviour.ContextMenuOptions.Buttons.Add(new ContextMenuButton("changeWireDistance", "Change Wire Distance", "Change Wire Distance", () =>
                {
                    Utils.OpenFloatInputDialog(rayDistance, this, (s, e) =>
                    {
                        rayDistance = e;
                    }, "Enter Wire Distance", $"default: 40.0");
                }));
                physicalBehaviour.ContextMenuOptions.Buttons.Add(new ContextMenuButton("toggleConnectToBackground", "Switch attaching to Background", "Switch attaching to Background", () =>
                {
                    canConnectToBackground = !canConnectToBackground;
                }));
                audioClip[0] = Utility.LoadSound("Sounds/hook.mp3");
                audioClip[1] = Utility.LoadSound("Sounds/gas.mp3");
                audioSource = gameObject.CreateAudioSource(5, 30);
                Global.main.AddAudioSource(audioSource);
                if (wireRenderer == null)
                {
                    var wire = new GameObject("wire");
                    wire.transform.parent = gameObject.transform;
                    wireRenderer = wire.AddComponent<LineRenderer>();
                    wireRenderer.material = Resources.Load<Material>("Materials/Wire");
                    wireRenderer.startColor = new Color(0f, 0f, 0.03f);
                    wireRenderer.endColor = new Color(0f, 0f, 0.03f);
                    wireRenderer.enabled = false;
                    wireRenderer.positionCount = 12;
                    wireRenderer.sortingLayerName = "Top";
                    wireRenderer.widthMultiplier = 0.05f;
                    wireRenderer.numCapVertices = 6;
                    wireRenderer.alignment = LineAlignment.Local;
                    wireRenderer.sortingOrder = -2;
                    wireRenderer.textureMode = LineTextureMode.Tile;
                }
                hookSprite = Utility.LoadSprite("Sprites/hook.png");
                SmokeCreator._Instance.CreateSmoke(gameObject.transform, (smoke) =>
                {
                    var ps = smoke.GetComponent<ParticleSystem>();
                    ps.gravityModifier = 0;
                    this.smoke = ps;
                }, false);
            }
            public RaycastHit2D RayHook()
            {
                var rays = Physics2D.RaycastAll(transform.TransformPoint(offsetHook), transform.TransformVector(Vector2.right), rayDistance, LayerMask.GetMask(new string[] { "Objects", "Bounds" }));
                var ray = rays.Where(r => r.rigidbody != null).Where(r => personBehaviour != null ? !personBehaviour.gameObject.GetComponentsInChildren<Rigidbody2D>().Contains(r.rigidbody) : true && gameObject.GetComponent<Rigidbody2D>() != r.rigidbody).OrderBy(r => r.distance);
                if (ray.ToArray().Length > 0)
                {
                    return ray.First();
                }
                return new RaycastHit2D();
            }
            private void Use()
            {
                Hook();
            }
            private void Hook()
            {
                if (hooked)
                {
                    Unhook();
                }
                else
                {
                    hooked = true;
                    var rayHook = RayHook();
                    if (rayHook.rigidbody != null)
                    {
                        StartCoroutine(HookLaunch(rayHook));
                    }
                    else if (canConnectToBackground)
                    {
                        StartCoroutine(HookLaunch2());
                    }
                }
            }
            private IEnumerator HookLaunch2()
            {
                audioSource.clip = audioClip[0];
                audioSource.Play();
                GameObject newFakeObj = new GameObject("fakeOBJ");
                hookJoint = gameObject.AddComponent<SpringJoint2D>();
                hookJoint.autoConfigureConnectedAnchor = false;
                hookJoint.anchor = offsetHook;
                var point = transform.TransformPoint(offsetHook) + transform.TransformVector(Vector2.right) * rayDistance;
                newFakeObj.transform.position = point;
                var fakeRB = newFakeObj.AddComponent<Rigidbody2D>();
                fakeObj = newFakeObj;
                fakeRB.bodyType = RigidbodyType2D.Static;
                hookJoint.connectedAnchor = Vector2.zero;
                var distance = Vector2.Distance(transform.TransformPoint(offsetHook), point);
                hookJoint.enableCollision = false;
                hookJoint.frequency = powerWire;
                hookJoint.distance = distance;
                hookJoint.connectedBody = fakeRB;
                var hook = new GameObject("hook");
                hook.GetOrAddComponent<Optout>();
                hook.transform.localScale = gameObject.transform.lossyScale;
                hook.SetSprite(hookSprite);
                hook.transform.rotation = gameObject.transform.rotation;
                var startPos = transform.TransformPoint(offsetHook);
                this.hook = hook;
                needHookObj = false;
                hookedObject = null;
                hooked = true;
                hook.transform.position = startPos;
                var hookLossyScale = hook.transform.lossyScale;
                float travelTime = distance / hookSpeed;
                for (float t = 0; t < 1f; t += Time.deltaTime / travelTime)
                {
                    hook.transform.position = Vector3.Lerp(startPos, point, t);
                    yield return null;
                }
                hook.transform.position = Vector3.Lerp(startPos, point, 1);
                yield return new WaitForEndOfFrame();
                hook.transform.localScale = hook.transform.GetLocalScale(hookLossyScale);
            }
            private IEnumerator HookLaunch(RaycastHit2D ray)
            {
                audioSource.clip = audioClip[0];
                audioSource.Play();
                hookJoint = gameObject.AddComponent<SpringJoint2D>();
                hookJoint.autoConfigureConnectedAnchor = false;
                hookJoint.anchor = offsetHook;
                hookJoint.connectedAnchor = ray.rigidbody.transform.InverseTransformPoint(ray.point);
                hookJoint.distance = ray.distance;
                hookJoint.enableCollision = true;
                hookJoint.frequency = powerWire;
                hookJoint.connectedBody = ray.rigidbody;
                var hook = new GameObject("hook");
                hook.GetOrAddComponent<Optout>();
                hook.transform.localScale = gameObject.transform.lossyScale;
                hook.SetSprite(hookSprite);
                hook.transform.rotation = gameObject.transform.rotation;
                var startPos = transform.TransformPoint(offsetHook);
                this.hook = hook;
                needHookObj = true;
                hookedObject = ray.rigidbody.gameObject;
                hooked = true;
                hook.transform.position = startPos;
                var hookLossyScale = hook.transform.lossyScale;
                var point = ray.rigidbody.transform.InverseTransformPoint(ray.point);
                float travelTime = ray.distance / hookSpeed;
                for (float t = 0; t < 1f; t += Time.deltaTime / travelTime)
                {
                    ModAPI.Draw.Circle(point, 0.1f);
                    hook.transform.position = Vector3.Lerp(startPos, ray.rigidbody.transform.TransformPoint(point), t);
                    yield return null;
                }
                hook.transform.position = Vector3.Lerp(startPos, ray.rigidbody.transform.TransformPoint(point), 1);
                hook.transform.parent = hookedObject.transform;
                yield return new WaitForEndOfFrame();
                hook.transform.localScale = hook.transform.GetLocalScale(hookLossyScale);
            }
            public override void OnDestroy()
            {
                Unhook();
                base.OnDestroy();
            }
            private void Unhook()
            {
                hooked = false;
                steamEmission = false;
                if (hook != null)
                {
                    hook.Destroy();
                }
                if (hookJoint != null)
                {
                    hookJoint.Destroy();
                    hookJoint = null;
                }
                if (fakeObj != null)
                {
                    fakeObj.Destroy();
                    fakeObj = null;
                }
                if (hookJoint2 != null)
                {
                    hookJoint2.Destroy();
                    hookJoint2 = null;
                }
                if (wireRenderer.enabled == true)
                {
                    wireRenderer.enabled = false;
                }
            }
            private void Update()
            {
                if (hooked && ((hookedObject == null && needHookObj) || hook == null))
                {
                    Unhook();
                }
                if (hooked && wireRenderer.enabled == false)
                {
                    wireRenderer.enabled = true;
                }
                if (hooked)
                {
                    wireRenderer.SetPositions(CalculateParabola(transform.TransformPoint(offsetHook), hook.transform.position, vertexCount));
                }
                if (Input.GetKeyDown(KeyCode.H) && SelectionController.Main.SelectedObjects.Contains(physicalBehaviour))
                {
                    if (hooked)
                    {
                        if (!steamEmission)
                        {
                            steamEmission = true;
                            audioSource.clip = audioClip[1];
                            audioSource.Play();
                            steamEmission = true;
                            if (hookJoint != null)
                            {
                                hookJoint.distance = 0.1f;
                                hookJoint.frequency = 2f;
                            }
                        }
                        else
                        {
                            steamEmission = false;
                            if (hookJoint2 == null)
                            {
                                hookJoint2 = gameObject.AddComponent<DistanceJoint2D>();
                                hookJoint2.autoConfigureDistance = false;
                                hookJoint2.autoConfigureConnectedAnchor = false;
                                hookJoint2.connectedAnchor = hookJoint.connectedAnchor;
                                hookJoint2.anchor = hookJoint.anchor;
                                hookJoint2.maxDistanceOnly = true;
                                hookJoint2.enableCollision = true;
                                hookJoint2.distance = Vector2.Distance(transform.TransformPoint(offsetHook), hook.transform.position);
                                hookJoint2.connectedBody = hookJoint.connectedBody;
                                hookJoint.frequency = 0.001f;
                            }
                            else
                            {
                                hookJoint.frequency = 2f;
                                hookJoint2.Destroy();
                                hookJoint2 = null;
                            }
                        }
                    }
                }
                if (steamEmission && smoke.isStopped)
                {
                    smoke.Play();
                }
                else if (!steamEmission && smoke.isPlaying)
                {
                    smoke.Stop();
                }
            }
            private Vector3[] CalculateParabola(Vector3 pointA, Vector3 pointB, int vertexCount)
            {
                var vertices = new Vector3[vertexCount];
                if (vertexCount > 1)
                {
                    float num = 0f;
                    var distance = Vector2.Distance(pointA, pointB);
                    num = distance * distance;
                    float num2 = Mathf.Pow(1f - (pointA - pointB).sqrMagnitude / num, 0.65f) * num / 2f;
                    for (int i = 0; i < vertexCount; i++)
                    {
                        float num3 = (float)i / (float)vertexCount;
                        Vector3 vector = Vector3.Lerp(pointA, pointB, num3);
                        if (num2 > 1E-45f)
                        {
                            vector.y += this.ParabolaFunction(num3) * num2;
                        }
                        vertices[i] = vector;
                    }
                }
                vertices[0] = pointA;
                vertices[vertexCount - 1] = pointB;
                return vertices;
            }
            private float ParabolaFunction(float x)
            {
                return Utils.Cosh(2f * x * 1.316958f - 1.316958f) - 2f;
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
            private void Awake()
            {
                scale = new Vector2(1, 1);
                limbClassification = LimbClassification.LowerBody;
                connectedAnchor = Vector2.zero;
                attributeName = "ODM Gear";
            }
            public override void OnAttach()
            {
                var spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
                spriteRenderer.sortingOrder = 0;
                spriteRenderer.sortingLayerName = "Foreground";
                if (personBehaviour != null)
                {
                    foreach (var grip in personBehaviour.gameObject.GetComponentsInChildren<GripBehaviour>())
                    {
                        grip.gameObject.GetOrAddComponent<ODMArm>();
                    }
                }
            }
            public static void GripAttach(GripBehaviour gripBehaviour, PhysicalBehaviour physicalBehaviour, Vector2 holdingPos)
            {
                typeof(GripBehaviour).GetMethod("Attach", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance).Invoke(gripBehaviour, new object[] { physicalBehaviour, holdingPos });
            }
            [SkipSerialisation]
            public class ODMArm : MonoBehaviour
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
                    var filterColliders = colliders.Where(col => col.gameObject.GetComponent<ODMGear>());
                    if (filterColliders.ToArray().Length > 0)
                    {
                        var randomKnives = filterColliders.ToArray().PickRandom();
                        if (gripBehaviour.CurrentlyHolding == null)
                        {
                            Debug.Log("grip take");
                            Debug.Log($"grip take item {gripBehaviour.CurrentlyHolding}");
                            if (randomKnives.gameObject.GetComponent<ODMGear>().Take())
                            {
                                Debug.Log("grip take suc");
                                var katana = Utility.GetPerformedMod(ModAPI.FindSpawnable("[AOH] Sword"), gameObject.transform.position);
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
                                    katana.GetOrAddComponent<SwordNoCollide>().root = gameObject.transform.root;
                                });
                            }
                        }
                        else if (gripBehaviour.CurrentlyHolding.name == "[AOH] Sword")
                        {
                            if (randomKnives.gameObject.GetComponent<ODMGear>().Push())
                            {
                                var katana = gripBehaviour.CurrentlyHolding;
                                gripBehaviour.DropObject();
                                katana.Disintegrate();
                            }
                        }
                    }
                }
            }
            public class SwordNoCollide : MonoBehaviour, Messages.IOnGripped, Messages.IOnDrop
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
        }
        public static void ShowGuideDialog()
        {
            var dialog = (DialogBox)null;
            dialog = DialogBoxManager.Dialog(Utility.GetTranslatedString("We've put together a detailed guide for you, as well as a couple things that will be added in the future.\nPlease watch it, so you can support us!", "Мы подготовили для вас подробный гайд, а также пару вещей которые будут добавлены в будущем.\nПросим вас ознакомиться с ним, так вы можете поддержать нас!"), new DialogButton[]
            {
                new DialogButton("Watch Guide", false, () => Utility.OpenLink("https://youtu.be/tXYEsPhi5-w")),
                new DialogButton("Discord Server", false, () => Utility.OpenLink("https://discord.gg/tUvF8jmbWm")),
                new DialogButton("Patreon/Boosty", false, () => Utility.OpenLink("https://01studio.ru/donate")),
                new DialogButton("Close", true),
            });
        }
        public static void ShowGuideDialog2()
        {
            var dialog = (DialogBox)null;
            dialog = DialogBoxManager.Dialog(Utility.GetTranslatedString("<size=200%>Attack On Human <color=#6af292>Update<color=#ffffff> is here! <size=100%>\nCheck out the guide on how to control ODM Gear and see what new stuff has been added!", "<size=200%>Attack On Human <color=#6af292>Update<color=#ffffff> уже здесь! <size=100%>\nПосмотрите гайд как управлять ODM Gear и узнайте что новое было добавлено!"), new DialogButton[]
            {
                new DialogButton("Watch Guide", false, () => Utility.OpenLink("https://youtu.be/A9BNYh5EICI")),
                new DialogButton("Discord Server", false, () => Utility.OpenLink("https://discord.gg/tUvF8jmbWm")),
                new DialogButton("Patreon/Boosty", false, () => Utility.OpenLink("https://01studio.ru/donate")),
                new DialogButton("Close", true),
            });
        }
        public static void ShowGuideDialog3()
        {
            var dialog = (DialogBox)null;
            dialog = DialogBoxManager.Dialog(Utility.GetTranslatedString("<size=200%>Attack On Human <color=#6af292>Small Update<color=#ffffff>! <size=100%>\nAdded new settings for ODM Gear, spinal syringe added priority and more", "<size=200%>Attack On Human <color=#6af292>Small Update<color=#ffffff>! <size=100%>\nДобавил новые настройки для ODM Gear, приоритетность выдачи титана и другое"), new DialogButton[]
            {
                new DialogButton("Watch Guide", false, () => Utility.OpenLink("https://www.youtube.com/watch?v=rKg62-Or8OU&list=PLuuCEOD0AqN6mD0ypBf-KRd0p5eHHL3kF&index=1")),
                new DialogButton("Discord Server", false, () => Utility.OpenLink("https://discord.gg/tUvF8jmbWm")),
                new DialogButton("Patreon/Boosty", false, () => Utility.OpenLink("https://01studio.ru/donate")),
                new DialogButton("Close", true),
            });
        }
    }
    public class SpinalSyringe : SyringeBehaviour
    {
        public static bool canGiveFreeUniqueTitan = true;
        public static string priorityTitan = "none";
        public override string GetLiquidID() => SpinalLiquid.ID;
        public class SpinalLiquid : Liquid
        {
            public const string ID = "Spinal Liquid";

            public SpinalLiquid()
            {
                Color = new Color(0.3f, 0.3f, 0.3f, 0.3f);
            }
            public override void OnEnterLimb(LimbBehaviour limb)
            {
                if (!limb.Person.gameObject.GetComponent<Titan>() && limb.Person.Limbs[0].name == "Head")
                {
                    limb.Person.gameObject.GetOrAddComponent<Titan>().canGetRandomUniqueTitan = SpinalSyringe.canGiveFreeUniqueTitan;
                }
            }
            public override void OnUpdate(BloodContainer container)
            {
            }
            public override void OnEnterContainer(BloodContainer container)
            {
            }
            public override void OnExitContainer(BloodContainer container)
            {
            }
        }
        public class DrinkingSpinalLiquid : Liquid
        {
            public const string ID = "Drinking Spinal Liquid";
            public override string GetDisplayName()
            {
                return "Spinal Liquid";
            }

            public DrinkingSpinalLiquid()
            {
                Color = new Color(0.3f, 0.3f, 0.3f, 0.3f);
            }
            public override void OnEnterLimb(LimbBehaviour limb)
            {
                if (!limb.Person.gameObject.GetComponent<Titan>() && limb.Person.Limbs[0].name == "Head")
                {
                    var titan = limb.Person.gameObject.GetOrAddComponent<Titan>();
                    titan.canGetRandomUniqueTitan = false;
                    titan.needFirstTitanization = false;
                }
            }
            public override void OnUpdate(BloodContainer container)
            {
            }
            public override void OnEnterContainer(BloodContainer container)
            {
            }
            public override void OnExitContainer(BloodContainer container)
            {
            }
        }
    }
    public class CustomLightningBehaviour : MonoBehaviour
    {
        public static CustomLightningBehaviour _Instance;
        public float Width;
        public float Interval = 0.1f;
        public SpriteRenderer LightSprite;
        private LayerMask mask;
        private Vector3[] vertices;
        public LineRenderer LineRenderer;
        private float t;
        public float targetX;
        public Vector3 offsetLightSprite;
        public float raycastDistanceMultiplier = 0.2f;
        public Vector2 raycastPointOffset;
        public static void Init()
        {
            var map = GameObject.FindObjectOfType<MapConfig>();
            var customLightning = GameObject.Instantiate(MapRegistry.GetMap("35a41d94-8bc7-47a2-93de-3a297955e97c").Prefab.GetComponent<MapConfig>().LightningCreatorPrefab, map.transform);
            customLightning.GetOrAddComponent<CustomLightningBehaviour>();
            var bounds = GameObject.FindObjectOfType<CameraControlBehaviour>().BoundingBox;
            customLightning.transform.position = new Vector3(bounds.min.x, bounds.max.y, 0f);
        }
        private void Awake()
        {
            LineRenderer = gameObject.GetComponent<LineRenderer>();
            mask = LayerMask.GetMask("Objects", "Bounds");
            vertices = new Vector3[LineRenderer.positionCount];
        }
        private void Start()
        {
            var oldLightning = gameObject.GetComponent<WeatherLightningBehaviour>();
            Width = oldLightning.Width;
            LightSprite = oldLightning.LightSprite;
            LightSprite.enabled = false;
            oldLightning.Destroy();
            _Instance = this;
        }
        public void Shot(float targetX)
        {
            this.targetX = targetX;
            StartCoroutine(FireBolt());
        }
        public void SetColor(Color color)
        {
            LightSprite.color = color;
        }
        private IEnumerator FireBolt()
        {
            Vector3 vector = new Vector3(targetX, transform.position.y);
            RaycastHit2D raycastHit2D = Physics2D.Raycast(vector, Vector3.down, 10000f, mask);
            if ((bool)raycastHit2D)
            {
                float x = UnityEngine.Random.value * 10000f;
                float num = raycastHit2D.distance * raycastDistanceMultiplier;
                LightSprite.transform.position = vector + offsetLightSprite;
                int num2 = vertices.Length;
                for (int j = 0; j < num2; j++)
                {
                    float num3 = (float)j / (float)num2;
                    float num4 = 1f - Mathf.Abs(2f * num3 - 1f);
                    Vector3 vector2 = (Utils.GetPerlin2Mapped(x, num3 / num * 19f) + (Vector3)UnityEngine.Random.insideUnitCircle * 0.2f) * num4;
                    vertices[j] = Vector3.Lerp(vector, raycastHit2D.point + raycastPointOffset, num3) + num * vector2;
                }
                vertices[vertices.Length - 1] = raycastHit2D.point;

                LineRenderer.SetPositions(vertices);

                CameraShakeBehaviour.main.Shake(150f, raycastHit2D.point, 0.1f);
                for (int i = 0; i < UnityEngine.Random.Range(2, 5); i++)
                {
                    LineRenderer.enabled = true;
                    LightSprite.enabled = true;
                    yield return new WaitForSeconds(0.032f);
                    LineRenderer.enabled = false;
                    LightSprite.enabled = false;
                    yield return new WaitForSeconds(UnityEngine.Random.Range(0.032f, 0.3f));
                }
            }
        }
        private void OnDestroy()
        {
            CustomLightningBehaviour.Init();
        }
    }
    public static class AttackTitanSystem2
    {
        public static List<UniqueTitan> uniqueTitans = new List<UniqueTitan>();
        public static List<Action<PersonBehaviour>> regularTitans = new List<Action<PersonBehaviour>>();
        private static List<Titan> titans = new List<Titan>();
        public static void ModAPI_OnDeath(object sender, PersonBehaviour e)
        {
            if (IsTitan(e))
            {
                var titan = GetTitan(e);
                titan.Dead();
            }
        }
        public static Titan GetTitan(PersonBehaviour personBehaviour)
        {
            return titans.Where(titan => titan.personBehaviour == personBehaviour).FirstOrDefault();
        }
        public static void RegisterRegularTitan(Action<PersonBehaviour> afterTitanization)
        {
            regularTitans.Add(afterTitanization);
        }
        public static UniqueTitan GetUniqueTitan(string nameTitan)
        {
            var tryTitan = uniqueTitans.Where(titan => titan.name == nameTitan).First();
            if (tryTitan != null)
            {
                return tryTitan;
            }
            else
            {
                return null;
            }
        }
        public static bool IsTitan(PersonBehaviour personBehaviour)
        {
            if (titans.Select(titan => titan.personBehaviour).Contains(personBehaviour))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public static void RegisterUniquieTitan(UniqueTitan uniqueTitan)
        {
            uniqueTitans.Add(uniqueTitan);
        }
        public static void TransferTitans(Titan eater, Titan eaten)
        {
            var eatenUniqueTitans = eaten.myTitans;
            foreach (var eatenUniquieTitan in eatenUniqueTitans)
            {
                eatenUniquieTitan.Transfer(eater);
            }
        }
        public static void RegisterTitan(Titan titan, bool canGetFreeTitan = true)
        {
            titans.Add(titan);
            Utility.InvokeAfterDelay(0.2f, () =>
            {
                Debug.Log("nft " + titan.needFirstTitanization);
                if (titan.needFirstTitanization)
                {
                    if (canGetFreeTitan)
                    {
                        var freeUniqueTitans = uniqueTitans.Where(uniqueTitan => uniqueTitan.currentOwner == null).ToList();
                        if (freeUniqueTitans.Count > 0)
                        {
                            if (SpinalSyringe.priorityTitan != "none")
                            {
                                var freePriorTitan = freeUniqueTitans.Where(freeTitan => freeTitan.name == SpinalSyringe.priorityTitan);
                                if (freePriorTitan.ToArray().Length > 0)
                                {
                                    freePriorTitan.First().Transfer(titan);
                                }
                                else
                                {
                                    freeUniqueTitans.PickRandom().Transfer(titan);
                                }
                            }
                            else
                            {
                                freeUniqueTitans.PickRandom().Transfer(titan);
                            }
                        }
                    }
                }
            });
        }
        public static void DeregisterTitan(Titan titan)
        {
            foreach (var uniqueTitan in titan.myTitans)
            {
                uniqueTitan.currentOwner = null;
            }
            titans.Remove(titan);
        }
    }
    public class UniqueTitan
    {
        public string name;
        public Action<PhysicalBehaviour> onArmUsedContinuously;
        public Action<PhysicalBehaviour> onArmUse;
        public Action<PersonBehaviour> onAfterMorph;

        public Action<PersonBehaviour, Titan> onMorph;
        public Action<PersonBehaviour> onDemorph;
        public Action<Collision2D> onBite;
        public Action<PersonBehaviour> onBite2;
        public Titan currentOwner;

        public Texture2D skinMouthOpen;
        public Texture2D skinMouthClose;

        public float punchForce;
        public float scale;
        public bool changeTextures = true;
        public bool canMorph = true;

        public UniqueTitan(string name, float scale, Texture2D skinOpen, Texture2D skinClosed, Action<PhysicalBehaviour> onArmUsedContinuously, Action<PhysicalBehaviour> onArmUse, Action<PersonBehaviour> onAfterMorph, Action<Collision2D> onBite = null, float punchArmForce = 1)
        {
            this.name = name;
            this.onArmUse = onArmUse;
            this.onArmUsedContinuously = onArmUsedContinuously;
            this.onMorph = OnMorph;
            this.skinMouthOpen = skinOpen;
            this.skinMouthClose = skinClosed;
            this.scale = scale;
            this.onAfterMorph = onAfterMorph;
            this.onBite = onBite;
            this.punchForce = punchArmForce;
        }
        private void OnMorph(PersonBehaviour personBehaviour, Titan titan)
        {
            if (changeTextures)
                personBehaviour.SetBodyTextures(skinMouthOpen, null, null, skinMouthClose.width / 18);
            onAfterMorph.Invoke(personBehaviour);
        }
        internal void Transfer(Titan titan)
        {
            currentOwner = titan;
        }
        public IEnumerator BiteAction(Collision2D collision, PersonBehaviour personBehaviour)
        {
            Debug.Log("BiteAction");
            if (changeTextures)
                personBehaviour.SetBodyTextures(skinMouthClose);
            if (onBite != null)
            {
                onBite.Invoke(collision);
            }
            if (onBite2 != null)
            {
                onBite2.Invoke(personBehaviour);
            }
            yield return new WaitForSeconds(0.2f);
            if (currentOwner.personBehaviour == personBehaviour)
            {
                if (changeTextures)
                    personBehaviour.SetBodyTextures(skinMouthOpen);
            }
        }
    }
    public class TitanRegrowthController : RegrowthModule.StandardPassiveController
    {
        public Titan titan;
        public override bool createFakeLimbs => true;
        public override bool DontRegrowthDead => true;
        public override LimbDestroyType destroyType => LimbDestroyType.Disintegrate;
        private float timeToRegrowth
        {
            get
            {
                if (titan == null)
                {
                    return 1;
                }
                if (titan.transformed)
                {
                    return 6f;
                }
                else
                {
                    return 3f;
                }
            }
        }
        public override float PassiveTimeUpdate => timeToRegrowth;
        public override float StepAcidProgress => timeToRegrowth / 1000f;
        public override float StepTimeAcidProgress => timeToRegrowth / 10000f;
        public override void AfterStart()
        {
            titan = gameObject.GetComponent<Titan>();
        }
        public override void OnPassiveUpdate()
        {
            if (!titan.transformed)
            {
                base.OnPassiveUpdate();
            }
        }
        public override void OnRegrowthLimb(LimbBehaviour limbBehaviour)
        {
            StartCoroutine(RegrowthEffect(limbBehaviour));
            SmokeCreator._Instance.CreateSmoke(limbBehaviour.transform, timeToRegrowth, (a) => { });
            titan.FixYellowLights();
            regrowthModule.RepositingLimb(limbBehaviour);
        }
        public override void AfterCreateFakeLimbs(PersonBehaviour fakePerson)
        {
            if (fakePerson.gameObject.TryGetComponent(out Titan titan))
            {
                titan.Destroy();
            }
            foreach (var limb in fakePerson.Limbs.Where(l => l.gameObject.activeSelf))
            {
                StartCoroutine(RotLimb(limb));
            }
        }
        private IEnumerator RotLimb(LimbBehaviour limbBehaviour)
        {
            SmokeCreator._Instance.CreateSmoke(limbBehaviour.transform, timeToRegrowth, (a) => { });
            for (float i = 0; i < 1; i += StepAcidProgress)
            {
                yield return new WaitForSeconds(StepTimeAcidProgress);
                limbBehaviour.SkinMaterialHandler.renderer.material.SetFloat("_AcidProgress", i);
            }
            for (int i = 800; i > 0; i -= 5)
            {
                yield return new WaitForSeconds(0.0125f);
                float alpha = (float)i / (float)800;
                limbBehaviour.PhysicalBehaviour.spriteRenderer.color = new Color(limbBehaviour.PhysicalBehaviour.spriteRenderer.color.r, limbBehaviour.PhysicalBehaviour.spriteRenderer.color.g, limbBehaviour.PhysicalBehaviour.spriteRenderer.color.b, alpha);
            }
            limbBehaviour.PhysicalBehaviour.Disintegrate();
        }
    }
    public class Titan : MonoBehaviour
    {
        public struct BodyParts
        {
            public Transform[] arms;
            public Transform head;
        }
        private BodyParts bodyParts;
        public bool canGetRandomUniqueTitan = false;
        [SkipSerialisation]
        public PersonBehaviour personBehaviour;
        private Bite biteComponent;
        public float mutatedScale;
        public bool transformed = false;
        public Vector3 startPersonScale;
        private static GameObject explosionPrefab = Resources.Load<GameObject>("Prefabs/SyringeExplosion");
        public SerializedHuman originalHuman;
        public bool newlySpawned = true;
        [SkipSerialisation]
        public bool dead = false;
        internal UniqueTitan currentTitan;
        private List<ContextMenuButton> buttons = new List<ContextMenuButton>();
        private PhysicalBehaviour physicalBehaviour;
        public bool needFirstTitanization = true;
        public List<ParticleSystem> yellowLights;
        public string nameCurrentTitan = "";
        public string[] myOldTitans = new string[] { };
        [SkipSerialisation]
        public float timeForFirstTitanization = -1f;
        [SkipSerialisation]
        public bool transformationProccess = false;
        [SkipSerialisation]
        public TitanRegrowthController regrowthController;
        [SkipSerialisation]
        public bool IsUnique
        {
            get
            {
                if (AttackTitanSystem2.uniqueTitans.Select(uniqueTitan => uniqueTitan.currentOwner).Contains(this))
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }
        internal UniqueTitan[] myTitans
        {
            get
            {
                return AttackTitanSystem2.uniqueTitans.Where(titan => titan.currentOwner == this).ToArray();
            }
        }
        public void OnBeforeSerialise()
        {
            if (currentTitan != null)
            {
                nameCurrentTitan = currentTitan.name;
            }
            else
            {
                nameCurrentTitan = "";
            }
            myOldTitans = myTitans.Select(titan => titan.name).ToArray();
        }
        private void OnAfterDeserialise()
        {
            Utility.InvokeAfterDelay(0.0001f, () =>
            {
                if (nameCurrentTitan != "")
                {
                    var tryTitan = AttackTitanSystem2.GetUniqueTitan(nameCurrentTitan);
                    if (tryTitan != null)
                    {
                        if (tryTitan.currentOwner == null)
                        {
                            tryTitan.Transfer(this);
                            currentTitan = tryTitan;
                            if (transformed)
                            {
                                tryTitan.onMorph.Invoke(gameObject.GetComponent<PersonBehaviour>(), this);
                            }
                        }
                    }
                }
                foreach (var myOldTitan in myOldTitans)
                {
                    var tryTitan = AttackTitanSystem2.GetUniqueTitan(myOldTitan);
                    if (tryTitan != null)
                    {
                        if (tryTitan.currentOwner == null)
                        {
                            tryTitan.Transfer(this);
                        }
                    }
                }
            });
        }
        private void Start()
        {
            personBehaviour = gameObject.GetComponent<PersonBehaviour>();
            AutoLimbRepFix();
            mutatedScale = UnityEngine.Random.Range(1.5f, 3f);
            biteComponent = personBehaviour.Limbs[0].gameObject.GetOrAddComponent<Bite>();
            biteComponent.onBite = (col, limb) => OnBite(col, limb);
            AttackTitanSystem2.RegisterTitan(this, canGetRandomUniqueTitan);
            canGetRandomUniqueTitan = false;
            bodyParts = new BodyParts()
            {
                arms = new Transform[] { personBehaviour.transform.Find("FrontArm/LowerArmFront"), personBehaviour.transform.Find("BackArm/LowerArm") },
                head = personBehaviour.transform.Find("Head"),
            };
            var regrowthModule = gameObject.GetOrAddComponent<RegrowthModule>();
            regrowthController = gameObject.GetOrAddComponent<TitanRegrowthController>();
            regrowthModule.controller = regrowthController;
            if (newlySpawned)
            {
                newlySpawned = false;
                startPersonScale = personBehaviour.transform.localScale;

                originalHuman.Objects = ObjectStateConverter.Convert(personBehaviour.Limbs.Select(limb => limb.gameObject).ToArray(), transform.position).ToList();
            }
            physicalBehaviour = personBehaviour.Limbs[0].gameObject.GetComponent<PhysicalBehaviour>();
            foreach (var arm in new LimbBehaviour[] { personBehaviour.Limbs[11], personBehaviour.Limbs[13] })
            {
                arm.gameObject.GetOrAddComponent<TitanPunchArm>().titan = this;
            }
            foreach (var limb in personBehaviour.Limbs)
            {
                limb.PhysicalBehaviour.ForceNoChargeParticles = true;
            }
            if (gameObject.transform.localScale.z == 0)
            {
                gameObject.transform.localScale = new Vector3(gameObject.transform.localScale.x, gameObject.transform.localScale.y, 1);
            }
            foreach (var limb in new LimbBehaviour[] { personBehaviour.Limbs[11], personBehaviour.Limbs[13] })
            {
                var biteSelf = limb.gameObject.GetOrAddComponent<BiteSelfLimb>();
                biteSelf.titan = this;
                biteSelf.biteComponent = biteComponent;
            }
            PrepareYellowLights();
            RegisterButtons();
            StartCoroutine(FirstTitanization());
        }
        public void SetAcidProgress(float progress)
        {
            foreach (var limbBehaviour in personBehaviour.Limbs)
            {
                limbBehaviour.SkinMaterialHandler.renderer.material.SetFloat("_AcidProgress", progress);
            }
        }
        private void SetAcidProgress(LimbBehaviour limbBehaviour, float progress)
        {
            limbBehaviour.SkinMaterialHandler.renderer.material.SetFloat("_AcidProgress", progress);
        }
        private float GetAcidProgress(LimbBehaviour limbBehaviour)
        {
            return limbBehaviour.SkinMaterialHandler.renderer.material.GetFloat("_AcidProgress");
        }
        private bool HasBleeding()
        {
            foreach (var limb in personBehaviour.Limbs)
            {
                if (limb.CirculationBehaviour.BleedingRate > 0)
                {
                    return true;
                }
            }
            return false;
        }
        private void RegisterButtons()
        {
            foreach (var uniqueTitan in AttackTitanSystem2.uniqueTitans)
            {
                buttons.Add(new ContextMenuButton(() => myTitans.Contains(uniqueTitan) && !transformed && HasBleeding() && personBehaviour.IsAlive() && currentTitan == null, "morphTo" + uniqueTitan.name, "Morph to " + uniqueTitan.name, "Morph to " + uniqueTitan.name, () =>
                {
                    currentTitan = uniqueTitan;
                    Titanization();
                    uniqueTitan.onMorph.Invoke(personBehaviour, this);
                }));
            }
            buttons.Add(new ContextMenuButton(() => transformed && IsUnique, "demorph", "Leave titan", "Leave titan", () =>
            {
                if (transformed)
                {
                    Dead();
                }
            }));
            foreach (var arm in bodyParts.arms)
            {
                arm.gameObject.AddComponent<UseEventTrigger>().Action = () =>
                {
                    if (currentTitan != null)
                    {
                        currentTitan.onArmUse(arm.gameObject.GetPhysicalBehaviour());
                    }
                };
            }
            physicalBehaviour.ContextMenuOptions.Buttons.AddRange(buttons);
        }
        private void DeregisterButtons()
        {
            foreach (var button in buttons)
            {
                physicalBehaviour.ContextMenuOptions.Buttons.Remove(button);
            }
            buttons = new List<ContextMenuButton>();
        }
        public void Dead()
        {
            if (!dead)
            {
                dead = true;
                if (transformed)
                {
                    if (IsUnique)
                    {
                        if (currentTitan != null)
                        {
                            if (currentTitan.onDemorph != null)
                            {
                                currentTitan.onDemorph.Invoke(personBehaviour);
                            }
                        }
                        StartCoroutine(RespawnOwnerCor());
                    }
                    personBehaviour.Braindead = true;
                    foreach (var limb in personBehaviour.Limbs)
                    {
                        limb.CirculationBehaviour.IsPump = false;
                        limb.CirculationBehaviour.BloodFlow = 0;
                        limb.Health = 0;
                    }
                    foreach (var limb in personBehaviour.Limbs)
                    {
                        limb.PhysicalBehaviour.Selectable = false;
                        limb.PhysicalBehaviour.gameObject.layer = 10;
                        limb.gameObject.GetOrAddComponent<Undraggable>();
                    }
                    StartCoroutine(DeadAction());
                }
            }
        }
        private void RespawnOwner()
        {
            StartCoroutine(RespawnOwnerCor());
        }
        public IEnumerator RespawnOwnerCor()
        {
            Vector3 upperBodyPos = personBehaviour.Limbs[1].transform.position;
            GameObject[] serializedLimbs = ObjectStateConverter.Convert(originalHuman.Objects, upperBodyPos, false);
            var newOwner = serializedLimbs[0].GetComponent<PersonBehaviour>();
            foreach (var limb in newOwner.Limbs)
            {
                limb.gameObject.GetComponent<FreezeBehaviour>().Destroy();
                limb.PhysicalBehaviour.rigidbody.bodyType = RigidbodyType2D.Dynamic;
            }
            var newOwnerTitan = newOwner.gameObject.GetOrAddComponent<Titan>();
            newOwnerTitan.currentTitan = null;
            newOwnerTitan.needFirstTitanization = false;
            newOwnerTitan.originalHuman = originalHuman;
            AttackTitanSystem2.TransferTitans(newOwnerTitan, this);

            List<(LimbBehaviour, Vector2)> points = new List<(LimbBehaviour, Vector2)>();
            foreach (var limb in newOwner.Limbs)
            {
                if (limb.Joint != null && limb.Joint.connectedBody != null)
                {
                    points.Add((limb, limb.Joint.connectedAnchor));
                }
            }
            foreach (var limb in newOwner.Limbs)
            {
                Vector2 oldAnchorPosition = new Vector2(0, 0);
                if (limb.Joint != null && limb.Joint.connectedAnchor != null)
                {
                    oldAnchorPosition = points.Where(point => point.Item1 == limb).First().Item2;
                }
                if (limb.Joint != null && limb.Joint.connectedAnchor != null && limb.Joint.connectedAnchor != oldAnchorPosition)
                {
                    limb.Joint.autoConfigureConnectedAnchor = false;
                    limb.Joint.connectedAnchor = oldAnchorPosition;
                }
            }
            foreach (var limb in newOwner.Limbs)
            {
                limb.transform.position = upperBodyPos;
            }
            yield return new WaitForSeconds(0.05f);
            foreach (var limb in newOwner.Limbs)
            {
                Vector2 oldAnchorPosition = new Vector2(0, 0);
                if (limb.Joint != null && limb.Joint.connectedAnchor != null)
                {
                    oldAnchorPosition = points.Where(point => point.Item1 == limb).First().Item2;
                }
                if (limb.Joint != null && limb.Joint.connectedAnchor != null && limb.Joint.connectedAnchor != oldAnchorPosition)
                {
                    limb.Joint.autoConfigureConnectedAnchor = false;
                    limb.Joint.connectedAnchor = oldAnchorPosition;
                }
            }
            AutoLimbRepFix();
            yield return new WaitForSeconds(1.2f);
            foreach (var limb in newOwner.Limbs)
            {
                if (limb.Joint != null && limb.Joint.connectedAnchor != null)
                {
                    limb.Joint.autoConfigureConnectedAnchor = true;
                }
            }
            Debug.Log("Respawning Success");
        }
        private void AutoLimbRepFix()
        {
            foreach (var limb in personBehaviour.Limbs)
            {
                foreach (Component Component in limb.gameObject.GetComponentsInChildren<Component>())
                {
                    if (Component.GetType().Name.Contains("AutoLimbReposition"))
                    {
                        Utility.SetExternField(Component, "EnablePositioning", false);
                    }
                }
            }
        }
        internal IEnumerator Scale(Vector3 scale)
        {
            List<(LimbBehaviour, Vector2)> points = new List<(LimbBehaviour, Vector2)>();
            foreach (var limb in personBehaviour.Limbs)
            {
                if (limb.Joint != null && limb.Joint.connectedBody != null)
                {
                    points.Add((limb, limb.Joint.connectedAnchor));
                }
            }
            foreach (var limb in personBehaviour.Limbs)
            {
                limb.gameObject.transform.localScale = new Vector3(Mathf.Abs(scale.x), scale.y, scale.z);
            }
            var upperBodyPos = personBehaviour.Limbs[1].transform.position;
            foreach (var limb in personBehaviour.Limbs)
            {
                limb.transform.position = upperBodyPos;
            }
            for (int i = 0; i < 5; i++)
            {
                yield return new WaitForSeconds(0.05f);
                foreach (var limb in personBehaviour.Limbs)
                {
                    Vector2 oldAnchorPosition = new Vector2(0, 0);
                    if (limb.Joint != null && limb.Joint.connectedAnchor != null)
                    {
                        oldAnchorPosition = points.Where(point => point.Item1 == limb).First().Item2;
                    }
                    if (limb.Joint != null && limb.Joint.connectedAnchor != null && limb.Joint.connectedAnchor != oldAnchorPosition)
                    {
                        limb.Joint.autoConfigureConnectedAnchor = false;
                        limb.Joint.connectedAnchor = oldAnchorPosition;
                    }
                }
            }
        }
        private void PrepareYellowLights()
        {
            yellowLights = new List<ParticleSystem>();
            foreach (var limb in personBehaviour.Limbs)
            {
                var ChargedParticlePrefab = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Prefabs/ChargedParticles"), limb.transform.position, Quaternion.identity, limb.transform);
                ChargedParticlePrefab.AddComponent<Optout>();
                var ChargedParticleSystem = ChargedParticlePrefab.GetComponent<ParticleSystem>();
                ChargedParticleSystem.startColor = new Color(1, 0.5f, 0, 1);
                var psr = ChargedParticleSystem.GetComponent<ParticleSystemRenderer>();
                ChargedParticleSystem.startSize = 0.3f;
                var newMaterial = Instantiate(psr.trailMaterial);
                newMaterial.color = new Color(1, 0.5f, 0, 1);
                psr.trailMaterial = newMaterial;
                var psr2 = ChargedParticlePrefab.transform.GetChild(0).gameObject.GetComponent<ParticleSystemRenderer>();
                var newMaterial2 = Instantiate(psr2.material);
                newMaterial2.color = new Color(1f, 0.56f, 0f, 10);
                psr2.material = newMaterial2;
                ParticleSystem.ShapeModule shape = ChargedParticleSystem.shape;
                shape.spriteRenderer = limb.GetComponent<SpriteRenderer>();
                yellowLights.Add(ChargedParticleSystem);
            }
        }
        public void FixYellowLights()
        {
            foreach (var yellowLight in yellowLights)
            {
                yellowLight.gameObject.Destroy();
            }
            yellowLights.Clear();
            PrepareYellowLights();
        }
        private void PlayYellowLights()
        {
            foreach (var light in yellowLights)
            {
                var emission = light.emission;
                emission.rateOverTime = new ParticleSystem.MinMaxCurve(30);
                light.Play();
            }
        }
        private void StopYellowLights()
        {
            foreach (var light in yellowLights)
            {
                var emission = light.emission;
                emission.rateOverTime = new ParticleSystem.MinMaxCurve(0);
                light.Stop();
            }
        }
        private IEnumerator DeadAction()
        {
            foreach (var limb in personBehaviour.Limbs)
            {
                SmokeCreator._Instance.CreateSmoke(limb.transform, 5, (smoke) =>
                {
                    var ps = smoke.GetComponent<ParticleSystem>();

                });
            }
            List<(LimbBehaviour, float)> acidProgressInfo = new List<(LimbBehaviour, float)>();
            foreach (var limb in personBehaviour.Limbs)
            {
                acidProgressInfo.Add((limb, GetAcidProgress(limb)));
            }
            for (float i = 0; i < 1; i += 0.01f)
            {
                yield return new WaitForSeconds(0.05f);
                foreach (var acidProgressI in acidProgressInfo)
                {
                    SetAcidProgress(acidProgressI.Item1, Mathf.Clamp(i, acidProgressI.Item2, 1));
                }
            }
            for (int i = 800; i > 0; i -= 5)
            {
                yield return new WaitForSeconds(0.0125f);
                float alpha = (float)i / (float)800;
                foreach (var limb in personBehaviour.Limbs)
                {
                    limb.PhysicalBehaviour.spriteRenderer.color = new Color(limb.PhysicalBehaviour.spriteRenderer.color.r, limb.PhysicalBehaviour.spriteRenderer.color.g, limb.PhysicalBehaviour.spriteRenderer.color.b, alpha);
                }
            }
            foreach (var limb in personBehaviour.Limbs)
            {
                limb.PhysicalBehaviour.Disintegrate();
            }
        }
        public void Titanization()
        {
            transformed = true;
            dead = false;
            personBehaviour.Limbs[1].gameObject.GetOrAddComponent<StabIssue>();
            foreach (var limb in personBehaviour.Limbs)
            {
                limb.gameObject.GetComponent<FreezeBehaviour>().Destroy();
                limb.PhysicalBehaviour.rigidbody.bodyType = RigidbodyType2D.Dynamic;
                limb.SkinMaterialHandler.ClearAllDamage();
            }
            if (currentTitan == null)
            {
                StartCoroutine(Scale(startPersonScale * mutatedScale));
                foreach (var limb in personBehaviour.Limbs)
                {
                    limb.Vitality *= 0.1f;
                    limb.RegenerationSpeed *= 100f;
                    limb.ImpactPainMultiplier *= 0.01f;
                    limb.InitialHealth *= 100f;
                    limb.Health = limb.InitialHealth;
                    limb.BreakingThreshold *= 100f;
                    limb.ImpactDamageMultiplier *= 0.01f;
                    limb.ShotDamageMultiplier *= 0.01f;
                    limb.CirculationBehaviour.HealBleeding();
                    limb.SkinMaterialHandler.intensityMultiplier = 0.2f;
                    limb.ChangeLimbHealthBar((obj) =>
                    {
                        obj.transform.localScale = obj.transform.localScale * mutatedScale;
                    });
                }
                if (AttackTitanSystem2.regularTitans.Count > 0)
                {
                    AttackTitanSystem2.regularTitans.PickRandom().Invoke(personBehaviour);
                }
            }
            else
            {
                StartCoroutine(Scale(startPersonScale * currentTitan.scale));
                foreach (var limb in personBehaviour.Limbs)
                {
                    limb.gameObject.GetOrAddComponent<AntiEmp>();
                    limb.ChangeLimbHealthBar((obj) =>
                    {
                        obj.transform.localScale = obj.transform.localScale * currentTitan.scale;
                    });
                }
                gameObject.GetOrAddComponent<AntiWater>();
            }
            StartCoroutine(TitanizationEffect());
        }
        internal void CreateVapor(Transform parent)
        {
            var vaporExplosion = Instantiate(explosionPrefab);
            var pseudoChild = vaporExplosion.AddComponent<PseudoChild>();
            pseudoChild.Parent = parent;
            pseudoChild.RotationSync = false;
            pseudoChild.DeleteAfterParentDestroy = 5;
            vaporExplosion.transform.position = parent.transform.position;
            vaporExplosion.GetComponent<AudioSource>().Destroy();
            vaporExplosion.GetComponent<ParticleSystem>().startColor = Color.white;
            vaporExplosion.GetComponent<ParticleSystem>().Play();
            vaporExplosion.GetComponent<SyringeExplosionBehaviour>().Destroy();
        }

        private IEnumerator FirstTitanization()
        {
            if (needFirstTitanization && !transformed)
            {
                if (timeForFirstTitanization == -1f) yield return new WaitForSeconds(UnityEngine.Random.Range(4f, 7f));
                else yield return new WaitForSeconds(timeForFirstTitanization);
                if (!IsUnique)
                {
                    Titanization();
                }
            }
        }
        internal IEnumerator SkinAugmentation()
        {
            transformationProccess = true;
            for (int i = 0; i < 101; i++)
            {
                float delta = 1f - (i / 100f);
                SetAcidProgress(delta);
                yield return new WaitForSeconds(0.075f);
            }
            transformationProccess = false;
        }
        private void FixedUpdate()
        {
        }
        internal IEnumerator TitanizationEffect()
        {
            List<LightSprite> lights = new List<LightSprite>();
            foreach (var limb in personBehaviour.Limbs.Where(limb => limb.gameObject.activeSelf))
            {
                SmokeCreator._Instance.CreateSmoke(limb.transform, 5, (smoke) =>
                {
                });
            }
            StartCoroutine(SkinAugmentation());
            foreach (var limb in personBehaviour.Limbs.Where(limb => limb.gameObject.activeSelf))
            {
                lights.Add(ModAPI.CreateLight(limb.transform, Color.yellow, 10, 10));
            }
            CustomLightningBehaviour._Instance.SetColor(Color.yellow);
            yield return new WaitForSeconds(0.5f);
            var startBrightness = lights[0].Brightness;
            for (float brightness = startBrightness; brightness > 0; brightness -= 0.05f)
            {
                CustomLightningBehaviour._Instance.Shot(personBehaviour.Limbs[0].transform.position.x);
                foreach (var light in lights)
                {
                    light.Brightness = brightness;
                }
                yield return new WaitForSeconds(0.01f);
            }
            foreach (var light in lights)
            {
                light.gameObject.Destroy();
            }

        }
        private void Update()
        {
            if (!transformed && HasBleeding() && personBehaviour.IsAlive())
            {
                PlayYellowLights();
            }
            else
            {
                StopYellowLights();
            }
            if (!dead)
            {
                if (transformed && personBehaviour.Limbs[1].CirculationBehaviour.StabWoundCount == 0 && !dead)
                {
                    foreach (var limb in personBehaviour.Limbs)
                    {
                        limb.Numbness = 0;
                        limb.CirculationBehaviour.AddLiquid(limb.GetOriginalBloodType(), (Mathf.Max(0f, 1f - limb.CirculationBehaviour.GetAmount(limb.GetOriginalBloodType()))) * 2);
                        limb.CirculationBehaviour.HealBleeding();
                        limb.CirculationBehaviour.IsPump = limb.CirculationBehaviour.WasInitiallyPumping;
                    }
                    personBehaviour.Consciousness = 1;
                    personBehaviour.PainLevel = 0;
                }
                if (currentTitan != null)
                {
                    foreach (var arm in bodyParts.arms)
                    {
                        var phys = arm.gameObject.GetPhysicalBehaviour();
                        if (phys.IsBeingUsedContinuously())
                        {
                            currentTitan.onArmUsedContinuously.Invoke(phys);
                        }
                    }
                }
            }
            if (personBehaviour.IsAlive() && transformed && regrowthController.inRegrowth.Count == 0)
            {
                foreach (LimbBehaviour limb in personBehaviour.Limbs)
                {
                    if (limb.TryGetComponent(out HingeJoint2D Joint))
                    {
                        Joint.breakForce = float.PositiveInfinity;
                        Joint.breakTorque = float.PositiveInfinity;
                    }
                    limb.BreakingThreshold = float.PositiveInfinity;
                    limb.IsLethalToBreak = false;
                }
            }
        }
        private void OnBite(Collision2D collision2D, LimbBehaviour limbBehaviour)
        {
            if (!dead)
            {
                Debug.Log("OnBite");
                if (transformed)
                {
                    if (currentTitan != null)
                    {
                        if (currentTitan.currentOwner == this)
                        {
                            StartCoroutine(currentTitan.BiteAction(collision2D, personBehaviour));
                        }
                    }
                    if (AttackTitanSystem2.IsTitan(limbBehaviour.Person))
                    {
                        var titan = AttackTitanSystem2.GetTitan(limbBehaviour.Person);
                        if (!titan.transformed)
                        {
                            if (limbBehaviour == limbBehaviour.Person.Limbs[0])
                            {
                                AttackTitanSystem2.TransferTitans(this, titan);
                                limbBehaviour.Crush();
                            }
                            else
                            {
                                limbBehaviour.Crush();
                            }
                        }
                    }
                    else
                    {
                        limbBehaviour.Crush();
                    }
                }
            }
        }
        private void OnDestroy()
        {
            AttackTitanSystem2.DeregisterTitan(this);
        }
        public void CreateWeapon(GripBehaviour gripBehaviour, MorpherWeapon morpherWeapon)
        {
            if (gripBehaviour.CurrentlyHolding != null)
            {
                gripBehaviour.DropObject();
            }
            var item = Instantiate(morpherWeapon.originalItem.Prefab);
            if (morpherWeapon.sprite)
            {
                item.GetSpriteRenderer().sprite = morpherWeapon.sprite;
                item.FixColliders();
            }
            var direction = gripBehaviour.transform.root.localScale.x > 0 ? 1 : -1;
            item.transform.localScale = new Vector3(item.transform.localScale.x * direction, item.transform.localScale.y);
            item.transform.position = gripBehaviour.gameObject.transform.position;
            var rotation = gripBehaviour.gameObject.transform.rotation;
            rotation.eulerAngles = new Vector3(rotation.eulerAngles.x, rotation.eulerAngles.y, rotation.eulerAngles.z + (morpherWeapon.offsetRotation * direction));
            item.transform.rotation = rotation;
            morpherWeapon.afterSpawn.Invoke(item);
            GripAttach(gripBehaviour, item.GetPhysicalBehaviour(), morpherWeapon.offsetPosition);
        }
        public static void GripAttach(GripBehaviour gripBehaviour, PhysicalBehaviour physicalBehaviour, Vector2 holdingPos)
        {
            typeof(GripBehaviour).GetMethod("Attach", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance).Invoke(gripBehaviour, new object[] { physicalBehaviour, holdingPos });
        }
        public class MorpherWeaponBehaviour : MonoBehaviour, Messages.IOnGripped, Messages.IOnDrop
        {
            public Action<GameObject, GripBehaviour> onPickup;
            public Action<GameObject, GripBehaviour> onDrop;
            public void OnDrop(GripBehaviour formerGripper)
            {
                if (onDrop != null)
                {
                    onDrop.Invoke(gameObject, formerGripper);
                }
            }
            public void OnGripped(GripBehaviour gripper)
            {
                if (onPickup != null)
                {
                    onPickup.Invoke(gameObject, gripper);
                }
            }
        }
        public struct MorpherWeapon
        {
            public string GUID;
            public string name;
            public SpawnableAsset originalItem;
            public Vector2 offsetPosition;
            public float offsetRotation;
            [SkipSerialisation]
            public Sprite sprite;
            public Action<GameObject> afterSpawn;
            public MorpherWeapon(string name, SpawnableAsset originalItem, Vector2 offsetPosition, float offsetRotation, Sprite sprite, Action<GameObject> afterSpawn)
            {
                GUID = Guid.NewGuid().ToString();
                this.name = name;
                this.originalItem = originalItem;
                this.offsetPosition = offsetPosition;
                this.offsetRotation = offsetRotation;
                this.sprite = sprite;
                this.afterSpawn = afterSpawn;
            }
        }
        public class Bite : MonoBehaviour
        {
            [SkipSerialisation]
            public float radiusFind = 0.1f;
            private Vector2 point = new Vector2(0.1f, -0.1f);
            private GameObject pointObj;
            public Action<Collision2D, LimbBehaviour> onBite;
            private PersonBehaviour personBehaviour;
            public Vector2 offset = new Vector2(0.15f, -0.1f);
            private void Start()
            {
                personBehaviour = gameObject.GetComponent<LimbBehaviour>().Person;
                pointObj = new GameObject("point");
            }
            private void Update()
            {
                pointObj.transform.position = gameObject.transform.TransformPoint(offset);
            }
            private void OnCollisionEnter2D(Collision2D collision)
            {
                if (NearMouth(collision) && personBehaviour.IsAlive())
                {
                    if (collision.gameObject.TryGetComponent(out LimbBehaviour limb))
                    {
                        var colliders = Physics2D.OverlapCircleAll(pointObj.transform.position, radiusFind * Mathf.Abs(gameObject.transform.lossyScale.x)).Where(collider => !personBehaviour.Limbs.Select(limbV => limbV.gameObject).ToArray().Contains(collider.gameObject));
                        foreach (var collider in colliders)
                        {
                            if (collider.gameObject.TryGetComponent(out LimbBehaviour limbC))
                            {
                                onBite.Invoke(collision, limbC);
                            }
                        }
                    }
                }
            }
            private bool NearMouth(Collision2D collision)
            {
                var colliders = Physics2D.OverlapCircleAll(pointObj.transform.position, radiusFind * Mathf.Abs(gameObject.transform.lossyScale.x));
                if (colliders.Contains(collision.collider))
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }
            public bool NearMouth(Collider2D collider2D)
            {
                var colliders = Physics2D.OverlapCircleAll(pointObj.transform.position, radiusFind * Mathf.Abs(gameObject.transform.lossyScale.x));
                if (colliders.Contains(collider2D))
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }
            private void OnDestroy()
            {
                pointObj.Destroy();
            }
        }
    }
    public class WarHammerArm : MonoBehaviour
    {
        private GripBehaviour gripBehaviour;
        private PhysicalBehaviour physicalBehaviour;
        private Titan.MorpherWeapon hammer;
        private Sprite hammerSprite;
        public Titan titan;
        public GameObject lastWarHammerObject;
        private static void CreateParticle(Vector3 position)
        {
            var particleObject = ModAPI.CreateParticleEffect("Disintegration", position);
            particleObject.transform.localScale = new Vector3(8, 8, 1);
            var mainModule = particleObject.GetComponent<ParticleSystem>().main;
            mainModule.startColor = new ParticleSystem.MinMaxGradient(Color.white);
            particleObject.transform.GetChild(0).gameObject.Destroy();
        }
        private void Start()
        {
            gripBehaviour = gameObject.GetComponent<GripBehaviour>();
            physicalBehaviour = gripBehaviour.PhysicalBehaviour;
            hammerSprite = Utility.LoadSprite("Sprites/33.png");
            hammer = new Titan.MorpherWeapon("War Hammer", ModAPI.FindSpawnable("Power Hammer"), new Vector2(0, -0.7f), -90, hammerSprite, (obj) =>
            {
                obj.transform.localScale = obj.transform.GetLocalScale(new Vector3(4, 4, 1));
                obj.GetOrAddComponent<Optout>();
                obj.transform.Find("visual").gameObject.SetActive(false);
                var impactCollider = obj.AddComponent<BoxCollider2D>();
                impactCollider.size = new Vector2(1.4f, 0.48f);
                impactCollider.offset = new Vector2(0, 1.74f);
                var powerHammer = obj.GetComponent<PowerHammerBehaviour>();
                powerHammer.SetField("powerImpactCollider", impactCollider);
                powerHammer.RequiredImpactForce = 150000;
                powerHammer.ForceMultiplier = 5f;
                var powerHammerRewrited = obj.GetOrAddComponent<PowerHammerBehaviourRewrited>();
                powerHammerRewrited.CopyAllFields(powerHammer);
                powerHammer.Destroy();
                obj.GetOrAddComponent<TitanPunchArm>().titan = titan;
                Utility.InvokeOnStart(obj, () => obj.GetComponent<Rigidbody2D>().mass = 30000f);
                var morpherWeaponBehaviour = obj.GetOrAddComponent<Titan.MorpherWeaponBehaviour>();
                morpherWeaponBehaviour.onPickup = (pickupedObj, gripper) =>
                {
                    lastWarHammerObject = pickupedObj;
                    CreateParticle(pickupedObj.transform.position);
                };
                morpherWeaponBehaviour.onDrop = (dropObj, gripper) =>
                {
                    CreateParticle(dropObj.transform.position);
                    dropObj.Destroy();
                };
            });
        }
        private void OnDestroy()
        {
            if (lastWarHammerObject != null)
            {
                CreateParticle(lastWarHammerObject.transform.position);
                lastWarHammerObject.Destroy();
            }
        }
        private void Use()
        {
            if (lastWarHammerObject == null)
            {
                titan.CreateWeapon(gripBehaviour, hammer);
            }
        }
    }
    public class TitanPunchArm : MonoBehaviour
    {
        public Titan titan;
        private void OnCollisionEnter2D(Collision2D coll)
        {
            if (titan.transformed)
            {
                ContactPoint2D[] contacts = coll.contacts;
                if (coll.gameObject.TryGetComponent<LimbBehaviour>(out LimbBehaviour limb))
                {
                    var averageImpact = Utils.GetAverageImpulse(contacts, contacts.Length);
                    if (titan.currentTitan != null)
                    {
                        limb.Health -= titan.currentTitan.punchForce * averageImpact;
                    }
                    else
                    {
                        limb.Health -= averageImpact;
                    }
                }
            }
        }
    }
    public class AttackTitanArm : MonoBehaviour
    {
        public float recoilTime = 5;
        private float t = 0;
        private bool activated = false;
        private Rigidbody2D rb;
        private SpriteRenderer spriteRenderer;
        private bool recoiling;
        public PersonBehaviour person;
        private void Start()
        {
            rb = transform.parent.gameObject.GetComponent<Rigidbody2D>();
            spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
            var actOnCollide = transform.parent.gameObject.AddComponent<ActOnCollideOwn>();
            actOnCollide.DispatchChance = 2;
            actOnCollide.ImpactForceThreshold = 0;
            actOnCollide.Actions = (collision) =>
            {
                if (person.IsAlive())
                {
                    if (collision.gameObject.TryGetComponent(out LimbBehaviour limb))
                    {
                        if (!recoiling && activated)
                        {
                            recoiling = true;
                        }
                        if (recoiling)
                        {
                            Debug.Log("Superudar " + collision.gameObject.name);
                            if (AttackTitanSystem2.IsTitan(limb.Person))
                            {
                                collision.rigidbody.AddForce(rb.velocity * 5000f, ForceMode2D.Impulse);
                            }
                            else
                            {
                                collision.rigidbody.AddForce(rb.velocity / 100f, ForceMode2D.Impulse);
                            }
                            recoiling = false;
                            activated = false;
                            t = 0;
                        }
                    }
                    else
                    {
                        if (!recoiling && activated)
                        {
                            recoiling = true;
                        }
                        if (recoiling)
                        {
                            Debug.Log("Superudar " + collision.gameObject.name);
                            collision.rigidbody.AddForce(rb.velocity, ForceMode2D.Impulse);
                            recoiling = false;
                            activated = false;
                            t = 0;
                        }
                    }
                }
            };
        }
        private void Update()
        {
            t += Time.deltaTime;
            spriteRenderer.enabled = person.IsAlive() ? activated : false;
        }
        private void Use()
        {
            if (t > recoilTime && !activated)
            {
                activated = true;
            }
        }
    }
    public class SmokeCreator : MonoBehaviour
    {
        public static SmokeCreator _Instance;
        private static GameObject smokePrefab = ModAPI.FindSpawnable("Particle Projector").Prefab.transform.Find("smoke").gameObject;
        private void Awake()
        {
            _Instance = this;
        }
        public void CreateSmoke(Transform parent, float life, Action<GameObject> afterSpawn)
        {
            if (parent.gameObject.activeSelf)
            {
                StartCoroutine(CreateSmokeCor(parent, life, afterSpawn));
            }
        }
        public ParticleSystem CreateSmoke(Transform parent, Action<GameObject> afterSpawn, bool needSmokeCollision = true)
        {
            var smoke = Instantiate(smokePrefab);
            smoke.transform.position = parent.transform.position;
            smoke.transform.localScale = smokePrefab.transform.localScale / 7 * parent.transform.lossyScale.x;
            var pseudoChild = smoke.AddComponent<PseudoChild>();
            pseudoChild.ScaleSync = false;
            pseudoChild.RotationSync = false;
            pseudoChild.Parent = parent;
            pseudoChild.DeleteAfterParentDestroy = 0;
            if (afterSpawn != null)
            {
                afterSpawn.Invoke(smoke);
            }
            var ps = smoke.GetComponent<ParticleSystem>();
            var main = ps.main;
            var emession = ps.emission;
            var shape = ps.shape;
            main.maxParticles = 5000;
            emession.rateOverDistanceMultiplier = 250f;
            if (needSmokeCollision)
                smoke.GetOrAddComponent<SmokeCollisionDetecter>();
            shape.radius = 1;
            shape.angle = 90;
            shape.arc = 1;
            shape.randomDirectionAmount = 1f;
            shape.radiusSpeedMultiplier = 1;
            main.simulationSpeed = 20;
            main.simulationSpace = ParticleSystemSimulationSpace.Custom;
            return ps;
        }
        internal IEnumerator CreateSmokeCor(Transform parent, float life, Action<GameObject> afterSpawn)
        {
            var smoke = Instantiate(smokePrefab);
            smoke.transform.position = parent.transform.position;
            smoke.transform.localScale = smokePrefab.transform.localScale / 7 * parent.transform.lossyScale.x;
            var pseudoChild = smoke.AddComponent<PseudoChild>();
            pseudoChild.ScaleSync = false;
            pseudoChild.RotationSync = false;
            pseudoChild.Parent = parent;
            pseudoChild.DeleteAfterParentDestroy = 0;
            if (afterSpawn != null)
            {
                afterSpawn.Invoke(smoke);
            }
            var ps = smoke.GetComponent<ParticleSystem>();
            var main = ps.main;
            var emession = ps.emission;
            var shape = ps.shape;
            main.maxParticles = 5000;
            emession.rateOverDistanceMultiplier = 250f;
            smoke.GetOrAddComponent<SmokeCollisionDetecter>();
            shape.radius = 1;
            shape.angle = 90;
            shape.arc = 1;
            shape.randomDirectionAmount = 1f;
            shape.radiusSpeedMultiplier = 1;
            main.simulationSpeed = 20;
            main.simulationSpace = ParticleSystemSimulationSpace.Custom;
            ps.Play();
            yield return new WaitForSeconds(life);
            ps.Stop();
            yield return new WaitForSeconds(life);
            smoke.Destroy();
        }
    }
    public class PowerHammerBehaviourRewrited : MonoBehaviour
    {
        private static readonly ContactPoint2D[] buffer = new ContactPoint2D[4];

        private static readonly Collider2D[] collbuffer = new Collider2D[64];

        private float lastImpactTime = float.MinValue;

        [SerializeField]
        private Collider2D powerImpactCollider;

        [SerializeField]
        private AudioSource mainAudioSource;

        [SerializeField]
        private PhysicalBehaviour physicalBehaviour;

        [SkipSerialisation]
        public AudioClip[] ImpactClips;

        [SkipSerialisation]
        public float ForceMultiplier = 1f;

        [SkipSerialisation]
        public float Range = 1f;

        [SkipSerialisation]
        public float CameraShakeIntensity = 3f;

        [SkipSerialisation]
        public float RequiredImpactForce = 15f;

        [SkipSerialisation]
        public LayerMask LayersToConsider;

        [SkipSerialisation]
        public float ImpactCharge;

        [SkipSerialisation]
        public GameObject HammerEffectPrefab;

        public float ChargeMultiplier = 0f;
        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (Time.time - lastImpactTime < 1f || collision.otherCollider != powerImpactCollider)
            {
                return;
            }

            float num = Utils.GetMinImpulse(buffer, collision.GetContacts(buffer));
            if (collision.gameObject.TryGetComponent<LimbBehaviour>(out var _))
            {
                num *= 12f;
            }

            if (num <= RequiredImpactForce)
            {
                return;
            }

            ContactPoint2D contact = collision.GetContact(0);
            Vector2 normal = contact.normal;
            Vector2 point = contact.point;
            float z = Mathf.Atan2(normal.y, normal.x) * 57.29578f - 90f;
            GameObject gameObject = GameObject.Instantiate(HammerEffectPrefab, point, Quaternion.Euler(0f, 0f, z));
            Vector3 up = base.transform.up;
            if (Vector2.SignedAngle(normal, up) > 0f)
            {
                gameObject.transform.localScale = new Vector3(-1f, 1f, 1f);
            }

            float num2 = Mathf.Max(base.transform.localScale.x, base.transform.localScale.y);
            Vector2 dir = (Vector2)gameObject.transform.right.normalized * (float)((gameObject.transform.localScale.x > 0f) ? 1 : (-1));
            gameObject.transform.localScale *= num2;
            mainAudioSource.PlayOneShot(ImpactClips.PickRandom());
            CameraShakeBehaviour.main.Shake(CameraShakeIntensity * num2, base.transform.position);
            Vector2 affectingForce = dir * ForceMultiplier * num2;
            affectingForce *= Mathf.Max(1f, physicalBehaviour.Charge);
            applyForce(collision.collider);
            Vector2 pointA = point - normal;
            Vector2 pointB = point + dir * Range * num2 + normal * 3f;
            int num3 = Physics2D.OverlapAreaNonAlloc(pointA, pointB, collbuffer, LayersToConsider);
            for (int i = 0; i < num3; i++)
            {
                if (collbuffer[i].gameObject != base.gameObject)
                {
                    applyForce(collbuffer[i]);
                }
            }

            ExplosionCreator.CreatePulseExplosion(point, 2f * (physicalBehaviour.Charge + 1), 2f, soundAndEffects: false);
            lastImpactTime = Time.time;
            void applyForce(Collider2D e)
            {
                e.SendMessage("Break", dir, SendMessageOptions.DontRequireReceiver);
                if ((bool)e.attachedRigidbody)
                {
                    e.attachedRigidbody.AddForce(affectingForce * e.attachedRigidbody.mass, ForceMode2D.Impulse);
                }

                if (Global.main.PhysicalObjectsInWorldByTransform.TryGetValue(e.transform, out var value))
                {
                    value.Charge += ImpactCharge * ChargeMultiplier;
                }
            }
        }
    }
    [SkipSerialisation]
    public class PoseFixer : MonoBehaviour
    {
        public PersonBehaviour Person;
        public float radius = 0;
        private void Start()
        {
            Person = gameObject.GetComponent<PersonBehaviour>();
            if (radius == 0)
            {
                radius = Mathf.Abs(Person.Limbs[0].gameObject.transform.lossyScale.x);
            }
        }
        private bool IsTouching()
        {
            foreach (var limb in Person.Limbs)
            {
                if (limb.IsOnFloor)
                {
                    return true;
                }
            }
            return false;
        }
        private bool IsNearBounds()
        {
            foreach (var limb in Person.Limbs.Where(limb => limb.NodeBehaviour.IsConnectedToRoot))
            {
                var bounds = Physics2D.OverlapCircleAll(limb.transform.position, radius).Where(collider => collider.gameObject.layer == 11).ToArray();
                if (bounds.Length > 0)
                {
                    return true;
                }
            }
            return false;
        }
        private void LateUpdate()
        {
            if (Person & Person.IsAlive() & IsNearBounds())
            {
                if (Person.IsTouchingFloor && Person.ActivePose.State == PoseState.Protective || Person.ActivePose.State == PoseState.Flailing)
                    Person.SetPose(Person.Poses[0]);
                foreach (var limb in Person.Limbs)
                {
                    limb.IsOnFloor = true;
                    limb.DoBalanceJerk = true;
                    limb.DoStumble = false;
                }
            }
        }
        private void Update()
        {
            if (Person & Person.IsAlive() & IsTouching())
            {
                foreach (var limb in Person.Limbs)
                {
                    limb.IsOnFloor = true;
                    limb.DoBalanceJerk = true;
                    limb.DoStumble = false;
                }
                Person.ShockLevel = 0;
            }
        }
        private void FixedUpdate()
        {
            if (Person & Person.IsAlive() & IsTouching())
            {
                foreach (var limb in Person.Limbs)
                {
                    limb.IsOnFloor = true;
                    limb.DoBalanceJerk = true;
                    limb.DoStumble = false;
                }
            }
        }
    }
    public class AntiWater : MonoBehaviour
    {
        public PersonBehaviour Person;
        private void Start()
        {
            Person = gameObject.GetComponent<PersonBehaviour>();
        }
        private void FixedUpdate()
        {
            foreach (LimbBehaviour Limb in Person.Limbs)
                if (Limb.IsConsideredAlive)
                    Limb.PhysicalBehaviour.Wetness = 0;
        }
    }
    [SkipSerialisation]
    public class SoftBodyLimb : MonoBehaviour
    {
        public LimbBehaviour referenceLimb;
        public SpriteRenderer spriteRenderer;
        public Texture fleshSprite;
        public Texture damageSprite;
        public Texture boneSprite;
        private void Start()
        {
            spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
            spriteRenderer.material = referenceLimb.SkinMaterialHandler.renderer.material;
            spriteRenderer.material.SetTexture("_BoneTex", boneSprite);
            spriteRenderer.material.SetTexture("_DamageTex", damageSprite);
            spriteRenderer.material.SetTexture("_FleshTex", fleshSprite);

        }
        public void Update()
        {
            if (referenceLimb == null && !referenceLimb.gameObject.activeSelf)
            {
                gameObject.Destroy();
            }
            var material = spriteRenderer.material;
            material.SetFloat("_AcidProgress", referenceLimb.SkinMaterialHandler.renderer.material.GetFloat("_AcidProgress"));
            material.SetFloat("_BurnProgress", referenceLimb.SkinMaterialHandler.renderer.material.GetFloat("_BurnProgress"));
            material.SetFloat("_RottenProgress", referenceLimb.SkinMaterialHandler.renderer.material.GetFloat("_RottenProgress"));
            if (referenceLimb.transform.lossyScale.x < 0)
            {
                if (gameObject.transform.lossyScale.x > 0)
                {
                }
            }
            else
            {
                if (gameObject.transform.lossyScale.x < 0)
                {
                }
            }
        }
        private void FixedUpdate()
        {
            for (int i = 0; i < transform.childCount; i++)
            {
                transform.GetChild(i).gameObject.layer = referenceLimb.gameObject.layer;
            }
        }
    }
    public class AntiEmp : MonoBehaviour, Messages.IOnEMPHit
    {
        public LimbBehaviour Limb;
        public void Start() => Limb = GetComponent<LimbBehaviour>();
        public void OnEMPHit() => Limb.Health += Limb.InitialHealth;
    }
    [RequireComponent(typeof(LimbBehaviour))]
    public class BiteSelfLimb : MonoBehaviour
    {
        public LimbBehaviour limbBehaviour;
        public Titan.Bite biteComponent;
        public Titan titan;
        private void Start()
        {
            limbBehaviour = gameObject.GetComponent<LimbBehaviour>();
        }
        private void Use()
        {
            if (titan.transformed || !titan.IsUnique)
            {
                return;
            }
            if (biteComponent.NearMouth(limbBehaviour.PhysicalBehaviour.colliders[0]))
            {
                limbBehaviour.SendMessage("Shot", new Shot(limbBehaviour.transform.TransformDirection(Vector2.left), Global.main.MousePosition, 10));
                limbBehaviour.PhysicalBehaviour.Stabbed(new Stabbing());
            }
        }
    }
    public struct SerializedHuman
    {
        public List<ObjectState> Objects;
    }
    public class BeastTianRoar : MonoBehaviour
    {
        [SkipSerialisation]
        public bool Recoil = false;
        private LimbBehaviour limbBehaviour;
        private Titan titan;
        public AudioClip roar;
        private AudioSource audioSource;
        public int distanceScale = 1;
        public bool isFounder = false;
        private void Start()
        {
            limbBehaviour = gameObject.GetComponent<LimbBehaviour>();
            audioSource = gameObject.CreateAudioSource();
            Global.main.AddAudioSource(audioSource);
            audioSource.clip = roar;
            audioSource.volume = 5;
            StartCoroutine(StartDelay());
        }
        private IEnumerator StartDelay()
        {
            yield return new WaitForEndOfFrame();
            titan = AttackTitanSystem2.GetTitan(limbBehaviour.Person);
        }
        private void Use()
        {
            if (!Recoil && !titan.dead && titan.transformed)
            {
                StartCoroutine(Roar());
            }
        }
        private IEnumerator Roar()
        {
            Recoil = true;

            roar.PlayClip(transform.position, 1, 15, 10, 5, 100, limbBehaviour.transform);
            yield return new WaitForSeconds(2);
            GameObject Obj = Instantiate<GameObject>(ModAPI.FindSpawnable("EMP Generator").Prefab.GetComponent<EMPBehaviour>().Effect, gameObject.transform.position, Quaternion.identity);
            Obj.GetComponent<ParticleSystem>().startColor = Color.white;
            Obj.transform.GetChild(0).gameObject.GetComponent<ParticleSystem>().startColor = Color.yellow;
            Obj.transform.localScale *= 1 * distanceScale;
            foreach (PhysicalBehaviour Phys in Global.main.PhysicalObjectsInWorld.Where(phys => Vector2.Distance(gameObject.transform.position, phys.gameObject.transform.position) < 100 * distanceScale))
            {
                if (Phys.gameObject.TryGetComponent(out LimbBehaviour limbBehaviourA))
                {
                    if (limbBehaviourA.RoughClassification == LimbBehaviour.BodyPart.Head && AttackTitanSystem2.IsTitan(limbBehaviourA.Person))
                    {
                        var aTitan = AttackTitanSystem2.GetTitan(limbBehaviourA.Person);
                        if (aTitan.needFirstTitanization == false && !aTitan.IsUnique && !aTitan.transformed && !aTitan.canGetRandomUniqueTitan && !aTitan.dead)
                        {
                            var distance = Vector2.Distance(gameObject.transform.position, limbBehaviourA.transform.position);
                            Utility.InvokeAfterDelay(distance / 45f, () =>
                            {
                                aTitan.Titanization();
                            });
                        }
                    }
                    else if (isFounder && !AttackTitanSystem2.IsTitan(limbBehaviourA.Person))
                    {
                        var aTitan = limbBehaviourA.Person.gameObject.GetOrAddComponent<Titan>();
                        aTitan.needFirstTitanization = true;
                        aTitan.timeForFirstTitanization = 1;
                        aTitan.canGetRandomUniqueTitan = false;
                        var distance = Vector2.Distance(gameObject.transform.position, limbBehaviourA.transform.position);
                    }
                }
            }
            yield return new WaitForSeconds(10);
            Recoil = false;
        }
    }
    [RequireComponent(typeof(Titan))]
    public class ColossalSmokeController : MonoBehaviour
    {
        public Titan Titan;
        public float Power = 1f;
        public bool Activated = false;
        public float Speed = 1f;
        public List<(ParticleSystem, SmokeCollisionDetecter, PseudoChild)> values = new List<(ParticleSystem, SmokeCollisionDetecter, PseudoChild)>();
        private void Start()
        {
            Titan = gameObject.GetComponent<Titan>();
            Titan.personBehaviour.Limbs[0].gameObject.AddComponent<UseEventTrigger>().Action = () =>
            {
                Activated = !Activated;
            };
            Titan.personBehaviour.Limbs[0].PhysicalBehaviour.ContextMenuOptions.Buttons.Add(new ContextMenuButton("changeSpeedSteamEmission", "Change Speed Steam Emission", "Change Speed Steam Emission", () =>
            {
                Utils.OpenFloatInputDialog<ColossalSmokeController>(Speed, this, (s, e) =>
                {
                    Speed = Mathf.Clamp(e, 0.1f, 50f);
                }, "Change Speed Steam Emission", $"current: {Speed}");
            }));
            foreach (var limb in Titan.personBehaviour.Limbs)
            {
                var ps = SmokeCreator._Instance.CreateSmoke(limb.transform, (obj) => { });
                values.Add((ps, ps.gameObject.GetComponent<SmokeCollisionDetecter>(), ps.gameObject.GetComponent<PseudoChild>()));
            }
        }
        private void FixedUpdate()
        {
            if (Activated && Power > 0)
            {
                Power -= Time.fixedDeltaTime * Speed / 20;
                foreach (var val in values)
                {
                    if (!val.Item3.Parent.gameObject.activeSelf && val.Item1.isPlaying && !Titan.dead)
                    {
                        val.Item1.Stop();
                        val.Item2.CallbackOnTrigger = false;
                    }
                    else
                    {
                        if (!val.Item1.isPlaying)
                        {
                            val.Item1.Play();
                        }
                        if (!val.Item2.CallbackOnTrigger)
                        {
                            val.Item2.CallbackOnTrigger = true;
                        }
                    }
                }
            }
            else
            {
                foreach (var val in values)
                {
                    if (val.Item1.isPlaying)
                    {
                        val.Item1.Stop();
                    }
                    if (val.Item2.CallbackOnTrigger)
                    {
                        val.Item2.CallbackOnTrigger = false;
                    }
                }
                if (Power <= 0 && !Titan.dead)
                {
                    Titan.Dead();
                }
                else if (Power > 0 && Power < 1)
                {
                    Power += Time.fixedDeltaTime / 40;
                }
            }
            if (!Titan.dead && !Titan.transformationProccess)
            {
                Titan.SetAcidProgress(1 - Power);
            }
        }
    }
    public class StabIssue : MonoBehaviour
    {
        public Titan Titan;
        public Bounds VitalPart = new Bounds(new Vector3(-0.1f, 0, 0), new Vector3(0.1f, 0.3f));
        private void Start()
        {
            Titan = AttackTitanSystem2.GetTitan(gameObject.GetComponent<LimbBehaviour>().Person);
        }
        public void Stabbed(Stabbing stab)
        {
            if (IsWorldPointInVitalPart(stab.point))
            {
                Titan.Dead();
            }

        }
        public bool IsWorldPointInVitalPart(Vector2 worldPoint, float mindistance = 0.01f)
        {
            Vector3 vector = transform.InverseTransformPoint(worldPoint);
            if ((VitalPart.ClosestPoint(vector) - vector).sqrMagnitude <= mindistance * mindistance)
            {
                return true;
            }
            return false;
        }
    }
    public class SmokeCollisionDetecter : MonoBehaviour
    {
        private ParticleSystem particleSystem;
        public List<ParticleCollisionEvent> collisionEvents = new List<ParticleCollisionEvent>();
        public float Temperature;
        public CircleCollider2D trigger;
        public bool CallbackOnTrigger = true;

        private void Start()
        {
            particleSystem = gameObject.GetComponent<ParticleSystem>();
            var scale = Mathf.Abs(gameObject.GetComponent<PseudoChild>().Parent.transform.lossyScale.x);
            Temperature = 70 / 3 * scale;
            trigger = gameObject.AddComponent<CircleCollider2D>();
            trigger.radius = 4;
            trigger.isTrigger = true;
            gameObject.layer = 9;
        }
        private void OnTriggerStay2D(Collider2D collider)
        {
            if (!CallbackOnTrigger)
            {
                return;
            }
            if (collider.gameObject.TryGetComponent(out LimbBehaviour limbBehaviour))
            {
                if (!AttackTitanSystem2.IsTitan(limbBehaviour.Person))
                {
                    limbBehaviour.Person.AddPain(1);
                    if (limbBehaviour.PhysicalBehaviour.Temperature < Temperature)
                    {
                        limbBehaviour.PhysicalBehaviour.Temperature += Temperature / 200;
                    }
                }
            }
            else if (collider.gameObject.TryGetComponent(out PhysicalBehaviour physicalBehaviour))
            {
                if (physicalBehaviour.Temperature < Temperature)
                {
                    physicalBehaviour.Temperature += Temperature / 200;
                }
            }
        }
    }
    public static class ExplodeThing
    {
        public static void CreateExplode(Vector3 Position, float ColorMult = 1, float Size = 1, float Range = 980, float Power = 2500, params Collider2D[] Exclude)
        {
            GameObject ExplosionPrefab = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Atom Bomb").Prefab.GetComponent<AtomBombBehaviour>().ExplosionPrefab, Position, Quaternion.identity);
            foreach (ParticleSystem particleSystem in ExplosionPrefab.GetComponentsInChildren<ParticleSystem>())
            {
                particleSystem.startColor *= ColorMult;
                particleSystem.startSize *= Size;
            }
            NewAtomBombExplosionBehaviour newAtomBombExplosionBehaviour = ExplosionPrefab.GetComponent<NewAtomBombExplosionBehaviour>();
            newAtomBombExplosionBehaviour.MaxColliderSize = Range;
            newAtomBombExplosionBehaviour.MaxForceMagnitude = Power;
            foreach (Collider2D Collider2D in Exclude)
            {
                Physics2D.IgnoreCollision(newAtomBombExplosionBehaviour.ShockwaveCollider, Collider2D);
            }
        }
    }
}

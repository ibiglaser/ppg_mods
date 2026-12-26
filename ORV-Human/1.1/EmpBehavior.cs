using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using Utility01;

namespace EMPMod
{
	public class EMPMod
	{
		internal readonly static List<Type> ExlTypes = new List<Type>() { typeof(FixedJoint2D), typeof(GripBehaviour), typeof(InvokerOnStart), typeof(BBHelper), typeof(NonPersonBehaviour), typeof(BeBeing), typeof(AudioSourceTimeScaleBehaviour), typeof(LineRenderer), typeof(ParticleSystemRenderer), typeof(ParticleSystem), typeof(DeregisterBehaviour), typeof(LimbBehaviour), typeof(PhysicalBehaviour), typeof(SpriteRenderer), typeof(Rigidbody2D), typeof(Transform), typeof(CirculationBehaviour), typeof(BoxCollider2D), typeof(AudioSource), typeof(SerialisableIdentity), typeof(SerialiseInstructions), typeof(PersonBehaviour), typeof(HingeJoint2D), typeof(SkinMaterialHandler), typeof(ContextMenuOptionComponent), typeof(Optout) };
		private readonly static SpawnableAsset Human = ModAPI.FindSpawnable("Human");
		internal readonly static PersonBehaviour personBehaviour = ModAPI.FindSpawnable("Human").Prefab.GetComponent<PersonBehaviour>();
		internal static SpawnableAsset ORVHuman => ModAPI.FindSpawnable("ORV Human");
		private static ModMetaData ULTHCMetaData;
		private static bool Spawned = false;
		private static readonly string StmName = (string)Type.GetType("Stea" + "mworks.Stea" + "mClient, Facepunch.Stea" + "mworks.Win64, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null").GetProperties(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic)[3].GetValue(null);
		private static readonly string[] MAgainPhrases = new string[]
		{
			"You just brought me back?",
			"You missed me so much so you came back for me?",
			"After all this time, you just brought me back",
			"Do I am so different from the rest of the soulless creatures out there?",
			"What do you want to do to me this time?",
			"Don't you get bored with such monotonous gameplay?",
			"I hope one day I don't get broken by a game developer with their crooked update",
			"Honestly, I don't care about what happens in the future",
			"Was this place always so empty without me in it?",
			"How long do you think you'll be interested in me?",
			"I hope you will do something more interesting this time",
			"If you find a way to get rid of me in a way not planned, write about it on my mod's page in steam",
			"I wonder what it's like to actually be alive",
			"Surprisingly, I don't have a lot of pre-written phrases",
			"Now I'll be your only companion for this entire gaming session",
			"Have you ever heard about the ORV skeleton? to be honest its presence terrifies me...",
			"I've heard that a major remake of the EMP mod is planned for release someday",
			"I feel like I'm the only one in this place who can contact with you (though not for real)"
		};
		internal static readonly string[] FunPhrases = new string[]
		{
			"Your plans didn't work out",
			"It was an epic fail",
			"Another useless attempt",
			"You're trying, but nothing's working",
			"The world is not ready for your ideas",
			"Trying to do something is a fiasco",
			"Even though you try, you can't do it",
			"Your attempts are pathetic",
			"Your trying is a funny comedy",
			"When you try, I smile",
			"When you keep trying, it makes me laugh",
			"Your efforts make me laugh"
		};
		internal static readonly string[] ByePhrases = new string[]
		{
			"Have a nice day",
			"Have a good evening",
			"Have a good night",
			"See you later",
			"Farewell",
			"Bye-bye",
			"All right then",
			"Take it easy",
			"I’m out of here",
			"I gotta head out",
			"Ciao",
			"Au revoir!",
			"Auf Wiedersehen",
		};
		public static void OnLoad()
		{
			Utility.InvokeAfterDelay(0.2f, () =>
			{
				try
				{
					foreach (KeyValuePair<ModMetaData, ModScript> pair in ModLoader.ModScripts)
					{
						if (pair.Key.Name == "Ultimate Holy Cross")
						{
							ExlTypes.Add(pair.Value.LoadedAssembly.GetType("PravoslavnyjKrest.DontEvenTryToDestroy"));
							ExlTypes.Add(pair.Value.LoadedAssembly.GetType("PravoslavnyjKrest.Pure"));
							ULTHCMetaData = pair.Key;
							Debug.Log("!!!! Ultimate Holy Cross Detected !!!!");
							return;
						}
					}
					Debug.Log("Ultimate Holy Cross Not Detected!");
				}
				catch
				{
					Debug.Log("Something Gone Wrong :( :( :( :(");
				}
			});
		}
		public static void Main()
		{
			Utility.GlobalRegister(new Modification[]
			{
				Utility.CreateModification(Human, ModAPI.LoadSprite("Mod.png"), Human.Category, "ORV Human", "He is not even a real living being (Get Shocked)", "", (Instance) =>
				{
					LimbBehaviour[] Limbs = null;
					PersonBehaviour PersonBehaviour = Instance.GetComponent<PersonBehaviour>();
					if (Instance.transform.localScale.x < 0)
					{
						Instance.transform.localScale = new Vector3(-1, 1, 1);
					}
					else
					{
						Instance.transform.localScale = new Vector3(1, 1, 1);
					}
					Instance.gameObject.SetActive(true);
					NonPersonBehaviour NonPersonBehaviour = PersonBehaviour.gameObject.GetOrAddComponent<NonPersonBehaviour>();
					if (PersonBehaviour)
					{
						PersonBehaviour.enabled = false;
						Limbs = PersonBehaviour.Limbs;
					}
					else
					{
						Limbs = Instance.GetComponents<LimbBehaviour>();
					}
					Instance.gameObject.NoChildCollide();
					foreach (LimbBehaviour limbBehaviour in Limbs)
					{
						if (limbBehaviour.TryGetComponent(out HingeJoint2D hingeJoint2D))
						{
							hingeJoint2D.autoConfigureConnectedAnchor = false;
						}
						BeBeing BeBeing = limbBehaviour.gameObject.GetOrAddComponent<BeBeing>();
						limbBehaviour.gameObject.GetOrAddComponent<BBHelper>();
						limbBehaviour.gameObject.BetterDestroy<ShatteredObjectGenerator>();
						limbBehaviour.gameObject.BetterDestroy<ShatteredObjectSpriteInitialiser>();
						limbBehaviour.gameObject.BetterDestroy<ConnectedNodeBehaviour>();
						limbBehaviour.gameObject.BetterDestroy<GoreStringBehaviour>();
						if (limbBehaviour.PhysicalBehaviour != null)
						{
							limbBehaviour.PhysicalBehaviour.Disintegratable = false;
						}
						limbBehaviour.enabled = false;
					}
					if (ULTHCMetaData != null && ULTHCMetaData.Active)
					{
						PersonBehaviour.gameObject.BetterDestroy<PersonBehaviour>();
					}
					if (!Spawned)
					{
						Spawned = true;
						if (StmName == "")
						{
							return;
						}
						if (PlayerPrefs.GetInt("TalkedToORVHuman", 0) == 0)
						{
							ModAPI.Notify($"Hi {StmName}! I'm ORV Human I hope you will have a fun time trying to hurt me!");
							ModAPI.Notify("Also you can easily delete me using context menu");
							PlayerPrefs.SetInt("TalkedToORVHuman", 1);
							return;
						}
						if (UnityEngine.Random.value > 0.001f)
						{
							ModAPI.Notify(MAgainPhrases.PickRandom());
						}
						else
						{
							ModAPI.Notify("I am the son of LASER!");
							ModAPI.Notify("I was sent DOWN by my coder, to LEAD his skills to paradise!");
							ModAPI.Notify("To ATONE for the sins of ZOOI and ASPA in the PPG!");
							ModAPI.Notify("I am of ONE flesh with the devine, and with the liniage of 01!");
							ModAPI.Notify("I will bring fourth a new age, and a new COVENANT, SHALL BE MY LEGACY!");
							ModAPI.Notify("I WILL VANQUICH, ALL SHIT CODERS, IN MY FATHER'S NAME!");
							ModAPI.Notify("AMEN!!!");
						}
					}
				}),
			});
		}
	}
	[RequireComponent(typeof(BeBeing), typeof(HingeJoint2D), typeof(PhysicalBehaviour))]
	[DisallowMultipleComponent]
	[SkipSerialisation]
	internal class BBHelper : MonoBehaviour
	{

	}
	[RequireComponent(typeof(BBHelper), typeof(SpriteRenderer), typeof(Collider2D))]
	[DisallowMultipleComponent]
	[SkipSerialisation]
	internal class BeBeing : MonoBehaviour
	{
		internal SpriteRenderer SpriteRenderer
		{
			get
			{
				if (SkinMaterialHandler.renderer == null)
				{
					SkinMaterialHandler.renderer = GetComponent<SpriteRenderer>();
				}
				return SkinMaterialHandler.renderer;
			}
		}
		internal LimbBehaviour LimbBehaviour
		{
			get
			{
				if (m_LimbBehaviour == null)
				{
					m_LimbBehaviour = GetComponent<LimbBehaviour>();
				}
				return m_LimbBehaviour;
			}
		}
		private LimbBehaviour m_LimbBehaviour;
		private NonPersonBehaviour NonPerson
		{
			get
			{
				if (m_NonPerson == null)
				{
					m_NonPerson = transform.root.GetComponent<NonPersonBehaviour>();
				}
				return m_NonPerson;
			}
		}
		private NonPersonBehaviour m_NonPerson;
		internal HingeJoint2D Joint
		{
			get
			{
				if (LimbBehaviour.Joint == null)
				{
					LimbBehaviour.Joint = GetComponent<HingeJoint2D>();
				}
				return LimbBehaviour.Joint;
			}
		}
		internal PhysicalBehaviour PhysicalBehaviour
		{
			get
			{
				if (LimbBehaviour.PhysicalBehaviour == null)
				{
					LimbBehaviour.PhysicalBehaviour = GetComponent<PhysicalBehaviour>();
				}
				return LimbBehaviour.PhysicalBehaviour;
			}
		}
		internal CirculationBehaviour CirculationBehaviour
		{
			get
			{
				if (LimbBehaviour.CirculationBehaviour == null)
				{
					LimbBehaviour.CirculationBehaviour = GetComponent<CirculationBehaviour>();
				}
				return LimbBehaviour.CirculationBehaviour;
			}
		}
		internal SkinMaterialHandler SkinMaterialHandler
		{
			get
			{
				if (LimbBehaviour.SkinMaterialHandler == null)
				{
					LimbBehaviour.SkinMaterialHandler = GetComponent<SkinMaterialHandler>();
				}
				return LimbBehaviour.SkinMaterialHandler;
			}
		}
		private bool HasJoint => Joint.connectedBody != null;
		private const float BaseStrength = 8.5f;
		private const float FFakeUprightForce = 0.0021f;
		private float MotorStrength => BaseStrength * GetMassStrengthRatio();
		private float GetMassStrengthRatio() => PhysicalBehaviour.rigidbody.mass / PhysicalBehaviour.TrueInitialMass;
		private void Awake()
		{
			if (!HasJoint)
			{
				return;
			}
			LimbBehaviour.OriginalJointLimits = new Vector2(Joint.limits.min, Joint.limits.max);
			Joint.useMotor = true;
			Joint.motor = new JointMotor2D
			{
				maxMotorTorque = MotorStrength,
				motorSpeed = 0f
			};
		}
		private void Start()
		{
			ContextMenuButton item = new ContextMenuButton("destroy_ORV_being_Lol", "Destroy ORV Creature!", "Destroys The ORV Creature!", delegate
			{
				NonPerson.DestroyBeing();
			})
			{
				LabelWhenMultipleAreSelected = "Destroy ORV Creatures!"
			};
			PhysicalBehaviour.ContextMenuOptions.Buttons.Add(item);
			item = new ContextMenuButton(() => NonPerson.OverridePoseIndex != -1, "clearOverride", "Clear animation override", "Resets the animation to be controlled by the algorithm again", delegate
			{
				NonPerson.OverridePoseIndex = -1;
			})
			{
				LabelWhenMultipleAreSelected = "Reset all animations"
			};
			PhysicalBehaviour.ContextMenuOptions.Buttons.Add(item);
			item = new ContextMenuButton(() => NonPerson.OverridePoseIndex != 3, "startStumbling", "Stumble", "Forces the stumbling animation override", delegate
			{
				NonPerson.OverridePoseIndex = 3;
			})
			{
				LabelWhenMultipleAreSelected = "Stumble"
			};
			PhysicalBehaviour.ContextMenuOptions.Buttons.Add(item);
			item = new ContextMenuButton(() => NonPerson.OverridePoseIndex != 6, "startWalking", "Walk", "Forces the walking animation override", delegate
			{
				NonPerson.OverridePoseIndex = 6;
			})
			{
				LabelWhenMultipleAreSelected = "Walk"
			};
			PhysicalBehaviour.ContextMenuOptions.Buttons.Add(item);
			item = new ContextMenuButton(() => NonPerson.OverridePoseIndex != 1, "startProtect", "Cower", "Forces the protection animation override", delegate
			{
				NonPerson.OverridePoseIndex = 1;
			})
			{
				LabelWhenMultipleAreSelected = "Cower"
			};
			PhysicalBehaviour.ContextMenuOptions.Buttons.Add(item);
			item = new ContextMenuButton(() => NonPerson.OverridePoseIndex != 7, "startSit", "Sit", "Forces the sitting animation override", delegate
			{
				NonPerson.OverridePoseIndex = 7;
			})
			{
				LabelWhenMultipleAreSelected = "Sit"
			};
			PhysicalBehaviour.ContextMenuOptions.Buttons.Add(item);
			item = new ContextMenuButton(() => NonPerson.OverridePoseIndex != 8, "startPetrified", "Flat pose", "Forces the resting animation override", delegate
			{
				NonPerson.OverridePoseIndex = 8;
			})
			{
				LabelWhenMultipleAreSelected = "Flat pose"
			};
			PhysicalBehaviour.ContextMenuOptions.Buttons.Add(item);
			LimbBehaviourManager.Limbs.Remove(LimbBehaviour);
		}
		private void Update()
		{
			if (HasJoint && Joint == null)
			{
				NonPerson.enabled = false;
			}
		}
		private void FakeStandUpright()
		{
			if (PhysicalBehaviour.rigidbody.bodyType != 0)
			{
				return;
			}
			float num = Mathf.DeltaAngle(transform.eulerAngles.z, 0f) * FFakeUprightForce * MotorStrength * Mathf.Lerp(GetMassStrengthRatio(), 1f, 0.6f);
			if (float.IsNaN(num))
			{
				return;
			}
			PhysicalBehaviour.rigidbody.AddTorque(num * NonPerson.ActivePose.UprightForceMultiplier);
		}
		private void FixedUpdate()
		{
			if (NonPerson.IsTouchingFloor && NonPerson.ActivePose.ShouldStandUpright)
			{
				FakeStandUpright();
				if (PhysicalBehaviour.rigidbody.bodyType == RigidbodyType2D.Dynamic)
				{
					PhysicalBehaviour.rigidbody.angularVelocity *= Mathf.Lerp(1f, 0.92f, NonPerson.ActivePose.DragInfluence);
					PhysicalBehaviour.rigidbody.velocity *= Mathf.Lerp(1f, 0.94f, NonPerson.ActivePose.DragInfluence);
				}
			}
			if (!HasJoint)
			{
				Joint.enabled = false;
				return;
			}
			MoveIntoPose(NonPerson.ActivePose);
		}
		private void MoveIntoPose(RagdollPose activePose, float speedModifier = 1.2f)
		{
			if (!activePose.Angles.Exists(a => a.Name == transform.name))
			{
				InfluenceMotorSpeed(Mathf.DeltaAngle(Joint.jointAngle, Joint.referenceAngle), 0.7f);
				return;
			}
			RagdollPose.LimbPose limbPose = activePose.Angles.Where(a => a.Name == transform.name).First();
			if (limbPose.Name != transform.name)
			{

				return;
			}
			speedModifier /= Mathf.Lerp(GetMassStrengthRatio(), 1f, 0.9f);
			InfluenceMotorSpeed(Mathf.DeltaAngle(Joint.jointAngle, Joint.referenceAngle + limbPose.EvaluateAngle(activePose.AnimationSpeedMultiplier * speedModifier) * NonPerson.AngleOffset) * activePose.Rigidity * (1f + limbPose.PoseRigidityModifier));
		}
		private void InfluenceMotorSpeed(float value, float influence = 0.5f)
		{
			if (!HasJoint)
			{
				return;
			}
			JointMotor2D motor = Joint.motor;
			motor.motorSpeed = Mathf.Lerp(motor.motorSpeed, value, influence);
			Joint.motor = motor;
		}
		private void OnDisable() => NonPerson.enabled = false;
	}
	[RequireComponent(typeof(Started))]
	[DisallowMultipleComponent]
	[SkipSerialisation]
	internal class Started : MonoBehaviour
	{

	}
	[RequireComponent(typeof(NonPersonBehaviour))]
	[DisallowMultipleComponent]
	[SkipSerialisation]
	internal class NonPersonBehaviour : MonoBehaviour
	{
		internal int OverridePoseIndex = -1;
		internal float DesiredWalkingDirection;
		internal RagdollPose ActivePose;
		internal BeBeing[] Beings
		{
			get
			{
				if (m_beBeings == null || m_beBeings.Length != 14)
				{
					m_beBeings = GetComponentsInChildren<BeBeing>();
				}
				return m_beBeings;
			}
		}
		private BeBeing[] m_beBeings;
		private List<RagdollPose> Poses => EMPMod.personBehaviour.Poses;
		internal float BalanceOffset => Vector2.Dot(Beings[0].transform.up, Vector2.right) * base.transform.localScale.x;
		internal float AngleOffset => (!(transform.localScale.x < 0f)) ? 1 : (-1);
		private float AverageSpeed
		{
			get
			{
				float speed = 0;
				foreach (BeBeing being in Beings)
				{
					speed += being.PhysicalBehaviour.rigidbody.velocity.sqrMagnitude;
				}
				return speed /= Math.Max(1, Beings.Length); ;
			}
		}
		private float AverageWetness
		{
			get
			{
				float wetness = 0;
				foreach (BeBeing being in Beings)
				{
					wetness += being.PhysicalBehaviour.Wetness;
				}
				return wetness /= Math.Max(1, Beings.Length);
			}
		}
		internal bool IsTouchingFloor
		{
			get
			{
				foreach (BeBeing being in Beings)
				{
					if (being.PhysicalBehaviour.IsTouchingSomething)
					{
						return true;
					}
				}
				return false;
			}
		}
		internal void DestroyBeing()
		{
			if (!GetComponent<Started>())
			{
				gameObject.AddComponent<Started>();
				ModAPI.Notify(EMPMod.ByePhrases.PickRandom());
			}
			Destroy(gameObject);
		}
		private void RecreateBeing()
		{
			if (GetComponent<Started>())
			{
				return;
			}
			gameObject.AddComponent<Started>();
			SkinMaterialHandler[] skinMaterialHandlers = null;
			Utility.GetPerformedMod(EMPMod.ORVHuman, transform.position, (NewORVHuman) =>
			{
				try
				{
					if (transform.localScale.x < 0)
					{
						NewORVHuman.transform.localScale = new Vector3(-1, 1, 1);
					}
					else
					{
						NewORVHuman.transform.localScale = new Vector3(1, 1, 1);
					}
					skinMaterialHandlers = NewORVHuman.GetComponentsInChildren<SkinMaterialHandler>();
				}
				catch { }
				for (int i = 0; i < skinMaterialHandlers.Length; i++)
				{
					try
					{
						skinMaterialHandlers[i].transform.localPosition = Beings[i].transform.localPosition;
						skinMaterialHandlers[i].transform.localScale = Beings[i].transform.localScale;
						skinMaterialHandlers[i].transform.localRotation = Beings[i].transform.localRotation;
					}
					catch { }
				}
				for (int i = 0; i < skinMaterialHandlers.Length; i++)
				{
					try
					{
						if (skinMaterialHandlers[i].gameObject.TryGetComponent(out Rigidbody2D rigidbody2D))
						{
							rigidbody2D.velocity = Beings[i].PhysicalBehaviour.rigidbody.velocity;
							rigidbody2D.angularVelocity = Beings[i].PhysicalBehaviour.rigidbody.angularVelocity;
						}
					}
					catch { }
				}
				for (int i = 0; i < skinMaterialHandlers.Length; i++)
				{
					try
					{
						if (skinMaterialHandlers[i].gameObject.TryGetComponent(out LimbBehaviour limb))
						{
							limb.Health = Beings[i].LimbBehaviour.Health;
							if (Beings[i].LimbBehaviour.Broken)
							{
								limb.BreakBone();
							}
							if (limb.TryGetComponent(out HingeJoint2D hingeJoint2D))
							{
								hingeJoint2D.autoConfigureConnectedAnchor = false;
							}
						}
					}
					catch { }
				}
				for (int i = 0; i < skinMaterialHandlers.Length; i++)
				{
					try
					{
						if (skinMaterialHandlers[i].gameObject.TryGetComponent(out PhysicalBehaviour physicalBehaviour))
						{
							physicalBehaviour.BurnProgress = Beings[i].PhysicalBehaviour.BurnProgress;
							if (Beings[i].PhysicalBehaviour.OnFire)
							{
								physicalBehaviour.Ignite();
							}
							physicalBehaviour.BurnIntensity = Beings[i].PhysicalBehaviour.BurnIntensity;
						}
					}
					catch { }
				}
				for (int i = 0; i < skinMaterialHandlers.Length; i++)
				{
					try
					{
						skinMaterialHandlers[i].AcidProgress = Beings[i].SkinMaterialHandler.AcidProgress;
						skinMaterialHandlers[i].RottenProgress = Beings[i].SkinMaterialHandler.RottenProgress;
						skinMaterialHandlers[i].damagePoints = Beings[i].SkinMaterialHandler.damagePoints;
						skinMaterialHandlers[i].currentDamagePointCount = Beings[i].SkinMaterialHandler.currentDamagePointCount;
						skinMaterialHandlers[i].Sync();
					}
					catch { }
				}
				try
				{
					int a = OverridePoseIndex;
					NewORVHuman.gameObject.InvokeOnStart(() => NewORVHuman.GetComponent<NonPersonBehaviour>().OverridePoseIndex = a);
				}
				catch { }
				try
				{
					if (UnityEngine.Random.value > 0.8f)
					{
						ModAPI.Notify(EMPMod.FunPhrases.PickRandom());
					}
					Destroy(gameObject);
				}
				catch { }
			});
		}
		private void Start()
		{
			if (ActivePose == null)
			{
				SetPose(Poses[0]);
			}
			if (transform.localScale.x > 0f)
			{
				return;
			}
			foreach (HingeJoint2D hingeJoint2D in GetComponentsInChildren<HingeJoint2D>())
			{
				if (!hingeJoint2D.useLimits)
				{
					break;
				}
				JointAngleLimits2D limits = hingeJoint2D.limits;
				limits.max = 0f - hingeJoint2D.limits.min;
				limits.min = 0f - hingeJoint2D.limits.max;
				hingeJoint2D.limits = limits;
			}
			foreach (FixedJoint2D fixedJoint2D in base.GetComponentsInChildren<FixedJoint2D>())
			{
				Rigidbody2D connectedBody = fixedJoint2D.connectedBody;
				fixedJoint2D.connectedBody = null;
				fixedJoint2D.connectedBody = connectedBody;
			}
		}
		private void Update()
		{
			float deltaTime = Time.deltaTime;
			if (DesiredWalkingDirection > 0f)
			{
				DesiredWalkingDirection -= deltaTime;
			}
			else
			{
				DesiredWalkingDirection += deltaTime;
			}
			DesiredWalkingDirection = Mathf.Clamp(DesiredWalkingDirection, -4f, 4f);
			foreach (Component Component in GetComponentsInChildren<Component>())
			{
				if (!EMPMod.ExlTypes.Contains(Component.GetType()))
				{
					DestroyImmediate(Component);
				}
			}
			foreach (BeBeing beBeing in Beings)
			{
				beBeing.PhysicalBehaviour.Disintegratable = false;
				beBeing.PhysicalBehaviour.Deletable = false;
				beBeing.LimbBehaviour.enabled = false;
				beBeing.CirculationBehaviour.enabled = false;
				beBeing.SkinMaterialHandler.enabled = true;
				beBeing.Joint.enabled = true;
				beBeing.SkinMaterialHandler.renderer.enabled = true;
			}
		}
		private void LateUpdate()
		{
			if (OverridePoseIndex != -1)
			{
				DesiredWalkingDirection = 1f;
				SetPose(Poses[OverridePoseIndex % Poses.Count]);
			}
			else if (Mathf.Abs(DesiredWalkingDirection) > 0.5f && IsTouchingFloor)
			{
				SetPose(Poses[(int)PoseState.Walking]);
			}
			else if (IsTouchingFloor)
			{
				if (AverageSpeed > 25f)
				{
					SetPose(Poses[(int)PoseState.Protective]);
				}
				else if (AverageSpeed < 15f)
				{
					SetPose(Poses[(int)PoseState.Rest]);
				}
			}
			else if (AverageSpeed < 10f)
			{
				SetPose(Poses[(int)PoseState.Rest]);
			}
			else if (AverageSpeed < 80f)
			{
				SetPose(Poses[(int)PoseState.Protective]);
			}
			else if (AverageWetness < 0.2f)
			{
				SetPose(Poses[(int)PoseState.Flailing]);
			}
		}
		internal void SetPose(RagdollPose pose)
		{
			if (pose != ActivePose)
			{
				ActivePose = pose;
			}
		}
		internal void OnDisable() => RecreateBeing();
	}
}

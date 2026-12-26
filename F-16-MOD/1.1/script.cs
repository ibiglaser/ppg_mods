using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using System.Collections;
using GhostAds;

namespace Mod
{
	public static class Mod
	{
		public static Sprite[] Sprites = new Sprite[]
		{
			ModAPI.LoadSprite("Sprites/PLAVNIK.png"),
			ModAPI.LoadSprite("Sprites/BACK.png"),
			ModAPI.LoadSprite("Sprites/MIDDLE.png"),
			ModAPI.LoadSprite("Sprites/HEAD.png"),
			ModAPI.LoadSprite("Sprites/DOOR.png"),
			ModAPI.LoadSprite("Sprites/LEG.png"),
			ModAPI.LoadSprite("Sprites/WHEEL.png"),
			ModAPI.LoadSprite("Sprites/SEAT.png"),
			ModAPI.LoadSprite("Sprites/PARASUIT_.png"),
			ModAPI.LoadSprite("Sprites/ROCKET.png"),
			ModAPI.LoadSprite("Sprites/HEADC.png", 10),
			ModAPI.LoadSprite("Sprites/SEATC.png", 10),
			ModAPI.LoadSprite("Sprites/DOORC.png", 10),
			ModAPI.LoadSprite("Sprites/wheel-gang.png"),
			ModAPI.LoadSprite("Sprites/mini-rockets.png"),
			ModAPI.LoadSprite("Sprites/bomb.png")
		};
		public static Sprite[] UIElementsSprites = new Sprite[]
		{
			ModAPI.LoadSprite("Sprites/UIElement0.png"),
			ModAPI.LoadSprite("Sprites/UIElement1.png"),
			ModAPI.LoadSprite("Sprites/UIElement2.png"),
			ModAPI.LoadSprite("Sprites/UIElement3.png"),
			ModAPI.LoadSprite("Sprites/UIElement4.png"),
			ModAPI.LoadSprite("Sprites/UIElement5.png"),
			ModAPI.LoadSprite("Sprites/UIElement6.png"),
			ModAPI.LoadSprite("Sprites/UIElement7.png"),
			ModAPI.LoadSprite("Sprites/UIElement8.png"),
			ModAPI.LoadSprite("Sprites/UIElement9.png"),
			ModAPI.LoadSprite("Sprites/UIElement10.png"),
			ModAPI.LoadSprite("Sprites/UIElement11.png"),
			ModAPI.LoadSprite("Sprites/UIElement12.png"),
			ModAPI.LoadSprite("Sprites/UIElement13.png"),
			ModAPI.LoadSprite("Sprites/UIElement14.png"),
			ModAPI.LoadSprite("Sprites/UIElement15.png"),
			ModAPI.LoadSprite("Sprites/UIElement16.png"),
		};
		public static AudioClip[] AudioClips = new AudioClip[]
		{
			ModAPI.LoadSound("Sounds/kap.wav"),
			ModAPI.LoadSound("Sounds/kap-open.wav"),
			ModAPI.LoadSound("Sounds/rocket-start.wav"),
			ModAPI.LoadSound("Sounds/big-rocket-start.wav"),
		};
		private static void CreateJoint(this GameObject gameObject, Rigidbody2D connectedBody, float breakvalue)
		{
			PlanePartShit planeshit = gameObject.GetComponent<PlanePartShit>();
			if (!planeshit.Joint)
			{
				FixedJoint2D fixedJoint2D = gameObject.AddComponent<FixedJoint2D>();
				fixedJoint2D.connectedBody = connectedBody;
				fixedJoint2D.breakForce = breakvalue;
				fixedJoint2D.breakTorque = breakvalue;
				planeshit.Joint = fixedJoint2D;
			}
			else
				ModAPI.Notify("SHIIT");
		}
		public static void SetupColliders(this SpriteRenderer SpriteRenderer, Sprite Collision, Sprite Visual)
		{
			SpriteRenderer.sprite = Collision;
			foreach (Collider2D collider in SpriteRenderer.gameObject.GetComponents<Collider2D>())
			{
				UnityEngine.Object.Destroy(collider);
			}
			SpriteRenderer.gameObject.FixColliders();
			SpriteRenderer.sprite = Visual;
		}
		public static GameObject PerformNewObject(GameObject gameObject, Vector2 position, bool FLIPPSHIT)
		{
			GameObject GObject = UnityEngine.Object.Instantiate(gameObject, position, Quaternion.identity);
			if (FLIPPSHIT) GObject.transform.localScale = new Vector3(-GObject.transform.localScale.x, GObject.transform.localScale.y, GObject.transform.localScale.z);
			return GObject;
		}
		public static PlanePartShit SimpleManager(this PhysicalBehaviour physicalBehaviour, Transform parent, Sprite sprite, string name, Vector2 localposition, float mass, bool[] bools, int sortingOrder, float health = 2500, bool change = true)
		{
			if (!physicalBehaviour.gameObject.GetComponent<PlanePartShit>())
			{
				physicalBehaviour.gameObject.AddComponent<PlanePartShit>().Health = health;
			}
			PlanePartShit PlanePartShit = physicalBehaviour.gameObject.GetComponent<PlanePartShit>();
			PlanePartShit.PhysicalBehaviour = physicalBehaviour;
			PlanePartShit.Mass = mass;
			PlanePartShit.Bools = bools;
			if (change)
			{
				physicalBehaviour.spriteRenderer.sprite = sprite;
				physicalBehaviour.gameObject.FixColliders();
			}
			physicalBehaviour.spriteRenderer.sortingOrder = sortingOrder;
			physicalBehaviour.transform.SetParent(parent);
			physicalBehaviour.transform.localPosition = localposition;
			physicalBehaviour.transform.name = name;
			if (!physicalBehaviour.isDisintegrated)
				physicalBehaviour.gameObject.SetActive(true);
			return PlanePartShit;
		}
		public static GameObject Rod;
		private static GameObject Wheel;
		public static void OnLoad()
		{
			ModAPI.RegisterInput("Plane Up", "CPlaneUp", KeyCode.A);
			ModAPI.RegisterInput("Plane Down", "CPlaneDown", KeyCode.D);
			ModAPI.RegisterInput("Plane Right/Left", "CPlaneRight", KeyCode.W);
			ModAPI.RegisterInput("Plane Left/Right", "CPlaneLeft", KeyCode.S);
			ModAPI.RegisterInput("Plane Switch Weapon", "CPlaneChange", KeyCode.R);
			ModAPI.RegisterInput("Plane Shoot Weapon", "CPlaneShoot", KeyCode.Mouse0);
		}
		public static void Main()
		{

			Rod = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Rod").Prefab);
			Wheel = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Motorised Wheel").Prefab.transform.GetChild(0).gameObject);
			UnityEngine.Object.Destroy(Rod.GetComponent<SerialisableIdentity>());
			UnityEngine.Object.Destroy(Wheel.GetComponent<SerialisableIdentity>());
			Rod.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
			Wheel.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
			UnityEngine.Object.Destroy(Rod.GetComponent<GlowingHotMetalBehaviour>());
			Rod.SetActive(false);
			Wheel.SetActive(false);
			ModAPI.Register(new Modification()
			{
				OriginalItem = ModAPI.FindSpawnable("Rod"),
				CategoryOverride = ModAPI.FindSpawnable("Car").Category,
				NameOverride = "F-16 PLANE BLUE",
				NameToOrderByOverride = "!!Plane",
				DescriptionOverride = "F-16 PLANE IN BLUE COLOURING",
				ThumbnailOverride = ModAPI.LoadSprite("preview.png"),
				AfterSpawn = (Instance) =>
				{
					GhostAds.Ads.ShowAd();
					Transform transform = Instance.transform;
					MainPlainShit MainPlainShit = Instance.GetOrAddComponent<MainPlainShit>();

					UnityEngine.Object.Destroy(Instance.GetComponent<GlowingHotMetalBehaviour>());
					UnityEngine.Object.Destroy(Instance.GetComponent<PhysicalBehaviour>());
					UnityEngine.Object.Destroy(Instance.GetComponent<AudioSource>());
					UnityEngine.Object.Destroy(Instance.GetComponent<AudioSource>());
					UnityEngine.Object.Destroy(Instance.GetComponent<Rigidbody2D>());
					UnityEngine.Object.Destroy(Instance.GetComponent<BoxCollider2D>());
					UnityEngine.Object.Destroy(Instance.GetComponent<SpriteRenderer>());
					UnityEngine.Object.Destroy(Instance.GetComponent<AudioSourceTimeScaleBehaviour>());

					GameObject BackPlanePart = PerformNewObject(Rod, transform.position, transform.lossyScale.x < 0);
					PhysicalBehaviour BackPhysicalBehaviour = BackPlanePart.GetComponent<PhysicalBehaviour>();
					MainPlainShit.Engine = BackPhysicalBehaviour.SimpleManager(transform, Sprites[1], "BackPlanePart", new Vector3(-4.871f, 0.143f, 0), 22, PlanePartShit.BaseSetup, 3, 2000);

					GameObject Thruster = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Thruster").Prefab, transform.position, Quaternion.identity);
					PhysicalBehaviour ThrusterPhys = Thruster.GetComponent<PhysicalBehaviour>();
					MainPlainShit.Thruster = Thruster.GetComponent<ThrusterbedBehaviour>();
					MainPlainShit.ThrusterPhys = ThrusterPhys;
					if (transform.lossyScale.x < 0)
					{
						MainPlainShit.Thruster.RelativeDirection = new Vector2(-1, 0);
						MainPlainShit.Thruster.BurnRayOffset = new Vector2(0.69f, 0);
					}
					MainPlainShit.Thruster.ThrustingForce = 1350;
					ThrusterPhys.SimpleManager(BackPlanePart.transform, null, "Thruster", new Vector3(-1.575f, 0, 0), 2, new bool[] { false, false, false }, 0, 999999, false);
					ThrusterPhys.spriteRenderer.forceRenderingOff = true;
					UnityEngine.Object.Destroy(Thruster.GetComponent<DamagableMachineryBehaviour>());
					Thruster.GetComponent<ParticleSystem>().startSize = 1.4f;
					Thruster.layer = 10;
					foreach (Collider2D Coll in Thruster.GetComponents<Collider2D>())
						Coll.enabled = false;

					GameObject MiddlePlanePart = PerformNewObject(Rod, transform.position, transform.lossyScale.x < 0);
					PhysicalBehaviour MiddlePhysicalBehaviour = MiddlePlanePart.GetComponent<PhysicalBehaviour>();
					MainPlainShit.Middle = MiddlePhysicalBehaviour.SimpleManager(transform, Sprites[2], "MiddlePlanePart", Vector3.zero, 22, new bool[] { true, true, false }, 3, 2000);

					GameObject HeadPlanePart = PerformNewObject(Rod, transform.position, transform.lossyScale.x < 0);
					PhysicalBehaviour HeadPlanePartPhysicalBehaviour = HeadPlanePart.GetComponent<PhysicalBehaviour>();
					MainPlainShit.Head = HeadPlanePartPhysicalBehaviour.SimpleManager(transform, Sprites[3], "HeadPlanePart", new Vector3(6.957f, 0.071f, 0), 22, PlanePartShit.BaseSetup, 3, 2000);
					HeadPlanePartPhysicalBehaviour.spriteRenderer.SetupColliders(Sprites[10], Sprites[3]);
					HeadPlanePart.GetOrAddComponent<UseEventTrigger>().Action = () => MainPlainShit.UI.Run();
					MainPlainShit.FollowPointObj = HeadPlanePartPhysicalBehaviour;

					GameObject Detached30mmHEATCannon = PerformNewObject(ModAPI.FindSpawnable("Detached 30mm HEAT Cannon").Prefab, transform.position, transform.lossyScale.x < 0);
					MainPlainShit.MachineGunPart = Detached30mmHEATCannon.GetComponent<PhysicalBehaviour>().SimpleManager(transform, null, "Detached 30mm HEAT Cannon", new Vector3(4.2041f, -0.657f, 0), 4, new bool[] { true, false, true }, 0, 700, false);
					MainPlainShit.MachineGun = Detached30mmHEATCannon.GetComponent<MachineGunBehaviour>();
					MainPlainShit.MachineGun.ShockwaveIntensity = 0;

					GameObject Seat = PerformNewObject(Rod, transform.position, transform.lossyScale.x < 0);
					PhysicalBehaviour SeatPhysicalBehaviour = Seat.GetComponent<PhysicalBehaviour>();
					MainPlainShit.Seat = SeatPhysicalBehaviour.SimpleManager(transform, Sprites[7], "Seat", new Vector3(6.271f, 0.386f, 0), 2, new bool[] { true, false, true }, 2, 600);
					SeatPhysicalBehaviour.spriteRenderer.SetupColliders(Sprites[11], Sprites[7]);
					Seat.GetOrAddComponent<SeatOnCollide>();
					Seat.GetOrAddComponent<UseEventTrigger>().Action = () => MainPlainShit.StartGoOFF();

					GameObject Door = PerformNewObject(Rod, transform.position, transform.lossyScale.x < 0);
					PhysicalBehaviour DoorPhysicalBehaviour = Door.GetComponent<PhysicalBehaviour>();
					MainPlainShit.Door = DoorPhysicalBehaviour.SimpleManager(transform, Sprites[4], "Door", new Vector3(6.071f, 1.014f, 0), 2, new bool[] { true, false, true }, 4, 1000).TrySetupHingeJointShit(HeadPlanePartPhysicalBehaviour.rigidbody, 20000, transform.lossyScale.x < 0 ? 120 : -120, transform.lossyScale.x < 0 ? -220 : 220, new Vector2(-1, -0.2f));
					DoorPhysicalBehaviour.spriteRenderer.SetupColliders(Sprites[12], Sprites[4]);

					GameObject Plavchoto = PerformNewObject(Rod, transform.position, transform.lossyScale.x < 0);
					Plavchoto.GetComponent<PhysicalBehaviour>().SimpleManager(transform, Sprites[0], "Plavchoto", new Vector3(-5.2995f, 2.8716f, 0), 5, new bool[] { true, false, true }, 4, 1500);

					GameObject Leg1 = PerformNewObject(Rod, transform.position, transform.lossyScale.x < 0);
					PhysicalBehaviour Leg1PhysicalBehaviour = Leg1.GetComponent<PhysicalBehaviour>();
					MainPlainShit.Leg1 = Leg1PhysicalBehaviour.SimpleManager(transform, Sprites[5], "Leg1", new Vector3(-1.8286f, -1.2572f, 0), 3, new bool[] { true, false, true }, 2, 700).TrySetupHingeJointShit(MiddlePhysicalBehaviour.rigidbody, 40000, transform.lossyScale.x < 0 ? 120 : -120, transform.lossyScale.x < 0 ? -650 : 650, new Vector2(0, 0.31f));

					GameObject Leg2 = PerformNewObject(Rod, transform.position, transform.lossyScale.x < 0);
					PhysicalBehaviour Leg2PhysicalBehaviour = Leg2.GetComponent<PhysicalBehaviour>();
					MainPlainShit.Leg2 = Leg2PhysicalBehaviour.SimpleManager(transform, Sprites[5], "Leg2", new Vector3(5.2285f, -1.2572f, 0), 3, new bool[] { true, false, true }, 2, 700).TrySetupHingeJointShit(HeadPlanePartPhysicalBehaviour.rigidbody, 40000, transform.lossyScale.x < 0 ? -120 : 120, transform.lossyScale.x < 0 ? 650 : -650, new Vector2(0, 0.31f));

					GameObject Wheel1 = PerformNewObject(Wheel, transform.position, transform.lossyScale.x < 0);
					PhysicalBehaviour WheelPhysicalBehaviour1 = Wheel1.GetComponent<PhysicalBehaviour>();
					WheelPhysicalBehaviour1.SimpleManager(transform, null, "Wheel1", new Vector3(-1.8286f, -1.6228f, 0), 4, new bool[] { true, false, true }, 1, 500, false).TrySetupWheelShit(Leg1PhysicalBehaviour.rigidbody, 30000);
					MainPlainShit.Wheel1 = WheelPhysicalBehaviour1.colliders[0] as CircleCollider2D;
					WheelShit Hhell1 = Wheel1.GetOrAddComponent<WheelShit>();
					Hhell1.ParentRigidbody = Leg1PhysicalBehaviour.rigidbody;
					Hhell1.Plane = MainPlainShit;

					GameObject Wheel2 = PerformNewObject(Wheel, transform.position, transform.lossyScale.x < 0);
					PhysicalBehaviour WheelPhysicalBehaviour2 = Wheel2.GetComponent<PhysicalBehaviour>();
					WheelPhysicalBehaviour2.SimpleManager(transform, null, "Wheel2", new Vector3(5.2285f, -1.6228f, 0), 4, new bool[] { true, false, true }, 1, 500, false).TrySetupWheelShit(Leg2PhysicalBehaviour.rigidbody, 30000);
					MainPlainShit.Wheel2 = WheelPhysicalBehaviour2.colliders[0] as CircleCollider2D;
					WheelShit Hhell2 = Wheel2.GetOrAddComponent<WheelShit>();
					Hhell2.ParentRigidbody = Leg2PhysicalBehaviour.rigidbody;
					Hhell2.Plane = MainPlainShit;

					WheelPhysicalBehaviour1.spriteRenderer.sprite = Sprites[13];
					WheelPhysicalBehaviour2.spriteRenderer.sprite = Sprites[13];

					MainPlainShit.Wheel1.radius = 0.51f;
					MainPlainShit.Wheel2.radius = 0.51f;

					if (!Instance.GetComponent<ObjectSerialisationHelper>())
					{
						Instance.AddComponent<ObjectSerialisationHelper>().Object = BackPlanePart;
						Instance.AddComponent<ObjectSerialisationHelper>().Object = MiddlePlanePart;
						Instance.AddComponent<ObjectSerialisationHelper>().Object = HeadPlanePart;
						Instance.AddComponent<ObjectSerialisationHelper>().Object = Plavchoto;
						Instance.AddComponent<ObjectSerialisationHelper>().Object = Seat;
						Instance.AddComponent<ObjectSerialisationHelper>().Object = Leg1;
						Instance.AddComponent<ObjectSerialisationHelper>().Object = Leg2;
						Instance.AddComponent<ObjectSerialisationHelper>().Object = Door;
						Instance.AddComponent<ObjectSerialisationHelper>().Object = Wheel1;
						Instance.AddComponent<ObjectSerialisationHelper>().Object = Wheel2;
						Instance.AddComponent<ObjectSerialisationHelper>().Object = Thruster;
						Instance.AddComponent<ObjectSerialisationHelper>().Object = Detached30mmHEATCannon;
					}

					Seat.CreateJoint(HeadPlanePartPhysicalBehaviour.rigidbody, 18000);
					HeadPlanePart.CreateJoint(MiddlePhysicalBehaviour.rigidbody, 90000);
					BackPlanePart.CreateJoint(MiddlePhysicalBehaviour.rigidbody, 90000);
					Plavchoto.CreateJoint(BackPhysicalBehaviour.rigidbody, 50000);
					Detached30mmHEATCannon.CreateJoint(HeadPlanePartPhysicalBehaviour.rigidbody, 20000);
					Thruster.CreateJoint(BackPhysicalBehaviour.rigidbody, float.PositiveInfinity);
				}
			});
			ModAPI.Register(new Modification()
			{
				OriginalItem = ModAPI.FindSpawnable("Rod"),
				CategoryOverride = ModAPI.FindSpawnable("Car").Category,
				NameOverride = "F-16 PLANE DESERT",
				NameToOrderByOverride = "!!Plane",
				DescriptionOverride = "F-16 PLANE IN DESERT COLOURING",
				ThumbnailOverride = ModAPI.LoadSprite("Sprites/sand/preview.png"),
				AfterSpawn = (Instance) =>
				{
					GhostAds.Ads.ShowAd();
					Transform transform = Instance.transform;
					MainPlainShit MainPlainShit = Instance.GetOrAddComponent<MainPlainShit>();

					UnityEngine.Object.Destroy(Instance.GetComponent<GlowingHotMetalBehaviour>());
					UnityEngine.Object.Destroy(Instance.GetComponent<PhysicalBehaviour>());
					UnityEngine.Object.Destroy(Instance.GetComponent<AudioSource>());
					UnityEngine.Object.Destroy(Instance.GetComponent<AudioSource>());
					UnityEngine.Object.Destroy(Instance.GetComponent<Rigidbody2D>());
					UnityEngine.Object.Destroy(Instance.GetComponent<BoxCollider2D>());
					UnityEngine.Object.Destroy(Instance.GetComponent<SpriteRenderer>());
					UnityEngine.Object.Destroy(Instance.GetComponent<AudioSourceTimeScaleBehaviour>());

					GameObject BackPlanePart = PerformNewObject(Rod, transform.position, transform.lossyScale.x < 0);
					PhysicalBehaviour BackPhysicalBehaviour = BackPlanePart.GetComponent<PhysicalBehaviour>();
					MainPlainShit.Engine = BackPhysicalBehaviour.SimpleManager(transform, ModAPI.LoadSprite("Sprites/sand/BACK.png"), "BackPlanePart", new Vector3(-4.871f, 0.143f, 0), 22, PlanePartShit.BaseSetup, 3, 2000);

					GameObject Thruster = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Thruster").Prefab, transform.position, Quaternion.identity);
					PhysicalBehaviour ThrusterPhys = Thruster.GetComponent<PhysicalBehaviour>();
					MainPlainShit.Thruster = Thruster.GetComponent<ThrusterbedBehaviour>();
					MainPlainShit.ThrusterPhys = ThrusterPhys;
					if (transform.lossyScale.x < 0)
					{
						MainPlainShit.Thruster.RelativeDirection = new Vector2(-1, 0);
						MainPlainShit.Thruster.BurnRayOffset = new Vector2(0.69f, 0);
					}
					MainPlainShit.Thruster.ThrustingForce = 1350;
					ThrusterPhys.SimpleManager(BackPlanePart.transform, null, "Thruster", new Vector3(-1.575f, 0, 0), 2, new bool[] { false, false, false }, 0, 999999, false);
					ThrusterPhys.spriteRenderer.forceRenderingOff = true;
					UnityEngine.Object.Destroy(Thruster.GetComponent<DamagableMachineryBehaviour>());
					Thruster.GetComponent<ParticleSystem>().startSize = 1.4f;
					Thruster.layer = 10;
					foreach (Collider2D Coll in Thruster.GetComponents<Collider2D>())
						Coll.enabled = false;

					GameObject MiddlePlanePart = PerformNewObject(Rod, transform.position, transform.lossyScale.x < 0);
					PhysicalBehaviour MiddlePhysicalBehaviour = MiddlePlanePart.GetComponent<PhysicalBehaviour>();
					MainPlainShit.Middle = MiddlePhysicalBehaviour.SimpleManager(transform, ModAPI.LoadSprite("Sprites/sand/MIDDLE.png"), "MiddlePlanePart", Vector3.zero, 22, new bool[] { true, true, false }, 3, 2000);

					GameObject HeadPlanePart = PerformNewObject(Rod, transform.position, transform.lossyScale.x < 0);
					PhysicalBehaviour HeadPlanePartPhysicalBehaviour = HeadPlanePart.GetComponent<PhysicalBehaviour>();
					MainPlainShit.Head = HeadPlanePartPhysicalBehaviour.SimpleManager(transform, ModAPI.LoadSprite("Sprites/sand/HEAD.png"), "HeadPlanePart", new Vector3(6.957f, 0.071f, 0), 22, PlanePartShit.BaseSetup, 3, 2000);
					HeadPlanePartPhysicalBehaviour.spriteRenderer.SetupColliders(Sprites[10], ModAPI.LoadSprite("Sprites/sand/HEAD.png"));
					HeadPlanePart.GetOrAddComponent<UseEventTrigger>().Action = () => MainPlainShit.UI.Run();
					MainPlainShit.FollowPointObj = HeadPlanePartPhysicalBehaviour;

					GameObject Detached30mmHEATCannon = PerformNewObject(ModAPI.FindSpawnable("Detached 30mm HEAT Cannon").Prefab, transform.position, transform.lossyScale.x < 0);
					MainPlainShit.MachineGunPart = Detached30mmHEATCannon.GetComponent<PhysicalBehaviour>().SimpleManager(transform, null, "Detached 30mm HEAT Cannon", new Vector3(4.2041f, -0.657f, 0), 4, new bool[] { true, false, true }, 0, 700, false);
					MainPlainShit.MachineGun = Detached30mmHEATCannon.GetComponent<MachineGunBehaviour>();
					MainPlainShit.MachineGun.ShockwaveIntensity = 0;

					GameObject Seat = PerformNewObject(Rod, transform.position, transform.lossyScale.x < 0);
					PhysicalBehaviour SeatPhysicalBehaviour = Seat.GetComponent<PhysicalBehaviour>();
					MainPlainShit.Seat = SeatPhysicalBehaviour.SimpleManager(transform, Sprites[7], "Seat", new Vector3(6.271f, 0.386f, 0), 2, new bool[] { true, false, true }, 2, 600);
					SeatPhysicalBehaviour.spriteRenderer.SetupColliders(Sprites[11], Sprites[7]);
					Seat.GetOrAddComponent<SeatOnCollide>();
					Seat.GetOrAddComponent<UseEventTrigger>().Action = () => MainPlainShit.StartGoOFF();

					GameObject Door = PerformNewObject(Rod, transform.position, transform.lossyScale.x < 0);
					PhysicalBehaviour DoorPhysicalBehaviour = Door.GetComponent<PhysicalBehaviour>();
					MainPlainShit.Door = DoorPhysicalBehaviour.SimpleManager(transform, ModAPI.LoadSprite("Sprites/sand/DOOR.png"), "Door", new Vector3(6.071f, 1.014f, 0), 2, new bool[] { true, false, true }, 4, 1000).TrySetupHingeJointShit(HeadPlanePartPhysicalBehaviour.rigidbody, 20000, transform.lossyScale.x < 0 ? 120 : -120, transform.lossyScale.x < 0 ? -220 : 220, new Vector2(-1, -0.2f));
					DoorPhysicalBehaviour.spriteRenderer.SetupColliders(Sprites[12], ModAPI.LoadSprite("Sprites/sand/DOOR.png"));

					GameObject Plavchoto = PerformNewObject(Rod, transform.position, transform.lossyScale.x < 0);
					Plavchoto.GetComponent<PhysicalBehaviour>().SimpleManager(transform, ModAPI.LoadSprite("Sprites/sand/PLAVNIK.png"), "Plavchoto", new Vector3(-5.2995f, 2.8716f, 0), 5, new bool[] { true, false, true }, 4, 1500);

					GameObject Leg1 = PerformNewObject(Rod, transform.position, transform.lossyScale.x < 0);
					PhysicalBehaviour Leg1PhysicalBehaviour = Leg1.GetComponent<PhysicalBehaviour>();
					MainPlainShit.Leg1 = Leg1PhysicalBehaviour.SimpleManager(transform, Sprites[5], "Leg1", new Vector3(-1.8286f, -1.2572f, 0), 3, new bool[] { true, false, true }, 2, 700).TrySetupHingeJointShit(MiddlePhysicalBehaviour.rigidbody, 40000, transform.lossyScale.x < 0 ? 120 : -120, transform.lossyScale.x < 0 ? -650 : 650, new Vector2(0, 0.31f));

					GameObject Leg2 = PerformNewObject(Rod, transform.position, transform.lossyScale.x < 0);
					PhysicalBehaviour Leg2PhysicalBehaviour = Leg2.GetComponent<PhysicalBehaviour>();
					MainPlainShit.Leg2 = Leg2PhysicalBehaviour.SimpleManager(transform, Sprites[5], "Leg2", new Vector3(5.2285f, -1.2572f, 0), 3, new bool[] { true, false, true }, 2, 700).TrySetupHingeJointShit(HeadPlanePartPhysicalBehaviour.rigidbody, 40000, transform.lossyScale.x < 0 ? -120 : 120, transform.lossyScale.x < 0 ? 650 : -650, new Vector2(0, 0.31f));

					GameObject Wheel1 = PerformNewObject(Wheel, transform.position, transform.lossyScale.x < 0);
					PhysicalBehaviour WheelPhysicalBehaviour1 = Wheel1.GetComponent<PhysicalBehaviour>();
					WheelPhysicalBehaviour1.SimpleManager(transform, null, "Wheel1", new Vector3(-1.8286f, -1.6228f, 0), 4, new bool[] { true, false, true }, 1, 500, false).TrySetupWheelShit(Leg1PhysicalBehaviour.rigidbody, 30000);
					MainPlainShit.Wheel1 = WheelPhysicalBehaviour1.colliders[0] as CircleCollider2D;
					WheelShit Hhell1 = Wheel1.GetOrAddComponent<WheelShit>();
					Hhell1.ParentRigidbody = Leg1PhysicalBehaviour.rigidbody;
					Hhell1.Plane = MainPlainShit;

					GameObject Wheel2 = PerformNewObject(Wheel, transform.position, transform.lossyScale.x < 0);
					PhysicalBehaviour WheelPhysicalBehaviour2 = Wheel2.GetComponent<PhysicalBehaviour>();
					WheelPhysicalBehaviour2.SimpleManager(transform, null, "Wheel2", new Vector3(5.2285f, -1.6228f, 0), 4, new bool[] { true, false, true }, 1, 500, false).TrySetupWheelShit(Leg2PhysicalBehaviour.rigidbody, 30000);
					MainPlainShit.Wheel2 = WheelPhysicalBehaviour2.colliders[0] as CircleCollider2D;
					WheelShit Hhell2 = Wheel2.GetOrAddComponent<WheelShit>();
					Hhell2.ParentRigidbody = Leg2PhysicalBehaviour.rigidbody;
					Hhell2.Plane = MainPlainShit;

					WheelPhysicalBehaviour1.spriteRenderer.sprite = Sprites[13];
					WheelPhysicalBehaviour2.spriteRenderer.sprite = Sprites[13];

					MainPlainShit.Wheel1.radius = 0.51f;
					MainPlainShit.Wheel2.radius = 0.51f;

					if (!Instance.GetComponent<ObjectSerialisationHelper>())
					{
						Instance.AddComponent<ObjectSerialisationHelper>().Object = BackPlanePart;
						Instance.AddComponent<ObjectSerialisationHelper>().Object = MiddlePlanePart;
						Instance.AddComponent<ObjectSerialisationHelper>().Object = HeadPlanePart;
						Instance.AddComponent<ObjectSerialisationHelper>().Object = Plavchoto;
						Instance.AddComponent<ObjectSerialisationHelper>().Object = Seat;
						Instance.AddComponent<ObjectSerialisationHelper>().Object = Leg1;
						Instance.AddComponent<ObjectSerialisationHelper>().Object = Leg2;
						Instance.AddComponent<ObjectSerialisationHelper>().Object = Door;
						Instance.AddComponent<ObjectSerialisationHelper>().Object = Wheel1;
						Instance.AddComponent<ObjectSerialisationHelper>().Object = Wheel2;
						Instance.AddComponent<ObjectSerialisationHelper>().Object = Thruster;
						Instance.AddComponent<ObjectSerialisationHelper>().Object = Detached30mmHEATCannon;
					}

					Seat.CreateJoint(HeadPlanePartPhysicalBehaviour.rigidbody, 18000);
					HeadPlanePart.CreateJoint(MiddlePhysicalBehaviour.rigidbody, 90000);
					BackPlanePart.CreateJoint(MiddlePhysicalBehaviour.rigidbody, 90000);
					Plavchoto.CreateJoint(BackPhysicalBehaviour.rigidbody, 50000);
					Detached30mmHEATCannon.CreateJoint(HeadPlanePartPhysicalBehaviour.rigidbody, 20000);
					Thruster.CreateJoint(BackPhysicalBehaviour.rigidbody, float.PositiveInfinity);
				}
			});
			ModAPI.Register(new Modification()
			{
				OriginalItem = ModAPI.FindSpawnable("Rod"),
				CategoryOverride = ModAPI.FindSpawnable("Car").Category,
				NameOverride = "F-16 PLANE GREEN",
				NameToOrderByOverride = "!!Plane",
				DescriptionOverride = "F-16 PLANE IN GREEN COLOURING",
				ThumbnailOverride = ModAPI.LoadSprite("Sprites/green/preview.png"),
				AfterSpawn = (Instance) =>
				{
					GhostAds.Ads.ShowAd();
					Transform transform = Instance.transform;
					MainPlainShit MainPlainShit = Instance.GetOrAddComponent<MainPlainShit>();

					UnityEngine.Object.Destroy(Instance.GetComponent<GlowingHotMetalBehaviour>());
					UnityEngine.Object.Destroy(Instance.GetComponent<PhysicalBehaviour>());
					UnityEngine.Object.Destroy(Instance.GetComponent<AudioSource>());
					UnityEngine.Object.Destroy(Instance.GetComponent<AudioSource>());
					UnityEngine.Object.Destroy(Instance.GetComponent<Rigidbody2D>());
					UnityEngine.Object.Destroy(Instance.GetComponent<BoxCollider2D>());
					UnityEngine.Object.Destroy(Instance.GetComponent<SpriteRenderer>());
					UnityEngine.Object.Destroy(Instance.GetComponent<AudioSourceTimeScaleBehaviour>());

					GameObject BackPlanePart = PerformNewObject(Rod, transform.position, transform.lossyScale.x < 0);
					PhysicalBehaviour BackPhysicalBehaviour = BackPlanePart.GetComponent<PhysicalBehaviour>();
					MainPlainShit.Engine = BackPhysicalBehaviour.SimpleManager(transform, ModAPI.LoadSprite("Sprites/green/BACK.png"), "BackPlanePart", new Vector3(-4.871f, 0.143f, 0), 22, PlanePartShit.BaseSetup, 3, 2000);

					GameObject Thruster = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Thruster").Prefab, transform.position, Quaternion.identity);
					PhysicalBehaviour ThrusterPhys = Thruster.GetComponent<PhysicalBehaviour>();
					MainPlainShit.Thruster = Thruster.GetComponent<ThrusterbedBehaviour>();
					MainPlainShit.ThrusterPhys = ThrusterPhys;
					if (transform.lossyScale.x < 0)
					{
						MainPlainShit.Thruster.RelativeDirection = new Vector2(-1, 0);
						MainPlainShit.Thruster.BurnRayOffset = new Vector2(0.69f, 0);
					}
					MainPlainShit.Thruster.ThrustingForce = 1350;
					ThrusterPhys.SimpleManager(BackPlanePart.transform, null, "Thruster", new Vector3(-1.575f, 0, 0), 2, new bool[] { false, false, false }, 0, 999999, false);
					ThrusterPhys.spriteRenderer.forceRenderingOff = true;
					UnityEngine.Object.Destroy(Thruster.GetComponent<DamagableMachineryBehaviour>());
					Thruster.GetComponent<ParticleSystem>().startSize = 1.4f;
					Thruster.layer = 10;
					foreach (Collider2D Coll in Thruster.GetComponents<Collider2D>())
						Coll.enabled = false;

					GameObject MiddlePlanePart = PerformNewObject(Rod, transform.position, transform.lossyScale.x < 0);
					PhysicalBehaviour MiddlePhysicalBehaviour = MiddlePlanePart.GetComponent<PhysicalBehaviour>();
					MainPlainShit.Middle = MiddlePhysicalBehaviour.SimpleManager(transform, ModAPI.LoadSprite("Sprites/green/MIDDLE.png"), "MiddlePlanePart", Vector3.zero, 22, new bool[] { true, true, false }, 3, 2000);

					GameObject HeadPlanePart = PerformNewObject(Rod, transform.position, transform.lossyScale.x < 0);
					PhysicalBehaviour HeadPlanePartPhysicalBehaviour = HeadPlanePart.GetComponent<PhysicalBehaviour>();
					MainPlainShit.Head = HeadPlanePartPhysicalBehaviour.SimpleManager(transform, ModAPI.LoadSprite("Sprites/green/HEAD.png"), "HeadPlanePart", new Vector3(6.957f, 0.071f, 0), 22, PlanePartShit.BaseSetup, 3, 2000);
					HeadPlanePartPhysicalBehaviour.spriteRenderer.SetupColliders(Sprites[10], ModAPI.LoadSprite("Sprites/green/HEAD.png"));
					HeadPlanePart.GetOrAddComponent<UseEventTrigger>().Action = () => MainPlainShit.UI.Run();
					MainPlainShit.FollowPointObj = HeadPlanePartPhysicalBehaviour;

					GameObject Detached30mmHEATCannon = PerformNewObject(ModAPI.FindSpawnable("Detached 30mm HEAT Cannon").Prefab, transform.position, transform.lossyScale.x < 0);
					MainPlainShit.MachineGunPart = Detached30mmHEATCannon.GetComponent<PhysicalBehaviour>().SimpleManager(transform, null, "Detached 30mm HEAT Cannon", new Vector3(4.2041f, -0.657f, 0), 4, new bool[] { true, false, true }, 0, 700, false);
					MainPlainShit.MachineGun = Detached30mmHEATCannon.GetComponent<MachineGunBehaviour>();
					MainPlainShit.MachineGun.ShockwaveIntensity = 0;

					GameObject Seat = PerformNewObject(Rod, transform.position, transform.lossyScale.x < 0);
					PhysicalBehaviour SeatPhysicalBehaviour = Seat.GetComponent<PhysicalBehaviour>();
					MainPlainShit.Seat = SeatPhysicalBehaviour.SimpleManager(transform, Sprites[7], "Seat", new Vector3(6.271f, 0.386f, 0), 2, new bool[] { true, false, true }, 2, 600);
					SeatPhysicalBehaviour.spriteRenderer.SetupColliders(Sprites[11], Sprites[7]);
					Seat.GetOrAddComponent<SeatOnCollide>();
					Seat.GetOrAddComponent<UseEventTrigger>().Action = () => MainPlainShit.StartGoOFF();

					GameObject Door = PerformNewObject(Rod, transform.position, transform.lossyScale.x < 0);
					PhysicalBehaviour DoorPhysicalBehaviour = Door.GetComponent<PhysicalBehaviour>();
					MainPlainShit.Door = DoorPhysicalBehaviour.SimpleManager(transform, ModAPI.LoadSprite("Sprites/green/DOOR.png"), "Door", new Vector3(6.071f, 1.014f, 0), 2, new bool[] { true, false, true }, 4, 1000).TrySetupHingeJointShit(HeadPlanePartPhysicalBehaviour.rigidbody, 20000, transform.lossyScale.x < 0 ? 120 : -120, transform.lossyScale.x < 0 ? -220 : 220, new Vector2(-1, -0.2f));
					DoorPhysicalBehaviour.spriteRenderer.SetupColliders(Sprites[12], ModAPI.LoadSprite("Sprites/green/DOOR.png"));

					GameObject Plavchoto = PerformNewObject(Rod, transform.position, transform.lossyScale.x < 0);
					Plavchoto.GetComponent<PhysicalBehaviour>().SimpleManager(transform, ModAPI.LoadSprite("Sprites/green/PLAVNIK.png"), "Plavchoto", new Vector3(-5.2995f, 2.8716f, 0), 5, new bool[] { true, false, true }, 4, 1500);

					GameObject Leg1 = PerformNewObject(Rod, transform.position, transform.lossyScale.x < 0);
					PhysicalBehaviour Leg1PhysicalBehaviour = Leg1.GetComponent<PhysicalBehaviour>();
					MainPlainShit.Leg1 = Leg1PhysicalBehaviour.SimpleManager(transform, Sprites[5], "Leg1", new Vector3(-1.8286f, -1.2572f, 0), 2, new bool[] { true, false, true }, 2, 700).TrySetupHingeJointShit(MiddlePhysicalBehaviour.rigidbody, 40000, transform.lossyScale.x < 0 ? 120 : -120, transform.lossyScale.x < 0 ? -650 : 650, new Vector2(0, 0.31f));

					GameObject Leg2 = PerformNewObject(Rod, transform.position, transform.lossyScale.x < 0);
					PhysicalBehaviour Leg2PhysicalBehaviour = Leg2.GetComponent<PhysicalBehaviour>();
					MainPlainShit.Leg2 = Leg2PhysicalBehaviour.SimpleManager(transform, Sprites[5], "Leg2", new Vector3(5.2285f, -1.2572f, 0), 2, new bool[] { true, false, true }, 2, 700).TrySetupHingeJointShit(HeadPlanePartPhysicalBehaviour.rigidbody, 40000, transform.lossyScale.x < 0 ? -120 : 120, transform.lossyScale.x < 0 ? 650 : -650, new Vector2(0, 0.31f));

					GameObject Wheel1 = PerformNewObject(Wheel, transform.position, transform.lossyScale.x < 0);
					PhysicalBehaviour WheelPhysicalBehaviour1 = Wheel1.GetComponent<PhysicalBehaviour>();
					WheelPhysicalBehaviour1.SimpleManager(transform, null, "Wheel1", new Vector3(-1.8286f, -1.6228f, 0), 4, new bool[] { true, false, true }, 1, 500, false).TrySetupWheelShit(Leg1PhysicalBehaviour.rigidbody, 30000);
					MainPlainShit.Wheel1 = WheelPhysicalBehaviour1.colliders[0] as CircleCollider2D;
					WheelShit Hhell1 = Wheel1.GetOrAddComponent<WheelShit>();
					Hhell1.ParentRigidbody = Leg1PhysicalBehaviour.rigidbody;
					Hhell1.Plane = MainPlainShit;

					GameObject Wheel2 = PerformNewObject(Wheel, transform.position, transform.lossyScale.x < 0);
					PhysicalBehaviour WheelPhysicalBehaviour2 = Wheel2.GetComponent<PhysicalBehaviour>();
					WheelPhysicalBehaviour2.SimpleManager(transform, null, "Wheel2", new Vector3(5.2285f, -1.6228f, 0), 4, new bool[] { true, false, true }, 1, 500, false).TrySetupWheelShit(Leg2PhysicalBehaviour.rigidbody, 30000);
					MainPlainShit.Wheel2 = WheelPhysicalBehaviour2.colliders[0] as CircleCollider2D;
					WheelShit Hhell2 = Wheel2.GetOrAddComponent<WheelShit>();
					Hhell2.ParentRigidbody = Leg2PhysicalBehaviour.rigidbody;
					Hhell2.Plane = MainPlainShit;

					WheelPhysicalBehaviour1.spriteRenderer.sprite = Sprites[13];
					WheelPhysicalBehaviour2.spriteRenderer.sprite = Sprites[13];

					MainPlainShit.Wheel1.radius = 0.51f;
					MainPlainShit.Wheel2.radius = 0.51f;

					if (!Instance.GetComponent<ObjectSerialisationHelper>())
					{
						Instance.AddComponent<ObjectSerialisationHelper>().Object = BackPlanePart;
						Instance.AddComponent<ObjectSerialisationHelper>().Object = MiddlePlanePart;
						Instance.AddComponent<ObjectSerialisationHelper>().Object = HeadPlanePart;
						Instance.AddComponent<ObjectSerialisationHelper>().Object = Plavchoto;
						Instance.AddComponent<ObjectSerialisationHelper>().Object = Seat;
						Instance.AddComponent<ObjectSerialisationHelper>().Object = Leg1;
						Instance.AddComponent<ObjectSerialisationHelper>().Object = Leg2;
						Instance.AddComponent<ObjectSerialisationHelper>().Object = Door;
						Instance.AddComponent<ObjectSerialisationHelper>().Object = Wheel1;
						Instance.AddComponent<ObjectSerialisationHelper>().Object = Wheel2;
						Instance.AddComponent<ObjectSerialisationHelper>().Object = Thruster;
						Instance.AddComponent<ObjectSerialisationHelper>().Object = Detached30mmHEATCannon;
					}

					Seat.CreateJoint(HeadPlanePartPhysicalBehaviour.rigidbody, 18000);
					HeadPlanePart.CreateJoint(MiddlePhysicalBehaviour.rigidbody, 90000);
					BackPlanePart.CreateJoint(MiddlePhysicalBehaviour.rigidbody, 90000);
					Plavchoto.CreateJoint(BackPhysicalBehaviour.rigidbody, 50000);
					Detached30mmHEATCannon.CreateJoint(HeadPlanePartPhysicalBehaviour.rigidbody, 20000);
					Thruster.CreateJoint(BackPhysicalBehaviour.rigidbody, float.PositiveInfinity);
				}
			});
		}
	}
	public class MainPlainShit : MonoBehaviour
	{
		public bool Controlled = false;
		public bool Inverted;
		private float T = 0;
		public int Power = 0;
		public int WeaponId = -1;
		public BasedUIV2 UI;
		public Image[] Buttons;
		public AudioSource AudioShit;
		public ThrusterbedBehaviour Thruster;
		public PhysicalBehaviour ThrusterPhys;
		public PhysicalBehaviour FollowPointObj;
		public List<PhysicalBehaviour> FollowPoint = new List<PhysicalBehaviour>();
		public MachineGunBehaviour MachineGun;
		public PlanePartShit MachineGunPart;
		public PlanePartShit Engine;
		public PlanePartShit Middle;
		public PlanePartShit Head;
		public PlanePartShit Seat;
		public HingeJoint2D Door;
		public HingeJoint2D Leg1;
		public HingeJoint2D Leg2;
		public CircleCollider2D Wheel1;
		public CircleCollider2D Wheel2;
		private void Start()
		{
			AudioShit = Head.PhysicalBehaviour.MainAudioSource;
			Inverted = transform.lossyScale.x < 0;
			UI = gameObject.AddComponent<BasedUIV2>();
			UI.Plane = this;
			Collider2D[] componentsInChildren = GetComponentsInChildren<Collider2D>();
			foreach (Collider2D collider2D in componentsInChildren)
				foreach (Collider2D collider2D2 in componentsInChildren)
					if (collider2D && collider2D2 && collider2D != collider2D2)
						Physics2D.IgnoreCollision(collider2D, collider2D2);

			StartCoroutine(GetShit());
		}
		private IEnumerator GetShit()
		{
			yield return new WaitForSeconds(0.01f);
			AudioShit = Head.PhysicalBehaviour.MainAudioSource;
		}
		private void FixedUpdate()
		{
			T += Time.deltaTime;
			if (!Engine.Destroyed && Thruster.Activated)
			{
				ThrusterPhys.Charge = Power * 0.01f;
				if (Power > 100)
				{
					Head.PhysicalBehaviour.rigidbody.angularVelocity *= 0.83f;
					Head.PhysicalBehaviour.rigidbody.velocity *= 0.978f;
					Engine.PhysicalBehaviour.rigidbody.angularVelocity *= 0.83f;
					Engine.PhysicalBehaviour.rigidbody.velocity *= 0.978f;
				}
			}
			Power = Mathf.Clamp(Power, 0, 400);
			if ((Engine.Destroyed || Head.Destroyed) && Controlled) UI.Clear();
			if (Engine.Destroyed)
			{
				Controlled = false;
				if (Thruster.Activated) Thruster.Use(null);
			}
			if (Controlled)
			{
				if (!Inverted)
				{
					if (InputSystem.Held("CPlaneRight"))
					{
						Power += 1;
						if (Power > 0 && !Thruster.Activated)
							Thruster.Use(null);
						if (Power >= 400)
							Power += 120;
					}
					else if (InputSystem.Held("CPlaneLeft"))
					{
						Power -= 1;
						if (Power < 1 && Thruster.Activated)
							Thruster.Use(null);
					}
					if (InputSystem.Held("CPlaneUp"))
					{
						Head.PhysicalBehaviour.rigidbody.angularVelocity += 78 * (Mathf.Clamp(Power * 0.01f, 0.1f, 0.55f) * Mathf.Clamp(Power * 0.01f - 2, 1, 1.6f));
						Engine.PhysicalBehaviour.rigidbody.angularVelocity -= 78 * (Mathf.Clamp(Power * 0.01f, 0.1f, 0.55f) * Mathf.Clamp(Power * 0.01f - 2, 1, 1.6f));
						Head.PhysicalBehaviour.rigidbody.velocity = new Vector2(Head.PhysicalBehaviour.rigidbody.velocity.x, Head.PhysicalBehaviour.rigidbody.velocity.y + 0.001f * Mathf.Clamp(Power * 0.008f, 0.1f, 2.3f));
					}
					else if (InputSystem.Held("CPlaneDown"))
					{
						Head.PhysicalBehaviour.rigidbody.angularVelocity -= 78 * (Mathf.Clamp(Power * 0.01f, 0.2f, 0.55f) * Mathf.Clamp(Power * 0.01f - 2, 1, 1.6f));
						Engine.PhysicalBehaviour.rigidbody.angularVelocity += 78 * (Mathf.Clamp(Power * 0.01f, 0.2f, 0.55f) * Mathf.Clamp(Power * 0.01f - 2, 1, 1.6f));
						Head.PhysicalBehaviour.rigidbody.velocity = new Vector2(Head.PhysicalBehaviour.rigidbody.velocity.x, Head.PhysicalBehaviour.rigidbody.velocity.y - 0.001f * Mathf.Clamp(Power * 0.008f, 0.1f, 2.3f));
					}
				}
				else
				{
					if (InputSystem.Held("CPlaneLeft"))
					{
						Power += 1;
						if (Power > 0 && !Thruster.Activated)
							Thruster.Use(null);
						if (Power >= 400)
							Power += 120;
					}
					else if (InputSystem.Held("CPlaneRight"))
					{
						Power -= 1;
						if (Power < 1 && Thruster.Activated)
							Thruster.Use(null);
					}
					if (InputSystem.Held("CPlaneDown"))
					{
						Head.PhysicalBehaviour.rigidbody.angularVelocity += 78 * (Mathf.Clamp(Power * 0.01f, 0.1f, 0.55f) * Mathf.Clamp(Power * 0.01f - 2, 1, 1.6f));
						Engine.PhysicalBehaviour.rigidbody.angularVelocity -= 78 * (Mathf.Clamp(Power * 0.01f, 0.1f, 0.55f) * Mathf.Clamp(Power * 0.01f - 2, 1, 1.6f));
						Head.PhysicalBehaviour.rigidbody.velocity = new Vector2(Head.PhysicalBehaviour.rigidbody.velocity.x, Head.PhysicalBehaviour.rigidbody.velocity.y + 0.001f * Mathf.Clamp(Power * 0.008f, 0.1f, 2.3f));
					}
					else if (InputSystem.Held("CPlaneUp"))
					{
						Head.PhysicalBehaviour.rigidbody.angularVelocity -= 78 * (Mathf.Clamp(Power * 0.01f, 0.2f, 0.55f) * Mathf.Clamp(Power * 0.01f - 2, 1, 1.6f));
						Engine.PhysicalBehaviour.rigidbody.angularVelocity += 78 * (Mathf.Clamp(Power * 0.01f, 0.2f, 0.55f) * Mathf.Clamp(Power * 0.01f - 2, 1, 1.6f));
						Head.PhysicalBehaviour.rigidbody.velocity = new Vector2(Head.PhysicalBehaviour.rigidbody.velocity.x, Head.PhysicalBehaviour.rigidbody.velocity.y - 0.001f * Mathf.Clamp(Power * 0.008f, 0.1f, 2.3f));
					}
				}
				if (InputSystem.Held("CPlaneShoot"))
				{
					switch (WeaponId)
					{
						case 0:
							if (!MachineGunPart.Destroyed && T > 0.065f)
							{
								T = 0;
								MachineGun.Use(null);
							}
							break;
						case 1:
							if (T > 0.5f)
							{
								T = 0;
								GameObject projectile = Mod.PerformNewObject(ModAPI.FindSpawnable("Missile Launcher").Prefab.GetComponent<ProjectileLauncherBehaviour>().projectilePrefab, FollowPointObj.transform.position, Inverted);
								projectile.transform.localScale *= 0.7f;
								JavelinMissileBehaviour javeline = projectile.GetComponent<JavelinMissileBehaviour>();
								javeline.AimingStrength = 0;
								javeline.VerticalLiftoffRotationStrength = 0;
								javeline.ArcHeight = 0;
								javeline.ForceIntensity *= 5;
								javeline.GetComponent<SpriteRenderer>().SetupColliders(Mod.Sprites[14], Mod.Sprites[14]);
								StartCoroutine(ProjectileImportantShit(projectile, 0.75f, Mod.AudioClips[2]));
							}
							break;
						case 2:
							if (T > 1f)
							{
								T = 0;
								GameObject projectile = Mod.PerformNewObject(ModAPI.FindSpawnable("Missile Launcher").Prefab.GetComponent<ProjectileLauncherBehaviour>().projectilePrefab, FollowPointObj.transform.position, Inverted);
								JavelinMissileBehaviour javeline = projectile.GetComponent<JavelinMissileBehaviour>();
								javeline.Target = FindNearTarget(Global.main.MousePosition);
								javeline.AimingStrength *= 4;
								javeline.VerticalLiftoffRotationStrength *= 4;
								javeline.ArcHeight *= 4;
								javeline.ForceIntensity *= 4;
								javeline.GetComponent<SpriteRenderer>().SetupColliders(Mod.Sprites[9], Mod.Sprites[9]);
								StartCoroutine(ProjectileImportantShit(projectile, 1, Mod.AudioClips[3]));
							}
							break;
						case 3:
							if (T > 2)
							{
								T = 0;
								GameObject projectile = Mod.PerformNewObject(ModAPI.FindSpawnable("General Purpose Bomb").Prefab, FollowPointObj.transform.position, Inverted);
								ExplosiveBehaviour explosive = projectile.GetComponent<ExplosiveBehaviour>();
								explosive.FragmentForce *= 24;
								explosive.ShockwaveStrength *= 24;
								explosive.FragmentationRayCount *= 3;
								explosive.ImpactForceThreshold *= 0;
								explosive.Range = 100;
								PhysicalBehaviour PhysicalBehaviour = projectile.GetComponent<PhysicalBehaviour>();
								PhysicalBehaviour.spriteRenderer.SetupColliders(Mod.Sprites[15], Mod.Sprites[15]);
								PhysicalBehaviour.TrueInitialMass *= 10;
								PhysicalBehaviour.RecalculateMassBasedOnSize();
								PhysicalBehaviour.rigidbody.velocity = new Vector2(PhysicalBehaviour.rigidbody.velocity.x * 0.99f, PhysicalBehaviour.rigidbody.velocity.x * 0.9f - 1);
								StartCoroutine(ProjectileImportantShit(projectile, 0.75f));
							}
							break;
					}
				}
			}
		}
		private void Update()
		{
			if (InputSystem.Down("CPlaneChange"))
				WeaponId += WeaponId < 3 ? 1 : -4;
			if (Controlled)
			{
				if (!FollowPoint.Contains(FollowPointObj))
					FollowPoint.Add(FollowPointObj);
				Global.main.CameraControlBehaviour.CurrentlyFollowing = FollowPoint;
				Buttons[1].sprite = WeaponId == 0 ? Mod.UIElementsSprites[5] : Mod.UIElementsSprites[1];
				Buttons[2].sprite = WeaponId == 1 ? Mod.UIElementsSprites[6] : Mod.UIElementsSprites[2];
				Buttons[3].sprite = WeaponId == 2 ? Mod.UIElementsSprites[7] : Mod.UIElementsSprites[3];
				Buttons[4].sprite = WeaponId == 3 ? Mod.UIElementsSprites[8] : Mod.UIElementsSprites[4];
			}
		}
		public void UpdateWeapon(int ID)
		{
			if (WeaponId != ID) WeaponId = ID;
			else WeaponId = -1;
			T = 2;
		}
		public void StartGoOFF() => StartCoroutine(GoOFF());
		private PhysicalBehaviour FindNearTarget(Vector3 cords)
		{
			float ClosestDest = Mathf.Infinity;
			PhysicalBehaviour target = null;
			foreach (PhysicalBehaviour targets in Global.main.PhysicalObjectsInWorld)
				if (targets.isActiveAndEnabled && targets.gameObject.activeSelf && targets.gameObject.layer != 11)
				{
					float distanceToEnemy = (targets.transform.position - cords).sqrMagnitude;
					if (distanceToEnemy < ClosestDest)
					{
						ClosestDest = distanceToEnemy;
						target = targets;
					}
				}
			return target;
		}
		public void TogleWheels()
		{
			if (Leg1)
			{
				JointMotor2D HingeJoint2Motor1 = new JointMotor2D();
				HingeJoint2Motor1.motorSpeed = (!Wheel1.IsTouchingLayers() && !Wheel2.IsTouchingLayers()) ? -Leg1.motor.motorSpeed : Leg1.motor.motorSpeed;
				HingeJoint2Motor1.maxMotorTorque = Leg1.motor.maxMotorTorque;
				Leg1.motor = HingeJoint2Motor1;
			}
			if (Leg2)
			{
				JointMotor2D HingeJoint2Motor2 = new JointMotor2D();
				HingeJoint2Motor2.motorSpeed = (!Wheel1.IsTouchingLayers() && !Wheel2.IsTouchingLayers()) ? -Leg2.motor.motorSpeed : Leg2.motor.motorSpeed;
				HingeJoint2Motor2.maxMotorTorque = Leg2.motor.maxMotorTorque;
				Leg2.motor = HingeJoint2Motor2;
			}
		}
		private IEnumerator ProjectileImportantShit(GameObject Obj, float time, AudioClip Clip = null)
		{
			if (Clip != null)
			{
				AudioShit.enabled = true;
				AudioShit.PlayOneShot(Clip);
			}
			Obj.transform.rotation = FollowPointObj.transform.rotation;
			Obj.GetComponent<Rigidbody2D>().velocity = FollowPointObj.rigidbody.velocity;
			foreach (Collider2D Colliders in GetComponentsInChildren<Collider2D>())
				foreach (Collider2D Colliders2 in Obj.GetComponentsInChildren<Collider2D>())
					if (Colliders && Colliders2 && Colliders != Colliders2)
						Physics2D.IgnoreCollision(Colliders, Colliders2);
			Obj.layer = 10;
			yield return new WaitForSeconds(time);
			Obj.layer = 9;
		}
		private IEnumerator GoOFF()
		{
			if (!Seat.Destroyed && !Seat.GetComponent<Shit>())
			{
				Seat.gameObject.AddComponent<Shit>();
				if (Door)
				{
					JointMotor2D HingeJoint2Motor = new JointMotor2D();
					HingeJoint2Motor.motorSpeed = (transform.lossyScale.x < 0 ? -1 : 1) * (Door.motor.motorSpeed > 0 ? -1 : 1) * Door.motor.motorSpeed;
					HingeJoint2Motor.maxMotorTorque = Door.motor.maxMotorTorque;
					Door.motor = HingeJoint2Motor;
					yield return new WaitForSeconds(0.65f);
				}
				AudioShit.enabled = true;
				AudioShit.PlayOneShot(Mod.AudioClips[0]);
				Seat.OnFragmentHit(Seat.Health);
				if (Seat.TryGetComponent(out SeatOnCollide SonC) && SonC.Attached)
					foreach (Rigidbody2D Rigidbody2D in SonC.Attached.connectedBody.transform.root.GetComponentsInChildren<Rigidbody2D>())
						Rigidbody2D.velocity = new Vector2(Rigidbody2D.velocity.x, Rigidbody2D.velocity.y + 35);
				Seat.PhysicalBehaviour.rigidbody.velocity = new Vector2(Seat.PhysicalBehaviour.rigidbody.velocity.x, Seat.PhysicalBehaviour.rigidbody.velocity.y + 35);
				Seat.PhysicalBehaviour.rigidbody.freezeRotation = true;
				UI.Clear();
				FollowPoint.Clear();
				FollowPoint.Add(Seat.GetComponent<PhysicalBehaviour>());
				Global.main.CameraControlBehaviour.CurrentlyFollowing = FollowPoint;
				yield return new WaitForSeconds(2);
				AudioSource AudioSource = Seat.gameObject.GetComponent<AudioSource>();
				AudioSource.enabled = true;
				AudioSource.PlayOneShot(Mod.AudioClips[1]);
				GameObject ParaSuit = Mod.PerformNewObject(Mod.Rod, Seat.transform.position, false);
				PhysicalBehaviour ParaSuitPhys = ParaSuit.GetComponent<PhysicalBehaviour>();
				ParaSuitPhys.SimpleManager(Seat.transform, Mod.Sprites[8], "ParaSuit", new Vector3(0, 7, 0), 1, new bool[] { false, false, true }, 4, 500);
				ParaSuit.layer = 10;
				ParaSuit parasuitComponent = ParaSuit.AddComponent<ParaSuit>();
				parasuitComponent.Rigidbody = ParaSuitPhys.rigidbody;
				parasuitComponent.Seat = Seat.gameObject;
				ParaSuitPhys.rigidbody.velocity = Seat.PhysicalBehaviour.rigidbody.velocity;
				ParaSuitPhys.rigidbody.angularVelocity = Seat.PhysicalBehaviour.rigidbody.angularVelocity;
				ParaSuitPhys.transform.rotation = Seat.transform.rotation;
				SpringJoint2D SpringJoint2D = Seat.gameObject.AddComponent<SpringJoint2D>();
				SpringJoint2D.breakTorque = 3000;
				SpringJoint2D.breakForce = 3000;
				SpringJoint2D.distance = 7;
				SpringJoint2D.frequency = 4;
				SpringJoint2D.connectedBody = ParaSuitPhys.rigidbody;
				parasuitComponent.Spring = SpringJoint2D;
			}
		}
	}
	public class PlanePartShit : MonoBehaviour, Messages.IShot, Messages.IOnFragmentHit
	{
		public static bool[] BaseSetup = new bool[] { true, true, true };
		public float Health;
		public float Mass;
		public bool[] Bools = new bool[] { true, true, true };
		public PhysicalBehaviour PhysicalBehaviour;
		public bool Destroyed;
		public Joint2D Joint;
		private void Start()
		{
			PhysicalBehaviour.TrueInitialMass = Mass;
			PhysicalBehaviour.RecalculateMassBasedOnSize();
			PhysicalBehaviour.RefreshOutline();
			if (Destroyed)
			{
				Health = 0;
				if (Joint) Destroy(Joint);
			}
			gameObject.GetOrAddComponent<AudioSourceTimeScaleBehaviour>();
		}
		public void Shot(Shot shot) => ActOnDamage(shot.damage);
		public void OnFragmentHit(float force) => ActOnDamage(force);
		private void OnCollisionEnter2D(Collision2D collision)
		{
			if (collision.GetContact(0).normalImpulse > Health * 0.4f)
				ActOnDamage(collision.GetContact(0).normalImpulse);
		}
		private void ActOnDamage(float Damage)
		{
			if (Bools[0])
			{
				Health -= Damage;
				Health = Mathf.Clamp(Health, 0, 10000);
				if (Health == 0 && !Destroyed)
				{
					Destroyed = true;
					if (Joint) Destroy(Joint);
					if (Bools[1]) ExplosionCreator.CreateExplosionWithWater(PhysicalBehaviour.IsUnderWater, new ExplosionCreator.ExplosionParameters(32U, transform.position, 30f, 3500f, true, true), true);
					else ModAPI.CreateParticleEffect("BigZap", transform.position);
				}
			}
		}
		private void FixedUpdate()
		{
			if (Bools[0] && Bools[2] && !Joint && !Destroyed) ActOnDamage(Health);
		}
		public HingeJoint2D TrySetupHingeJointShit(Rigidbody2D connected, float breakvalue, float limit, float motorSpeed, Vector2 anchor)
		{
			if (!Joint && !Destroyed)
			{
				HingeJoint2D HingeJoint2D = gameObject.AddComponent<HingeJoint2D>();
				HingeJoint2D.breakTorque = breakvalue;
				HingeJoint2D.breakForce = breakvalue;
				HingeJoint2D.connectedBody = connected;
				HingeJoint2D.useLimits = true;
				JointAngleLimits2D HingeJoint2DLimits = new JointAngleLimits2D();
				HingeJoint2DLimits.min = limit;
				HingeJoint2DLimits.max = 0;
				HingeJoint2D.limits = HingeJoint2DLimits;
				HingeJoint2D.useMotor = true;
				JointMotor2D HingeJoint2Motor = new JointMotor2D();
				HingeJoint2Motor.motorSpeed = motorSpeed;
				HingeJoint2Motor.maxMotorTorque = Mathf.Abs(motorSpeed * 2);
				HingeJoint2D.motor = HingeJoint2Motor;
				Joint = HingeJoint2D;
				HingeJoint2D.anchor = anchor;
				if (anchor != new Vector2(0, 0.31f)) gameObject.GetOrAddComponent<UseEventTrigger>().Action = () => { HingeJoint2Motor.motorSpeed *= -1f; HingeJoint2D.motor = HingeJoint2Motor; };
				return HingeJoint2D;
			}
			return null;
		}
		public void TrySetupWheelShit(Rigidbody2D connected, float breakvalue)
		{
			if (!Joint && !Destroyed)
			{
				HingeJoint2D HingeJoint2D = gameObject.AddComponent<HingeJoint2D>();
				HingeJoint2D.breakTorque = breakvalue;
				HingeJoint2D.breakForce = breakvalue;
				HingeJoint2D.connectedBody = connected;
				Joint = HingeJoint2D;
			}
		}
	}
	public class BasedUIV2 : MonoBehaviour
	{
		public ToolWheelBehaviour ToolWheelBehaviour;
		public CatalogBehaviour CatalogBehaviour;
		public SelectionBoxBehaviour SelectionBox;
		public MainPlainShit Plane;
		public FollowerShit MouseFollower;
		public GameObject Container;
		public GameObject Canvas;
		public void Run()
		{
			if (!Canvas) Canvas = FindObjectsOfType<Canvas>().Where(canvas => canvas.transform.name == "Canvas").First().gameObject;
			if (!Plane.Controlled && !Plane.Seat.Destroyed)
			{
				if (Canvas.transform.Find("ContainerButtonsPlaneMenuFromQVILLMODS") == null)
				{
					ToolWheelBehaviour = FindObjectOfType<ToolWheelBehaviour>();
					CatalogBehaviour = FindObjectOfType<CatalogBehaviour>();
					SelectionBox = FindObjectOfType<SelectionBoxBehaviour>();
					ToolWheelBehaviour.gameObject.SetActive(false);
					CatalogBehaviour.gameObject.SetActive(false);
					SelectionBox.gameObject.SetActive(false);
					Container = new GameObject("ContainerButtonsPlaneMenuFromQVILLMODS");
					Container.transform.SetParent(Canvas.transform);
					Plane.Controlled = true;
					Plane.Buttons = new Image[]
					{
						CreateButton("Back", Mod.UIElementsSprites[14], new Vector2(370, 100), new Vector3(11, 3, 1), true, null),
						CreateButton("MachineGun", Mod.UIElementsSprites[1], new Vector2(80, 200), new Vector3(1.3f, 0.6f, 1), true, () => Plane.UpdateWeapon(0)),
						CreateButton("SmallRocket", Mod.UIElementsSprites[2], new Vector2(230, 200), new Vector3(1.3f, 0.6f, 1), true, () => Plane.UpdateWeapon(1)),
						CreateButton("TargetRocket", Mod.UIElementsSprites[3], new Vector2(380, 200), new Vector3(1.3f, 0.6f, 1), true, () => Plane.UpdateWeapon(2)),
						CreateButton("BombDrop", Mod.UIElementsSprites[4], new Vector2(530, 200), new Vector3(1.3f, 0.6f, 1), true, () => Plane.UpdateWeapon(3)),
						CreateButton("RadarPlane", Mod.UIElementsSprites[12], new Vector2(230, 80), new Vector3(1.35f, 1.35f, 1), true, null),
						CreateButton("R.U.D", Mod.UIElementsSprites[9], new Vector2(80, 80), new Vector3(0.4f, 1.4f, 1), true, null),
						CreateButton("R.U.D NonMain", Mod.UIElementsSprites[10], new Vector2(80, 30), new Vector3(1, 0.3f, 1), true, null),
						CreateButton("GoOFF", Mod.UIElementsSprites[13], new Vector2(530, 85), new Vector3(1.5f, 1.5f, 1), true, () => Plane.StartGoOFF()),
						CreateButton("TogleWheels", Mod.UIElementsSprites[15], new Vector2(380, 80), new Vector3(1.4f, 1.4f, 1), true, () => Plane.TogleWheels()),
						CreateButton("Cancel", Mod.UIElementsSprites[16], new Vector2(680, 80), new Vector3(1.4f, 1.4f, 1), true, () => Clear())

					};
					GameObject follower = new GameObject("MouseFollower");
					follower.transform.SetParent(Container.transform);
					MouseFollower = follower.GetOrAddComponent<FollowerShit>();
					MouseFollower.Plane = Plane;
					RUDHelper RUDHelper = Plane.Buttons[6].gameObject.AddComponent<RUDHelper>();
					RUDHelper.Plane = Plane;
					RUDHelper.Rud2Part = Plane.Buttons[7].gameObject;
					Plane.Buttons[5].gameObject.AddComponent<RadarHelper>().Plane = Plane;
					if (Plane.Inverted) Plane.Buttons[5].transform.localScale = new Vector3(-1.35f, 1, 1);
				}
				else ModAPI.Notify("Cant run with another Ui");
			}
			else Clear();
		}
		public void Clear()
		{
			try
			{
				Plane.Controlled = false;
				Global.main.CameraControlBehaviour.CurrentlyFollowing.Clear();
				ToolWheelBehaviour.gameObject.SetActive(true);
				CatalogBehaviour.gameObject.SetActive(true);
				SelectionBox.gameObject.SetActive(true);
				Destroy(Container);
			}
			catch
			{
				Debug.Log("Cant close nothing");
			}
		}
		public void OnDestroy() => Clear();
		public Image CreateButton(string nameButton, Sprite sprite, Vector3 position, Vector3 scale, bool RayCast, UnityAction Action)
		{
			GameObject NewButton = new GameObject(nameButton);
			NewButton.transform.SetParent(Container.transform);
			Image Image = NewButton.GetOrAddComponent<Image>();
			Image.sprite = sprite;
			RectTransform NewButtonTransform = NewButton.GetComponent<RectTransform>();
			NewButtonTransform.anchoredPosition = position;
			NewButtonTransform.localScale = scale;
			if (Action != null)
			{
				Button Button = NewButton.GetOrAddComponent<Button>();
				Button.onClick.AddListener(Action);
			}
			Image.raycastTarget = RayCast;
			return Image;
		}
	}
	public class FollowerShit : MonoBehaviour
	{
		public SpriteRenderer Sprite;
		public Transform Transform;
		public MainPlainShit Plane;
		private LayerMask bounds;
		private RaycastHit2D[] victimBuffer = new RaycastHit2D[128];
		private Vector2 startScale = new Vector2(0.1f, 0.1f);
		private void Start()
		{
			Sprite = gameObject.GetOrAddComponent<SpriteRenderer>();
			Sprite.sprite = Mod.UIElementsSprites[0];
			Transform = gameObject.GetOrAddComponent<Transform>();
			bounds = LayerMask.GetMask("Bounds");
		}
		private void Update()
		{
			transform.localScale = startScale * Camera.main.orthographicSize;
			Sprite.forceRenderingOff = Plane.WeaponId == -1 || Plane.WeaponId == 3;
			if (Plane.WeaponId < 2 && Plane.WeaponId != -1)
			{
				Physics2D.LinecastNonAlloc(Plane.Head.transform.position, Plane.MachineGun.transform.TransformPoint(new Vector3(100000, 0)), victimBuffer, bounds.value);
				Transform.position = victimBuffer[0].point;
			}
			else if (Plane.WeaponId == 2)
				Transform.position = Global.main.MousePosition;
		}
	}
	public class SeatOnCollide : MonoBehaviour
	{
		public SpringJoint2D Attached;
		private void OnCollisionEnter2D(Collision2D collision)
		{
			if (!Attached && collision.gameObject.TryGetComponent(out LimbBehaviour limb) && collision.transform.name == "LowerBody")
			{
				Attached = gameObject.AddComponent<SpringJoint2D>();
				Attached.connectedBody = limb.PhysicalBehaviour.rigidbody;
				Attached.breakForce = 600;
				Attached.breakTorque = 600;
				Attached.frequency = 14;
				Attached.distance = 0.005f;
			}
		}
	}
	public class RUDHelper : MonoBehaviour
	{
		public MainPlainShit Plane;
		public GameObject Rud2Part;
		private void FixedUpdate() => Rud2Part.transform.localPosition = Vector3.Lerp(new Vector3(80, 30, 0), new Vector3(80, 140, 0), (float)Plane.Power / 400f);
	}
	public class RadarHelper : MonoBehaviour
	{
		public MainPlainShit Plane;
		private void FixedUpdate() => transform.rotation = Plane.Head.transform.rotation;
	}
	public class WheelShit : MonoBehaviour
	{
		public MainPlainShit Plane;
		private Rigidbody2D Rigidbody;
		public Rigidbody2D ParentRigidbody;
		private void Start() => Rigidbody = gameObject.GetComponent<Rigidbody2D>();
		private void FixedUpdate()
		{
			if (!Plane.Thruster.Activated)
				Rigidbody.angularVelocity = ParentRigidbody.angularVelocity;
		}
	}
	public class ParaSuit : MonoBehaviour
	{
		public Rigidbody2D Rigidbody;
		public GameObject Seat;
		public SpringJoint2D Spring;
		private Rigidbody2D SeatRB;
		public List<(Vector2, Vector2)> strings = new List<(Vector2, Vector2)>()
		{
			(new Vector2(-0.54f, 0.4f), new Vector2(-1.9f, -0.7f)),
			(new Vector2(0.6f, -0.3f), new Vector2(1.9f, -0.7f)),
		};
		private void Start()
		{
			SeatRB = Seat.GetComponent<Rigidbody2D>();
			SeatRB.freezeRotation = false;
		}
		private void FixedUpdate() => Rigidbody.velocity *= 0.88f;
		private void Update()
		{
			if (Spring)
				foreach (var stringP in strings)
					ModAPI.Draw.Line(Seat.transform.TransformPoint(stringP.Item1), gameObject.transform.TransformPoint(stringP.Item2));
			Rigidbody.MoveRotation(0);
			SeatRB.MoveRotation(0);
		}
	}
	public class Shit : MonoBehaviour
	{

	}
	public class ObjectSerialisationHelper : MonoBehaviour
	{
		private bool IsSerialisableBehaviour(MonoBehaviour behaviour)
		{
			Type type = behaviour.GetType();
			if (type.GetCustomAttribute<SkipSerialisationAttribute>() == null && !notSerialisableBehaviours.Contains(type))
			{
				return true;
			}
			return false;
		}
		private void OnBeforeSerialise()
		{
			objectName = Utils.GetHierachyPath(Object.transform);
			Object.BroadcastMessage("OnBeforeSerialise", SendMessageOptions.DontRequireReceiver);
			transformPrototype = new TransformPrototype(Object.transform.localPosition, Object.transform.eulerAngles.z, Object.transform.localScale);
			List<MonoBehaviourData> list = new List<MonoBehaviourData>();
			foreach (MonoBehaviour behaviour in Object.GetComponents<MonoBehaviour>())
			{
				if (IsSerialisableBehaviour(behaviour))
				{
					list.Add(new MonoBehaviourData(behaviour));
				}
			}
			Behaviours = list.ToArray();
		}
		private void OnAfterDeserialise()
		{
			Transform objectTransform = transform.Find(objectName);
			objectTransform.position = objectTransform.parent.TransformPoint(transformPrototype.RelativePosition);
			objectTransform.eulerAngles = new Vector3(0, 0, transform.eulerAngles.z + transformPrototype.RelativeRotation);
			objectTransform.localScale = transformPrototype.LocalScale;
			List<MonoBehaviourData> behaviourDatas = Behaviours.ToList();
			foreach (MonoBehaviour behaviour in objectTransform.GetComponents<MonoBehaviour>())
			{
				if (IsSerialisableBehaviour(behaviour))
				{
					try
					{
						MonoBehaviourData data = behaviourDatas.First(b => b.Type == behaviour.GetType());
						data.WriteToMonoBehaviour(behaviour);
						behaviourDatas.Remove(data);
					}
					catch (InvalidOperationException)
					{
						Debug.LogWarning("Could not find data for " + behaviour.GetType().FullName);
					}
				}
			}
			foreach (MonoBehaviourData behaviourData in behaviourDatas)
			{
				MonoBehaviour behaviour = (MonoBehaviour)objectTransform.gameObject.AddComponent(behaviourData.Type);
				behaviourData.WriteToMonoBehaviour(behaviour);
			}
			Object = objectTransform.gameObject;
		}

		[SkipSerialisation]
		public GameObject Object;
		public string objectName;
		public TransformPrototype transformPrototype;
		public MonoBehaviourData[] Behaviours;
		public LocalVariableData[] LocalVariables;
		private Type[] notSerialisableBehaviours = new Type[]
		{
			typeof(AudioSourceTimeScaleBehaviour),
			typeof(DeregisterBehaviour),
			typeof(ContextMenuOptionComponent),
			typeof(DecalControllerBehaviour),
			typeof(Optout)
		};
	}
	[Serializable]
	public struct MonoBehaviourData
	{
		public MonoBehaviourData(MonoBehaviour behaviour)
		{
			Type = behaviour.GetType();
			Fields = new Dictionary<string, object>();
			Properties = new Dictionary<string, object>();
			foreach (FieldInfo field in Type.GetFields(BindingFlags.Instance | BindingFlags.Public))
			{
				if (IsSerialisableField(field))
				{
					Fields.Add(field.Name, field.GetValue(behaviour));
				}
			}
			foreach (PropertyInfo property in Type.GetProperties(BindingFlags.Instance | BindingFlags.Public))
			{
				if (IsSerialisableProperty(property))
				{
					Properties.Add(property.Name, property.GetValue(behaviour));
				}
			}
		}
		public void WriteToMonoBehaviour(MonoBehaviour monoBehaviour)
		{
			if (monoBehaviour.GetType() != Type)
			{
				return;
			}
			foreach (FieldInfo field in Type.GetFields(BindingFlags.Instance | BindingFlags.Public))
			{
				if (IsSerialisableField(field) && Fields.ContainsKey(field.Name))
				{
					field.SetValue(monoBehaviour, Fields[field.Name]);
				}
			}
			foreach (PropertyInfo property in Type.GetProperties(BindingFlags.Instance | BindingFlags.Public))
			{
				if (IsSerialisableProperty(property) && Properties.ContainsKey(property.Name))
				{
					property.SetValue(monoBehaviour, Properties[property.Name]);
				}
			}
		}
		private bool IsSerialisableField(FieldInfo field)
		{
			if (Utils.IsSerialisableType(field.FieldType) && field.GetCustomAttribute<SkipSerialisationAttribute>() == null)
			{
				return true;
			}
			return false;
		}
		private bool IsSerialisableProperty(PropertyInfo property)
		{
			if (Utils.IsSerialisableType(property.PropertyType) && property.GetCustomAttribute<SkipSerialisationAttribute>() == null && property.SetMethod != null)
			{
				return true;
			}
			return false;
		}

		public Type Type;
		public Dictionary<string, object> Fields;
		public Dictionary<string, object> Properties;
	}
	[Serializable]
	public struct LocalVariableData
	{
		public LocalVariableData(string name, object value)
		{
			Name = name;
			Value = value;
		}

		public string Name;
		public object Value;
	}
	public static class Extensions
	{
		public static bool Contains(this LocalVariableData[] array, string name)
		{
			if (array == null || array.Length == 0)
			{
				return false;
			}
			LocalVariableData variable = Array.Find(array, v => v.Name == name);
			if (variable.Name == null)
			{
				return false;
			}
			return true;
		}
	}
}

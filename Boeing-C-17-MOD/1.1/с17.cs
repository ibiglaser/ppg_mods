using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using System.Collections;
using System.Threading.Tasks;
using GhostAds;

namespace Mod
{
    public static class Mod
    {
        internal static Vector2 GetDirection(this Transform Transform, Vector2 BarrelDirection)
        {
            return Transform.TransformDirection(BarrelDirection.x * Transform.localScale.x, BarrelDirection.y, Transform.localPosition.z);
        }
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
            ModAPI.LoadSprite("Sprites/bomb.png"),
            ModAPI.LoadSprite("Sprites/LEG1.png"),
            ModAPI.LoadSprite("Sprites/WHEEL1.png")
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
                NameOverride = "Boeing C-17 Globemaster III",
                NameToOrderByOverride = "!!Plane",
                DescriptionOverride = "Boeing C-17",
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
                    MainPlainShit.Engine = BackPhysicalBehaviour.SimpleManager(transform, Sprites[1], "BackPlanePart", new Vector3(-14.4425f, 0.343f, 0), 22, PlanePartShit.BaseSetup, 3, 2000);

                    GameObject Thruster = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Thruster").Prefab, transform.position, Quaternion.identity);
                    PhysicalBehaviour ThrusterPhys = Thruster.GetComponent<PhysicalBehaviour>();
                    MainPlainShit.Thruster = Thruster.GetComponent<ThrusterbedBehaviour>();
                    MainPlainShit.ThrusterPhys = ThrusterPhys;

                    if (transform.lossyScale.x < 0)
                    {
                        MainPlainShit.Thruster.RelativeDirection = new Vector2(-1, 0);
                        MainPlainShit.Thruster.BurnRayOffset = new Vector2(0.69f, 0);
                    }
                    MainPlainShit.Thruster.ThrustingForce = 10000;
                    ThrusterPhys.SimpleManager(BackPlanePart.transform, null, "Thruster", new Vector3(16.3248f, -0.25f, 0f), 20, new bool[] { false, false, false }, 0, 999999, false);
                    ThrusterPhys.spriteRenderer.forceRenderingOff = true;
                    UnityEngine.Object.Destroy(Thruster.GetComponent<DamagableMachineryBehaviour>());
                    Thruster.GetComponent<ParticleSystem>().startSize = 1.4f;
                    MainPlainShit.Thruster.DoBurnOthers = false;
                    Thruster.layer = 10;
                    foreach (Collider2D Coll in Thruster.GetComponents<Collider2D>())
                        Coll.enabled = false;
                    GameObject MiddlePlanePart = PerformNewObject(Rod, transform.position, transform.lossyScale.x < 0);
                    PhysicalBehaviour MiddlePhysicalBehaviour = MiddlePlanePart.GetComponent<PhysicalBehaviour>();
                    MainPlainShit.Middle = MiddlePhysicalBehaviour.SimpleManager(transform, Sprites[2], "MiddlePlanePart", Vector3.zero, 220, new bool[] { true, true, false }, 3, 2000);


                    GameObject HeadPlanePart = PerformNewObject(Rod, transform.position, transform.lossyScale.x < 0);
                    PhysicalBehaviour HeadPlanePartPhysicalBehaviour = HeadPlanePart.GetComponent<PhysicalBehaviour>();
                    MainPlainShit.Head = HeadPlanePartPhysicalBehaviour.SimpleManager(transform, Sprites[3], "HeadPlanePart", new Vector3(12.1713f, 0.0859f, 0), 220, PlanePartShit.BaseSetup, 3, 2000);
                    HeadPlanePartPhysicalBehaviour.spriteRenderer.SetupColliders(Sprites[10], Sprites[3]);
                    HeadPlanePart.GetOrAddComponent<UseEventTrigger>().Action = () => MainPlainShit.UI.Run();
                    MainPlainShit.FollowPointObj = HeadPlanePartPhysicalBehaviour;
                    MainPlainShit.missilePoint = MiddlePhysicalBehaviour;


                    GameObject Seat = PerformNewObject(Rod, transform.position, transform.lossyScale.x < 0);
                    PhysicalBehaviour SeatPhysicalBehaviour = Seat.GetComponent<PhysicalBehaviour>();
                    MainPlainShit.Seat = SeatPhysicalBehaviour.SimpleManager(transform, Sprites[7], "Seat", new Vector3(16.7561f, 0.2569f, 0), 1, new bool[] { true, false, true }, 2, 600);
                    SeatPhysicalBehaviour.spriteRenderer.SetupColliders(Sprites[11], Sprites[7]);
                    Seat.GetOrAddComponent<SeatOnCollide>();

                    FixedJoint2D Light = GameObject.Instantiate(ModAPI.FindSpawnable("LED Bulb").Prefab, BackPlanePart.transform.position, Quaternion.identity).AddComponent<FixedJoint2D>();
                    Light.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Bubbles");
                    Light.transform.localScale = new Vector3(1f * Instance.transform.lossyScale.x, 1f);
                    Light.gameObject.FixColliders();




                    GameObject Door = PerformNewObject(Rod, transform.position, transform.lossyScale.x < 0);
                    PhysicalBehaviour DoorPhysicalBehaviour = Door.GetComponent<PhysicalBehaviour>();
                    MainPlainShit.Door = DoorPhysicalBehaviour.SimpleManager(transform, Sprites[4], "Door", new Vector3(-11.2558f, -0.9904f, 0f), 15, new bool[] { true, false, true }, 4, 1000).TrySetupHingeJointShit3(BackPhysicalBehaviour.rigidbody, 1000000, new Vector2(transform.lossyScale.x < 0 ? 21 : -21, transform.lossyScale.x < 0 ? 0f : 0f), transform.lossyScale.x < 0 ? -10 : 10, new Vector2(5.5f, -1f), Light);
                    DoorPhysicalBehaviour.spriteRenderer.SetupColliders(Sprites[12], Sprites[4]);
                    Light.gameObject.layer = 10;
                    Light.transform.parent = Door.transform;
                    Light.connectedBody = BackPlanePart.GetComponent<Rigidbody2D>();
                    Light.anchor = new Vector2(0f, 0f);
                    Light.breakForce = 60000f;
                    Light.breakTorque = 60000f;
                    Light.GetComponent<LEDBulbBehaviour>().Color = new Color(1f, 0.408f, 0f, 1f);
                    Light.transform.localPosition = new Vector3(0.0215f, 3.4626f, 0f);
                    Light.GetComponent<SpriteRenderer>().sprite = null;
                    Light.transform.GetChild(1).GetComponent<SpriteRenderer>().sprite = null;
                    Light.transform.GetChild(2).GetComponent<SpriteRenderer>().sprite = null;
                    Light.GetComponent<LEDBulbBehaviour>().MinBrightness = 0.01f;
                    var doorlim = Door.GetComponent<HingeJoint2D>().limits;
                    doorlim.min = -2f;
                    JointMotor2D doormotor = new JointMotor2D();
                    doormotor.motorSpeed = 10000f;
                    doormotor.maxMotorTorque = 10000f;
                    Door.GetComponent<HingeJoint2D>().motor = doormotor;

                    Thruster.GetComponent<ParticleSystemRenderer>().sortingLayerID = SortingLayer.NameToID("Decals");
                    SliderJoint2D door1 = GameObject.Instantiate(ModAPI.FindSpawnable("Metal Cube").Prefab, HeadPlanePart.transform.position, Quaternion.identity).AddComponent<SliderJoint2D>();
                    door1.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Door-Front.png");
                    door1.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Top");
                    door1.transform.localScale = new Vector3(1f * Instance.transform.lossyScale.x, 1f);
                    door1.gameObject.FixColliders();
                    door1.gameObject.layer = 10;
                    door1.connectedBody = HeadPlanePart.GetComponent<Rigidbody2D>();
                    door1.autoConfigureAngle = false;
                    door1.angle = Instance.transform.lossyScale.x < 0 ? 180 : 0;
                    door1.anchor = new Vector2(1.6419f, 0.0863f);
                    JointTranslationLimits2D doorLimits = new JointTranslationLimits2D();
                    doorLimits.min = 0f;
                    doorLimits.max = 0f;
                    door1.limits = doorLimits;
                    JointMotor2D doorMotor = new JointMotor2D();
                    doorMotor.motorSpeed = -100f;
                    doorMotor.maxMotorTorque = 100f;
                    door1.motor = doorMotor;
                    bool door1Check = true;
                    door1.gameObject.AddComponent<UseEventTrigger>().Action = () =>
                    {
                        if (door1Check)
                        {
                            door1.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Bottom");
                            door1Check = false;
                        }
                        else
                        {
                            door1.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Top");
                            door1Check = true;
                        }
                    };

                    SliderJoint2D door2 = GameObject.Instantiate(ModAPI.FindSpawnable("Metal Cube").Prefab, MiddlePlanePart.transform.position, Quaternion.identity).AddComponent<SliderJoint2D>();
                    door2.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Door-Middle.png");
                    door2.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Top");
                    door2.transform.localScale = new Vector3(1f * Instance.transform.lossyScale.x, 1f);
                    door2.gameObject.FixColliders();
                    door2.gameObject.layer = 10;
                    door2.connectedBody = MiddlePlanePart.GetComponent<Rigidbody2D>();
                    door2.autoConfigureAngle = false;
                    door2.angle = Instance.transform.lossyScale.x < 0 ? 180 : 0;
                    door2.anchor = new Vector2(-0.0012f, -0.0999f);
                    JointTranslationLimits2D doorLimits2 = new JointTranslationLimits2D();
                    doorLimits2.min = 0f;
                    doorLimits2.max = 0f;
                    door2.limits = doorLimits2;
                    JointMotor2D doorMotor2 = new JointMotor2D();
                    doorMotor2.motorSpeed = -100f;
                    doorMotor2.maxMotorTorque = 100f;
                    door2.motor = doorMotor2;
                    bool door2Check = true;
                    door2.gameObject.AddComponent<UseEventTrigger>().Action = () =>
                    {
                        if (door2Check)
                        {
                            door2.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Bottom");
                            Thruster.GetComponent<ParticleSystemRenderer>().sortingLayerID = SortingLayer.NameToID("Bottom");
                            door2Check = false;
                        }
                        else
                        {
                            door2.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Top");
                            Thruster.GetComponent<ParticleSystemRenderer>().sortingLayerID = SortingLayer.NameToID("Decals");
                            door2Check = true;
                        }
                    };

                    SliderJoint2D door3 = GameObject.Instantiate(ModAPI.FindSpawnable("Metal Cube").Prefab, BackPlanePart.transform.position, Quaternion.identity).AddComponent<SliderJoint2D>();
                    door3.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Door-Back.png");
                    door3.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Top");
                    door3.transform.localScale = new Vector3(1f * Instance.transform.lossyScale.x, 1f);
                    door3.gameObject.FixColliders();
                    door3.gameObject.layer = 10;
                    door3.connectedBody = BackPlanePart.GetComponent<Rigidbody2D>();
                    door3.autoConfigureAngle = false;
                    door3.angle = Instance.transform.lossyScale.x < 0 ? 180 : 0;
                    door3.anchor = new Vector2(-3.3146f, -0.0287f);
                    JointTranslationLimits2D doorLimits3 = new JointTranslationLimits2D();
                    doorLimits3.min = 0f;
                    doorLimits3.max = 0f;
                    door3.limits = doorLimits3;
                    JointMotor2D doorMotor3 = new JointMotor2D();
                    doorMotor3.motorSpeed = -100f;
                    doorMotor3.maxMotorTorque = 100f;
                    door3.motor = doorMotor3;
                    bool door3Check = true;
                    door3.gameObject.AddComponent<UseEventTrigger>().Action = () =>
                    {
                        if (door3Check)
                        {
                            door3.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Bottom");
                            door3Check = false;
                        }
                        else
                        {
                            door3.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Top");
                            door3Check = true;
                        }
                    };

                    SliderJoint2D door4 = GameObject.Instantiate(ModAPI.FindSpawnable("Metal Cube").Prefab, BackPlanePart.transform.position, Quaternion.identity).AddComponent<SliderJoint2D>();
                    door4.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Door-Head.png");
                    door4.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Top");
                    door4.transform.localScale = new Vector3(1f * Instance.transform.lossyScale.x, 1f);
                    door4.gameObject.FixColliders();
                    door4.gameObject.layer = 10;
                    door4.connectedBody = HeadPlanePart.GetComponent<Rigidbody2D>();
                    door4.autoConfigureAngle = false;
                    door4.angle = Instance.transform.lossyScale.x < 0 ? 180 : 0;
                    door4.anchor = new Vector2(-4.78f, -0.485f);
                    JointTranslationLimits2D doorLimits4 = new JointTranslationLimits2D();
                    doorLimits4.min = 0f;
                    doorLimits4.max = 0f;
                    door4.limits = doorLimits4;
                    JointMotor2D doorMotor4 = new JointMotor2D();
                    doorMotor4.motorSpeed = -100f;
                    doorMotor4.maxMotorTorque = 100f;
                    door4.motor = doorMotor4;
                    bool door4Check = true;
                    door4.gameObject.AddComponent<UseEventTrigger>().Action = () =>
                    {
                        if (door4Check)
                        {
                            door4.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Bottom");
                            door4Check = false;
                        }
                        else
                        {
                            door4.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Top");
                            door4Check = true;
                        }
                    };


                    GameObject Plavchoto = PerformNewObject(Rod, transform.position, transform.lossyScale.x < 0);
                    Plavchoto.GetComponent<PhysicalBehaviour>().SimpleManager(transform, Sprites[0], "Plavchoto", new Vector3(-20.0135f, 7.0854f, 0), 1, new bool[] { true, false, true }, 4, 1500);

                    GameObject Leg1 = PerformNewObject(Rod, transform.position, transform.lossyScale.x < 0);
                    PhysicalBehaviour Leg1PhysicalBehaviour = Leg1.GetComponent<PhysicalBehaviour>();
                    MainPlainShit.Leg1 = Leg1PhysicalBehaviour.SimpleManager(transform, Sprites[5], "Leg1", new Vector3(-2.4042f, -3.3947f, 0f), 20, new bool[] { true, false, true }, 2, 700).TrySetupHingeJointShit2(MiddlePhysicalBehaviour.rigidbody, 1000000, new Vector2(transform.lossyScale.x < 0 ? 0 : 0, transform.lossyScale.x < 0 ? 0 : 0), transform.lossyScale.x < 0 ? -650 : 650, new Vector2(0, 0.31f));

                    GameObject Leg2 = PerformNewObject(Rod, transform.position, transform.lossyScale.x < 0);
                    PhysicalBehaviour Leg2PhysicalBehaviour = Leg2.GetComponent<PhysicalBehaviour>();
                    MainPlainShit.Leg2 = Leg2PhysicalBehaviour.SimpleManager(transform, Sprites[5], "Leg2", new Vector3(-1.2076f, -3.3947f, 0f), 20, new bool[] { true, false, true }, 2, 700).TrySetupHingeJointShit2(MiddlePhysicalBehaviour.rigidbody, 1000000, new Vector2(transform.lossyScale.x < 0 ? 0 : 0, transform.lossyScale.x < 0 ? 0 : 0), transform.lossyScale.x < 0 ? 650 : -650, new Vector2(0, 0.31f));

                    GameObject Leg3 = PerformNewObject(Rod, transform.position, transform.lossyScale.x < 0);
                    PhysicalBehaviour Leg3PhysicalBehaviour = Leg3.GetComponent<PhysicalBehaviour>();
                    MainPlainShit.Leg3 = Leg3PhysicalBehaviour.SimpleManager(transform, Sprites[5], "Leg3", new Vector3(-0.0696f, -3.3947f, 0f), 20, new bool[] { true, false, true }, 2, 700).TrySetupHingeJointShit2(MiddlePhysicalBehaviour.rigidbody, 1000000, new Vector2(transform.lossyScale.x < 0 ? 0 : 0, transform.lossyScale.x < 0 ? 0 : 0), transform.lossyScale.x < 0 ? -650 : 650, new Vector2(0, 0.31f));

                    GameObject Leg4 = PerformNewObject(Rod, transform.position, transform.lossyScale.x < 0);
                    PhysicalBehaviour Leg4PhysicalBehaviour = Leg4.GetComponent<PhysicalBehaviour>();
                    MainPlainShit.Leg4 = Leg4PhysicalBehaviour.SimpleManager(transform, Sprites[5], "Leg4", new Vector3(0.9949f, -3.3947f, 0f), 20, new bool[] { true, false, true }, 2, 700).TrySetupHingeJointShit2(MiddlePhysicalBehaviour.rigidbody, 1000000, new Vector2(transform.lossyScale.x < 0 ? 0 : 0, transform.lossyScale.x < 0 ? 0 : 0), transform.lossyScale.x < 0 ? -650 : 650, new Vector2(0, 0.31f));

                    GameObject Leg5 = PerformNewObject(Rod, transform.position, transform.lossyScale.x < 0);
                    PhysicalBehaviour Leg5PhysicalBehaviour = Leg5.GetComponent<PhysicalBehaviour>();
                    MainPlainShit.Leg5 = Leg5PhysicalBehaviour.SimpleManager(transform, Sprites[5], "Leg5", new Vector3(2.0703f, -3.3947f, 0f), 20, new bool[] { true, false, true }, 2, 700).TrySetupHingeJointShit2(MiddlePhysicalBehaviour.rigidbody, 1000000, new Vector2(transform.lossyScale.x < 0 ? 0 : 0, transform.lossyScale.x < 0 ? 0 : 0), transform.lossyScale.x < 0 ? -650 : 650, new Vector2(0, 0.31f));

                    GameObject Leg6 = PerformNewObject(Rod, transform.position, transform.lossyScale.x < 0);
                    PhysicalBehaviour Leg6PhysicalBehaviour = Leg6.GetComponent<PhysicalBehaviour>();
                    MainPlainShit.Leg6 = Leg6PhysicalBehaviour.SimpleManager(transform, Sprites[5], "Leg6", new Vector3(3.2275f, -3.3947f, 0f), 20, new bool[] { true, false, true }, 2, 700).TrySetupHingeJointShit2(MiddlePhysicalBehaviour.rigidbody, 1000000, new Vector2(transform.lossyScale.x < 0 ? 0 : 0, transform.lossyScale.x < 0 ? 0 : 0), transform.lossyScale.x < 0 ? -650 : 650, new Vector2(0, 0.31f));

                    GameObject Leg7 = PerformNewObject(Rod, transform.position, transform.lossyScale.x < 0);
                    PhysicalBehaviour Leg7PhysicalBehaviour = Leg7.GetComponent<PhysicalBehaviour>();
                    MainPlainShit.Leg7 = Leg7PhysicalBehaviour.SimpleManager(transform, Sprites[16], "Leg7", new Vector3(10.8183f, -2.8661f, 0f), 20, new bool[] { true, false, true }, 2, 700).TrySetupHingeJointShit2(MiddlePhysicalBehaviour.rigidbody, 1000000, new Vector2(transform.lossyScale.x < 0 ? 0 : 0, transform.lossyScale.x < 0 ? 0 : 0), transform.lossyScale.x < 0 ? -650 : 650, new Vector2(0, 0.31f));

                    GameObject Leg8 = PerformNewObject(Rod, transform.position, transform.lossyScale.x < 0);
                    PhysicalBehaviour Leg8PhysicalBehaviour = Leg8.GetComponent<PhysicalBehaviour>();
                    MainPlainShit.Leg8 = Leg8PhysicalBehaviour.SimpleManager(transform, Sprites[16], "Leg8", new Vector3(11.9364f, -2.8661f, 0f), 20, new bool[] { true, false, true }, 2, 700).TrySetupHingeJointShit2(MiddlePhysicalBehaviour.rigidbody, 1000000, new Vector2(transform.lossyScale.x < 0 ? 0 : 0, transform.lossyScale.x < 0 ? 0 : 0), transform.lossyScale.x < 0 ? -650 : 650, new Vector2(0, 0.31f));



                    GameObject Wheel1 = PerformNewObject(Wheel, transform.position, transform.lossyScale.x < 0);
                    PhysicalBehaviour WheelPhysicalBehaviour1 = Wheel1.GetComponent<PhysicalBehaviour>();
                    WheelPhysicalBehaviour1.SimpleManager(transform, null, "Wheel1", new Vector3(-2.4706f, -3.7077f, 0f), 4, new bool[] { true, false, true }, 1, 500, false).TrySetupWheelShit(Leg1PhysicalBehaviour.rigidbody, 1000000);
                    MainPlainShit.Wheel1 = WheelPhysicalBehaviour1.colliders[0] as CircleCollider2D;
                    WheelShit Hhell1 = Wheel1.GetOrAddComponent<WheelShit>();
                    Hhell1.ParentRigidbody = Leg1PhysicalBehaviour.rigidbody;
                    Hhell1.Plane = MainPlainShit;
                    Wheel1.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Default");

                    GameObject Wheel2 = PerformNewObject(Wheel, transform.position, transform.lossyScale.x < 0);
                    PhysicalBehaviour WheelPhysicalBehaviour2 = Wheel2.GetComponent<PhysicalBehaviour>();
                    WheelPhysicalBehaviour2.SimpleManager(transform, null, "Wheel2", new Vector3(-1.2173f, -3.7077f, 0f), 4, new bool[] { true, false, true }, 1, 500, false).TrySetupWheelShit(Leg2PhysicalBehaviour.rigidbody, 1000000);
                    MainPlainShit.Wheel2 = WheelPhysicalBehaviour2.colliders[0] as CircleCollider2D;
                    WheelShit Hhell2 = Wheel2.GetOrAddComponent<WheelShit>();
                    Hhell2.ParentRigidbody = Leg2PhysicalBehaviour.rigidbody;
                    Hhell2.Plane = MainPlainShit;
                    Wheel2.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Default");

                    GameObject Wheel3 = PerformNewObject(Wheel, transform.position, transform.lossyScale.x < 0);
                    PhysicalBehaviour WheelPhysicalBehaviour3 = Wheel3.GetComponent<PhysicalBehaviour>();
                    WheelPhysicalBehaviour3.SimpleManager(transform, null, "Wheel3", new Vector3(-0.066f, -3.7077f, 0f), 4, new bool[] { true, false, true }, 1, 500, false).TrySetupWheelShit(Leg3PhysicalBehaviour.rigidbody, 1000000);
                    MainPlainShit.Wheel3 = WheelPhysicalBehaviour3.colliders[0] as CircleCollider2D;
                    WheelShit Hhell3 = Wheel3.GetOrAddComponent<WheelShit>();
                    Hhell3.ParentRigidbody = Leg3PhysicalBehaviour.rigidbody;
                    Hhell3.Plane = MainPlainShit;
                    Wheel3.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Default");

                    GameObject Wheel4 = PerformNewObject(Wheel, transform.position, transform.lossyScale.x < 0);
                    PhysicalBehaviour WheelPhysicalBehaviour4 = Wheel4.GetComponent<PhysicalBehaviour>();
                    WheelPhysicalBehaviour4.SimpleManager(transform, null, "Wheel4", new Vector3(1.0445f, -3.7077f, 0f), 4, new bool[] { true, false, true }, 1, 500, false).TrySetupWheelShit(Leg4PhysicalBehaviour.rigidbody, 1000000);
                    MainPlainShit.Wheel4 = WheelPhysicalBehaviour4.colliders[0] as CircleCollider2D;
                    WheelShit Hhell4 = Wheel4.GetOrAddComponent<WheelShit>();
                    Hhell4.ParentRigidbody = Leg4PhysicalBehaviour.rigidbody;
                    Hhell4.Plane = MainPlainShit;
                    Wheel4.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Default");

                    GameObject Wheel5 = PerformNewObject(Wheel, transform.position, transform.lossyScale.x < 0);
                    PhysicalBehaviour WheelPhysicalBehaviour5 = Wheel5.GetComponent<PhysicalBehaviour>();
                    WheelPhysicalBehaviour5.SimpleManager(transform, null, "Wheel5", new Vector3(2.1488f, -3.7077f, 0f), 4, new bool[] { true, false, true }, 1, 500, false).TrySetupWheelShit(Leg5PhysicalBehaviour.rigidbody, 1000000);
                    MainPlainShit.Wheel5 = WheelPhysicalBehaviour5.colliders[0] as CircleCollider2D;
                    WheelShit Hhell5 = Wheel5.GetOrAddComponent<WheelShit>();
                    Hhell5.ParentRigidbody = Leg5PhysicalBehaviour.rigidbody;
                    Hhell5.Plane = MainPlainShit;
                    Wheel5.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Default");

                    GameObject Wheel6 = PerformNewObject(Wheel, transform.position, transform.lossyScale.x < 0);
                    PhysicalBehaviour WheelPhysicalBehaviour6 = Wheel6.GetComponent<PhysicalBehaviour>();
                    WheelPhysicalBehaviour6.SimpleManager(transform, null, "Wheel6", new Vector3(3.2903f, -3.7077f, 0f), 4, new bool[] { true, false, true }, 1, 500, false).TrySetupWheelShit(Leg6PhysicalBehaviour.rigidbody, 1000000);
                    MainPlainShit.Wheel6 = WheelPhysicalBehaviour6.colliders[0] as CircleCollider2D;
                    WheelShit Hhell6 = Wheel6.GetOrAddComponent<WheelShit>();
                    Hhell6.ParentRigidbody = Leg6PhysicalBehaviour.rigidbody;
                    Hhell6.Plane = MainPlainShit;
                    Wheel6.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Default");

                    GameObject Wheel7 = PerformNewObject(Wheel, transform.position, transform.lossyScale.x < 0);
                    PhysicalBehaviour WheelPhysicalBehaviour7 = Wheel7.GetComponent<PhysicalBehaviour>();
                    WheelPhysicalBehaviour7.SimpleManager(transform, null, "Wheel7", new Vector3(10.82f, -3.7077f, 0f), 4, new bool[] { true, false, true }, 1, 500, false).TrySetupWheelShit(Leg7PhysicalBehaviour.rigidbody, 1000000);
                    MainPlainShit.Wheel7 = WheelPhysicalBehaviour7.colliders[0] as CircleCollider2D;
                    WheelShit Hhell7 = Wheel7.GetOrAddComponent<WheelShit>();
                    Hhell7.ParentRigidbody = Leg7PhysicalBehaviour.rigidbody;
                    Hhell7.Plane = MainPlainShit;
                    Wheel7.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Default");

                    GameObject Wheel8 = PerformNewObject(Wheel, transform.position, transform.lossyScale.x < 0);
                    PhysicalBehaviour WheelPhysicalBehaviour8 = Wheel8.GetComponent<PhysicalBehaviour>();
                    WheelPhysicalBehaviour8.SimpleManager(transform, null, "Wheel8", new Vector3(11.9364f, -3.7077f, 0f), 4, new bool[] { true, false, true }, 1, 500, false).TrySetupWheelShit(Leg8PhysicalBehaviour.rigidbody, 1000000);
                    MainPlainShit.Wheel8 = WheelPhysicalBehaviour8.colliders[0] as CircleCollider2D;
                    WheelShit Hhell8 = Wheel8.GetOrAddComponent<WheelShit>();
                    Hhell8.ParentRigidbody = Leg8PhysicalBehaviour.rigidbody;
                    Hhell8.Plane = MainPlainShit;
                    Wheel8.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Default");

                    float direction = Instance.transform.localScale.x;
                    Leg1.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Background");
                    Leg2.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Background");
                    Leg3.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Background");
                    Leg4.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Background");
                    Leg5.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Background");
                    Leg6.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Background");
                    Leg7.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Background");
                    Leg8.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Background");


                    SpriteRenderer background = new GameObject().AddComponent<SpriteRenderer>();
                    background.transform.localScale = new Vector3(direction, 1f, 1f);
                    background.transform.parent = HeadPlanePart.transform;
                    background.transform.localPosition = new Vector3(-1.642f, -0.115f, 0f);
                    background.sprite = ModAPI.LoadSprite("Sprites/Background3.png");
                    background.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Background");

                    SpriteRenderer background1 = new GameObject().AddComponent<SpriteRenderer>();
                    background1.transform.localScale = new Vector3(direction, 1f, 1f);
                    background1.transform.parent = MiddlePlanePart.transform;
                    background1.transform.localPosition = new Vector3(0.001f, 0.071f, 0f);
                    background1.sprite = ModAPI.LoadSprite("Sprites/Background2.png");
                    background1.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Background");

                    SpriteRenderer background2 = new GameObject().AddComponent<SpriteRenderer>();
                    background2.transform.localScale = new Vector3(direction, 1f, 1f);
                    background2.transform.parent = BackPlanePart.transform;
                    background2.transform.localPosition = new Vector3(3.315f, 0.027f, 0f);
                    background2.sprite = ModAPI.LoadSprite("Sprites/Background1.png");
                    background2.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Background");

                    SpriteRenderer background3 = new GameObject().AddComponent<SpriteRenderer>();
                    background3.transform.localScale = new Vector3(direction, 1f, 1f);
                    background3.transform.parent = HeadPlanePart.transform;
                    background3.transform.localPosition = new Vector3(4.785f, 0.485f, 0f);
                    background3.sprite = ModAPI.LoadSprite("Sprites/Background-Head.png");
                    background3.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Background");





                    WheelPhysicalBehaviour1.spriteRenderer.sprite = Sprites[13];
                    WheelPhysicalBehaviour2.spriteRenderer.sprite = Sprites[13];
                    WheelPhysicalBehaviour3.spriteRenderer.sprite = Sprites[13];
                    WheelPhysicalBehaviour4.spriteRenderer.sprite = Sprites[13];
                    WheelPhysicalBehaviour5.spriteRenderer.sprite = Sprites[13];
                    WheelPhysicalBehaviour6.spriteRenderer.sprite = Sprites[13];
                    WheelPhysicalBehaviour7.spriteRenderer.sprite = Sprites[13];
                    WheelPhysicalBehaviour8.spriteRenderer.sprite = Sprites[13];

                    MainPlainShit.Wheel1.radius = 0.51f;
                    MainPlainShit.Wheel2.radius = 0.51f;
                    MainPlainShit.Wheel3.radius = 0.51f;
                    MainPlainShit.Wheel4.radius = 0.51f;
                    MainPlainShit.Wheel5.radius = 0.51f;
                    MainPlainShit.Wheel6.radius = 0.51f;
                    MainPlainShit.Wheel7.radius = 0.51f;
                    MainPlainShit.Wheel8.radius = 0.51f;

                    GameObject.DestroyImmediate(Wheel1.gameObject.GetComponent<TyreDeflationBehaviour>());
                    GameObject.DestroyImmediate(Wheel2.gameObject.GetComponent<TyreDeflationBehaviour>());
                    GameObject.DestroyImmediate(Wheel3.gameObject.GetComponent<TyreDeflationBehaviour>());
                    GameObject.DestroyImmediate(Wheel4.gameObject.GetComponent<TyreDeflationBehaviour>());
                    GameObject.DestroyImmediate(Wheel5.gameObject.GetComponent<TyreDeflationBehaviour>());
                    GameObject.DestroyImmediate(Wheel6.gameObject.GetComponent<TyreDeflationBehaviour>());
                    GameObject.DestroyImmediate(Wheel7.gameObject.GetComponent<TyreDeflationBehaviour>());
                    GameObject.DestroyImmediate(Wheel8.gameObject.GetComponent<TyreDeflationBehaviour>());
                    Wheel1.GetComponent<PhysicalBehaviour>().BurningProgressionMultiplier = -1f;
                    Wheel2.GetComponent<PhysicalBehaviour>().BurningProgressionMultiplier = -1f;
                    Wheel1.GetComponent<PhysicalBehaviour>().BurnProgress = 5f;
                    Wheel2.GetComponent<PhysicalBehaviour>().BurnProgress = 5f;
                    Wheel3.GetComponent<PhysicalBehaviour>().BurningProgressionMultiplier = -1f;
                    Wheel4.GetComponent<PhysicalBehaviour>().BurningProgressionMultiplier = -1f;
                    Wheel3.GetComponent<PhysicalBehaviour>().BurnProgress = 5f;
                    Wheel4.GetComponent<PhysicalBehaviour>().BurnProgress = 5f;
                    Wheel5.GetComponent<PhysicalBehaviour>().BurningProgressionMultiplier = -1f;
                    Wheel6.GetComponent<PhysicalBehaviour>().BurningProgressionMultiplier = -1f;
                    Wheel5.GetComponent<PhysicalBehaviour>().BurnProgress = 5f;
                    Wheel6.GetComponent<PhysicalBehaviour>().BurnProgress = 5f;
                    Wheel7.GetComponent<PhysicalBehaviour>().BurningProgressionMultiplier = -1f;
                    Wheel7.GetComponent<PhysicalBehaviour>().BurnProgress = 5f;
                    Wheel8.GetComponent<PhysicalBehaviour>().BurningProgressionMultiplier = -1f;
                    Wheel8.GetComponent<PhysicalBehaviour>().BurnProgress = 5f;

                    HeadPlanePart.GetComponent<Rigidbody2D>().centerOfMass = new Vector2(-9f, 0f);
                    BackPlanePart.GetComponent<Rigidbody2D>().centerOfMass = new Vector2(1f, 0f);
                    MiddlePlanePart.GetComponent<Rigidbody2D>().centerOfMass = new Vector2(0f, 0f);


                    if (!Instance.GetComponent<ObjectSerialisationHelper>())
                    {
                        Instance.AddComponent<ObjectSerialisationHelper>().Object = BackPlanePart;
                        Instance.AddComponent<ObjectSerialisationHelper>().Object = MiddlePlanePart;
                        Instance.AddComponent<ObjectSerialisationHelper>().Object = HeadPlanePart;
                        Instance.AddComponent<ObjectSerialisationHelper>().Object = Plavchoto;
                        Instance.AddComponent<ObjectSerialisationHelper>().Object = Seat;
                        Instance.AddComponent<ObjectSerialisationHelper>().Object = Leg1;
                        Instance.AddComponent<ObjectSerialisationHelper>().Object = Leg2;
                        Instance.AddComponent<ObjectSerialisationHelper>().Object = Leg3;
                        Instance.AddComponent<ObjectSerialisationHelper>().Object = Leg4;
                        Instance.AddComponent<ObjectSerialisationHelper>().Object = Leg5;
                        Instance.AddComponent<ObjectSerialisationHelper>().Object = Leg6;
                        Instance.AddComponent<ObjectSerialisationHelper>().Object = Leg7;
                        Instance.AddComponent<ObjectSerialisationHelper>().Object = Door;
                        Instance.AddComponent<ObjectSerialisationHelper>().Object = Wheel1;
                        Instance.AddComponent<ObjectSerialisationHelper>().Object = Wheel2;
                        Instance.AddComponent<ObjectSerialisationHelper>().Object = Wheel3;
                        Instance.AddComponent<ObjectSerialisationHelper>().Object = Wheel4;
                        Instance.AddComponent<ObjectSerialisationHelper>().Object = Wheel5;
                        Instance.AddComponent<ObjectSerialisationHelper>().Object = Wheel6;
                        Instance.AddComponent<ObjectSerialisationHelper>().Object = Wheel7;
                        Instance.AddComponent<ObjectSerialisationHelper>().Object = Wheel8;
                        Instance.AddComponent<ObjectSerialisationHelper>().Object = Thruster;
                    }

                    Seat.CreateJoint(HeadPlanePartPhysicalBehaviour.rigidbody, 18000);
                    HeadPlanePart.CreateJoint(MiddlePhysicalBehaviour.rigidbody, 1000000);
                    BackPlanePart.CreateJoint(MiddlePhysicalBehaviour.rigidbody, 1000000);
                    Plavchoto.CreateJoint(BackPhysicalBehaviour.rigidbody, 1000000);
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
        public PhysicalBehaviour missilePoint;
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
        public HingeJoint2D Leg3;
        public HingeJoint2D Leg4;
        public HingeJoint2D Leg5;
        public HingeJoint2D Leg6;
        public HingeJoint2D Leg7;
        public HingeJoint2D Leg8;
        public CircleCollider2D Wheel1;
        public CircleCollider2D Wheel2;
        public CircleCollider2D Wheel3;
        public CircleCollider2D Wheel4;
        public CircleCollider2D Wheel5;
        public CircleCollider2D Wheel6;
        public CircleCollider2D Wheel7;
        public CircleCollider2D Wheel8;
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
            MachineGun.BallisticsEmitter.MaxRange = 40;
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
                    Head.PhysicalBehaviour.rigidbody.angularVelocity *= 0.73f;
                    Head.PhysicalBehaviour.rigidbody.velocity *= 0.978f;
                    Engine.PhysicalBehaviour.rigidbody.angularVelocity *= 0.73f;
                    Engine.PhysicalBehaviour.rigidbody.velocity *= 0.978f;
                }
            }
            Power = Mathf.Clamp(Power, 0, 320);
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
                        Head.PhysicalBehaviour.rigidbody.angularVelocity += 30 * (Mathf.Clamp(Power * 0.01f, 0.1f, 0.55f) * Mathf.Clamp(Power * 0.01f - 2, 1, 1.6f));
                        Engine.PhysicalBehaviour.rigidbody.angularVelocity -= 30 * (Mathf.Clamp(Power * 0.01f, 0.1f, 0.55f) * Mathf.Clamp(Power * 0.01f - 2, 1, 1.6f));
                        Head.PhysicalBehaviour.rigidbody.velocity = new Vector2(Head.PhysicalBehaviour.rigidbody.velocity.x, Head.PhysicalBehaviour.rigidbody.velocity.y + 0.001f * Mathf.Clamp(Power * 0.008f, 0.1f, 2.3f));
                    }
                    else if (InputSystem.Held("CPlaneDown"))
                    {
                        Head.PhysicalBehaviour.rigidbody.angularVelocity -= 30 * (Mathf.Clamp(Power * 0.01f, 0.2f, 0.55f) * Mathf.Clamp(Power * 0.01f - 2, 1, 1.6f));
                        Engine.PhysicalBehaviour.rigidbody.angularVelocity += 30 * (Mathf.Clamp(Power * 0.01f, 0.2f, 0.55f) * Mathf.Clamp(Power * 0.01f - 2, 1, 1.6f));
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
                        Head.PhysicalBehaviour.rigidbody.angularVelocity += 30 * (Mathf.Clamp(Power * 0.01f, 0.1f, 0.55f) * Mathf.Clamp(Power * 0.01f - 2, 1, 1.6f));
                        Engine.PhysicalBehaviour.rigidbody.angularVelocity -= 30 * (Mathf.Clamp(Power * 0.01f, 0.1f, 0.55f) * Mathf.Clamp(Power * 0.01f - 2, 1, 1.6f));
                        Head.PhysicalBehaviour.rigidbody.velocity = new Vector2(Head.PhysicalBehaviour.rigidbody.velocity.x, Head.PhysicalBehaviour.rigidbody.velocity.y + 0.001f * Mathf.Clamp(Power * 0.008f, 0.1f, 2.3f));
                    }
                    else if (InputSystem.Held("CPlaneUp"))
                    {
                        Head.PhysicalBehaviour.rigidbody.angularVelocity -= 30 * (Mathf.Clamp(Power * 0.01f, 0.2f, 0.55f) * Mathf.Clamp(Power * 0.01f - 2, 1, 1.6f));
                        Engine.PhysicalBehaviour.rigidbody.angularVelocity += 30 * (Mathf.Clamp(Power * 0.01f, 0.2f, 0.55f) * Mathf.Clamp(Power * 0.01f - 2, 1, 1.6f));
                        Head.PhysicalBehaviour.rigidbody.velocity = new Vector2(Head.PhysicalBehaviour.rigidbody.velocity.x, Head.PhysicalBehaviour.rigidbody.velocity.y - 0.001f * Mathf.Clamp(Power * 0.008f, 0.1f, 2.3f));
                    }
                }
            }
        }
        private void Update()
        {
            if (Controlled)
            {
                if (!FollowPoint.Contains(FollowPointObj))
                    FollowPoint.Add(FollowPointObj);
                Global.main.CameraControlBehaviour.CurrentlyFollowing = FollowPoint;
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
                HingeJoint2DLimits.max = 0f;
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
        public HingeJoint2D TrySetupHingeJointShit(Rigidbody2D connected, float breakvalue, Vector2 limit, float motorSpeed, Vector2 anchor)
        {
            if (!Joint && !Destroyed)
            {
                HingeJoint2D HingeJoint2D = gameObject.AddComponent<HingeJoint2D>();
                HingeJoint2D.breakTorque = breakvalue;
                HingeJoint2D.breakForce = breakvalue;
                HingeJoint2D.connectedBody = connected;
                HingeJoint2D.useLimits = true;
                JointAngleLimits2D HingeJoint2DLimits = new JointAngleLimits2D();
                HingeJoint2DLimits.min = limit.x;
                HingeJoint2DLimits.max = limit.y;
                HingeJoint2D.limits = HingeJoint2DLimits;
                HingeJoint2D.useMotor = true;
                JointMotor2D HingeJoint2Motor = new JointMotor2D();
                HingeJoint2Motor.motorSpeed = motorSpeed;
                HingeJoint2Motor.maxMotorTorque = Mathf.Abs(motorSpeed * 2);
                HingeJoint2D.motor = HingeJoint2Motor;
                Joint = HingeJoint2D;
                HingeJoint2D.anchor = anchor;
                if (anchor != new Vector2(0, 0.31f)) gameObject.GetOrAddComponent<UseEventTrigger>().Action = () =>
                {
                    HingeJoint2Motor.motorSpeed *= -1f;
                    HingeJoint2D.motor = HingeJoint2Motor;
                };

                return HingeJoint2D;

            }
            return null;
        }
        public HingeJoint2D TrySetupHingeJointShit3(Rigidbody2D connected, float breakvalue, Vector2 limit, float motorSpeed, Vector2 anchor, FixedJoint2D light)
        {
            if (!Joint && !Destroyed)
            {
                HingeJoint2D HingeJoint2D = gameObject.AddComponent<HingeJoint2D>();
                HingeJoint2D.breakTorque = breakvalue;
                HingeJoint2D.breakForce = breakvalue;
                HingeJoint2D.connectedBody = connected;
                HingeJoint2D.useLimits = true;
                JointAngleLimits2D HingeJoint2DLimits = new JointAngleLimits2D();
                HingeJoint2DLimits.min = limit.x;
                HingeJoint2DLimits.max = limit.y;
                HingeJoint2D.limits = HingeJoint2DLimits;
                HingeJoint2D.useMotor = true;
                JointMotor2D HingeJoint2Motor = new JointMotor2D();
                HingeJoint2Motor.motorSpeed = motorSpeed;
                HingeJoint2Motor.maxMotorTorque = Mathf.Abs(motorSpeed * 1480);
                HingeJoint2D.motor = HingeJoint2Motor;
                Joint = HingeJoint2D;
                HingeJoint2D.anchor = anchor;
                    if (anchor != new Vector2(0, 0.31f))
                    {
                        gameObject.GetOrAddComponent<UseEventTrigger>().Action = () =>
                        {
                            HingeJoint2Motor.motorSpeed *= -1f;
                            HingeJoint2D.motor = HingeJoint2Motor;

                            StartCoroutine(ChangeBrightness());
                        };
                    }
                IEnumerator ChangeBrightness()
                {
                    for (int i = 0; i < 3; i++)
                    {
                        yield return new WaitForSeconds(0.3f);
                        light.GetComponent<LEDBulbBehaviour>().MinBrightness = 0.6f;

                        Debug.Log("свет");
                        yield return new WaitForSeconds(0.3f);
                        light.GetComponent<LEDBulbBehaviour>().MinBrightness = 0.01f;
                        Debug.Log("не свет");
                    }
                }



                return HingeJoint2D;

            }
            return null;
        }
        public HingeJoint2D TrySetupHingeJointShit2(Rigidbody2D connected, float breakvalue, Vector2 limit, float motorSpeed, Vector2 anchor)
        {
            if (!Joint && !Destroyed)
            {
                HingeJoint2D HingeJoint2D = gameObject.AddComponent<HingeJoint2D>();
                HingeJoint2D.breakTorque = breakvalue;
                HingeJoint2D.breakForce = breakvalue;
                HingeJoint2D.connectedBody = connected;
                HingeJoint2D.useLimits = true;
                JointAngleLimits2D HingeJoint2DLimits = new JointAngleLimits2D();
                HingeJoint2DLimits.min = limit.x;
                HingeJoint2DLimits.max = limit.y;
                HingeJoint2D.limits = HingeJoint2DLimits;
                HingeJoint2D.useMotor = true;
                JointMotor2D HingeJoint2Motor = new JointMotor2D();
                HingeJoint2Motor.motorSpeed = motorSpeed;
                HingeJoint2Motor.maxMotorTorque = Mathf.Abs(motorSpeed * 15);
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
						CreateButton("Back", Mod.UIElementsSprites[14], new Vector2(150, 100), new Vector3(11, 3, 1), true, null),
                        CreateButton("RadarPlane", Mod.UIElementsSprites[12], new Vector2(230, 80), new Vector3(1.35f, 1.35f, 1), true, null),
                        CreateButton("R.U.D", Mod.UIElementsSprites[9], new Vector2(80, 80), new Vector3(0.4f, 1.4f, 1), true, null),
                        CreateButton("R.U.D NonMain", Mod.UIElementsSprites[10], new Vector2(80, 30), new Vector3(1, 0.3f, 1), true, null),
                        CreateButton("Cancel", Mod.UIElementsSprites[16], new Vector2(400, 80), new Vector3(1.4f, 1.4f, 1), true, () => Clear())

                    };
                    GameObject follower = new GameObject("MouseFollower");
                    follower.transform.SetParent(Container.transform);
                    MouseFollower = follower.GetOrAddComponent<FollowerShit>();
                    MouseFollower.Plane = Plane;
                    RUDHelper RUDHelper = Plane.Buttons[2].gameObject.AddComponent<RUDHelper>();
                    RUDHelper.Plane = Plane;
                    RUDHelper.Rud2Part = Plane.Buttons[3].gameObject;
                    Plane.Buttons[1].gameObject.AddComponent<RadarHelper>().Plane = Plane;
                    if (Plane.Inverted) Plane.Buttons[1].transform.localScale = new Vector3(-1.35f, 1, 1);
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

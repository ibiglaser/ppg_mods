using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

namespace CarMod
{
	public class CarMod : TankBarrelBehaviour
    {
        [SkipSerialisation]
        public static Texture2D trail = ModAPI.LoadTexture("trail.png");
        public static void Main()
        {
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Tank"),
                    NameOverride = "TERMINATOR APC",
                    NameToOrderByOverride = "!",
                    DescriptionOverride = "-",
                    CategoryOverride = ModAPI.FindCategory("Vehicles"),
                    ThumbnailOverride = ModAPI.LoadSprite("Textures/Thumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.CreateParticleEffect("IonExplosion", Instance.transform.position).transform.localScale = new Vector3(5f, 5f); ;
                        Destroy(Instance.GetComponentInChildren<RandomCarTextureBehaviour>());
                        var TankHead = Instance.transform.Find("Head");
                        var TankBody = Instance.transform.Find("Body");
                        var TankBarrel = Instance.transform.Find("Barrel");
                        var TankGasTank = Instance.transform.Find("Gas tank");
                        var TankEngine = Instance.transform.Find("Engine");
                        var hinge = Instance.transform.Find("Hinge");

                        hinge.gameObject.GetComponent<HingeJoint2D>().breakForce = 10000f;
                        hinge.gameObject.GetComponent<HingeJoint2D>().breakTorque = 10000f;

                        var TankSettings = TankBody.GetComponent<CarBehaviour>();
                        float direction = Instance.transform.localScale.x;
                        hinge.GetComponent<HingeJoint2D>().anchor = new Vector2(2.5f, 0.5f);
                        hinge.GetComponent<HingeJoint2D>().connectedAnchor = new Vector2(2.7f, -1f);
                        TankHead.gameObject.AddComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                        {
                                ModAPI.LoadSprite("Textures/tank tower.png"),
                        };
                        TankHead.gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/tank towerRed.png", 10);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        {
                            GameObject.Destroy(c);
                        }
                        TankHead.gameObject.FixColliders();
                        TankHead.gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;
                        TankHead.gameObject.GetComponent<FixedJoint2D>().breakForce = 20000f;
                        TankHead.gameObject.GetComponent<FixedJoint2D>().breakTorque = 20000f;

                        TankBody.gameObject.AddComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                                                {
                                ModAPI.LoadSprite("Textures/Body.png"),
                                                };
                        TankBody.gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/BodyRed.png", 10);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        {
                            GameObject.Destroy(c);
                        }
                        TankBody.gameObject.FixColliders();
                        TankBody.gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;

                        TankBody.gameObject.AddComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                                                                        {
                                ModAPI.LoadSprite("Textures/Body.png"),
                                                                        };
                        TankBody.gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/BodyRed.png", 10);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        {
                            GameObject.Destroy(c);
                        }
                        TankBody.gameObject.FixColliders();
                        TankBody.gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;

                        TankGasTank.gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Textures/Gastank.png");

                        TankEngine.transform.localScale = new Vector3(0.5f, 0.5f, 1f);
                        TankEngine.transform.localScale = new Vector3(0.5f, 0.5f, 1f);
                        TankEngine.transform.localPosition = new Vector3(-3.5991f, 0.0412f, 0f);  
                        TankGasTank.transform.localPosition = new Vector3(-2.3093f, -0.1892f, 0f);  
                        TankHead.transform.localPosition = new Vector3(-0.129f, 2.0199f, 0f);

                        TankBody.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Textures/background.png");
                        TankBody.transform.GetChild(0).transform.localPosition = new Vector3(0f, -0.6f, 0f);

                        Instance.transform.Find("Wheel").gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Textures/sideWheel.png");
                        Instance.transform.Find("Wheel (2)").gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Textures/mainWheel.png");
                        Instance.transform.Find("Wheel (3)").gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Textures/mainWheel.png");
                        Instance.transform.Find("Wheel (4)").gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Textures/mainWheel.png");
                        Instance.transform.Find("Wheel (5)").gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Textures/mainWheel.png");
                        Instance.transform.Find("Wheel (6)").gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Textures/mainWheel.png");
                        Instance.transform.Find("Wheel (7)").gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Textures/mainWheel.png");
                        Instance.transform.Find("Wheel (8)").gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Textures/sideWheel.png");


                        TankBody.gameObject.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Decals");
                        Instance.transform.Find("Wheel").gameObject.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Top");
                        Instance.transform.Find("Wheel (2)").gameObject.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Top");
                        Instance.transform.Find("Wheel (3)").gameObject.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Top");
                        Instance.transform.Find("Wheel (4)").gameObject.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Top");
                        Instance.transform.Find("Wheel (5)").gameObject.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Top");
                        Instance.transform.Find("Wheel (6)").gameObject.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Top");
                        Instance.transform.Find("Wheel (7)").gameObject.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Top");
                        Instance.transform.Find("Wheel (8)").gameObject.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Top");

                        Instance.transform.GetChild(0).GetComponent<CarBehaviour>().WheelJoints[8].anchor = new Vector3(-3.3471f, -0.786f);  
                        Instance.transform.GetChild(0).GetComponent<CarBehaviour>().WheelJoints[6].anchor = new Vector2(-2.1861f, -1.3433f);
                        Instance.transform.GetChild(0).GetComponent<CarBehaviour>().WheelJoints[5].anchor = new Vector2(-1.0346f, -1.3433f);
                        Instance.transform.GetChild(0).GetComponent<CarBehaviour>().WheelJoints[4].anchor = new Vector2(0.0584f, -1.3433f);
                        Instance.transform.GetChild(0).GetComponent<CarBehaviour>().WheelJoints[3].anchor = new Vector2(1.149f, -1.3433f);
                        Instance.transform.GetChild(0).GetComponent<CarBehaviour>().WheelJoints[2].anchor = new Vector2(2.2478f, -1.3433f);
                        Instance.transform.GetChild(0).GetComponent<CarBehaviour>().WheelJoints[1].anchor = new Vector2(3.3655f, -1.3433f);  
                        Instance.transform.GetChild(0).GetComponent<CarBehaviour>().WheelJoints[0].anchor = new Vector2(4.3217f, -0.8214f);

                        var wj = Instance.transform.GetChild(0).GetComponent<CarBehaviour>().WheelJoints;
                        foreach (var w in wj)
                        {
                            w.breakForce = 10000f;
                            w.breakTorque = 10000f;
                        }

                        Instance.transform.Find("Wheel").gameObject.transform.localPosition = new Vector3(-3.3471f, -0.786f);
                        Instance.transform.Find("Wheel (2)").gameObject.transform.localPosition = new Vector2(-2.1861f, -1.3433f);
                        Instance.transform.Find("Wheel (3)").gameObject.transform.localPosition = new Vector2(-1.0346f, -1.3433f);
                        Instance.transform.Find("Wheel (4)").gameObject.transform.localPosition = new Vector2(0.0584f, -1.3433f);
                        Instance.transform.Find("Wheel (5)").gameObject.transform.localPosition = new Vector2(1.149f, -1.3433f);
                        Instance.transform.Find("Wheel (6)").gameObject.transform.localPosition = new Vector2(2.2478f, -1.3433f);
                        Instance.transform.Find("Wheel (7)").gameObject.transform.localPosition = new Vector2(3.3655f, -1.3433f);
                        Instance.transform.Find("Wheel (8)").gameObject.transform.localPosition = new Vector2(4.3217f, -0.8214f);

                        Instance.transform.Find("Wheel").gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
                        Instance.transform.Find("Wheel (2)").gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
                        Instance.transform.Find("Wheel (3)").gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
                        Instance.transform.Find("Wheel (4)").gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
                        Instance.transform.Find("Wheel (5)").gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
                        Instance.transform.Find("Wheel (6)").gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
                        Instance.transform.Find("Wheel (7)").gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
                        Instance.transform.Find("Wheel (8)").gameObject.transform.localScale = new Vector3(1f, 1f, 1f);

                        TankBody.GetComponent<Rigidbody2D>().centerOfMass = new Vector2(0f, -0.5f);

                        TankHead.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Top");

                        HingeJoint2D smoke = GameObject.Instantiate(ModAPI.FindSpawnable("Particle Projector").Prefab, TankBody.transform.position + new Vector3(-4f * direction, 0.5f, 0f), Quaternion.identity).AddComponent<HingeJoint2D>();
                        smoke.connectedBody = TankBody.GetComponent<Rigidbody2D>();
                        smoke.GetComponent<SpriteRenderer>().sprite = null;
                        smoke.transform.parent = TankBody.transform;

                        SliderJoint2D door = GameObject.Instantiate(ModAPI.FindSpawnable("Metal Cube").Prefab, TankBody.transform.position + new Vector3(0.4866f, -0.2002f, 0f), Quaternion.identity).AddComponent<SliderJoint2D>();
                        door.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Textures/door.png");
                        door.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Decals");
                        door.transform.localScale = new Vector3(1f * Instance.transform.lossyScale.x, 1f);
                        door.gameObject.FixColliders();
                        door.gameObject.layer = 10;  
                        door.connectedBody = TankBody.GetComponent<Rigidbody2D>();
                        door.autoConfigureAngle = false;
                        door.angle = Instance.transform.lossyScale.x < 0 ? 180 : 0;
                        door.anchor = new Vector2(-0.4866f, 0.2002f);  
                        JointTranslationLimits2D doorLimits = new JointTranslationLimits2D();
                        doorLimits.min = 0f;
                        doorLimits.max = 0f;
                        door.limits = doorLimits;
                        JointMotor2D doorMotor = new JointMotor2D();
                        doorMotor.motorSpeed = -100f;
                        doorMotor.maxMotorTorque = 100f;
                        door.motor = doorMotor;
                        bool doorCheck = true;
                        door.gameObject.AddComponent<UseEventTrigger>().Action = () =>
                        {
                            if (doorCheck)
                            {
                                door.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Bottom");
                                Instance.transform.Find("Wheel (3)").gameObject.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Bottom");
                                Instance.transform.Find("Wheel (4)").gameObject.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Bottom");
                                Instance.transform.Find("Wheel (5)").gameObject.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Bottom");
                                Instance.transform.Find("Wheel (6)").gameObject.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Bottom");
                                doorCheck = false;
                            }
                            else
                            {
                                door.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Decals");
                                Instance.transform.Find("Wheel (3)").gameObject.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Top");
                                Instance.transform.Find("Wheel (4)").gameObject.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Top");
                                Instance.transform.Find("Wheel (5)").gameObject.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Top");
                                Instance.transform.Find("Wheel (6)").gameObject.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Top");
                                doorCheck = true;
                            }
                        };

                        var box = TankBody.gameObject.AddComponent<BoxCollider2D>();
                        box.offset = new Vector2(1f, 1f);
                        box.size = new Vector2(6f, 3f);
                        box.isTrigger = true;

                        NoCollideWithObjectsInTrigger noCollideWithObjectsInTrigger = TankBody.gameObject.AddComponent<NoCollideWithObjectsInTrigger>();
                        noCollideWithObjectsInTrigger.Colliders = new Collider2D[]
                        {
                            Instance.transform.Find("Wheel").gameObject.GetComponent<CircleCollider2D>(),
                            Instance.transform.Find("Wheel (1)").gameObject.GetComponent<CircleCollider2D>(),
                            Instance.transform.Find("Wheel (2)").gameObject.GetComponent<CircleCollider2D>(),
                            Instance.transform.Find("Wheel (3)").gameObject.GetComponent<CircleCollider2D>(),
                            Instance.transform.Find("Wheel (4)").gameObject.GetComponent<CircleCollider2D>(),
                            Instance.transform.Find("Wheel (5)").gameObject.GetComponent<CircleCollider2D>(),
                            Instance.transform.Find("Wheel (6)").gameObject.GetComponent<CircleCollider2D>(),
                            Instance.transform.Find("Wheel (7)").gameObject.GetComponent<CircleCollider2D>(),
                            Instance.transform.Find("Wheel (8)").gameObject.GetComponent<CircleCollider2D>(),
                        TankBody.GetComponent<BoxCollider2D>()
                        };
                        noCollideWithObjectsInTrigger.Trigger = box;


                        HingeJoint2D barrel = GameObject.Instantiate(ModAPI.FindSpawnable("Detached 30mm HEAT Cannon").Prefab, TankHead.transform.position + new Vector3(2.1092f * Instance.transform.lossyScale.x, -0.7793f, 0f), Quaternion.identity).AddComponent<HingeJoint2D>();
                        barrel.GetComponent<Rigidbody2D>().angularDrag = 100000f;
                        barrel.gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Textures/barrel.png");
                        barrel.gameObject.FixColliders();
                        barrel.gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;
                        barrel.transform.localScale = new Vector3(Instance.transform.lossyScale.x * 1f, 1f, 1f);
                        barrel.connectedBody = TankHead.GetComponent<Rigidbody2D>();
                        barrel.anchor = new Vector2(-1.5f, 0f);
                        barrel.breakForce = 10000f;
                        barrel.breakTorque = 10000f;
                        barrel.name = "barrel";
                        barrel.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Foreground");
                        barrel.transform.GetChild(0).transform.localPosition = new Vector3(1.804f, 0f, 1f);
                        barrel.transform.GetChild(0).transform.localScale = new Vector3(2f, 2f, 1f);
                        barrel.gameObject.GetComponent<MachineGunBehaviour>().ShockwaveIntensity = 0.55f;

                        barrel.gameObject.GetComponent<MachineGunBehaviour>().ExplosionSettings.EffectSize = ExplosionCreator.EffectSize.Large;
                        barrel.gameObject.GetComponent<MachineGunBehaviour>().ExplosionSettings.Range = 9f;
                        barrel.gameObject.GetComponent<MachineGunBehaviour>().ExplosionSettings.FragmentationRayCount = 10;
                        barrel.gameObject.GetComponent<MachineGunBehaviour>().ExplosionSettings.FragmentForce = 15f;

                        JointMotor2D barrelMotor = new JointMotor2D();
                        barrelMotor.motorSpeed = 0f;
                        barrelMotor.maxMotorTorque = 500f;
                        barrel.motor = barrelMotor;



                        JointAngleLimits2D jal2 = new JointAngleLimits2D();
                        jal2.min = Instance.transform.lossyScale.x < 0 ? -10f : -55f;
                        jal2.max = Instance.transform.lossyScale.x < 0 ? 55f : 10f;
                        barrel.limits = jal2;


                        barrel.gameObject.AddComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
{
                            ModAPI.LoadSprite("Textures/Barrel.png"),
};
                        barrel.gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/BarrelRed.png", 10);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        {
                            GameObject.Destroy(c);
                        }
                        barrel.gameObject.FixColliders();
                        barrel.gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;

                        HingeJoint2D gun = GameObject.Instantiate(ModAPI.FindSpawnable("Missile Launcher").Prefab, TankHead.transform.position + new Vector3(0.8178f * Instance.transform.lossyScale.x, -0.1616f, 0f), Quaternion.identity).AddComponent<HingeJoint2D>();
                        gun.GetComponent<Rigidbody2D>().angularDrag = 100000f;
                        gun.gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Textures/RocketBarrel.png");
                        gun.gameObject.FixColliders();
                        gun.gameObject.GetComponent<MuteBehaviour>().Muted = true;
                        gun.gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;
                        gun.transform.localScale = new Vector3(Instance.transform.lossyScale.x * 1f, 1f, 1f);
                        gun.connectedBody = TankHead.GetComponent<Rigidbody2D>();
                        gun.anchor = new Vector2(-1.5f, 0f);
                        gun.breakForce = 10000f;
                        gun.breakTorque = 10000f;
                        gun.name = "rocket";
                        gun.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Foreground");
                        gun.gameObject.transform.GetChild(0).gameObject.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
                        gun.gameObject.transform.GetChild(0).gameObject.transform.localRotation = new Quaternion(0f, 0f, 0f, 1f);
                        gun.gameObject.transform.GetChild(0).gameObject.transform.localPosition = new Vector3(1.2f, 0.051f, 0f);
                        gun.gameObject.transform.GetChild(1).gameObject.transform.GetChild(0).gameObject.transform.localScale = new Vector3(11.6673f, 4.9236f, 1f);
                        gun.gameObject.transform.GetChild(1).gameObject.transform.GetChild(0).gameObject.transform.localPosition = new Vector3(-0.396f, -0.004f, 0f);
                        gun.gameObject.GetComponent<ProjectileLauncherBehaviour>().barrelPosition = new Vector2(2f, 0f);
                        gun.gameObject.transform.GetChild(0).gameObject.SetActive(false);
                        JointMotor2D gunMotor = new JointMotor2D();
                        gunMotor.motorSpeed = 0f;
                        gunMotor.maxMotorTorque = 10000f;
                        gun.motor = gunMotor;

                        Sprite sprite = ModAPI.LoadSprite("Textures/shell.png");

                        ProjectileLauncherBehaviour lauchere = gun.GetComponent<ProjectileLauncherBehaviour>();
                        lauchere.OnLaunch += (object source, GameObject projectile) =>
                        {
                            gun.GetComponent<UseEventTrigger>().Event.Invoke();
                            JavelinMissileBehaviour javeline = projectile.GetComponent<JavelinMissileBehaviour>();
                            javeline.AimingStrength *= 4f;
                            javeline.VerticalLiftoffRotationStrength *= 4f;
                            javeline.ArcHeight = 0f;
                            javeline.TakeOffDelay = 0f;
                            javeline.ForceIntensity *= 5f;
                            javeline.gameObject.GetComponent<SpriteRenderer>().sprite = sprite;
                            projectile.gameObject.transform.GetChild(0).transform.localPosition = new Vector3(-1.379f, 0f, 0f);
                            projectile.gameObject.transform.GetChild(0).gameObject.transform.GetChild(1).GetComponent<ParticleSystem>().startLifetime = 0.25f;
                            projectile.gameObject.transform.GetChild(0).gameObject.transform.GetChild(1).GetComponent<ParticleSystem>().maxParticles = 1000000;
                            projectile.gameObject.transform.GetChild(0).gameObject.transform.GetChild(1).transform.localScale = new Vector3(2.5f, 2.5f, 1f);
                            projectile.gameObject.transform.GetChild(0).gameObject.transform.GetChild(2).GetComponent<ParticleSystem>().startLifetime = 20f;
                            projectile.gameObject.transform.GetChild(0).gameObject.transform.GetChild(2).GetComponent<ParticleSystem>().maxParticles = 1000000;
                            projectile.gameObject.transform.GetChild(0).gameObject.transform.GetChild(2).transform.localScale = new Vector3(3f, 3f, 1f);
                            Collider2D Jcollider = projectile.GetComponent<Collider2D>();
                            foreach (Collider2D Colliders in Instance.GetComponentsInChildren<Collider2D>())
                            {
                                Physics2D.IgnoreCollision(Jcollider, Colliders);
                            }
                        };

                        NoCollide noCollide = gun.gameObject.AddComponent<NoCollide>();
                        noCollide.NoCollideSetA = barrel.gameObject.GetComponentsInChildren<Collider2D>();
                        noCollide.NoCollideSetB = gun.gameObject.GetComponentsInChildren<Collider2D>();

                        NoCollide noCollide2 = TankBody.gameObject.AddComponent<NoCollide>();
                        noCollide2.NoCollideSetA = barrel.gameObject.GetComponentsInChildren<Collider2D>();
                        noCollide2.NoCollideSetB = TankBody.gameObject.GetComponentsInChildren<Collider2D>();

                        NoCollide noCollide3 = TankHead.gameObject.AddComponent<NoCollide>();
                        noCollide3.NoCollideSetA = barrel.gameObject.GetComponentsInChildren<Collider2D>();
                        noCollide3.NoCollideSetB = TankHead.gameObject.GetComponentsInChildren<Collider2D>();

                        JointAngleLimits2D jal1 = new JointAngleLimits2D();
                        jal1.min = Instance.transform.lossyScale.x < 0 ? -10f : -55f;
                        jal1.max = Instance.transform.lossyScale.x < 0 ? 55f : 10f;
                        gun.limits = jal1;

                        DestroyManager tank = Instance.AddComponent<DestroyManager>();
                        tank.objects = new GameObject[11];
                        tank.objects[0] = TankBody.gameObject;
                        tank.objects[2] = door.gameObject;
                        tank.objects[3] = TankHead.gameObject;
                        tank.objects[4] = gun.gameObject;
                        tank.objects[5] = barrel.gameObject;

                        GameObject.Destroy(gun.gameObject.transform.GetChild(2).gameObject);
                        GameObject.Destroy(Instance.transform.Find("Barrel").gameObject);
                        GameObject.Destroy(Instance.transform.GetChild(11).gameObject);
                        GameObject.Destroy(Instance.transform.Find("Wheel (1)").gameObject);
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("General Purpose Bomb"),
                    NameOverride = "LEOR",
                    DescriptionOverride = "A highly fragile explosive round.",
                    CategoryOverride = ModAPI.FindCategory("none"),
                    ThumbnailOverride = ModAPI.LoadSprite("Textures/thumb2.png"),
                    AfterSpawn = (Instance) =>
                    {
                        foreach (UnityEngine.Object component in Instance.GetComponents<Collider2D>())
                            UnityEngine.Object.Destroy(component);
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Textures/shell.png");
                        Instance.AddComponent<BoxCollider2D>();
                        Instance.GetComponent<ExplosiveBehaviour>().Range = 25f;
                        Instance.GetComponent<ExplosiveBehaviour>().ImpactForceThreshold = 0.1f;
                        Instance.GetComponent<ExplosiveBehaviour>().FragmentationRayCount = 500;
                        Instance.GetComponent<ExplosiveBehaviour>().FragmentForce = 350f;
                        Instance.GetComponent<PhysicalBehaviour>().InitialMass = 0.1f;
                        Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.1f;
                        Instance.GetComponent<PhysicalBehaviour>().rigidbody.mass = 0.1f;
                        Instance.GetComponent<ExplosiveBehaviour>().ExplodeBurnProgressThreshold = 0.1f;
                        Instance.GetComponent<ExplosiveBehaviour>().ShockwaveStrength = 1350f;

                        Instance.gameObject.AddComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                          {
                            ModAPI.LoadSprite("Textures/shell.png"),
                          };
                        Instance.gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/shellRed.png", 10);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        {
                            GameObject.Destroy(c);
                        }
                        Instance.gameObject.FixColliders();
                        Instance.gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;
                        Instance.gameObject.AddComponent<Optout>();

                        Instance.AddComponent<TrailRenderer>();
                        Instance.GetComponent<TrailRenderer>().time = 0.02f;
                        Instance.GetComponent<TrailRenderer>().startWidth = 0.1f;
                        Instance.GetComponent<TrailRenderer>().endWidth = 0.05f;
                        Instance.GetComponent<TrailRenderer>().startColor = new Color(0.851f, 0.502f, 0.9059f, 1f);
                        Instance.GetComponent<TrailRenderer>().endColor = new Color(1f, 0f, 1f, 0.149f);
                        var effect = Instance.GetComponent<ExplosiveBehaviour>().VFXOverride;
                        effect.gameObject.transform.localScale = new Vector3(3f, 3f, 3f);
                        effect.gameObject.transform.GetChild(3).GetComponent<ParticleSystem>().startLifetime = 10f;
                        effect.gameObject.transform.GetChild(3).gameObject.transform.localScale = new Vector3(10f, 10f, 10f);
                        Material mat = new Material(ModAPI.FindMaterial("VeryBright"));
                        mat.SetTexture("_MainTex", CarMod.trail);
                        Instance.GetComponent<TrailRenderer>().material = mat;

                    }
                }
            );
        }
    }





    public class DestroyManager : MonoBehaviour
    {
        public GameObject[] objects;

        void OnDestroy()
        {
            foreach (GameObject o in objects)
            {
                GameObject.Destroy(o);
            }
        }
    }
    [SkipSerialisation]
    public class NoCollideWithObjectsInTrigger : MonoBehaviour
    {
        private void Start()
        {
            collidersWithoutTrigger = GetComponents<Collider2D>().ToList();
            collidersWithoutTrigger.Remove(Trigger);
        }
        private void OnTriggerEnter2D(Collider2D collider)
        {
            if (collider.isTrigger || noCollides.ContainsKey(collider))
            {
                return;
            }
            NoCollide noCollide = gameObject.AddComponent<NoCollide>();
            noCollide.NoCollideSetA = Colliders;
            noCollide.NoCollideSetB = new Collider2D[]
            {
                collider
            };
            noCollides.Add(collider, noCollide);
        }
        private void OnTriggerExit2D(Collider2D collider)
        {
            if (!noCollides.ContainsKey(collider))
            {
                return;
            }
            Destroy(noCollides[collider]);
            noCollides.Remove(collider);
        }
        public void RemoveCollider(int index)
        {
            List<Collider2D> colliders = Colliders.ToList();
            colliders.RemoveAt(index);
            Colliders = colliders.ToArray();
            Dictionary<Collider2D, NoCollide>.KeyCollection otherColliders = noCollides.Keys;
            foreach (Collider2D collider in otherColliders.ToList())
            {
                OnTriggerExit2D(collider);
                OnTriggerEnter2D(collider);
            }
        }
        private void OnCableConnect(WireBehaviour wire)
        {
            if (wire.untypedJoint.enableCollision)
            {
                return;
            }
            wire.untypedJoint.enableCollision = true;
            if (wire.untypedJoint.connectedBody == GetComponent<Rigidbody2D>())
            {
                colliders.Add(wire, wire.GetComponents<Collider2D>());
            }
            else
            {
                colliders.Add(wire, wire.untypedJoint.connectedBody.GetComponents<Collider2D>());
            }
            foreach (Collider2D collider in collidersWithoutTrigger)
            {
                foreach (Collider2D otherCollider in colliders[wire])
                {
                    IgnoreCollisionStackController.IgnoreCollisionSubstituteMethod(collider, otherCollider);
                }
            }
            connectedWires.Add(wire);
        }
        private void OnCableDisconnect(WireBehaviour wire)
        {
            if (!connectedWires.Contains(wire))
            {
                return;
            }
            foreach (Collider2D collider in collidersWithoutTrigger)
            {
                foreach (Collider2D otherCollider in colliders[wire])
                {
                    IgnoreCollisionStackController.IgnoreCollisionSubstituteMethod(collider, otherCollider, false);
                }
            }
            connectedWires.Remove(wire);
            colliders.Remove(wire);
        }

        public Collider2D[] Colliders;
        public Collider2D Trigger;
        private List<Collider2D> collidersWithoutTrigger;
        private List<WireBehaviour> connectedWires = new List<WireBehaviour>();
        private Dictionary<WireBehaviour, Collider2D[]> colliders = new Dictionary<WireBehaviour, Collider2D[]>();
        private Dictionary<Collider2D, NoCollide> noCollides = new Dictionary<Collider2D, NoCollide>();
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Utility01;

namespace CarMod
{
    public class CarMod : MonoBehaviour
    {
        public static void OnLoad()
        {
            Utility.ModMetaCache(ModAPI.Metadata.MetaLocation);
        }
        public static void Main()
        {
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Truck"),
                    NameOverride = "Smerch MLRS",
                    DescriptionOverride = "Multiple launch rocket system Smerch",
                    CategoryOverride = ModAPI.FindCategory("Vehicles"),
                    ThumbnailOverride = ModAPI.LoadSprite("Textures/Thumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                        float direction = Instance.transform.localScale.x;

                        DestroyManager tank = Instance.AddComponent<DestroyManager>();
                        tank.objects = new GameObject[11];

                        Destroy(Instance.GetComponentInChildren<RandomCarTextureBehaviour>());

                        var Head = Instance.transform.Find("Head");
                        var Body = Instance.transform.Find("Container");
                        var GasTank = Instance.transform.Find("Gastank");
                        var Engine = Instance.transform.Find("Engine");

                        Head.transform.localPosition = new Vector3(8.4571f, -1.2001f);
                        Body.transform.localPosition = new Vector3(0f,0f);
                        GasTank.transform.localPosition = new Vector3(0.4959f, -2.3136f);
                        Engine.transform.localPosition = new Vector3(9.998f, -1.5733f);
                        Engine.transform.localScale = new Vector3(0.8f, 0.7f, 1f); 

                        Head.gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/HeadRed.png", 10);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        {
                            GameObject.Destroy(c);
                        }
                        Head.gameObject.FixColliders();
                        Head.gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Textures/Head.png");
                        Head.gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;

                        Body.gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/BodyRed.png", 10);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        {
                            GameObject.Destroy(c);
                        }
                        Body.gameObject.FixColliders();
                        Body.gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Textures/Body.png");
                        Body.gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;

                        GasTank.gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/GastankRed.png", 10);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        {
                            GameObject.Destroy(c);
                        }
                        GasTank.gameObject.FixColliders();
                        GasTank.gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Textures/Gastank.png");
                        GasTank.gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;

                        FixedJoint2D fixedJoint = Head.gameObject.AddComponent<FixedJoint2D>();
                        fixedJoint.connectedBody = Body.GetComponent<Rigidbody2D>();
                        fixedJoint.breakForce = 90000f;
                        fixedJoint.breakTorque = 90000f;

                        FixedJoint2D fixedJoint2 = GasTank.gameObject.AddComponent<FixedJoint2D>();
                        fixedJoint2.connectedBody = Body.GetComponent<Rigidbody2D>();
                        fixedJoint2.breakForce = 10000f;
                        fixedJoint2.breakTorque = 10000f;

                        SpriteRenderer backgroundBody = new GameObject().AddComponent<SpriteRenderer>();
                        backgroundBody.transform.localScale = new Vector3(direction, 1f, 1f);
                        backgroundBody.transform.parent = Body.transform;
                        backgroundBody.transform.localPosition = new Vector3(0.4285f, -0.942f);
                        backgroundBody.sprite = ModAPI.LoadSprite("Textures/BackgroundBody.png");
                        backgroundBody.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Background");

                        SpriteRenderer backgroundHead = new GameObject().AddComponent<SpriteRenderer>();
                        backgroundHead.transform.localScale = new Vector3(direction, 1f, 1f);
                        backgroundHead.transform.parent = Head.transform;
                        backgroundHead.transform.localPosition = new Vector3(-0.2f, -0.343f);
                        backgroundHead.sprite = ModAPI.LoadSprite("Textures/backgroundHead.png");
                        backgroundHead.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Background");

                        WheelJoint2D[] wheels = Body.GetComponents<WheelJoint2D>();
                        wheels[0].anchor = new Vector2(2.8458f, -2.683f);
                        wheels[0].connectedBody.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Textures/Wheel.png");
                        wheels[0].connectedBody.GetComponent<CircleCollider2D>().radius = 0.7142857f;

                        wheels[1].anchor = new Vector2(-1.7096f, -2.683f);
                        wheels[1].connectedBody.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Textures/Wheel.png");
                        wheels[1].connectedBody.GetComponent<CircleCollider2D>().radius = 0.7142857f;

                        wheels[2].anchor = new Vector2(-4.4695f, -2.683f);
                        wheels[2].connectedBody.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Textures/Wheel.png");
                        wheels[2].connectedBody.GetComponent<CircleCollider2D>().radius = 0.7142857f;

                        WheelJoint2D[] wheels1 = Head.GetComponents<WheelJoint2D>();
                        wheels1[0].anchor = new Vector2(-2.4297f, -1.5935f);
                        wheels1[0].connectedBody.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Textures/Wheel.png");
                        wheels1[0].connectedBody.GetComponent<CircleCollider2D>().radius = 0.7142857f;

                        Body.GetComponent<Rigidbody2D>().centerOfMass = new Vector2(-2f * Instance.transform.lossyScale.x, -2f);
                        Instance.GetComponent<CarBehaviour>().MotorSpeed = -800f;
                        PhysicalBehaviour phys = Body.gameObject.GetComponent<PhysicalBehaviour>();
                        phys.TrueInitialMass = 80f;
                        phys.InitialMass = 80f;
                        phys.rigidbody.mass = 80f;



                        GameObject cannon = ModAPI.CreatePhysicalObject("barrel", ModAPI.LoadSprite("Textures/Barrel.png"));
                        cannon.transform.parent = Instance.transform;
                        cannon.transform.localScale = new Vector3(1f, 1f, 1f);
                        GameObject.Destroy(cannon.GetComponent<Collider2D>());
                        cannon.FixColliders();
                        cannon.GetComponent<SpriteRenderer>().sortingOrder = 1;
                        cannon.transform.localPosition = new Vector2(-2.3145f, -0.0274f);
                        cannon.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Textures/Barrel.png");

                        var Joint2 = cannon.AddComponent<HingeJoint2D>();
                        Joint2.connectedBody = Body.GetComponent<Rigidbody2D>();
                        Joint2.enableCollision = true;
                        Joint2.anchor = new Vector3(-3f, 0f);
                        JointAngleLimits2D limits = new JointAngleLimits2D();
                        limits.min = -25f;
                        limits.max = 0f;
                        Joint2.limits = limits;
                        JointMotor2D Motor = new JointMotor2D();
                        Motor.maxMotorTorque = 100f;
                        Joint2.motor = Motor;
                        Joint2.breakForce = 90000f;
                        Joint2.breakTorque = 90000f;

                        cannon.gameObject.AddComponent<TargetMissle>();



                        SliderJoint2D door = GameObject.Instantiate(ModAPI.FindSpawnable("Metal Cube").Prefab, Instance.transform.position - new Vector3(-4.7439f, 0.0241f), Quaternion.identity).AddComponent<SliderJoint2D>();
                        door.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Textures/door1.png");
                        door.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Top");
                        door.transform.localScale = new Vector3(1f * Instance.transform.lossyScale.x, 1f);
                        door.gameObject.FixColliders();
                        door.gameObject.layer = 10;
                        door.connectedBody = Body.GetComponent<Rigidbody2D>();
                        door.autoConfigureAngle = false;
                        door.angle = Instance.transform.lossyScale.x < 0 ? 180f : 0f;
                        door.anchor = new Vector2(-4.7439f, 0.0241f);
                        JointTranslationLimits2D doorLimits = new JointTranslationLimits2D();
                        doorLimits.min = 0f;
                        doorLimits.max = 1.1f;
                        door.limits = doorLimits;
                        JointMotor2D doorMotor = new JointMotor2D();
                        doorMotor.motorSpeed = -100f;
                        doorMotor.maxMotorTorque = 100f;
                        door.motor = doorMotor;
                        door.gameObject.AddComponent<UseEventTrigger>().Action = () => { doorMotor.motorSpeed *= -1f; door.motor = doorMotor; };



                        SliderJoint2D door2 = GameObject.Instantiate(ModAPI.FindSpawnable("Metal Cube").Prefab, Instance.transform.position - new Vector3(-7.3377f, 1.0564f), Quaternion.identity).AddComponent<SliderJoint2D>();
                        door2.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Textures/door2.png");
                        door2.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Top");
                        door2.transform.localScale = new Vector3(1f * Instance.transform.lossyScale.x, 1f);
                        door2.gameObject.FixColliders();
                        door2.gameObject.layer = 10;
                        door2.connectedBody = Body.GetComponent<Rigidbody2D>();
                        door2.autoConfigureAngle = false;
                        door2.angle = Instance.transform.lossyScale.x < 0 ? -135 : -45f;
                        door2.anchor = new Vector2(-7.3377f, 1.0564f);
                        JointTranslationLimits2D doorLimits2 = new JointTranslationLimits2D();
                        doorLimits2.min = 0f;
                        doorLimits2.max = 1.7f;
                        door2.limits = doorLimits2;
                        JointMotor2D doorMotor2 = new JointMotor2D();
                        doorMotor2.motorSpeed = -100f;
                        doorMotor2.maxMotorTorque = 100f;
                        door2.motor = doorMotor2;
                        door2.gameObject.AddComponent<UseEventTrigger>().Action = () => { doorMotor2.motorSpeed *= -1f; door2.motor = doorMotor2; };


                        SliderJoint2D door3 = GameObject.Instantiate(ModAPI.FindSpawnable("Metal Cube").Prefab, Instance.transform.position - new Vector3(-8.8f, 1.01f), Quaternion.identity).AddComponent<SliderJoint2D>();
                        door3.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Textures/door3.png");
                        door3.GetComponent<Renderer>().sortingLayerID = SortingLayer.NameToID("Top");
                        door3.transform.localScale = new Vector3(1f * Instance.transform.lossyScale.x, 1f);
                        door3.gameObject.FixColliders();
                        door3.gameObject.layer = 10;
                        door3.connectedBody = Body.GetComponent<Rigidbody2D>();
                        door3.autoConfigureAngle = false;
                        door3.angle = Instance.transform.lossyScale.x < 0 ? 0f : 180f;
                        door3.anchor = new Vector2(-8.8f, 1.01f);
                        JointTranslationLimits2D doorLimits3 = new JointTranslationLimits2D();
                        doorLimits3.min = 0f;
                        doorLimits3.max = 1.4f;
                        door3.limits = doorLimits3;
                        JointMotor2D doorMotor3 = new JointMotor2D();
                        doorMotor3.motorSpeed = -100f;
                        doorMotor3.maxMotorTorque = 100f;
                        door3.motor = doorMotor3;
                        door3.gameObject.AddComponent<UseEventTrigger>().Action = () => { doorMotor3.motorSpeed *= -1f; door3.motor = doorMotor3; };



                        Instance.transform.Find("Container").GetChild(0).gameObject.transform.localScale = new Vector3(1.6f, 1.6f, 1f);
                        Instance.transform.Find("Container").GetChild(1).gameObject.transform.localScale = new Vector3(1.6f, 1.6f, 1f);
                        Instance.transform.Find("Container").GetChild(2).gameObject.transform.localScale = new Vector3(1.6f, 1.6f, 1f);
                        Instance.transform.Find("Head").GetChild(0).gameObject.transform.localScale = new Vector3(1.6f, 1.6f, 1f);

                        tank.objects[0] = Body.gameObject;
                        tank.objects[1] = Head.gameObject;
                        tank.objects[2] = GasTank.gameObject;
                        tank.objects[3] = Engine.gameObject;
                        tank.objects[4] = cannon.gameObject;
                        tank.objects[7] = door.gameObject;
                        tank.objects[8] = door2.gameObject;
                        tank.objects[9] = door3.gameObject;


                        GameObject.Destroy(Instance.transform.Find("Mirrors").gameObject);
                        GameObject.Destroy(Instance.transform.Find("Connector").gameObject);
                        GameObject.Destroy(Instance.transform.Find("Door").gameObject);
                        GameObject.Destroy(Instance.transform.Find("Bumper").gameObject);
                        GameObject.Destroy(Instance.transform.Find("Container").GetChild(3).gameObject);
                    }
                }
            );
        }
    }
    [RequireComponent(typeof(PhysicalBehaviour))]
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
    public class TargetMissle : MonoBehaviour
    {
        public GameObject prefabProjectile;
        public GameObject prefabMuzzle;
        public PhysicalBehaviour physicalBehaviour;
        public TargetMissleMenu targetMissleMenu;
        public float targetMisslesCount = 1;
        public Vector3 targetMisslePosition;
        public float timeRecoil = 1F;
        public bool running;
        public Vector3 barrelPosition = new Vector2(11.5f, 0f);
        public int maxMisslesCount = 12;
        public float maxTargetDistance = 10000f;
        public float returnScale = 0.3f;
        public Rigidbody2D rigidbody2D;
        public float randomForce = 0f;
        public Vector2 barrelZoneOffset = new Vector2(5, 0);
        public float recoilLaunch = 1f;
        private void Start()
        {
            rigidbody2D = gameObject.GetComponent<Rigidbody2D>();
            prefabProjectile = ModAPI.FindSpawnable("General Purpose Bomb").Prefab;
            prefabMuzzle = ModAPI.FindSpawnable("Tank").Prefab.transform.Find("Barrel").GetComponent<TankBarrelBehaviour>().muzzleFlash;
            physicalBehaviour = gameObject.GetComponent<PhysicalBehaviour>();
            physicalBehaviour.ContextMenuOptions.Buttons.Add(new ContextMenuButton("invokeTargetMissleMenu", () => targetMissleMenu == null ? "Open menu" : "Close menu", "Open missle menu", () => Use()));
        }
        private void Use()
        {
            if (!TargetMissleMenu.IsExist() || targetMissleMenu == TargetMissleMenu.instance)
            {
                if (targetMissleMenu == null)
                {
                    targetMissleMenu = new TargetMissleMenu();
                    targetMissleMenu.targetMissle = this;
                }
                else
                {
                    targetMissleMenu.Dispose();
                    targetMissleMenu = null;
                }
            }
            else
            {
                DialogBoxManager.Notification("Menu can't invoke, close actual menu!");
            }
        }
        public void Launch()
        {
            if (transform.root.localScale.x > 0)
            {
                if (targetMisslePosition.x > GetBarrelPosition().x + barrelZoneOffset.x)
                {
                    StartCoroutine(LaunchCoroutine());
                }
                else
                {
                    DialogBoxManager.Notification("Unable to set a target beyond reach");
                }
            }
            else
            {
                if (targetMisslePosition.x < GetBarrelPosition().x + barrelZoneOffset.x)
                {
                    StartCoroutine(LaunchCoroutine());
                }
                else
                {
                    DialogBoxManager.Notification("Unable to set a target beyond reach");
                }
            }
        }
        private IEnumerator LaunchCoroutine()
        {
            if (!targetMissleMenu.mouseFollower.inEdit && !running)
            {
                running = true;
                CreateProjectile();
                for (int i = 0; i < targetMisslesCount - 1; i++)
                {
                    yield return new WaitForSeconds(timeRecoil);
                    CreateProjectile();
                }
                yield return new WaitForSeconds(recoilLaunch);
                running = false;
            }
            else
            {
                DialogBoxManager.Notification("Target is not found, or the process has already started");
            }
        }
        public void CreateProjectile()
        {
            var newProjectile = GameObject.Instantiate(prefabProjectile);
            newProjectile.SetSprite(Utility.LoadSprite("Sprites/blingus.png"));
            var newFire = Utility.CreateChildObject(ModAPI.FindSpawnable("Thruster").Prefab, newProjectile.transform);
            Component[] components = newFire.GetComponents<Component>();
            for (int i = components.Length - 1; i >= 0; i--)
            {
                if (!(components[i] is Transform) &&
                    !(components[i] is ParticleSystem) &&
                    !(components[i] is ParticleSystemRenderer))
                {
                    Destroy(components[i]);
                }
            }
            Utility.SetPositionWithOffSet(newFire.transform, newProjectile.transform, -3.7764f, 0.03f);
            newFire.transform.localScale = new Vector3(3.4728f, 0.2163f, 1f);
            newFire.GetComponent<ParticleSystem>().Play();
            var smoke = Utility.CreateChildObject(ModAPI.FindSpawnable("Particle Projector").Prefab.transform.Find("smoke").gameObject, newProjectile.transform);
            Utility.SetPositionWithOffSet(smoke.transform, gameObject.transform, -1.8f, -0.8f);
            smoke.transform.rotation = newProjectile.transform.rotation;
            var smokeParticleSystem = smoke.GetComponent<ParticleSystem>();
            var mainSmokeParticleSystem = smokeParticleSystem.main;
            mainSmokeParticleSystem.startLifetime = 15;
            mainSmokeParticleSystem.maxParticles = 50000;
            smokeParticleSystem.Play();
            smoke.transform.localScale = new Vector3(3.7f, 3.7f);
            newProjectile.transform.rotation = gameObject.transform.rotation;
            newProjectile.transform.position = GetBarrelPosition();
            newProjectile.GetComponent<Rigidbody2D>().centerOfMass = new Vector2(4f, 0f);
            var projectileComponent = newProjectile.AddComponent<Projectile>();
            projectileComponent.targetMissle = this;
            var muzzleFlash = GameObject.Instantiate(prefabMuzzle);
            muzzleFlash.transform.rotation = transform.rotation;
            muzzleFlash.transform.position = transform.TransformPoint(new Vector2(5f, 0f));

            var muzzleFlashAudioSource = muzzleFlash.AddComponent<AudioSource>();
            muzzleFlashAudioSource.Stop();
            muzzleFlashAudioSource.clip = Utility.LoadSound("Sounds/vistrel.wav");
            muzzleFlashAudioSource.Play();
            
            var explosiveBehaviour = newProjectile.GetComponent<ExplosiveBehaviour>();
            explosiveBehaviour.ImpactForceThreshold = 0;
            projectileComponent.smoke = smoke;
            var blasterImpact = ModAPI.CreateParticleEffect("BlasterImpact", transform.TransformPoint(new Vector2(-6, 0)));
            blasterImpact.transform.eulerAngles = transform.eulerAngles * 5 * transform.localScale.x;
            blasterImpact.transform.localScale = new Vector3(30f, 20f, 1f);
            if (transform.root.localScale.x < 0)
            {
                newProjectile.transform.localScale = new Vector3(-transform.localScale.x, transform.localScale.y);
                smoke.transform.localScale = new Vector3(-5, 5);
                newFire.transform.localScale = new Vector3(-3.4728f, 0.2163f, 1);
            }
            explosiveBehaviour.FragmentForce = 125f;
            explosiveBehaviour.FragmentationRayCount = 400;
            explosiveBehaviour.ShockwaveStrength = 750f; 
            explosiveBehaviour.Range = 55f; 

            var audioSource = newProjectile.AddComponent<AudioSource>();
            audioSource.loop = true; 
            audioSource.minDistance = 10f;
            audioSource.maxDistance = 100f;
            audioSource.spatialBlend = 1; 
            audioSource.clip = Utility.LoadSound("Sounds/sound.wav");
            audioSource.volume = 1.0f; 
            audioSource.Play();

        }
        private void Update()
        {
            if (targetMissleMenu != null)
            {
                if (GameObject.FindObjectsOfType<DialogBox>().Length == 0)
                {
                    if (Input.GetKeyDown(KeyCode.Escape))
                    {
                        targetMissleMenu.Dispose();
                    }
                    else if (Input.GetKeyDown(KeyCode.Mouse0))
                    {
                        if (targetMissleMenu.mouseFollower.inEdit)
                        {
                            targetMisslePosition = targetMissleMenu.SetTargetPosition();
                        }
                    }
                }
                if (targetMissleMenu.buttonLaunchText != null)
                {
                    targetMissleMenu.buttonLaunchText.color = running ? Color.red : Color.green;
                }
            }
        }
        private void OnDestroy()
        {
            if (targetMissleMenu != null)
            {
                targetMissleMenu.Dispose();
            }
        }
        public Vector2 GetBarrelPosition()
        {
            return base.transform.TransformPoint(barrelPosition);
        }
    }
    public class TargetMissleMenu : IDisposable
    {
        public TargetMissle targetMissle;
        public Canvas canvas;
        public MouseFollower mouseFollower;
        public GameObject containerButtons;
        public Button closeButton;
        public GameObject iPad;
        public static TargetMissleMenu instance;
        public TextMeshProUGUI buttonLaunchText;
        public TargetMissleMenu()
        {
            instance = this;
            canvas = GameObject.FindObjectOfType<Canvas>();
            var mouseFollowerObject = new GameObject("mouseFollower");
            mouseFollowerObject.transform.SetParent(canvas.transform);
            mouseFollowerObject.AddComponent<RectTransform>();
            mouseFollower = mouseFollowerObject.AddComponent<MouseFollower>();
            mouseFollower.targetMissleMenu = this;
            var mouseFollowerCanvasGroup = mouseFollowerObject.AddComponent<CanvasGroup>();
            mouseFollowerCanvasGroup.interactable = false;
            mouseFollowerCanvasGroup.blocksRaycasts = false;
            iPad = new GameObject("iPad");
            iPad.transform.SetParent(canvas.transform);
            var ipadRect = iPad.AddComponent<RectTransform>();
            ipadRect.position = new Vector3(Screen.width / 2, Screen.height / 2);
            iPad.AddComponent<FullscreenImage>();
            var ipadCanvasGroup = iPad.AddComponent<CanvasGroup>();
            ipadCanvasGroup.interactable = false;
            ipadCanvasGroup.blocksRaycasts = false;
            containerButtons = new GameObject("containerButtonsMissleMenuFromQVILLMODS");
            containerButtons.transform.SetParent(canvas.transform);
            var rectContainer = containerButtons.AddComponent<RectTransform>();
            rectContainer.position = new Vector3(Screen.width / 3.3f, Screen.height / 10);
            var horizontalLayoutGroupButtons = containerButtons.AddComponent<HorizontalLayoutGroup>();
            horizontalLayoutGroupButtons.childControlWidth = false;
            horizontalLayoutGroupButtons.childAlignment = TextAnchor.MiddleCenter;
            var closeButtonObject = CreateButton("Close", Utility.LoadSprite("Sprites/button.png"), (tmpro) =>
            {
                this.Dispose();
            });
            var runButton = CreateButton("Launсh", Utility.LoadSprite("Sprites/button.png"), (tmpro) =>
            {
                var distance = Vector3.Distance(targetMissle.transform.position, targetMissle.targetMisslePosition);
                if (distance < targetMissle.maxTargetDistance)
                {
                    targetMissle.Launch();
                }
                else
                {
                    DialogBoxManager.Notification("You cannot make a shot that exceeds the maximum range of the shot");
                }
            });
            buttonLaunchText = runButton.transform.Find("textMeshPro").gameObject.GetComponent<TextMeshProUGUI>();
            var changeCountMissles = CreateButton("Count of rocket", Utility.LoadSprite("Sprites/button.png"), (tmpro) =>
            {
                Utils.OpenFloatInputDialog<TargetMissle>(targetMissle.targetMisslesCount, targetMissle, (s, e) =>
                {
                    targetMissle.targetMisslesCount = Mathf.Round(Mathf.Clamp(e, 1, targetMissle.maxMisslesCount));
                }, "Set count of missles", "Enter count");
            });
        }
        public static bool IsExist()
        {
            return GameObject.FindObjectOfType<Canvas>().transform.Find("containerButtonsMissleMenuFromQVILLMODS") == null ? false : true;
        }
        public Vector3 SetTargetPosition()
        {
            var targetPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            var distance = Vector3.Distance(targetMissle.transform.position, targetPos);
            if (distance < targetMissle.maxTargetDistance)
            {
                if (targetMissle.transform.root.localScale.x > 0)
                {
                    if (targetPos.x > targetMissle.GetBarrelPosition().x + targetMissle.barrelZoneOffset.x)
                    {
                        mouseFollower.inEdit = false;
                        return targetPos;
                    }
                    else
                    {
                    }
                }
                else
                {
                    if (targetPos.x < targetMissle.GetBarrelPosition().x + targetMissle.barrelZoneOffset.x)
                    {
                        mouseFollower.inEdit = false;
                        return targetPos;
                    }
                    else
                    {
                    }
                }
            }
            else
            {
                DialogBoxManager.Notification($"The maximum range limit has been exceeded.\nMax:{targetMissle.maxTargetDistance}m\nCurrent:{distance}m");
            }
            return Vector3.zero;
        }
        public Button CreateButton(string nameButton, Sprite sprite, Action<TextMeshProUGUI> action)
        {
            var newButton = new GameObject(nameButton);
            newButton.transform.SetParent(containerButtons.transform);
            var newButtonRect = newButton.AddComponent<RectTransform>();
            var image = newButton.AddComponent<Image>();
            image.sprite = sprite;
            image.SetNativeSize();
            var textObject = new GameObject("textMeshPro");
            var textRect = textObject.AddComponent<RectTransform>();
            textObject.transform.SetParent(newButton.transform);
            textRect.position = newButtonRect.position;
            var tmpro = textRect.gameObject.AddComponent<TextMeshProUGUI>();
            tmpro.fontSizeMin = 1;
            tmpro.text = nameButton;
            var buttonComponent = newButton.AddComponent<Button>();
            buttonComponent.onClick.AddListener(() => action.Invoke(tmpro));
            tmpro.alignment = TextAlignmentOptions.Center;
            tmpro.fontSizeMin = 0;
            tmpro.enableAutoSizing = true;
            return buttonComponent;
        }
        public void Dispose()
        {
            mouseFollower.gameObject.Destroy();
            containerButtons.gameObject.Destroy();
            iPad.Destroy();
            targetMissle.targetMissleMenu = null;
        }
    }
    public class JavelinMissleTypeChanger : MonoBehaviour
    {
        private void Update()
        {
            var javelinMissle = gameObject.GetComponent<JavelinMissileBehaviour>();
            FieldInfo suitField = javelinMissle.GetType().GetField("Stage", BindingFlags.NonPublic | BindingFlags.Instance);
            object spades = javelinMissle.GetType().GetNestedType("MissileStage", BindingFlags.NonPublic).GetField("TargetedStrike").GetValue(javelinMissle);
            Debug.Log(spades);
            suitField.SetValue(javelinMissle, spades);
        }
    }
    public class MouseFollower : MonoBehaviour, IPointerClickHandler
    {
        public Sprite[] sprites;
        public Image image;
        public RectTransform rectTransform;
        public float scale;
        public bool inEdit = true;
        public TargetMissleMenu targetMissleMenu;
        public CanvasGroup canvasGroup;
        private void Start()
        {
            canvasGroup = gameObject.GetComponent<CanvasGroup>();
            sprites = new Sprite[] { Utility.LoadSprite("Sprites/missleTarget.png"), Utility.LoadSprite("Sprites/missleTarget1.png") };
            image = gameObject.AddComponent<Image>();
            image.sprite = sprites[0];
            rectTransform = gameObject.GetComponent<RectTransform>();
        }
        private void Update()
        {
            if (inEdit)
            {
                rectTransform.position = Input.mousePosition;
            }
            else
            {
                rectTransform.position = Camera.main.WorldToScreenPoint(targetMissleMenu.targetMissle.targetMisslePosition);
            }
            canvasGroup.interactable = !inEdit;
            canvasGroup.blocksRaycasts = !inEdit;
            image.sprite = inEdit ? sprites[0] : sprites[1];
        }
        public void OnPointerClick(PointerEventData eventData)
        {
            Debug.Log("OnPointerClick");
            if (!inEdit)
            {
                inEdit = true;
            }
        }
    }
    public class Projectile : MonoBehaviour
    {
        public TargetMissle targetMissle;
        private Rigidbody2D rigidbody2D;
        public GameObject smoke;
        public float mass = 0.01f;

        private void Start()
        {
            rigidbody2D = gameObject.GetComponent<Rigidbody2D>();
            rigidbody2D.velocity = Vector2.zero;
            float angle = targetMissle.transform.eulerAngles.z;
            if (transform.root.localScale.x < 0)
            {
                angle = -angle;
            }
            var force = Utility.BallisticVel(targetMissle.targetMisslePosition, transform.position, angle);
            rigidbody2D.velocity = force + force * UnityEngine.Random.Range(-targetMissle.randomForce, targetMissle.randomForce);
            targetMissle.rigidbody2D.AddForce(-force * targetMissle.returnScale);
            rigidbody2D.mass = mass;
        }
        private void OnCollisionEnter2D(Collision2D collision)
        {
            gameObject.GetComponent<ExplosiveBehaviour>().ForceImmediateExplosion();
        }
        private void OnDestroy()
        {
            smoke.transform.SetParent(null);
            smoke.GetComponent<ParticleSystem>().Stop();
            smoke.AddComponent<DeleteAfterTime>().Life = 5f;
        }
    }
    public class FullscreenImage : MonoBehaviour
    {
        private Image image;
        void Start()
        {
            image = gameObject.AddComponent<Image>();
            image.sprite = Utility.LoadSprite("Sprites/ipad.png");

            SetFullscreen();
        }

        private void SetFullscreen()
        {
            RectTransform rectTransform = image.rectTransform;
            gameObject.transform.localScale = new Vector3(1, 1);
            rectTransform.anchorMin = Vector2.zero;
            rectTransform.anchorMax = Vector2.one;
            rectTransform.sizeDelta = Vector2.zero;
            rectTransform.anchoredPosition = Vector2.zero;
        }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using System.Reflection;
using System.Collections;
using System.Threading.Tasks;
using TMPro;
using UnityEngine.UI;
using System.Linq;
using System.Globalization;
using Utility01;
using Attachments01;

namespace ECollars
{
    public class Mod
    {
        public static void OnLoad()
        {
            Utility.ModMetaCache();
        }
        public static void Main()
        {
            ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
                NameOverride = "Explode Collar",
                DescriptionOverride = "",
                CategoryOverride = ModAPI.FindCategory("Machinery"),
                NameToOrderByOverride = "ECollars",
                ThumbnailOverride = ModAPI.LoadSprite("Thumbs/explode.png"),
                AfterSpawn = (Instance) =>
                {
                    Instance.SetSprite(Utility.LoadSprite("Sprites/red/Red2.png"), true, "Default", 1);
                    var glow = Utility.CreateChildObject("glow", Instance.transform);
                    Utility.SetPositionWithOffSet(glow.transform, Instance.transform);
                    glow.SetSprite(Utility.LoadSprite("Sprites/red/Red3.png"), false, "Foreground", 1);
                    var glowRenderer = glow.GetComponent<SpriteRenderer>();
                    glowRenderer.color = new Color(1, 0, 0, 0.02f);
                    glowRenderer.material = ModAPI.FindMaterial("VeryBright");
                    var explodeCollar = Instance.GetOrAddComponent<ExplodeCollar>();
                    explodeCollar.glowSpriteRenderer = glowRenderer;
                    explodeCollar.beep = ModAPI.LoadSound("Sounds/c4.mp3");
                }
            });
            ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
                NameOverride = "Electric Collar",
                DescriptionOverride = "",
                CategoryOverride = ModAPI.FindCategory("Machinery"),
                NameToOrderByOverride = "ECollars",
                ThumbnailOverride = ModAPI.LoadSprite("Thumbs/electric.png"),
                AfterSpawn = (Instance) =>
                {
                    Instance.SetSprite(Utility.LoadSprite("Sprites/Blue/Blue2.png"), true, "Default", 1);
                    var glow = Utility.CreateChildObject("glow", Instance.transform);
                    Utility.SetPositionWithOffSet(glow.transform, Instance.transform);
                    glow.SetSprite(Utility.LoadSprite("Sprites/Blue/Blue3.png"), false, "Foreground", 1);
                    var glowRenderer = glow.GetComponent<SpriteRenderer>();
                    glowRenderer.color = new Color(0, 0, 1, 0.02f);
                    glowRenderer.material = ModAPI.FindMaterial("VeryBright");
                    var electricCollar = Instance.GetOrAddComponent<ElectricCollar>();
                    electricCollar.glowSpriteRenderers[0] = glowRenderer;
                }
            });
            ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
                NameOverride = "Liquid Collar",
                DescriptionOverride = "",
                CategoryOverride = ModAPI.FindCategory("Machinery"),
                NameToOrderByOverride = "ECollars",
                ThumbnailOverride = ModAPI.LoadSprite("Thumbs/liquid.png"),
                AfterSpawn = (Instance) =>
                {
                    Instance.SetSprite(Utility.LoadSprite("Sprites/white/White2.png"), true, "Default", 1);
                    var glow = Utility.CreateChildObject("glow", Instance.transform);
                    Utility.SetPositionWithOffSet(glow.transform, Instance.transform);
                    glow.SetSprite(Utility.LoadSprite("Sprites/white/White3.png"), false, "Foreground", 1);
                    var glowRenderer = glow.GetComponent<SpriteRenderer>();
                    glowRenderer.color = new Color(1, 1, 1, 0.02f);
                    glowRenderer.material = ModAPI.FindMaterial("VeryBright");
                    var liquidCollar = Instance.GetOrAddComponent<LiquidCollar>();
                    liquidCollar.glowSpriteRenderers[0] = glowRenderer;
                    liquidCollar.audioClip = ModAPI.LoadSound("Sounds/syringe.mp3");
                }
            });
            Utility.InvokeAfterDelay(0, () =>
            {
                Action showDialog = () =>
                {
                    DialogBoxManager.Dialog(Utility.GetTranslatedString("We took the time to develop this mod for you.\nThe only thing we ask in return is that you watch the trailer\nwe prepared so that you can contribute to new updates of this mod", "Мы потратили время на разработку этого мода для вас.\nЕдинственное что мы просим от вас взамен это посмотреть трейлер который мы вам подготовили,\nтак вы сможете поспособствовать новым обновлениям этого мода"), new DialogButton[]
                    {
                    new DialogButton(Utility.GetTranslatedString("Watch", "Посмотреть"), true, () => Utility.OpenLink("https://youtu.be/0BYIubzYoRw")),
                    new DialogButton(Utility.GetTranslatedString("Close", "Закрыть"), true, () => {})
                    });
                };
                string[] collars = new string[] { "Liquid Collar", "Electric Collar", "Explode Collar" };
                foreach (var collar in collars)
                {
                    Utility.GetItemButtonBehaviour(ModAPI.FindSpawnable(collar)).gameObject.GetComponent<Button>().onClick.AddListener(() => Utility.DoOnce("openYTCol1", () =>
                    {
                        showDialog.Invoke();
                    }));
                }
            });
        }
    }
    public class ExplodeCollar : Attachments01.AttachmentAttribute
    {
        public SpriteRenderer glowSpriteRenderer;
        public Vector3 lastPositionDetonator = new Vector3(0, 0, 0);
        public Vector3 lastPositionCollar = new Vector3(0, 0, 0);
        public bool detonatorDestroyed = false;
        public bool newSpawned = true;
        public AudioClip beep;
        public AudioSource audioSource;
        [SkipSerialisation]
        public GameObject detonator;
        private void Awake()
        {
            base.attributeName = "Explode Collar";
            base.scale = new Vector2(1.1007f, 1.1389f);
            base.connectedAnchor = new Vector2(0.013f, -0.158f);
            base.offsetRotation = new Vector3(0, 0, 0);
            base.limbClassification = LimbClassification.Head;
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.spatialBlend = 1;
            audioSource.minDistance = 5f;
            audioSource.maxDistance = 50f;
            Global.main.AddAudioSource(audioSource);
        }
        public override void OnInitialized()
        {
            audioSource.clip = beep;
            if (!detonatorDestroyed)
            {
                detonator = ModAPI.CreatePhysicalObject("Detonator", Utility.LoadSprite("Sprites/red/Red1.png"));
                detonator.GetPhysicalBehaviour().HoldingPositions = new Vector3[] { new Vector3(0, 0, 0) };
                UndoControllerBehaviour.RegisterAction(new ObjectCreationAction(detonator, "Detonator"));
                detonator.AddComponent<UseEventTrigger>().Action = () => StartCoroutine(Explode());
                var eventDestroy = new UnityEvent();
                eventDestroy.AddListener(() => { detonatorDestroyed = true; });
                detonator.AddComponent<ActOnDestroy>().Event = eventDestroy;
                if (lastPositionDetonator != new Vector3(0, 0, 0))
                {
                    var offSet = lastPositionDetonator - lastPositionCollar;
                    detonator.transform.position = new Vector3(gameObject.transform.position.x + offSet.x, gameObject.transform.position.y + offSet.y);
                }
            }
            if (newSpawned)
            {
                newSpawned = false;
                detonator.transform.position = new Vector3(gameObject.transform.position.x + 2, gameObject.transform.position.y);
            }
        }
        private void Use()
        {
        }
        private IEnumerator Explode()
        {
            for (var i = 0; i < 5; i++)
            {
                yield return new WaitForSeconds(0.5f);
                glowSpriteRenderer.color = new Color(1, 0, 0, 0.00f);
                audioSource.Play();
                yield return new WaitForSeconds(0.5f);
                glowSpriteRenderer.color = new Color(1, 0, 0, 0.02f);
            }
            ExplosionCreator.Explode(new ExplosionCreator.ExplosionParameters()
            {
                Position = gameObject.transform.position,
                CreateParticlesAndSound = true,
                Range = 5
            });
            if (personBehaviour != null)
            {
                base.personBehaviour.Limbs[0].Crush();
            }
            gameObject.Destroy();
        }
        private void Update()
        {
            if (detonator)
            {
                lastPositionDetonator = detonator.transform.position;
                lastPositionCollar = gameObject.transform.position;
            }
        }
    }
    public class ElectricCollar : Attachments01.AttachmentAttribute
    {
        public SpriteRenderer[] glowSpriteRenderers = new SpriteRenderer[2];
        public Vector3 lastPositionDetonator = new Vector3(0, 0, 0);
        public Vector3 lastPositionCollar = new Vector3(0, 0, 0);
        public bool detonatorDestroyed = false;
        public bool newSpawned = true;
        public enum ElecticLevel
        {
            None,
            Normal,
            Middle,
            High
        }
        public ElecticLevel electicLevel = ElecticLevel.Normal;
        [SkipSerialisation]
        public bool active = false;
        [SkipSerialisation]
        public GameObject detonator;
        private PhysicalBehaviour detonatorPhys;
        private void Awake()
        {
            base.attributeName = "Electric Collar";
            base.scale = new Vector2(1.1007f, 1.1389f);
            base.connectedAnchor = new Vector2(0.013f, -0.158f);
            base.offsetRotation = new Vector3(0, 0, 0);
            base.limbClassification = LimbClassification.Head;
        }
        public override void OnInitialized()
        {
            if (!detonatorDestroyed)
            {
                detonator = ModAPI.CreatePhysicalObject("Detonator", Utility.LoadSprite("Sprites/Blue/Blue1.png"));
                detonator.GetPhysicalBehaviour().HoldingPositions = new Vector3[] { new Vector3(0, 0, 0) };
                UndoControllerBehaviour.RegisterAction(new ObjectCreationAction(detonator, "Detonator"));
                var detonatorGlow = Utility.CreateChildObject("glow", detonator.transform);
                detonatorGlow.SetSprite(Utility.LoadSprite("Sprites/Blue/Blue4.png"));
                Utility.SetPositionWithOffSet(detonatorGlow.transform, detonator.transform);
                glowSpriteRenderers[1] = detonatorGlow.GetComponent<SpriteRenderer>();
                glowSpriteRenderers[1].material = ModAPI.FindMaterial("VeryBright");
                detonatorPhys = detonator.GetPhysicalBehaviour();
                detonatorPhys.ContextMenuOptions.Buttons.AddRange(new ContextMenuButton[]
                {
                    new ContextMenuButton("setModeElC", "Set level electricity", "Set level electricity", () => ChangeMode()),
                });
                var eventDestroy = new UnityEvent();
                eventDestroy.AddListener(() => { detonatorDestroyed = true; });
                detonator.AddComponent<ActOnDestroy>().Event = eventDestroy;
                if (lastPositionDetonator != new Vector3(0, 0, 0))
                {
                    var offSet = lastPositionDetonator - lastPositionCollar;
                    detonator.transform.position = new Vector3(gameObject.transform.position.x + offSet.x, gameObject.transform.position.y + offSet.y);
                }
            }
            if (newSpawned)
            {
                newSpawned = false;
                detonator.transform.position = new Vector3(gameObject.transform.position.x + 2, gameObject.transform.position.y);
            }
        }
        private void ChangeMode()
        {
            DialogBox dialogBox = (DialogBox)null;
            dialogBox = DialogBoxManager.Dialog("Choose mode", new DialogButton[]
            {
                new DialogButton("Normal", true, () => electicLevel = ElecticLevel.Normal),
                new DialogButton("Middle", true, () => electicLevel = ElecticLevel.Middle),
                new DialogButton("High", true, () => electicLevel = ElecticLevel.High)
            });
        }
        private void Use()
        {
        }
        private void Update()
        {
            if (active)
            {
                foreach (var glowRenderer in glowSpriteRenderers)
                {
                    glowRenderer.color = new Color(0, 0, 1, 0.1f * ((int)electicLevel * 2));
                }
                if (personBehaviour != null)
                {
                    var headPhys = personBehaviour.Limbs[0].PhysicalBehaviour;
                    float levelCharge = 0;
                    switch (electicLevel)
                    {
                        case ElecticLevel.Normal:
                            {
                                levelCharge = 0.1f;
                                break;
                            }
                        case ElecticLevel.Middle:
                            {
                                levelCharge = 1f;
                                break;
                            }
                        case ElecticLevel.High:
                            {
                                levelCharge = 10f;
                                break;
                            }
                    }
                    if (levelCharge > headPhys.charge)
                    {
                        headPhys.charge = levelCharge;
                    }
                }
            }
            else
            {
                foreach (var glowRenderer in glowSpriteRenderers)
                {
                    glowRenderer.color = new Color(0, 0, 1, 0);
                }
            }
            if (detonatorPhys.StartedBeingUsedContinuously())
            {
                active = true;
            }
            if (detonatorPhys.StoppedBeingUsedContinuously())
            {
                active = false;
            }
            if (detonator)
            {
                lastPositionDetonator = detonator.transform.position;
                lastPositionCollar = gameObject.transform.position;
            }
        }
    }
    public class LiquidCollar : Attachments01.AttachmentAttribute
    {
        public SpriteRenderer[] glowSpriteRenderers = new SpriteRenderer[2];
        public Vector3 lastPositionDetonator = new Vector3(0, 0, 0);
        public Vector3 lastPositionCollar = new Vector3(0, 0, 0);
        public bool detonatorDestroyed = false;
        public bool newSpawned = true;
        public Liquid currentLiquid;
        [SkipSerialisation]
        public GameObject detonator;
        private PhysicalBehaviour detonatorPhys;
        private bool injecting = false;
        public AudioSource audioSource;
        public AudioClip audioClip;
        public enum Mode
        {
            Slow = 5,
            Middle = 3,
            Faster = 1
        }
        public Mode currentMode = Mode.Slow;
        private void Awake()
        {
            base.attributeName = "Liquid Collar";
            base.scale = new Vector2(1.1007f, 1.1389f);
            base.connectedAnchor = new Vector2(0.013f, -0.158f);
            base.offsetRotation = new Vector3(0, 0, 0);
            base.limbClassification = LimbClassification.Head;
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.spatialBlend = 1;
            audioSource.minDistance = 5f;
            audioSource.maxDistance = 50f;
            Global.main.AddAudioSource(audioSource);
        }
        public override void OnInitialized()
        {
            audioSource.clip = audioClip;
            if (!detonatorDestroyed)
            {
                detonator = ModAPI.CreatePhysicalObject("Detonator", Utility.LoadSprite("Sprites/white/White1.png"));
                detonator.GetPhysicalBehaviour().HoldingPositions = new Vector3[] { new Vector3(0, 0, 0) };
                var glow = Utility.CreateChildObject("glow", detonator.transform);
                glow.SetSprite(Utility.LoadSprite("Sprites/white/White4.png"));
                var glowRenderer = glow.GetComponent<SpriteRenderer>();
                glowRenderer.material = ModAPI.FindMaterial("VeryBright");
                glowRenderer.color = new Color(0, 0, 0, 0);
                glowSpriteRenderers[1] = glowRenderer;
                UndoControllerBehaviour.RegisterAction(new ObjectCreationAction(detonator, "Detonator"));
                var eventDestroy = new UnityEvent();
                eventDestroy.AddListener(() => { detonatorDestroyed = true; });
                detonator.AddComponent<ActOnDestroy>().Event = eventDestroy;
                detonatorPhys = detonator.GetPhysicalBehaviour();
                detonatorPhys.ContextMenuOptions.Buttons.AddRange(new ContextMenuButton[]
                {
                    new ContextMenuButton("changeLiquidECol", "Change Liquid", "Change Liquid", () => ChangeLiquid()),
                    new ContextMenuButton("changeModeECol", "Change Mode", "Change Mode", () => ChangeMode())
                });
                if (lastPositionDetonator != new Vector3(0, 0, 0))
                {
                    var offSet = lastPositionDetonator - lastPositionCollar;
                    detonator.transform.position = new Vector3(gameObject.transform.position.x + offSet.x, gameObject.transform.position.y + offSet.y);
                }
            }
            if (newSpawned)
            {
                newSpawned = false;
                detonator.transform.position = new Vector3(gameObject.transform.position.x + 2, gameObject.transform.position.y);
            }
        }
        private void Use()
        {
        }
        private void ChangeMode()
        {
            DialogBox dialogBox = (DialogBox)null;
            dialogBox = DialogBoxManager.Dialog("Choose mode", new DialogButton[]
            {
                new DialogButton("Slow", true, () => currentMode = Mode.Slow),
                new DialogButton("Middle", true, () => currentMode = Mode.Middle),
                new DialogButton("Faster", true, () => currentMode = Mode.Faster)
            });
        }
        private void ChangeLiquid()
        {
            DialogBox dialogBox = (DialogBox)null;
            dialogBox = DialogBoxManager.TextEntry("Enter liquid name", "Liquid Name", new DialogButton[]
            {
                new DialogButton("Apply", true, () => SetLiquid(dialogBox.EnteredText)),
                new DialogButton("Close", true, () => {})
            });
        }
        private void SetLiquid(string displayName)
        {
            currentLiquid = Liquid.GetLiquid("BLOOD").GetAll().Where(liquid => liquid.GetDisplayName().ToLower() == displayName.ToLower()).First();
            if (currentLiquid != null)
            {
                ModAPI.Notify("Liquid is selected: " + currentLiquid.GetDisplayName());
            }
            else
            {
                Utility.ErrorNotify("Liquid not found");
            }
        }
        private void Update()
        {
            if (detonator)
            {
                lastPositionDetonator = detonator.transform.position;
                lastPositionCollar = gameObject.transform.position;
            }
            if (detonatorPhys != null & detonatorPhys.StartedBeingUsedContinuously())
            {
                StartCoroutine(Inject());
            }
        }
        private IEnumerator Inject()
        {
            if (personBehaviour != null && currentLiquid != null && !injecting)
            {
                audioSource.Play();
                foreach (var glowRenderer in glowSpriteRenderers)
                {
                    glowRenderer.color = new Color(currentLiquid.Color.r, currentLiquid.Color.g, currentLiquid.Color.b, 0.2f);
                }
                yield return new WaitForSeconds((int)currentMode);
                personBehaviour.Limbs[0].CirculationBehaviour.AddLiquid(currentLiquid, 0.1f);
                injecting = false;
                glowSpriteRenderers[1].color = new Color(currentLiquid.Color.r, currentLiquid.Color.g, currentLiquid.Color.b, 0f);
                glowSpriteRenderers[0].color = new Color(1, 1, 1, 0.02f);
            }
            else
            {
                Utility.ErrorNotify("Something went wrong :(");
            }
        }
    }
}

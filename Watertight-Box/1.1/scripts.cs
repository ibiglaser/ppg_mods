using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using System.Reflection;
using System.Collections;
using System.Threading.Tasks;
using Utility01;
using System.Linq;

namespace Watertight
{
    public class Mod
    {
        public static void OnLoad()
        {
            Utility.ModMetaCache();
        }
        public static void ShowAd()
        {
            Utility.DoOnce("watertightMod", () =>
            {
                DialogBoxManager.Dialog(Utility.GetTranslatedString("We took the time to develop this mod for you.\nThe only thing we ask in return is that you watch the trailer we prepared.", "Мы потратили время на разработку этого мода для вас.\nЕдинственное что мы просим от вас взамен это посмотреть трейлер который мы вам подготовили."), new DialogButton[]
                {
                    new DialogButton(Utility.GetTranslatedString("Watch", "Посмотреть"), true, () => Utility.OpenLink("https://www.youtube.com/watch?v=lDd4lZAHNdc&list=PLuuCEOD0AqN6mD0ypBf-KRd0p5eHHL3kF&index=1")),
                    new DialogButton(Utility.GetTranslatedString("Close", "Закрыть"), true, () => {})
                });
            });
        }
        public static void Main()
        {
            ModAPI.FindSpawnable("Human").Prefab.GetComponent<PersonBehaviour>().BleedingParticlePrefab.transform.Find("water puff").gameObject.GetOrAddComponent<WatertightBleeding>();
            ModAPI.FindPhysicalProperties("Gorse").ShotImpact.transform.Find("water puff").gameObject.GetOrAddComponent<WatertightBleeding>();
            ModAPI.FindPhysicalProperties("Human").ShotImpact.transform.Find("water puff").gameObject.GetOrAddComponent<WatertightBleeding>();
            ModAPI.FindSpawnable("Gorse").Prefab.GetComponent<PersonBehaviour>().BleedingParticlePrefab.transform.Find("water puff").gameObject.GetOrAddComponent<WatertightBleeding>();
            ModAPI.Register(new Modification
            {
                OriginalItem = ModAPI.FindSpawnable("Metal Cube"),
                NameOverride = "Standart Watertight Box",
                NameToOrderByOverride = "Wtrbox",
                DescriptionOverride = "Keeps out water",
                CategoryOverride = ModAPI.FindCategory("Misc."),
                ThumbnailOverride = ModAPI.LoadSprite("tbox.png"),
                AfterSpawn = (gameObject) =>
                {
                    ShowAd();
                    gameObject.SetSprite(Utility.LoadSprite("Rod1.png"), false);
                    foreach (var collider in gameObject.GetComponents<Collider2D>())
                    {
                        collider.Destroy();
                    }
                    var polygonCollider = gameObject.AddComponent<PolygonCollider2D>();
                    polygonCollider.pathCount = 2;
                    polygonCollider.SetPath(0, new Vector2[]
                    {
                       new Vector2(-0.4142857f, 0.4142857f),
                       new Vector2(-0.4142857f, -0.4142857f),
                       new Vector2(0.4142857f, -0.4142857f),
                       new Vector2(0.4142857f, 0.4142857f)
                    });
                    polygonCollider.SetPath(1, new Vector2[]
                    {
                       new Vector2(-0.328572f, 0.3285741f),
                       new Vector2(0.3285691f, 0.3285715f),
                       new Vector2(0.3285848f, -0.3286831f),
                       new Vector2(-0.3285543f, -0.3285777f)
                    });
                    var watertight = gameObject.GetOrAddComponent<Watertight>();
                    watertight.insideCollider = watertight.gameObject.AddComponent<BoxCollider2D>();
                    watertight.insideCollider.isTrigger = true;
                    watertight.maskScale = new Vector3(1.25f, 1.25f, 1);
                    watertight.SpriteForMask = Utility.LoadSprite("Rod1Mask.png");
                }
            });
            ModAPI.Register(new Modification
            {
                OriginalItem = ModAPI.FindSpawnable("Metal Cube"),
                NameOverride = "Long Watertight Box",
                NameToOrderByOverride = "Wtrbox",
                DescriptionOverride = "Keeps out water",
                CategoryOverride = ModAPI.FindCategory("Misc."),
                ThumbnailOverride = ModAPI.LoadSprite("tbox2.png"),
                AfterSpawn = (gameObject) =>
                {
                    ShowAd();
                    gameObject.SetSprite(Utility.LoadSprite("Rod2.png"), false);
                    foreach (var collider in gameObject.GetComponents<Collider2D>())
                    {
                        collider.Destroy();
                    }
                    var polygonCollider = gameObject.AddComponent<PolygonCollider2D>();
                    polygonCollider.pathCount = 2;
                    polygonCollider.SetPath(0, new Vector2[]
                    {
                       new Vector2(-0.8285714f, 0.4142857f),
                       new Vector2(-0.8285714f, -0.4142857f),
                       new Vector2(0.8285714f, -0.4142857f),
                       new Vector2(0.8285714f, 0.4142857f)
                    });
                    polygonCollider.SetPath(1, new Vector2[]
                    {
                        new Vector2(-0.7428591f, 0.3285832f),
                        new Vector2(0.7428706f, 0.3286046f),
                        new Vector2(0.7428467f, -0.3285629f),
                        new Vector2(-0.7403977f, -0.3280477f)
                    });
                    var watertight = gameObject.GetOrAddComponent<Watertight>();
                    watertight.insideCollider = watertight.gameObject.AddComponent<BoxCollider2D>();
                    watertight.SpriteForMask = Utility.LoadSprite("Rod2Mask.png");
                    watertight.insideCollider.isTrigger = true;
                    watertight.maskScale = new Vector3(1.1f, 1.3f, 0);
                }
            });
        }
    }

    public class WatertightBleeding : MonoBehaviour
    {
        private void Update()
        {
            if (Watertight.InWatertightZone(gameObject.transform.position))
            {
                gameObject.SetActive(false);
            }
        }
    }
    public class WatertightWaterChecker : MonoBehaviour
    {
        public Watertight watertight;
        private int[] allowedLayers = new int[] { 9, 13 };
        public void OnTriggerEnter2D(Collider2D collider)
        {
            Debug.Log("enter: " + collider.name);
            if (collider.gameObject.TryGetComponent(out WaterBehaviour waterBehaviour))
            {
                watertight.lastWater = waterBehaviour;
                waterBehaviour.gameObject.GetSpriteRenderer().maskInteraction = SpriteMaskInteraction.VisibleOutsideMask;
            }
            Debug.Log(collider.gameObject.layer);
            if (collider.gameObject != watertight.gameObject && allowedLayers.Contains(collider.gameObject.layer) && !watertight.insideBox.Contains(collider.gameObject) && !collider.gameObject.GetComponent<Watertight>() && !collider.gameObject.GetComponent<WatertightWaterChecker>())
            {
                watertight.insideBox.Add(collider.gameObject);
            }
        }
        public void OnTriggerExit2D(Collider2D collider)
        {
            Debug.Log("exit: " + collider.name);
            if (collider.gameObject == watertight.lastWater.gameObject)
            {
                if (!collider.InCollider().Contains(watertight.gameObject.GetComponent<Collider2D>()))
                {
                    watertight.lastWater = null;
                }
            }
            if (watertight.insideBox.Contains(collider.gameObject))
            {
                watertight.insideBox.Remove(collider.gameObject);
            }
        }
    }
    public class Watertight : MonoBehaviour
    {
        public static List<Watertight> watertights = new List<Watertight>();
        [SkipSerialisation]
        public BoxCollider2D insideCollider;
        [SkipSerialisation]
        public WaterBehaviour lastWater;
        private PhysicalBehaviour physicalBehaviour;
        public bool spriteVisible = true;
        public bool showCollider = false;
        private SpriteRenderer spriteRenderer;
        public Sprite SpriteForMask;
        private GameObject maskHolder;
        public PointDebuggerCollider pointDebugger;
        public Vector3 maskScale;
        public bool undraggable = false;
        private Undraggable undraggableComponent;
        private bool InWater
        {
            get
            {
                return physicalBehaviour.IsUnderWater;
            }
        }
        [SkipSerialisation]
        public List<GameObject> insideBox = new List<GameObject>();
        [SkipSerialisation]
        public List<GameObject> ignoringObjects = new List<GameObject>();
        private void Start()
        {
            watertights.Add(this);
            physicalBehaviour = gameObject.GetPhysicalBehaviour();
            spriteRenderer = gameObject.GetSpriteRenderer();
            physicalBehaviour.ContextMenuOptions.Buttons.Add(new ContextMenuButton("swSpr", () => spriteVisible ? "Off sprite" : "On sprite", "Switch sprite", () =>
            {
                spriteVisible = !spriteVisible;
            }));
            physicalBehaviour.ContextMenuOptions.Buttons.Add(new ContextMenuButton("swCol", () => showCollider ? "Off hitbox" : "On hitbox", "Switch hitbox", () =>
            {
                showCollider = !showCollider;
            }));
            physicalBehaviour.ContextMenuOptions.Buttons.Add(new ContextMenuButton("swUndr", () => undraggable ? "Off undraggable" : "On undraggable", "Switch undraggable", () =>
            {
                undraggable = !undraggable;
            }));

            maskHolder = Utility.CreateChildObject("maskHolder", gameObject.transform);
            var spriteMask = maskHolder.AddComponent<SpriteMask>();
            spriteMask.sprite = SpriteForMask;
            spriteMask.backSortingOrder = 4;
            spriteMask.frontSortingOrder = 7;
            spriteMask.backSortingLayerID = 1377110059;
            spriteMask.frontSortingLayerID = -2037148013;
            spriteMask.isCustomRangeActive = true;
            maskHolder.transform.localScale = maskScale;
            Utility.InvokeAfterDelay(0.1f, () => spriteMask.backSortingOrder = 7);
            Utility.SetPositionWithOffSet(maskHolder.transform, gameObject.transform);
            var someColliderHandler = Utility.CreateChildObject("sdahdsahdas", gameObject.transform);
            someColliderHandler.SetLayer(11);
            var someBoxCollider = someColliderHandler.AddComponent<BoxCollider2D>();
            someBoxCollider.isTrigger = true;
            someBoxCollider.size = insideCollider.size;
            someColliderHandler.AddComponent<Optout>();
            someColliderHandler.AddComponent<WatertightWaterChecker>().watertight = this;
            Utility.SetPositionWithOffSet(someColliderHandler.transform, gameObject.transform);
            someColliderHandler.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
            pointDebugger = Utility.DrawCollider(someBoxCollider);
        }
        private void Update()
        {

            if (InWater && lastWater != null)
            {
                var currentWater = lastWater;
                foreach (var obj in insideBox)
                {
                    if (!currentWater.Ignore.ToListFix().Contains(obj) && obj != gameObject)
                    {
                        ignoringObjects.Add(obj);
                        currentWater.IgnoreObject(obj);
                    }
                }
                foreach (var ignoringObject in currentWater.Ignore.ToListFix().Where(ignoreObj => ignoringObjects.Contains(ignoreObj) && !insideBox.Contains(ignoreObj)))
                {
                    currentWater.StopIgnoringObject(ignoringObject);
                }
            }
            else if (lastWater != null)
            {
                foreach (var obj in insideBox)
                {
                    lastWater.StopIgnoringObject(obj);
                }
            }

            spriteRenderer.enabled = spriteVisible;
            pointDebugger.enabled = showCollider;
            if (undraggable && !undraggableComponent)
            {
                undraggableComponent = gameObject.GetOrAddComponent<Undraggable>();
            }
            else if (!undraggable && undraggableComponent)
            {
                undraggableComponent.Destroy();
            }
        }
        public static bool InWatertightZone(Vector3 position)
        {
            foreach (var watertight in watertights)
            {
                if (watertight != null)
                {
                    if (watertight.insideCollider.bounds.Contains(position))
                    {
                        return true;
                    }
                }
                else
                {
                    watertights.Remove(watertight);
                }
            }
            return false;
        }
        private void OnDestroy()
        {
            foreach (var obj in insideBox)
            {
                lastWater.StopIgnoringObject(obj);
            }
            watertights.Remove(this);
        }
    }
}

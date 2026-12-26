using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;
using TMPro;
using System.Reflection;
using System.Globalization;
using System.IO;
using UnityEngine.UI;
using System.Collections;

namespace Utility01
{
    public static class Utility
    {
        public static string modPath;
        public static string cultureInfo = CultureInfo.CurrentCulture.Name.ToLower();
        public static Vector3 GetModuleVector(this Vector3 vector)
        {
            return new Vector3(Math.Abs(vector.x), Math.Abs(vector.y), Math.Abs(vector.z));
        }
        public static void SetPositionWithOffSet(Transform child, Transform parent, float offSetX = 0, float offSetY = 0)
        {
            child.position = parent.position;
            child.localPosition = new Vector3(offSetX, offSetY);
            child.localRotation = Quaternion.identity;
        }
        internal static void AdvancedSpriteChange(this GameObject Instance, Sprite Sprite, bool Refresh = false, bool Fixcoll = true)
        {
            SpriteRenderer spriterender = Instance.GetComponent<SpriteRenderer>();
            spriterender.sprite = Sprite;
            if (Instance.transform.parent && Instance.transform.parent.TryGetComponent(out SpriteRenderer Pspriterender))
            {
                spriterender.sortingLayerName = Pspriterender.sortingLayerName;
                spriterender.sortingOrder = Pspriterender.sortingOrder + 1;
            }
            if (Refresh) Instance.GetComponent<PhysicalBehaviour>().RefreshOutline();
            if (Fixcoll) Instance.FixColliders();
        }
        public static Vector3 BallisticVel(Vector3 target, Vector3 source, float angle)
        {
            var dir = target - source;
            var h = dir.y;
            dir.y = 0;
            var dist = dir.magnitude;
            var a = angle * Mathf.Deg2Rad;
            dir.y = dist * Mathf.Tan(a);
            dist += h / Mathf.Tan(a);
            var vel = Mathf.Sqrt(dist * Physics.gravity.magnitude / Mathf.Sin(2 * a));
            var res = vel * dir.normalized;
            if (float.IsNaN(res.x)) res = new Vector3();
            return res;
        }
        public static Vector3 BallisticVel(Vector3 target, Vector3 source, float angle, float gravityScale)
        {
            var dir = target - source;
            var h = dir.y;
            dir.y = 0;
            var dist = dir.magnitude;
            var a = angle * Mathf.Deg2Rad;
            dir.y = dist * Mathf.Tan(a);
            dist += h / Mathf.Tan(a);
            var vel = Mathf.Sqrt(dist * (Physics.gravity.magnitude * gravityScale) / Mathf.Sin(2 * a));
            var res = vel * dir.normalized;
            if (float.IsNaN(res.x)) res = new Vector3();
            return res;
        }
        public static Vector2 Limit(this Vector2 vector2, Vector2 maxVector)
        {
            Vector2 correctedVector = new Vector2(vector2.x > maxVector.x ? maxVector.x : vector2.x, vector2.y > maxVector.y ? maxVector.y : vector2.y);
            return correctedVector;
        }
        public static Vector2 Limit(this Vector2 vector2, Vector2 minVector, Vector2 maxVector)
        {
            Vector2 correctedVector = new Vector2(vector2.x > maxVector.x ? maxVector.x : vector2.x, vector2.y > maxVector.y ? maxVector.y : vector2.y);
            correctedVector = new Vector2(correctedVector.x < minVector.x ? minVector.x : correctedVector.x, correctedVector.y < minVector.y ? minVector.y : correctedVector.y);
            return correctedVector;
        }
        public static Color GetColor(this GameObject obj)
        {
            SpriteRenderer spriteRenderer = obj.GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                Sprite sprite = spriteRenderer.sprite;
                if (sprite != null)
                {
                    int x = (int)sprite.rect.width / 2;
                    int y = (int)sprite.rect.height / 2;
                    return GetPixelColor(sprite, x, y);
                }
            }
            return Color.white;
        }
        public static Color GetPixelColor(Sprite sprite, int x, int y)
        {
            Texture2D texture = sprite.texture;
            if (texture == null)
            {
                return Color.white;
            }

            RenderTexture rt = RenderTexture.GetTemporary(texture.width, texture.height, 0, RenderTextureFormat.Default, RenderTextureReadWrite.Linear);
            Graphics.Blit(texture, rt);
            RenderTexture previous = RenderTexture.active;
            RenderTexture.active = rt;
            texture = new Texture2D(texture.width, texture.height);
            texture.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
            texture.Apply();
            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(rt);

            int pixelX = Mathf.FloorToInt(sprite.rect.x) + x;
            int pixelY = Mathf.FloorToInt(sprite.rect.y) + y;
            if (pixelX >= 0 && pixelX < texture.width && pixelY >= 0 && pixelY < texture.height)
            {
                return texture.GetPixel(pixelX, pixelY);
            }

            return Color.white;
        }
        public static void DoOnce(string nameOperation, Action action)
        {
            if(PlayerPrefs.GetInt(nameOperation, 0) == 0)
            {
                PlayerPrefs.SetInt(nameOperation, 1);
                action.Invoke();
            }
        }
        public static void CreateNewMix(string a, string b, string result, float speed = 0.01f)
        {
            List<LiquidMixInstructions> mixInstructions = LiquidMixingController.MixInstructions;
            LiquidMixInstructions liquidMixInstructions = new LiquidMixInstructions(Liquid.GetLiquid(a), Liquid.GetLiquid(b), Liquid.GetLiquid(result), 0.01f);
            liquidMixInstructions.ContainerFilter = ((BloodContainer c) => !(c is CirculationBehaviour));
            mixInstructions.Add(liquidMixInstructions);
        }
        public static void CreateNewMix(string a, string b, string c, string result, float speed = 0.01f)
        {
            List<LiquidMixInstructions> mixInstructions = LiquidMixingController.MixInstructions;
            LiquidMixInstructions liquidMixInstructions = new LiquidMixInstructions(Liquid.GetLiquid(a), Liquid.GetLiquid(b), Liquid.GetLiquid(c), Liquid.GetLiquid(result), 0.01f);
            liquidMixInstructions.ContainerFilter = ((BloodContainer d) => !(d is CirculationBehaviour));
            mixInstructions.Add(liquidMixInstructions);
        }
        public static void RegisterCategory(string name, string description, Sprite icon)
        {
            CatalogBehaviour manager = UnityEngine.Object.FindObjectOfType<CatalogBehaviour>();
            if (manager.Catalog.Categories.FirstOrDefault((Category c) => c.name == name) == null)
            {
                Category category = ScriptableObject.CreateInstance<Category>();
                category.name = name;
                category.Description = description;
                category.Icon = icon;
                Category[] NewCategories = new Category[manager.Catalog.Categories.Length + 1];
                Category[] categories = manager.Catalog.Categories;
                for (int i = 0; i < categories.Length; i++)
                {
                    NewCategories[i] = categories[i];
                }
                NewCategories[NewCategories.Length - 1] = category;
                manager.Catalog.Categories = NewCategories;
            }
        }
        public static ItemButtonBehaviour GetItemButtonBehaviour(SpawnableAsset spawnableAsset)
        {
            List<ItemButtonBehaviour> itemButtonBehaviours = (List<ItemButtonBehaviour>)typeof(CatalogBehaviour).GetField("items", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(GameObject.FindObjectOfType<CatalogBehaviour>());
            return itemButtonBehaviours.Where(itemButton => itemButton.Item == spawnableAsset).FirstOrDefault();
        }
        public static void AddButtonInCatalog(string name, string desc, string categoryName, Sprite sprite, int targetSibilingIndex, UnityAction action)
        {
            if (GameObject.Find("CustomButtons") == null)
            {
                new GameObject("CustomButtons");
            }
            var newButton = GameObject.Instantiate(CatalogBehaviour.Main.ItemButtonPrefab, CatalogBehaviour.Main.ItemContainer);
            newButton.GetComponent<ItemButtonBehaviour>().Destroy();
            var toolTip = newButton.GetComponent<HasTooltipBehaviour>();
            newButton.transform.Find("Outdated").gameObject.Destroy();
            newButton.transform.Find("Remove").gameObject.Destroy();
            newButton.transform.Find("button row").gameObject.SetActive(false);
            toolTip.TooltipText = CatalogBehaviour.Main.TooltipText;
            toolTip.Text = $"<b>{name}</b>\n{desc}";
            newButton.GetComponent<Image>().sprite = sprite;
            var button = newButton.GetComponent<Button>();
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(action);
            var customButton = GameObject.Find("CustomButtons").AddComponent<CustomButtonBehaviour>();
            customButton.targetCategory = categoryName;
            customButton.targetButton = newButton;
            newButton.transform.SetSiblingIndex(targetSibilingIndex);
        }
        public static bool IsVisible(this GameObject gameObject)
        {
            if(gameObject.TryGetComponent<SpriteRenderer>(out SpriteRenderer spriteRenderer))
            {
                if (spriteRenderer.isVisible)
                {
                    return true;
                }
            }
            else
            {
                foreach(var spriteRendererChild in gameObject.transform.GetComponentsInChildren<SpriteRenderer>())
                {
                    if (spriteRendererChild.isVisible)
                    {
                        return true;
                    }
                }
            }
            return false;
        }
        public static string GetTranslatedString(string en, string ru)
        {
            return cultureInfo.Contains("ru") ? ru : en;
        }
        public static JointMotor2D SetMotorForce(JointMotor2D jointMotor2D, float force, float torque = 10000f)
        {
            jointMotor2D.motorSpeed = force;
            jointMotor2D.maxMotorTorque = torque;
            return jointMotor2D;
        }
        public static void SetField<T>(this T obj, string nameField, object value)
        {
            typeof(T).GetFields(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic).Where(field => field.Name == nameField).FirstOrDefault().SetValue(obj, value);
        }
        public static object GetField<T>(this T obj, string nameField)
        {
            return typeof(T).GetFields(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic).Where(field => field.Name == nameField).FirstOrDefault().GetValue(obj);
        }
        public static FieldInfo GetFieldInfo<T>(this T obj, string nameField)
        {
            return typeof(T).GetFields(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic).Where(field => field.Name == nameField).FirstOrDefault();
        }
        public static A GetField<T, A>(this T obj, string nameField)
        {
            return (A)typeof(T).GetFields(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic).Where(field => field.Name == nameField).FirstOrDefault().GetValue(obj);
        }
        public static List<T> ToListFix<T>(this HashSet<T> hashset)
        {
            var list = new List<T>();
            foreach(var obj in hashset)
            {
                list.Add(obj);
            }
            return list;

        }
        public static PointDebuggerCircle DrawCircle(this GameObject gameObject, float radius = 0.3f)
        {
            var pointDebugger = gameObject.AddComponent<PointDebuggerCircle>();
            pointDebugger.radius = radius;
            return pointDebugger;
        }
        public static PointDebuggerVector DrawVector(this Vector2 vector, float radius = 0.3f)
        {
            var circleHandler = new GameObject("colliderHandler");
            var pointBehaviour = circleHandler.AddComponent<PointDebuggerVector>();
            pointBehaviour.radius = radius;
            pointBehaviour.vector = vector;
            return pointBehaviour;
        }
        public static HingeJointDebugger DrawJoint(this HingeJoint2D hingeJoint2D, float radius = 0.01f)
        {
            var jointHandler = new GameObject("jointHandler");
            var jointDebugger = jointHandler.AddComponent<HingeJointDebugger>();
            jointDebugger.joint = hingeJoint2D;
            jointDebugger.radius = radius;
            return jointDebugger;
        }
        public static bool IsColissionDisabled(this GameObject gameObject)
        {
            return gameObject.layer == 10 ? true : false;
        }
        public static PointDebuggerCollider DrawCollider(this GameObject gameObject)
        {
            var a = gameObject.AddComponent<PointDebuggerCollider>();
            a.collider = gameObject.GetComponent<Collider2D>();
            return a;
        }
        public static PointDebuggerCollider DrawCollider(this Collider2D collider)
        {
            var colliderHandler = new GameObject("colliderHandler");
            var a = colliderHandler.AddComponent<PointDebuggerCollider>();
            a.collider = collider;
            return a;
        }
        public static void Destroy(this UnityEngine.Object @object)
        {
            try
            {
                UnityEngine.Object.Destroy(@object);
            }
            catch { }
        }
        public static Vector2 GetDirection(this Vector2 v, Vector2 other)
        {
            Vector2 direction = other - v;

            float x = direction.x == 0 ? 0 : direction.x / (Mathf.Abs(direction.x));
            float y = direction.y == 0 ? 0 : direction.y / (Mathf.Abs(direction.y));

            return new Vector2(x, y);
        }
        public static void IgnoreCollision(this GameObject[] gameObjects, bool ignore = true)
        {
            foreach(var gameObject in gameObjects)
            {
                foreach(var gameObjectToCollision in gameObjects.Where(gameObjectFilter => gameObjectFilter != gameObject))
                {
                    Physics2D.IgnoreCollision(gameObject.GetComponent<Collider2D>(), gameObjectToCollision.GetComponent<Collider2D>(), ignore);
                }
            }
        }
        public static void SetSprite(this GameObject gameObject, Sprite sprite, bool fixColliders = true, string sortingLayerName = "Default", int sortingOrder = 4)
        {
            if (!gameObject.TryGetComponent<SpriteRenderer>(out SpriteRenderer spriteRenderer))
            {
                gameObject.AddComponent<SpriteRenderer>();
            }
            var renderer = gameObject.GetComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingLayerName = sortingLayerName;
            renderer.sortingOrder = sortingOrder;
            if (fixColliders)
            {
                gameObject.FixColliders();
            }
            if(gameObject.TryGetComponent<PhysicalBehaviour>(out PhysicalBehaviour physicalBehaviour))
            {
                physicalBehaviour.RefreshOutline();
            }
        }
        public static void ShowDialog(DialogBox dialogBox)
        {
            dialogBox.gameObject.SetActive(true);
        }
        public static void HideDialog(DialogBox dialogBox)
        {
            dialogBox.gameObject.SetActive(false);
        }
        public static Collider2D[] InCollider(this Collider2D collider)
        {
            List<Collider2D> colliders = new List<Collider2D>();
            collider.OverlapCollider(new ContactFilter2D(), colliders);
            return colliders.ToArray();
        }
        public static TMP_FontAsset GetTMP_FontAsset(string nameFont)
        {
            switch (nameFont)
            {
                case "Pixel": return ModAPI.FindSpawnable("Thermometer").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
                case "Clock": return ModAPI.FindSpawnable("Infrared Thermometer").Prefab.transform.Find("value").GetComponent<TextMeshPro>().font;
                default: return GameObject.Find("Canvas").transform.Find("Pre-release build text").GetComponent<TextMeshProUGUI>().font;
            }
        }
        public static GameObject CreateChildObject(string name, Transform parent)
        {
            var gameObject = new GameObject(name);
            gameObject.transform.SetParent(parent);
            gameObject.transform.localScale = new Vector3(1, 1, 1);
            return gameObject;
        }
        public static GameObject CreateChildObject(GameObject prefab, Transform parent)
        {
            var gameObject = GameObject.Instantiate(prefab);
            gameObject.transform.SetParent(parent);
            gameObject.transform.localScale = new Vector3(1, 1, 1);
            return gameObject;
        }
        public static void InitializePhysicalComponent(this GameObject gameObject)
        {
            gameObject.layer = LayerMask.NameToLayer("Objects");
            gameObject.AddComponent<Rigidbody2D>();
            gameObject.AddComponent<SpriteRenderer>();
            gameObject.AddComponent<BoxCollider2D>();
            PhysicalBehaviour physicalBehaviour = gameObject.AddComponent<PhysicalBehaviour>();
            physicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Metal");
            physicalBehaviour.SpawnSpawnParticles = false;
            gameObject.AddComponent<AudioSourceTimeScaleBehaviour>();
            physicalBehaviour.OverrideShotSounds = Array.Empty<AudioClip>();
            physicalBehaviour.OverrideImpactSounds = Array.Empty<AudioClip>();
        }
        public static void OpenLink(string url)
        {
            Type type = Type.GetType("UnityEngine.Application, UnityEngine.CoreModule");
            type.GetMethod("OpenURL", BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static).Invoke(null, new object[] { url });
        }
        public static string GetHierarchyPath(Transform startTransform, Transform endTransform)
        {
            try
            {
                string hierarchyPath = endTransform.name;
                if (endTransform.root == startTransform.root)
                {
                    Transform lastTransform = endTransform;
                    while (true)
                    {
                        if (lastTransform.parent == endTransform.root)
                        {
                            break;
                        }
                        hierarchyPath = lastTransform.parent.name + "/" + hierarchyPath;
                        lastTransform = lastTransform.parent;
                        if (lastTransform == startTransform)
                        {
                            break;
                        }
                    }
                    return hierarchyPath;
                }
                return hierarchyPath;
            }
            catch
            {
                return "";
            }
        }
        public static void ModMetaCache()
        {
            Utility.modPath = ModAPI.Metadata.MetaLocation;
        }
        public static Sprite LoadSprite(string path, bool withoutIncludeModPath = false, FilterMode filterMode = FilterMode.Point, float pixels = 35)
        {
            return Utils.LoadSprite((withoutIncludeModPath == true ? path : modPath + "\\" + path), filterMode, pixels, false);
        }
        public static SpriteRenderer GetSpriteRenderer(this GameObject gameObject)
        {
            return gameObject.GetComponent<SpriteRenderer>();
        }
        public static Texture2D LoadTexture(string path)
        {
            return Utils.LoadTexture(modPath + "\\" + path);
        }
        public static AudioClip LoadSound(string path)
        {
            return Utils.FileToAudioClip(modPath + "\\" + path);
        }
        public static void ChangeSpecificLimbSprite(this LimbBehaviour limbBehaviour, Sprite skin, Sprite flash, Sprite bone, Sprite damage)
        {
            var limbSpriteRenderer = limbBehaviour.GetComponent<SpriteRenderer>();
            limbSpriteRenderer.sprite = skin;
            limbSpriteRenderer.material.SetTexture(ShaderProperties.Get("_FleshTex"), flash.texture);
            limbSpriteRenderer.material.SetTexture(ShaderProperties.Get("_BoneTex"), bone.texture);
            limbSpriteRenderer.material.SetTexture(ShaderProperties.Get("_DamageTex"), damage.texture);
        }
        public static void ChangeSpecificLimbSprite(this SpriteRenderer spriteRenderer, Sprite skin, Sprite flash, Sprite bone, Sprite damage)
        {
            spriteRenderer.sprite = skin;
            spriteRenderer.material.SetTexture(ShaderProperties.Get("_FleshTex"), flash.texture);
            spriteRenderer.material.SetTexture(ShaderProperties.Get("_BoneTex"), bone.texture);
            spriteRenderer.material.SetTexture(ShaderProperties.Get("_DamageTex"), damage.texture);
        }
        public static GameObject FindPrefab(string name)
        {
            return Resources.Load<GameObject>(name);
        }
        public static void UpdateOutline(this GameObject gameObject)
        {
            if (gameObject.TryGetComponent<PhysicalBehaviour>(out PhysicalBehaviour physicalBehaviour))
            {
                physicalBehaviour.RefreshOutline();
            }
        }
        public static void ErrorNotify(string message)
        {
            ModAPI.Notify($"<color=\"red\">{message}");
        }
        public static void SuccessfulNotify(string message)
        {
            ModAPI.Notify($"<color=\"green\">{message}");
        }
        public static PhysicalProperties GetPhysicalProperties(this GameObject gameObject)
        {
            if (gameObject.TryGetComponent<PhysicalBehaviour>(out PhysicalBehaviour physicalBehaviour))
            {
                return physicalBehaviour.Properties;
            }
            else
            {
                return null;
            }
        }
        public static bool IsInsideCollider2D(Collider2D collider2D, GameObject gameObject)
        {
            SpriteRenderer spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                Bounds rendererBounds = spriteRenderer.bounds;
                Vector3[] corners = new Vector3[4];
                corners[0] = new Vector3(rendererBounds.min.x, rendererBounds.min.y, 0);
                corners[1] = new Vector3(rendererBounds.min.x, rendererBounds.max.y, 0);
                corners[2] = new Vector3(rendererBounds.max.x, rendererBounds.max.y, 0);
                corners[3] = new Vector3(rendererBounds.max.x, rendererBounds.min.y, 0);

                for (int i = 0; i < corners.Length; i++)
                {
                    corners[i] = gameObject.transform.TransformPoint(corners[i]);
                }

                rendererBounds = new Bounds(corners[0], Vector3.zero);
                for (int i = 1; i < corners.Length; i++)
                {
                    rendererBounds.Encapsulate(corners[i]);
                }

                Collider2D[] colliders = Physics2D.OverlapAreaAll(rendererBounds.min, rendererBounds.max);

                for (int i = 0; i < colliders.Length; i++)
                {
                    if (colliders[i] == collider2D)
                    {
                        return true;
                    }
                }

                return false;
            }
            else
            {
                return false;
            }
        }
        public static PhysicalBehaviour GetPhysicalBehaviour(this GameObject gameObject)
        {
            return gameObject.GetComponent<PhysicalBehaviour>();
        }
        public static float GetAverageImpulse(this Collision2D collision)
        {
            var averageImpulse = Utils.GetAverageImpulse(collision.contacts, collision.contacts.Length);
            return averageImpulse;
        }
        public static void CreateFolder(string path)
        {
            Type.GetType("System.IO.Directory").GetMethods().Where(method => method.Name == "CreateDirectory").FirstOrDefault().Invoke(null, new object[] { path });
        }
        public static bool IsFolderExists(string path)
        {
            return (bool)Type.GetType("System.IO.Directory").GetMethods().Where(method => method.Name == "Exists").FirstOrDefault().Invoke(null, new object[] { path });
        }
        public static string[] GetFileSystemEntriesFolder(string path)
        {
            return (string[])Type.GetType("System.IO.Directory").GetMethods().Where(method => method.Name == "GetFileSystemEntries").FirstOrDefault().Invoke(null, new object[] { path });
        }
        internal static void NoChildCollide(this GameObject Instance)
        {
            Collider2D[] componentsInChildren = Instance.GetComponentsInChildren<Collider2D>();
            foreach (Collider2D collider2D in componentsInChildren)
            {
                foreach (Collider2D collider2D2 in componentsInChildren)
                {
                    if (collider2D && collider2D2 && collider2D != collider2D2)
                    {
                        Physics2D.IgnoreCollision(collider2D, collider2D2);
                    }
                }
            }
        }
        public static void InvokeOnStart(GameObject gameObject, Action action)
        {
            var invoker = gameObject.AddComponent<InvokerOnStart>().actionForInvoke = action;
        }
        public static void InvokeAfterDelay(float delay, Action action)
        {
            var invoker = new GameObject("delayer").AddComponent<InvokerAfterDelay>();
            invoker.delay = delay;
            invoker.actionForInvoke = action;
        }
        public static AudioSource CreateAudioSource(this GameObject gameObject, float minDistance = 5, float maxDistance = 30)
        {
            var audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.spatialBlend = 1;
            audioSource.minDistance = minDistance;
            audioSource.maxDistance = maxDistance;
            return audioSource;
        }
        public static GameObject CreatePhysicalObject(string name, Sprite sprite, Vector3 position)
        {
            GameObject gameObject = new GameObject(name, new Type[]
            {
            typeof(SpriteRenderer),
            typeof(AudioSourceTimeScaleBehaviour),
            typeof(Optout)
            });
            gameObject.transform.position = position;
            gameObject.layer = LayerMask.NameToLayer("Objects");
            gameObject.GetComponent<SpriteRenderer>().sprite = sprite;
            gameObject.AddComponent<BoxCollider2D>();
            gameObject.AddComponent<Rigidbody2D>();
            PhysicalBehaviour physicalBehaviour = gameObject.AddComponent<PhysicalBehaviour>();
            physicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Metal");
            physicalBehaviour.SpawnSpawnParticles = false;
            gameObject.AddComponent<AudioSourceTimeScaleBehaviour>();
            physicalBehaviour.OverrideShotSounds = Array.Empty<AudioClip>();
            physicalBehaviour.OverrideImpactSounds = Array.Empty<AudioClip>();
            return gameObject;
        }
        public static GameObject GetPerformedMod(SpawnableAsset Asset, Vector3 Position)
        {
            GameObject Prefab = UnityEngine.Object.Instantiate(Asset.Prefab, Position, Quaternion.identity);
            Prefab.AddComponent<AudioSourceTimeScaleBehaviour>();
            Prefab.name = Asset.name;
            Prefab.GetOrAddComponent<SerialiseInstructions>().OriginalSpawnableAsset = Asset;
            CatalogBehaviour.PerformMod(Asset, Prefab);
            return Prefab;
        }
        public static T[] RemoveNulls<T>(this T[] objects) where T : class
        {
            var list = new List<T>();
            foreach(var obj in objects)
            {
                if(obj != null)
                {
                    list.Add(obj);
                }
            }
            return list.ToArray();
        }
    }
    public class CustomButtonBehaviour : MonoBehaviour
    {
        public string targetCategory;
        public GameObject targetButton;
        private void Update()
        {
            if(CatalogBehaviour.Main.SelectedCategory.name == targetCategory && !targetButton.activeInHierarchy)
            {
                targetButton.SetActive(true);
            }
            else if(CatalogBehaviour.Main.SelectedCategory.name != targetCategory && targetButton.activeInHierarchy)
            {
                targetButton.SetActive(false);
            }
        }
    }
    public class StabberFixer : MonoBehaviour
    {
        public SharpAxis sharpAxis
        {
            set
            {
                needChangeSharpAxis = true;
                m_SharpAxis = value;
            }
        }
        private bool needChangeSharpAxis = false;
        private SharpAxis m_SharpAxis;
        private PhysicalBehaviour physicalBehaviour;
        public Action<BoxCollider2D> onFixed;
        private void Start()
        {
            physicalBehaviour = gameObject.GetComponent<PhysicalBehaviour>();
            StartCoroutine(FixCor());
        }
        private IEnumerator FixCor()
        {
            yield return new WaitForEndOfFrame();
            if (needChangeSharpAxis)
            {
                var newProperties = Instantiate(physicalBehaviour.Properties);
                newProperties.name += "Changed";
                newProperties.Sharp = true;
                newProperties.SharpAxes = new SharpAxis[] { m_SharpAxis };
                physicalBehaviour.Properties = newProperties;
            }
            foreach (var collider in gameObject.GetComponents<Collider2D>())
            {
                Destroy(collider);
            }
            var boxCollider = gameObject.AddComponent<BoxCollider2D>();
            yield return new WaitForEndOfFrame();
            physicalBehaviour.ResetColliderArray();
            yield return new WaitForEndOfFrame();
            physicalBehaviour.BakeColliderGridPoints();
            if (onFixed != null)
            {
                onFixed.Invoke(boxCollider);
            }
        }
    }
    public class PseudoChild : MonoBehaviour
    {
        [SkipSerialisation]
        public Transform parent;
        private void Update()
        {
            if(parent == null)
            {
                gameObject.Destroy();
            }
            transform.position = parent.position;
            transform.localScale = parent.localScale;
            transform.rotation = parent.rotation;
        }
    }
    public class PointDebuggerCircle : MonoBehaviour
    {
        public float radius = 0.3f;
        private void Update()
        {
            ModAPI.Draw.Circle(gameObject.transform.position, radius);
        }
    }
    public class PointDebuggerVector : MonoBehaviour
    {
        public float radius = 0.3f;
        public Vector2 vector;
        private void Update()
        {
            ModAPI.Draw.Circle(vector, radius);
        }
    }
    public class ActOnBeforeSerialize : MonoBehaviour
    {
        public EventHandler eventHandler;
        public void OnBeforeSerialise()
        {
            eventHandler(this, null);
        }
    }
    public class PointDebuggerCollider : MonoBehaviour
    {
        public Collider2D collider;
        private void Update()
        {
            ModAPI.Draw.Collider(collider);
        }
    }
    public class HingeJointDebugger : MonoBehaviour
    {
        public HingeJoint2D joint;
        public float radius = 0.01f;
        public void Update()
        {
            if (joint)
            {
                ModAPI.Draw.Circle(joint.connectedBody.transform.TransformPoint(joint.connectedAnchor), radius);
                ModAPI.Draw.Circle(joint.gameObject.transform.TransformPoint(joint.anchor), radius);
            }
        }
    }
    public class FreezerDrag : MonoBehaviour
    {
        public FreezeBehaviour freezeBehaviour;
        private void Start()
        {
            OnMouseUp();
        }
        private void OnMouseUp()
        {
            freezeBehaviour = gameObject.GetOrAddComponent<FreezeBehaviour>();
        }
        private void OnMouseDown()
        {
            UnityEngine.Object.Destroy(freezeBehaviour);
        }
    }
    public class PID
    {
        public float Kp, Ki, Kd;

        private float lastError;
        private float P, I, D;

        public PID()
        {
            Kp = 1f;
            Ki = 0;
            Kd = 0.2f;
        }

        public PID(float pFactor, float iFactor, float dFactor)
        {
            this.Kp = pFactor;
            this.Ki = iFactor;
            this.Kd = dFactor;
        }

        public float Update(float error, float dt)
        {
            P = error;
            I += error * dt;
            D = (error - lastError) / dt;
            lastError = error;

            float CO = P * Kp + I * Ki + D * Kd;

            return CO;
        }
    }
    public class ActOnCollideOwn : MonoBehaviour
    {
        public float ImpactForceThreshold;
        public float DispatchChance = 0.5f;
        public Action<Collision2D> Actions;
        public bool debug = false;
        private void OnCollisionEnter2D(Collision2D coll)
        {
            ContactPoint2D[] contacts = coll.contacts;
            var averageImpact = Utils.GetAverageImpulse(contacts, contacts.Length);
            if (debug)
            {
                Debug.Log(averageImpact);
            }
            if (UnityEngine.Random.Range(0f, 1f) > DispatchChance)
            {
                return;
            }
            if (averageImpact > ImpactForceThreshold)
            {
                this.Actions.Invoke(coll);
            }
        }
    }
    internal class InvokerOnStart : MonoBehaviour
    {
        public Action actionForInvoke;

        public void Start()
        {
            actionForInvoke.Invoke();
            Destroy(this);
        }
    }
    [SkipSerialisation]
    [RequireComponent(typeof(SpriteRenderer))]
    internal class AnimatedSprite : MonoBehaviour
    {
        internal Sprite[] sprites;
        private int Local = 0;
        private float T = 0;
        public float speed;
        private void FixedUpdate()
        {
            T += Time.fixedDeltaTime;
            if (T > speed)
            {
                Local += Local >= sprites.Count() - 1 ? -Local : 1;
                gameObject.AdvancedSpriteChange(sprites[Local], true, false);
                T = 0;
            }
        }
    }
    internal class InvokerAfterDelay : MonoBehaviour
    {
        public Action actionForInvoke;
        public float delay;
        private void Start()
        {
            StartCoroutine(Delayer());
        }
        private IEnumerator Delayer()
        {
            yield return new WaitForSeconds(delay);
            actionForInvoke.Invoke();
            Destroy(gameObject);
        }
    }
}

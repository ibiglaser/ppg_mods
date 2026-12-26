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
using UnityEngine.Assertions.Must;
using UnityEngine.Rendering;

namespace Utility01
{
    public static class AssHelper
    {
        private static Type m_ass;
        private static MethodInfo m_getTypeAss;
        private static MethodInfo m_fileType;
        private static MethodInfo m_load;
        static AssHelper()
        {
            m_ass = Type.GetType("System.Reflection.Assembly");
            m_getTypeAss = Type.GetType("System.Reflection.Assembly").GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.Instance).Where(method => method.Name == "GetType" && method.GetParameters().Count() == 1 && method.GetParameters()[0].ParameterType.ToString() == "System.String").First();
            m_fileType = Type.GetType("System.IO.File").GetMethod("ReadAllBytes", BindingFlags.Public | BindingFlags.Static);
            m_load = m_ass.GetMethods(BindingFlags.Public | BindingFlags.Static).Where(method => method.Name == "Load").Where(method => method.GetParameters()[0].ParameterType.Name == "Byte[]").First();
        }
        public static object Load(string path)
        {
            var bytes = (byte[])m_fileType.Invoke(null, new object[] { path });
            return m_load.Invoke(null, new object[] { bytes });
        }
    }
    public static class AssetBundleExtractor
    {
        private static Type m_assetBundleType;
        private static MethodInfo m_LoadFromFile;
        private static MethodInfo m_LoadFromBundle;
        private static MethodInfo m_UnloadBundle;
        static AssetBundleExtractor()
        {
            m_assetBundleType = Type.GetType("UnityEngine.AssetBundle, UnityEngine.AssetBundleModule");
            m_LoadFromFile = m_assetBundleType.GetMethod("LoadFromFile", new[] { typeof(string) });
            m_LoadFromBundle = m_assetBundleType.GetMethod("LoadAsset", new[] { typeof(string), typeof(Type) });
            m_UnloadBundle = m_assetBundleType.GetMethod("Unload");
        }
        public static object LoadFromFile(string pathToBundle)
        {
            object assetBundle = m_LoadFromFile.Invoke(null, new object[] { pathToBundle });
            return assetBundle;
        }
        public static void UnloadBundle(object bundle)
        {
            m_UnloadBundle.Invoke(bundle, new object[] { false });
        }
        public static T LoadFromBundle<T>(object bundle, string nameAsset)
        {
            return (T)m_LoadFromBundle.Invoke(bundle, new object[] { nameAsset, typeof(T) });
        }
    }
    public static class Utility
    {
        public static string modPath;
        public static string cultureInfo = CultureInfo.CurrentCulture.Name.ToLower();
        internal static void SimpleLiquidRegister(IDWithLiqud liquid) => ModAPI.RegisterLiquid((string)liquid.GetField("ID"), liquid);
        internal static Quaternion RotateTo(this Transform transform, Transform target) => Quaternion.Euler(0, 0, Mathf.Atan2(target.position.y - transform.position.y, target.position.x - transform.position.x) * Mathf.Rad2Deg);
        internal static Vector2 GetDirection(this Transform transform, Vector2 barrelDirection) => transform.TransformDirection(barrelDirection.x * transform.localScale.x, barrelDirection.y, transform.localPosition.z);
        internal static T[] FindTypesInWorld<T>() => Resources.FindObjectsOfTypeAll(typeof(T)) as T[];
        internal static void GlobalRegister(Modification[] modifications)
        {
            foreach (Modification modification in modifications)
                ModAPI.Register(modification);
        }
        internal static Modification CreateModification(SpawnableAsset originalItem, Sprite thumbnailOverride, Category categoryOverride, string nameOverride, string descriptionOverride, string nameToOrderByOverride, Action<GameObject> afterSpawn)
        {
            return new Modification()
            {
                OriginalItem = originalItem,
                NameOverride = nameOverride + " - TUED",
                DescriptionOverride = descriptionOverride,
                CategoryOverride = categoryOverride,
                NameToOrderByOverride = nameToOrderByOverride,
                ThumbnailOverride = thumbnailOverride,
                AfterSpawn = afterSpawn
            };
        }
        internal static LimbBehaviour GetNearestLimb(this Vector2 vector, PersonBehaviour exclude = null)
        {
            float ClosestDest = Mathf.Infinity;
            LimbBehaviour Target = null;
            foreach (LimbBehaviour targets in LimbBehaviourManager.Limbs)
            {
                if (targets.isActiveAndEnabled && targets.gameObject.activeSelf && targets.HasBrain && targets.IsConsideredAlive && targets.Person && targets.Person.IsAlive() && targets.Person != exclude)
                {
                    float distanceToEnemy = (targets.transform.position - (Vector3)vector).sqrMagnitude;
                    if (distanceToEnemy < ClosestDest)
                    {
                        ClosestDest = distanceToEnemy;
                        Target = targets;
                    }
                }
            }
            return Target;
        }
        internal static void AdvancedSpriteChange(this SpriteRenderer spriteRenderer, Sprite sprite, bool refresh = true, bool fixColliders = true)
        {
            spriteRenderer.sprite = sprite;
            if (spriteRenderer.transform.parent && spriteRenderer.transform.parent.TryGetComponent(out SpriteRenderer Pspriterender))
            {
                spriteRenderer.sortingLayerName = Pspriterender.sortingLayerName;
                spriteRenderer.sortingOrder = Pspriterender.sortingOrder + 1;
            }
            if (fixColliders) spriteRenderer.gameObject.FixColliders();
            if (spriteRenderer.TryGetComponent(out PhysicalBehaviour Phys))
            {
                Phys.RecalculateMassBasedOnSize();
                if (refresh) Phys.RefreshOutline();
            }
        }
        internal static void HealLimb(this LimbBehaviour limb)
        {
            limb.PhysicalBehaviour.BurnProgress -= limb.PhysicalBehaviour.BurnProgress * 0.01f;
            limb.SkinMaterialHandler.AcidProgress -= limb.SkinMaterialHandler.AcidProgress * 0.01f;
            if (!limb.IsZombie) limb.SkinMaterialHandler.RottenProgress -= limb.SkinMaterialHandler.RottenProgress * 0.01f;
            for (int i = 0; i < limb.SkinMaterialHandler.damagePoints.Length; i++)
                limb.SkinMaterialHandler.damagePoints[i].z *= 0.998f;
            limb.SkinMaterialHandler.Sync();
            limb.HealBone();
            limb.LungsPunctured = false;
            limb.CirculationBehaviour.HealBleeding();
            limb.CirculationBehaviour.IsPump = limb.CirculationBehaviour.WasInitiallyPumping;
            limb.CirculationBehaviour.AddLiquid(limb.GetOriginalBloodType(), (limb.CirculationBehaviour.Limits.y - limb.CirculationBehaviour.GetAmountOfBlood()) * 0.02f);
            limb.CirculationBehaviour.BloodFlow = 1;
            limb.Health = Mathf.Clamp(limb.Health += limb.InitialHealth * 0.998f * 0.006f, limb.InitialHealth * 0.1f, limb.InitialHealth * 2);
            limb.InternalTemperature = limb.BodyTemperature;
        }
        internal static SpriteRenderer CreateSpriteObject(this Transform Parent, Vector3 LocalPosition, Vector3 LocalScale, Sprite Sprite, bool ShouldGlow = false, UnityAction<GameObject> Action = null)
        {
            GameObject SpriteObject = new GameObject($"SpriteObject_{Parent.name}_{UnityEngine.Random.Range(-99999, 99999)}");
            SpriteObject.AddComponent<Optout>();
            SpriteObject.transform.SetParent(Parent);
            SpriteObject.transform.localPosition = LocalPosition;
            SpriteObject.transform.rotation = SpriteObject.transform.parent.rotation;
            SpriteObject.transform.localScale = LocalScale;
            SpriteRenderer SpriteObjectRenderer = SpriteObject.GetOrAddComponent<SpriteRenderer>();
            if (Sprite != null)
                AdvancedSpriteChange(SpriteObjectRenderer, Sprite, false);
            if (ShouldGlow)
            {
                SpriteObjectRenderer.sharedMaterial = ModAPI.FindMaterial("VeryBright");
            }
            Action?.Invoke(SpriteObject);
            return SpriteObjectRenderer;
        }
        internal static void BetterDestroy<T>(this GameObject Instance) where T : Component
        {
            foreach (Component component in Instance.GetComponents<T>())
                Destroy(component);
        }
        internal static void InvokeMultTime(int Count, Action<int> MulltAction)
        {
            for (int i = 0; i < Count; i++)
            {
                MulltAction?.Invoke(i);
            }
        }
        public static Vector3 GetModuleVector(this Vector3 vector)
        {
            return new Vector3(Math.Abs(vector.x), Math.Abs(vector.y), Math.Abs(vector.z));
        }
        public static void SetPositionWithOffSet(this Transform child, Transform parent, float offSetX = 0, float offSetY = 0)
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
            if (PlayerPrefs.GetInt(nameOperation, 0) == 0)
            {
                PlayerPrefs.SetInt(nameOperation, 1);
                action.Invoke();
            }
        }
        public static void CreateNewMix(List<Liquid> liquids, float speed = 0.01f)
        {
            List<LiquidMixInstructions> mixInstructions = LiquidMixingController.MixInstructions;
            LiquidMixInstructions liquidMixInstructions = new LiquidMixInstructions
            (liquids.Where(l => l != liquids.Last()).ToArray(), liquids.Last(), speed);
            liquidMixInstructions.ContainerFilter = ((BloodContainer c) => !(c is CirculationBehaviour));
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
        internal static void ChangeLimbHealthBar(this LimbBehaviour Limb, Sprite Dead, Sprite Healthbar, Color Color, UnityAction<GameObject> Action = null)
        {
            GameObject LimbBar = (GameObject)typeof(LimbBehaviour).GetField("myStatus", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(Limb);
            LimbBar.transform.Find("bar").gameObject.GetComponent<SpriteRenderer>().color = Color;
            LimbStatusBehaviour Status = LimbBar.GetComponent<LimbStatusBehaviour>();
            if (Healthbar) Status.BarSprite = Healthbar;
            if (Dead) Status.DeadSprite = Dead;
            Action?.Invoke(LimbBar);
        }
        internal static void ChangeLimbHealthBar(this LimbBehaviour Limb, UnityAction<GameObject> Action = null)
        {
            GameObject LimbBar = (GameObject)typeof(LimbBehaviour).GetField("myStatus", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(Limb);
            LimbStatusBehaviour Status = LimbBar.GetComponent<LimbStatusBehaviour>();
            Action?.Invoke(LimbBar);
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
            customButton.TargetCategory = categoryName;
            customButton.TargetButton = newButton;
            newButton.transform.SetSiblingIndex(targetSibilingIndex);
        }
        public static bool IsVisible(this GameObject gameObject)
        {
            if (gameObject.TryGetComponent<SpriteRenderer>(out SpriteRenderer spriteRenderer))
            {
                if (spriteRenderer.isVisible)
                {
                    return true;
                }
            }
            else
            {
                foreach (var spriteRendererChild in gameObject.transform.GetComponentsInChildren<SpriteRenderer>())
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
        public static object GetField(this Type obj, string nameField)
        {
            return obj.GetFields(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic).Where(field => field.Name == nameField).FirstOrDefault().GetValue(obj);
        }
        public static FieldInfo GetFieldInfo<T>(this T obj, string nameField)
        {
            return typeof(T).GetFields(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic).Where(field => field.Name == nameField).FirstOrDefault();
        }
        public static A GetField<T, A>(this T obj, string nameField)
        {
            return (A)typeof(T).GetFields(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic).Where(field => field.Name == nameField).FirstOrDefault().GetValue(obj);
        }
        public static void CopyPublicFields(this object ObjectB, object ObjectA)
        {
            foreach (FieldInfo fieldinfo in ObjectA.GetType().GetFields())
            {
                var sameField = ObjectB.GetType().GetField(fieldinfo.Name, BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic);
                if (sameField != null && sameField.FieldType == fieldinfo.FieldType)
                {
                    sameField.SetValue(ObjectB, fieldinfo.GetValue(ObjectA));
                }
            }
        }
        public static void CopyAllFields(this object ObjectB, object ObjectA)
        {
            foreach (FieldInfo fieldinfo in ObjectA.GetType().GetFields(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic))
            {
                var sameField = ObjectB.GetType().GetField(fieldinfo.Name, BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic);
                if (sameField != null && sameField.FieldType == fieldinfo.FieldType)
                {
                    sameField.SetValue(ObjectB, fieldinfo.GetValue(ObjectA));
                }
            }
        }
        public static List<T> ToListFix<T>(this HashSet<T> hashset)
        {
            var list = new List<T>();
            foreach (var obj in hashset)
            {
                list.Add(obj);
            }
            return list;

        }
        public static PointDebuggerCircle DrawCircle(this GameObject gameObject, float radius = 0.3f)
        {
            var pointDebugger = gameObject.AddComponent<PointDebuggerCircle>();
            pointDebugger.Radius = radius;
            return pointDebugger;
        }
        public static PointDebuggerVector DrawVector(this Vector2 vector, float radius = 0.3f)
        {
            var circleHandler = new GameObject("colliderHandler");
            var pointBehaviour = circleHandler.AddComponent<PointDebuggerVector>();
            pointBehaviour.Radius = radius;
            pointBehaviour.Vector = vector;
            return pointBehaviour;
        }
        public static HingeJointDebugger DrawJoint(this HingeJoint2D hingeJoint2D, float radius = 0.01f)
        {
            var jointHandler = new GameObject("jointHandler");
            var jointDebugger = jointHandler.AddComponent<HingeJointDebugger>();
            jointDebugger.Joint = hingeJoint2D;
            jointDebugger.Radius = radius;
            return jointDebugger;
        }
        public static bool IsColissionDisabled(this GameObject gameObject)
        {
            return gameObject.layer == 10 ? true : false;
        }
        public static PointDebuggerCollider DrawCollider(this GameObject gameObject)
        {
            var a = gameObject.AddComponent<PointDebuggerCollider>();
            a.Collider = gameObject.GetComponent<Collider2D>();
            return a;
        }
        public static PointDebuggerCollider DrawCollider(this Collider2D collider)
        {
            var colliderHandler = new GameObject("colliderHandler");
            var a = colliderHandler.AddComponent<PointDebuggerCollider>();
            a.Collider = collider;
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
            foreach (var gameObject in gameObjects)
            {
                foreach (var gameObjectToCollision in gameObjects.Where(gameObjectFilter => gameObjectFilter != gameObject))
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
            if (gameObject.TryGetComponent<PhysicalBehaviour>(out PhysicalBehaviour physicalBehaviour))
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
        public static Vector3 GetLocalScale(this Transform transform, Vector3 targetLossyScale)
        {
            var xDif = transform.localScale.x / transform.lossyScale.x;
            if (float.IsNaN(xDif))
            {
                xDif = 0;
            }
            var yDif = transform.localScale.y / transform.lossyScale.y;
            if (float.IsNaN(yDif))
            {
                yDif = 0;
            }
            var zDif = transform.lossyScale.z / transform.lossyScale.z;
            if (float.IsNaN(zDif))
            {
                zDif = 0;
            }
            return new Vector3(targetLossyScale.x * xDif, targetLossyScale.y * yDif, targetLossyScale.z * zDif);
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
        public static bool IsInsideCollider2D(this Collider2D collider2D, GameObject gameObject)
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
        internal static void NoChildCollide(this GameObject instance)
        {
            Collider2D[] componentsInChildren = instance.GetComponentsInChildren<Collider2D>();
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
        public static void InvokeOnStart(this GameObject gameObject, Action action)
        {
            var invoker = gameObject.AddComponent<InvokerOnStart>().ActionForInvoke = action;
        }
        public static void InvokeAfterDelay(float delay, Action action)
        {
            var invoker = new GameObject("delayer").AddComponent<InvokerAfterDelay>();
            invoker.Delay = delay;
            invoker.ActionForInvoke = action;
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
        internal static void TryCatchAction(Action tryAction, Action catchAction)
        {
            try
            {
                tryAction?.Invoke();
            }
            catch
            {
                catchAction?.Invoke();
            }
        }
        internal static void OnlyOneTimeAction(this GameObject gameObject, UnityAction Action)
        {
            if (!gameObject.GetComponent<Dont>()) Action.Invoke();
            gameObject.GetOrAddComponent<Dont>();
        }
        public static GameObject GetPerformedMod(SpawnableAsset asset, Vector3 position)
        {
            GameObject Prefab = UnityEngine.Object.Instantiate(asset.Prefab, position, Quaternion.identity);
            Prefab.AddComponent<AudioSourceTimeScaleBehaviour>();
            Prefab.name = asset.name;
            Prefab.GetOrAddComponent<SerialiseInstructions>().OriginalSpawnableAsset = asset;
            CatalogBehaviour.PerformMod(asset, Prefab);
            return Prefab;
        }
        public static T[] RemoveNulls<T>(this T[] objects) where T : class
        {
            var list = new List<T>();
            foreach (var obj in objects)
            {
                if (obj != null)
                {
                    list.Add(obj);
                }
            }
            return list.ToArray();
        }
    }

    #region Serialisation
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
    #endregion
    #region AttachmentsModule
    public class AttachmentAttribute : MonoBehaviour
    {
        public string attributeName;
        public bool attached;
        public LimbClassification limbClassification;
        public Vector2 offsetPosition;
        public Vector3 offsetRotation;
        public Vector2 scale;
        public PersonBehaviour personBehaviour;
        public FixedJoint2D fixedJoint;
        public Vector2 connectedAnchor;
        private PhysicalBehaviour physicalBehaviour;
        public enum LimbClassification
        {
            NoLimb,
            Head,
            UpperBody,
            MiddleBody,
            LowerBody,
            UpperArm,
            LowerArm,
            Foot
        }
        private void Start()
        {
            physicalBehaviour = gameObject.GetComponent<PhysicalBehaviour>();
            physicalBehaviour.ContextMenuOptions.Buttons.Add(new ContextMenuButton(() => attached, "detachAttribute", "Detach " + attributeName, "Detach " + attributeName, () =>
            {
                Detach();
            }));
            AttachemntsUtils.attachmentAttributes.Add(this);
            physicalBehaviour.HoldingPositions = new Vector3[] { };
            OnInitialized();
        }
        public virtual void OnInitialized()
        {
        }
        private void OnCollisionEnter2D(Collision2D collision)
        {

            if (!collision.gameObject.IsAlreadyAttached())
            {
                if (collision.gameObject.TryGetComponent<LimbBehaviour>(out LimbBehaviour limb))
                {
                    if (limb.GetLimbClassification() == limbClassification)
                    {
                        if (!attached)
                        {
                            personBehaviour = limb.Person;
                            Attach(collision.rigidbody);
                        }
                        else
                        {
                            SelfEffect(collision);
                        }
                    }
                }
            }
        }
        private void SwitchCollision(PersonBehaviour person, bool enable = false)
        {
            foreach (var limb in personBehaviour.Limbs)
            {
                Physics2D.IgnoreCollision(limb.Collider, gameObject.GetComponent<Collider2D>(), !enable);
            }
            foreach (var attachmentAttribute in AttachemntsUtils.attachmentAttributes)
            {
                Physics2D.IgnoreCollision(attachmentAttribute.gameObject.GetComponent<Collider2D>(), gameObject.GetComponent<Collider2D>(), !enable);
            }
        }
        private void Attach(Rigidbody2D rigidbody)
        {
            SwitchCollision(personBehaviour);
            var mapScale = rigidbody.transform.root.localScale * scale * rigidbody.transform.localScale;
            gameObject.transform.position = new Vector3(rigidbody.transform.position.x + offsetPosition.x * mapScale.x, rigidbody.transform.position.y + offsetPosition.y * mapScale.y);
            var rotation = gameObject.transform.rotation;
            var rotationScale = rigidbody.transform.root.localScale.x >= 0 ? 1 : 3;
            rotation.eulerAngles = new Vector3(rigidbody.transform.rotation.eulerAngles.x + offsetRotation.x, rigidbody.transform.rotation.eulerAngles.y + offsetRotation.y, rigidbody.transform.rotation.eulerAngles.z + offsetRotation.z * rotationScale);
            gameObject.transform.rotation = rotation;
            gameObject.transform.localScale = new Vector3(mapScale.x, mapScale.y, 1);
            fixedJoint = gameObject.AddComponent<FixedJoint2D>();
            fixedJoint.connectedBody = rigidbody;
            if (connectedAnchor != new Vector2(0, 0))
            {
                fixedJoint.autoConfigureConnectedAnchor = false;
                fixedJoint.connectedAnchor = connectedAnchor ;
            }
            attached = true;
            var spriteRenderers = gameObject.transform.root.GetComponentsInChildren<SpriteRenderer>().ToList();
            spriteRenderers.Add(gameObject.GetComponent<SpriteRenderer>());
            foreach (var spriteRenderer in spriteRenderers)
            {
                var rigidBodyRenderer = rigidbody.gameObject.GetComponent<SpriteRenderer>();
                spriteRenderer.sortingLayerName = rigidBodyRenderer.sortingLayerName;
                spriteRenderer.sortingOrder = rigidBodyRenderer.sortingOrder + 1;
            }
            if (gameObject.TryGetComponent<SortingGroup>(out SortingGroup sortingGroup))
            {
                var spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
                sortingGroup.sortingLayerName = spriteRenderer.sortingLayerName;
                sortingGroup.sortingOrder = spriteRenderer.sortingOrder;
            }
            OnAttach();
        }
        public virtual void SelfEffect(Collision2D collision2D)
        {
        }
        public virtual void OnAttach()
        {
        }
        public virtual void OnDetach()
        {
        }
        public void Detach()
        {
            OnDetach();
            if (fixedJoint != null)
            {
                UnityEngine.Object.Destroy(fixedJoint);
                Task.Run(async () =>
                {
                    await Task.Delay(1000);
                    if (personBehaviour != null)
                    {
                        SwitchCollision(personBehaviour, true);
                    }
                    personBehaviour = null;
                    attached = false;
                });
            }
            fixedJoint = null;
        }
        private void OnDestroy()
        {
            AttachemntsUtils.attachmentAttributes.Remove(this);
            Detach();
        }
    }
    public static class AttachemntsUtils
    {
        public static List<AttachmentAttribute> attachmentAttributes = new List<AttachmentAttribute>();
        public static bool IsAlreadyAttached(this GameObject attachment)
        {
            bool attached = false;
            foreach (var attachmentAttribute in attachmentAttributes)
            {
                if (attachmentAttribute.fixedJoint != null)
                {
                    if (attachmentAttribute.fixedJoint.connectedBody.gameObject == attachment)
                    {
                        attached = true;
                    }
                }
            }
            return attached;
        }
        public static AttachmentAttribute.LimbClassification GetLimbClassification(this LimbBehaviour limbBehaviour)
        {
            var limbName = limbBehaviour.name;
            if (limbName.Contains("Head"))
            {
                return AttachmentAttribute.LimbClassification.Head;
            }
            else if (limbName.Contains("UpperBody"))
            {
                return AttachmentAttribute.LimbClassification.UpperBody;
            }
            else if (limbName.Contains("MiddleBody"))
            {
                return AttachmentAttribute.LimbClassification.MiddleBody;
            }
            else if (limbName.Contains("LowerBody"))
            {
                return AttachmentAttribute.LimbClassification.LowerBody;
            }
            else if (limbName.Contains("UpperArm"))
            {
                return AttachmentAttribute.LimbClassification.UpperArm;
            }
            else if (limbName.Contains("LowerArm"))
            {
                return AttachmentAttribute.LimbClassification.LowerArm;
            }
            else if (limbName.Contains("Foot"))
            {
                return AttachmentAttribute.LimbClassification.Foot;
            }
            else
            {
                return AttachmentAttribute.LimbClassification.NoLimb;
            }
        }
    }
    #endregion
    #region DebugClasses
    public class PointDebuggerCircle : MonoBehaviour
    {
        public float Radius = 0.3f;
        private void Update()
        {
            ModAPI.Draw.Circle(gameObject.transform.position, Radius);
        }
    }
    public class PointDebuggerVector : MonoBehaviour
    {
        public float Radius = 0.3f;
        public Vector2 Vector;
        private void Update()
        {
            ModAPI.Draw.Circle(Vector, Radius);
        }
    }
    public class ActOnBeforeSerialize : MonoBehaviour
    {
        public EventHandler EventHandler;
        public void OnBeforeSerialise()
        {
            EventHandler(this, null);
        }
    }
    public class PointDebuggerCollider : MonoBehaviour
    {
        public Collider2D Collider;
        private void Update()
        {
            ModAPI.Draw.Collider(Collider);
        }
    }
    public class HingeJointDebugger : MonoBehaviour
    {
        public HingeJoint2D Joint;
        public float Radius = 0.01f;
        public void Update()
        {
            if (Joint)
            {
                ModAPI.Draw.Circle(Joint.connectedBody.transform.TransformPoint(Joint.connectedAnchor), Radius);
                ModAPI.Draw.Circle(Joint.gameObject.transform.TransformPoint(Joint.anchor), Radius);
            }
        }
    }
    #endregion
    #region OtherClasses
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
        public bool Debug = false;
        private void OnCollisionEnter2D(Collision2D coll)
        {
            ContactPoint2D[] contacts = coll.contacts;
            var averageImpact = Utils.GetAverageImpulse(contacts, contacts.Length);
            if (Debug)
            {
                UnityEngine.Debug.Log(averageImpact);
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
        public Action ActionForInvoke;

        public void Start()
        {
            ActionForInvoke.Invoke();
            Destroy(this);
        }
    }
    internal class InvokerAfterDelay : MonoBehaviour
    {
        public Action ActionForInvoke;
        public float Delay;
        private void Start()
        {
            StartCoroutine(Delayer());
        }
        private IEnumerator Delayer()
        {
            yield return new WaitForSeconds(Delay);
            ActionForInvoke.Invoke();
            Destroy(gameObject);
        }
    }
    internal class Dont : MonoBehaviour
    {
        private void OnDisable()
        {
            gameObject.BetterDestroy<Dont>();
            gameObject.GetOrAddComponent<Dont>();
        }
    }
    [SkipSerialisation]
    [RequireComponent(typeof(UnityEngine.UI.Image))]
    internal class AnimatedImage : MonoBehaviour
    {
        internal Sprite[] Sprites;
        internal UnityEngine.UI.Image Image;
        private int Local = 0;
        private float T = 0;
        public float TimeFrame = 0.125f;
        private void Start() { Image = gameObject.GetComponent<UnityEngine.UI.Image>(); }
        private void FixedUpdate()
        {
            T += Time.fixedDeltaTime;
            if (T > TimeFrame)
            {
                Local += Local >= Sprites.Count() - 1 ? -Local : 1;
                Image.sprite = Sprites[Local];
                T = 0;
            }
        }
    }
    [SkipSerialisation]
    [RequireComponent(typeof(SpriteRenderer))]
    internal class AnimatedSprite : MonoBehaviour
    {
        internal Sprite[] Sprites;
        private int local = 0;
        private float T = 0;
        public float Speed;
        private void FixedUpdate()
        {
            T += Time.fixedDeltaTime;
            if (T > Speed)
            {
                local += local >= Sprites.Count() - 1 ? -local : 1;
                gameObject.AdvancedSpriteChange(Sprites[local], true, false);
                T = 0;
            }
        }
    }
    public abstract class IDWithLiqud : Liquid
    {
        public static string ID;
    }
    public class CustomButtonBehaviour : MonoBehaviour
    {
        public string TargetCategory;
        public GameObject TargetButton;
        private void Update()
        {
            if (CatalogBehaviour.Main.SelectedCategory.name == TargetCategory && !TargetButton.activeInHierarchy)
            {
                TargetButton.SetActive(true);
            }
            else if (CatalogBehaviour.Main.SelectedCategory.name != TargetCategory && TargetButton.activeInHierarchy)
            {
                TargetButton.SetActive(false);
            }
        }
    }
    public class StabberFixer : MonoBehaviour
    {
        public SharpAxis SharpAxis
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
        public Action<BoxCollider2D> OnFixed;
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
            if (OnFixed != null)
            {
                OnFixed.Invoke(boxCollider);
            }
        }
    }
    public class ParticleSystemShaderFixer : MonoBehaviour
    {
        private void Start()
        {
            var particleSystemRenderers = gameObject.GetComponents<ParticleSystemRenderer>();
            foreach (var psr in particleSystemRenderers)
            {
                foreach (var mat in psr.sharedMaterials)
                {
                    mat.shader = Shader.Find(mat.shader.name);
                    mat.name = mat.name + "Fixed";
                }
            }
        }
    }
    public class PseudoChild : MonoBehaviour
    {
        [SkipSerialisation]
        public Transform Parent;
        public bool RotationSync = true;
        public bool ScaleSync = true;
        public float DeleteAfterParentDestroy
        {
            set
            {
                needDestroy = true;
                m_deleteAfterParentDestroy = value;
            }
        }
        private float m_deleteAfterParentDestroy;
        private bool destroyed = false;
        private bool needDestroy = false;
        private void Update()
        {
            if (Parent == null)
            {
                if (!destroyed)
                {
                    StartCoroutine(DestroyAction());
                }
            }
            else
            {
                transform.position = Parent.position;
                if (ScaleSync)
                    transform.localScale = Parent.localScale;
                if (RotationSync)
                    transform.rotation = Parent.rotation;
            }
        }
        private IEnumerator DestroyAction()
        {
            destroyed = true;
            if (needDestroy)
            {
                yield return new WaitForSeconds(m_deleteAfterParentDestroy);
                gameObject.Destroy();
            }
        }
    }
    #endregion
}

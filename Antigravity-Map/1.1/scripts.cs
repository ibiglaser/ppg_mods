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
using Ad01;

namespace Antigravity
{
    public class Mod
    {
        public static Sprite square = ModAPI.LoadSprite("Square.png");
        public static Sprite panel = ModAPI.LoadSprite("panel.png");
        public static Vector3 gravityPoint = new Vector3(11.833f, 14.5636f, 0);
        public static float pointMass = 30000000000000;
        public static void OnLoad()
        {
            Map map = ScriptableObject.CreateInstance<Map>();
            map.name = "Antigravity";
            map.UniqueIdentity = Guid.NewGuid().ToString();
            map.Description = "wha?";
            map.Thumbnail = ModAPI.LoadSprite("mapIcon.png");
            map.Preview = ModAPI.LoadSprite("mapIcon.png");
            map.Prefab = MapRegistry.GetMap("544cf3d4-018d-4dd1-b442-b3845e07f1a3").Prefab;
            MapRegistry.Register(map);
            Ad.ShowAd(new Ad.Settings("Antigravity map", "https://youtu.be/oK3ITrq0Rqs", true, "We have prepared a video about the map, do you want to take a look?", "Here you can join our discord community and go to other sources. And also support the developer."));
            GameObject.FindObjectOfType<MapSelectionMenuBehaviour>().RegenerateView();
        }
        public static void Main()
        {
            if (MapLoaderBehaviour.CurrentMap.name == "Antigravity")
            {
                ModAPI.Register<Initializator>();
                ModAPI.OnItemSpawned += ModAPI_OnItemSpawned;
                ModAPI.Register<CustomGravity>();
                var myLight = new GameObject("myLight");
                myLight.AddComponent<MyLight>();
                GameObject.Destroy(myLight);
            }
        }
        private static void ModAPI_OnItemSpawned(object sender, UserSpawnEventArgs e)
        {
            UpdateGravityForAllObjects();
        }
        private static void UpdateGravityForAllObjects()
        {
            foreach (var rb in GameObject.FindObjectsOfType<Rigidbody2D>())
            {
                if (!rb.gameObject.GetComponent<Gravity>() && !rb.gameObject.CompareTag("Bounds") && rb.bodyType == RigidbodyType2D.Dynamic)
                {
                    var gravityBehaviour = rb.gameObject.AddComponent<Gravity>();
                    gravityBehaviour.gravityPoint = gravityPoint;
                    gravityBehaviour.rb = rb;
                    gravityBehaviour.pointMass = pointMass;
                    gravityBehaviour.playerTr = rb.transform;
                }
            }
        }
    }
    public class Initializator : MonoBehaviour
    {
        public static Initializator initializator;
        public void Start()
        {
            initializator = this;
        }
        public void InitilizeMap()
        {
            var prefabEffect = ModAPI.FindSpawnable("Decimator").Prefab.GetComponent<DecimatorBehaviour>().BlackHole.transform.Find("lensing").gameObject;
            var effectObject = Instantiate(prefabEffect);
            effectObject.transform.position = Mod.gravityPoint;
            effectObject.SetActive(true);
            var effectMaterial = effectObject.GetComponent<SpriteRenderer>().material;
            effectMaterial.SetFloat("_DistortIntensity", 0.05f);
            var myPanels = new GameObject("whiteRoom");
            myPanels.transform.SetParent(GameObject.Find("WORLD/MAP").transform.GetChild(0));
            var myPanelsRenderer = myPanels.AddComponent<SpriteRenderer>();
            myPanelsRenderer.sprite = Mod.panel;
            myPanelsRenderer.drawMode = SpriteDrawMode.Tiled;
            myPanelsRenderer.transform.position = Mod.gravityPoint;
            myPanels.transform.localScale = new Vector3(1.4f, 1.3f, 1);
            myPanelsRenderer.sortingLayerName = "Bottom";
            myPanelsRenderer.sortingOrder = 3;
            effectObject.layer = 11;
            myPanels.layer = 11;
        }
    }
    public class MyLight : MonoBehaviour
    {
        public void Start()
        {
            Initializator.initializator.InitilizeMap();
        }
        public void OnDestroy()
        {
            ClearMapAsync();
        }
        public void ClearMap()
        {
            var mapLightBehaviour = GameObject.Find("WORLD/MAP/Small(Clone)/Light 1").GetComponent<MapLightBehaviour>();
            UnityEngine.Object.Destroy(mapLightBehaviour.gameObject.GetComponent<BoxCollider2D>());
            mapLightBehaviour.OnGroup.SetActive(true);
            var whiteRoom = new GameObject("whiteRoom");
            whiteRoom.transform.SetParent(GameObject.Find("WORLD/MAP").transform.GetChild(0));
            whiteRoom.transform.localScale = new Vector3(100000f, 100000f, 1);
            var spriteWhiteRoom = whiteRoom.AddComponent<SpriteRenderer>();
            spriteWhiteRoom.color = new Color(0.4f, 0.4f, 0.4f, 1);
            spriteWhiteRoom.sprite = Mod.square;
            spriteWhiteRoom.sortingLayerName = "Bottom";
            spriteWhiteRoom.sortingOrder = 2;
            mapLightBehaviour.OnGroup = null;
            UnityEngine.Object.Destroy(mapLightBehaviour);
            Physics2D.gravity = new Vector2(0, 0);
            UnityEngine.Object.Destroy(GameObject.Find("WORLD/MAP/Small(Clone)/Light 1").GetComponent<BoxCollider2D>());
            whiteRoom.AddComponent<MyLight>();
        }
        public async void ClearMapAsync()
        {
            await Task.Run(() =>
            {
                Task.Delay(100);
                ClearMap();
            });
        }
    }
    public class CustomGravity : MonoBehaviour
    {
        public void Update()
        {
            Physics2D.gravity = new Vector2(0, 0);
        }
    }
    public class Gravity : MonoBehaviour
    {

        public Rigidbody2D rb;
        public Transform playerTr;
        public Vector3 gravityPoint;

        public float pointMass = 100;

        const long gravityConst = 15000000000;

        private float distanse;
        private float angle;
        private Vector2 deltaPos;
        private float acceleration;
        private Vector2 accelerationVector;

        private void Update()
        {
            deltaPos = gravityPoint - playerTr.position;
            angle = Mathf.Atan2(deltaPos.y, deltaPos.x);
            distanse = Mathf.Sqrt(deltaPos.x * deltaPos.x + deltaPos.y * deltaPos.y);
            acceleration = pointMass / (distanse * distanse * gravityConst);
            accelerationVector = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * acceleration;

            rb.velocity = rb.velocity + -accelerationVector * Time.deltaTime;
        }
    }
}

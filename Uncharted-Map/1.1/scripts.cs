using System;
using UnityEngine;
using System.Linq;

namespace Unc
{
    public class Mapa
    {
        public static void OnLoad()
        {
            try
            {
                Map UnchartedTerritory = ScriptableObject.CreateInstance<Map>();
                UnchartedTerritory.name = "Uncharted Territory";
                UnchartedTerritory.UniqueIdentity = Guid.NewGuid().ToString();
                UnchartedTerritory.Description = "Uncharted Territory";
                UnchartedTerritory.Thumbnail = ModAPI.LoadSprite("Thumb.png");
                UnchartedTerritory.Preview = ModAPI.LoadSprite("Thumb.png");
                UnchartedTerritory.Prefab = MapRegistry.GetAllMaps().ElementAt(2).Prefab;
                MapRegistry.Register(UnchartedTerritory);

            }
            catch
            {
                Debug.Log("fail map");
            }
        }
        public static void Main()
        {
            if (MapLoaderBehaviour.CurrentMap.name == "Uncharted Territory")
            {
                OnLoadMap.TC = ModAPI.FindSpawnable("Tesla Coil");
            }
            ModAPI.Register<OnLoadMap>();
        }
        public class OnLoadMap : MonoBehaviour
        {
            public static SpawnableAsset TC;
            void Start()
            {
                if (MapLoaderBehaviour.CurrentMap.name == "Uncharted Territory")
                {
                    var a = TC;
                    var b = SpawnableAsset.Instantiate(TC);
                    var c = b.Prefab.GetComponent<TeslaCoilBehaviour>();
                    var d = c.Wh;
                    var de = Instantiate(d);
                    var e = de.GetComponent<WhOpening>().Wh;
                    var g = Instantiate(e);
                    var f = g.GetComponent<wh>().Uncharted;
                    Instantiate(f);
                    GameObject.Destroy(g);
                    GameObject.Destroy(de);
                    SpawnableAsset.Destroy(b);
                }
            }
        }
    }
}

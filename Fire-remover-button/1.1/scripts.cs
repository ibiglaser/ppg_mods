using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using Unity;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Mod
{

    public class Mod
    {
        public static void Main()
        {
            var manager = new GameObject("dbb");
            manager.AddComponent<DeleteButtonBehaviour>();
        }
        public static void DeleteFire()
        {
            var physicalObjects = GameObject.FindObjectsOfType<PhysicalBehaviour>();
            foreach (var physicalObject in physicalObjects)
            {
                if (physicalObject.OnFire)
                    physicalObject.Extinguish();
            }
            ModAPI.Notify("Fire deleted!");
        }
        public class DeleteButtonBehaviour : MonoBehaviour
        {
            private void Start()
            {
                StartCoroutine(Initilize());
            }
            public IEnumerator Initilize()
            {
                var buutonsHandler = GameObject.Find("Canvas/Catalog/settings/map settings/");
                GameObject buttonObject = Instantiate(buutonsHandler.transform.Find("Settings").gameObject);
                buttonObject.transform.SetParent(buutonsHandler.transform);
                UnityEngine.Object.Destroy(buttonObject.GetComponent<Button>());
                yield return new WaitForSecondsRealtime(1);
                buttonObject.AddComponent<Button>();
                buttonObject.GetComponent<Button>().onClick.AddListener(() =>
                {
                    DeleteFire();
                });
                buttonObject.transform.localScale = buutonsHandler.transform.Find("Settings").localScale;
                buttonObject.SetActive(false);
                buttonObject.SetActive(true);
                buttonObject.GetComponent<Image>().color = Color.black;
                buttonObject.transform.Find("TextMeshPro Text").gameObject.GetComponent<TextMeshProUGUI>().text = "Clear\nfire";
                buttonObject.GetComponent<HasTooltipBehaviour>().Text = "Removes all fire.";
                yield return new WaitForSeconds(0);
                GameObject.Destroy(gameObject);
            }
        }
    }
}

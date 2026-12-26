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
        public static void DeleteDeadHumans()
        {
            var allCreatures = GameObject.FindObjectsOfType<PersonBehaviour>();
            int deadCount = 0;
            foreach (PersonBehaviour creature in allCreatures)
            {
                if (creature.Braindead == true || !creature.IsAlive())
                {
                    GameObject.Destroy(creature.gameObject);
                    deadCount++;
                }
            }
            ModAPI.Notify($"Dead {deadCount} creatures deleted");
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
                    DeleteDeadHumans();
                });
                buttonObject.transform.localScale = buutonsHandler.transform.Find("Settings").localScale;
                buttonObject.SetActive(false);
                buttonObject.SetActive(true);
                buttonObject.GetComponent<Image>().color = Color.black;
                buttonObject.transform.Find("TextMeshPro Text").gameObject.GetComponent<TextMeshProUGUI>().text = "Clear\ndead";
                buttonObject.GetComponent<HasTooltipBehaviour>().Text = "Removes all dead creatures.";
                yield return new WaitForSeconds(0);
                GameObject.Destroy(gameObject);
            }
        }
    }
}

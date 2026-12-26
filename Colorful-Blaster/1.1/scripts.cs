using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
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
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Blaster"),
                    NameOverride = "Colorful Blaster",
                    DescriptionOverride = "You can change color blaster.",
                    CategoryOverride = ModAPI.FindCategory("Firearms"),
                    ThumbnailOverride = ModAPI.LoadSprite("Sprites/Thumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var component = Instance.AddComponent<ColorfulBlaster>();
                        component.blasterBody = ModAPI.LoadSprite("Sprites/Body.png");
                        component.blasterGlow = ModAPI.LoadSprite("Sprites/Blaster.png");
                        Instance.GetComponent<SpriteRenderer>().sprite = component.blasterBody;
                        var newGlow = new GameObject("newColor");
                        newGlow.transform.parent = Instance.transform;
                        newGlow.transform.position = Instance.transform.position;
                        newGlow.AddComponent<SpriteRenderer>().sprite = component.blasterGlow;

                    }
                }
            );
        }
    }
    public class ColorfulBlaster : MonoBehaviour
    {
        public Color colorSync;
        public float r;
        public float g;
        public float b;
        public Sprite blasterBody;
        public Sprite blasterGlow;
        private void Start()
        {
            var contextComponent = gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions;
            var buttonChangeCollor = new ContextMenuButton("changeColor", "Change Color", "Change color blaster", new UnityAction[] { new UnityAction(changeColor) });
            contextComponent.Buttons.Add(buttonChangeCollor);
            for (var i = 0; i < gameObject.transform.childCount; i++)
            {
                if (gameObject.transform.GetChild(i).gameObject.name.Contains("light") || gameObject.transform.GetChild(i).gameObject.name.Contains("glow"))
                {
                    GameObject.Destroy(gameObject.transform.GetChild(i).gameObject);
                }
            }
            gameObject.transform.Find("newColor").transform.position = gameObject.transform.position;
            gameObject.transform.Find("newColor").transform.rotation = gameObject.transform.rotation;
            gameObject.transform.Find("newColor").transform.localScale = new Vector3(1f, 1f, 1f);

            GameObject prefabBolt = Instantiate(gameObject.GetComponent<BlasterBehaviour>().Bolt);
            prefabBolt.transform.position = new Vector2(1000000000000000000000f, 100000000000000000000f);
            gameObject.GetComponent<BlasterBehaviour>().Bolt = prefabBolt;
            if (r != 0 && g != 0 && b != 0)
            {
                changeBlasterColor(new Color(r, g, b));
            }
            else if (r == 0 && g == 0 && b == 0)
            {
            }
            else
            {
                changeBlasterColor(colorSync);
            }

        }
        private void changeColor()
        {
            Utils.OpenColourInputDialog(Color.white, "Pick a color", "Set blaster color", delegate (ColorfulBlaster colorfulBlaster, Color changeColor) { changeBlasterColor(changeColor); });
        }
        private void changeBlasterColor(Color color)
        {
            colorSync = color;
            r = colorSync.r;
            g = colorSync.g;
            b = colorSync.b;
            var glow = gameObject.transform.Find("newColor");
            glow.GetComponent<SpriteRenderer>().color = color;
            gameObject.GetComponent<BlasterBehaviour>().Bolt.GetComponent<BlasterboltBehaviour>().Trail.endColor = color;
            gameObject.GetComponent<BlasterBehaviour>().Bolt.GetComponent<BlasterboltBehaviour>().Trail.startColor = color;
            gameObject.transform.Find("BlasterMuzzleSmoke").gameObject.GetComponent<ParticleSystem>().startColor = color;
        }
    }
}

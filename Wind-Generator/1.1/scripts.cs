using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace Wind
{
    public class Wind
    {
        public static void Main()
        {
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Wind Generator",
                    DescriptionOverride = "Settings for wind in context menu Wind Generator.",
                    CategoryOverride = ModAPI.FindCategory("Machinery"),
                    ThumbnailOverride = ModAPI.LoadSprite("Catalog.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.AddComponent<WindEffect>();
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprite.png");
                        Instance.FixColliders();
                        Instance.GetComponent<PhysicalBehaviour>().RefreshOutline();
                        Instance.transform.localScale = new Vector3(1.93761f, 1.93761f, 1);
                        Instance.GetComponent<PhysicalBehaviour>().InitialMass = 100f;
                        Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 100f;
                        Instance.GetComponent<PhysicalBehaviour>().rigidbody.mass = 100f;
                        
                    }
                }
            );
        }
        public class WindEffect : MonoBehaviour
        {

            bool Activate;
            float forceWind = 0.5f;
            public bool shake = true;

            void Start()
            {
                gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("Enable/Disable shake", "Enable/Disable shake", "Enable/Disable shake", new UnityAction[1]
                {
                (UnityAction) (() =>
                {
                    shake = !shake;
                })
                }));
            }
            void Use()
            {
                Activate = !Activate;
            }
            void Update()
            {
                if (Activate == true)
                {
                    gameObject.GetComponent<PhysicalBehaviour>().charge = 1f;
                    foreach (GameObject gameObject in GameObject.FindObjectsOfType<GameObject>())
                    {
                        var ph = gameObject.GetComponent<PhysicalBehaviour>();
                        if (ph != null && gameObject.name != "Wind Generator")
                        {
                            var rb = gameObject.GetComponent<Rigidbody2D>();
                            if (!Global.main.Paused)
                            {
                                rb.AddForce(new Vector2(forceWind, 0));
                            }
                            
                            if (shake)
                            {
                                Global.main.camera.GetComponent<CameraShakeBehaviour>().Shake(1f, Global.main.camera.transform.position);
                            }
                        }
                    }
                }
            }
            public DialogBox dialog = (DialogBox)null;
            private void CreateContextMenuOptions()
            {
                GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("enterWind", "Change force wind", "Change force wind", () =>
                {
                    dialog = DialogBoxManager.TextEntry("Enter new force wind", "" + forceWind, new DialogButton("Apply", true, new UnityAction[1]
                    {
                    (UnityAction)(() =>
                    {
                        forceWind = float.Parse(dialog.EnteredText);
                        ModAPI.Notify("Force wind = " + forceWind);
                    })
                    }),
                    new DialogButton("Cancel", true, (UnityAction)(() => dialog.Close())));
                    ;
                }));
            }
            private void Awake() => CreateContextMenuOptions();
        }
    }
}

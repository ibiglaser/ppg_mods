using System;
using UnityEngine;
using UnityEngine.Events;
using System.Reflection;
using System.IO;

namespace Mod
{
    public class Mod
    {
        public static void OnLoad()
        {
            if (!Directory.Exists(@"Mods\\01STUDIO\\Everything Colourable"))
            {
                Directory.CreateDirectory(@"Mods\\01STUDIO\\Everything Colourable");

                DialogBox trailer = (DialogBox)null;
                DialogBox discordInvite = (DialogBox)null;
                trailer = DialogBoxManager.Dialog("Do you want to know how and where you can use the functions of this mod?", new DialogButton[]
                {
                    new DialogButton("Let's skip this", true, () =>
                    {
                        Utility.ShowDialog(discordInvite);
                    }),
                    new DialogButton("Yes <sprite=3> ", true, () =>
                    {
                        Utility.OpenLink("https://youtu.be/UHyWlMJypgo");
                        Utility.ShowDialog(discordInvite);
                    })
                });
                discordInvite = DialogBoxManager.Dialog("You can support us or go to our discord if you like our creativity.", new DialogButton[]
                {
                    new DialogButton("Join the community on Discord", false, () =>
                    {
                        Utility.OpenLink("https://discord.gg/tUvF8jmbWm");
                    }),
                    new DialogButton("Support Team 01 (Patreon analog)", false, () =>
                    {
                        Utility.OpenLink("https://boosty.to/dyadyushkadyadya");
                    }),
                    new DialogButton("Close forever", true, () => DialogBoxManager.Notification("Thanks for installing the mod. \nYours 01 Studio"))
                });
                Utility.HideDialog(discordInvite);
            }
        }
        public static void Main()
        {
            ModAPI.OnItemSpawned += (sender, obj) =>
            {
                GameObject gameObject = obj.Instance;
                if (!gameObject.GetComponent<EditableTintBehaviour>())
                {
                    gameObject.GetOrAddComponent<NewEditableTintBehaviour>();
                    if (gameObject.GetComponent<SpriteRenderer>() && !gameObject.GetComponent<FlaskBehaviour>())
                    {
                        if (!gameObject.GetComponent<SpriteRenderer>().material.name.ToLower().Contains("water"))
                        {
                            gameObject.GetComponent<SpriteRenderer>().material = ModAPI.FindMaterial("Sprites-Default");
                        }
                    }
                    if (gameObject.GetComponent<PersonBehaviour>())
                    {
                        foreach (var Limbs in gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                            Limbs.gameObject.GetOrAddComponent<NewEditableTintBehaviour>();
                        }
                    }
                    else
                    {
                        foreach (Transform child in gameObject.transform)
                        {
                            if (child.gameObject.GetComponent<SpriteRenderer>() && !child.gameObject.GetComponent<LiquidContainerController>())
                            {
                                child.gameObject.GetOrAddComponent<NewEditableTintBehaviour>();
                                if (!child.gameObject.GetComponent<SpriteRenderer>().material == ModAPI.FindMaterial("VeryBright") && !child.gameObject.GetComponent<SpriteRenderer>().material.name.ToLower().Contains("water"))
                                {
                                    child.gameObject.GetComponent<SpriteRenderer>().material = ModAPI.FindMaterial("Sprites-Default");
                                }
                            }
                        }
                    }
                }
            };
        }
    }
    public class NewEditableTintBehaviour : MonoBehaviour
    {
        public Color Tint;
        public PhysicalBehaviour phys;
        public bool firstSpawned = true;

        public void Awake() => phys = GetComponent<PhysicalBehaviour>();

        public void Update()
        {
            if (gameObject.GetComponent<BloodContainer>() && Tint != Color.white && !gameObject.GetComponent<LimbBehaviour>())
            {
                SetTrue(gameObject.GetComponent<BloodContainer>(), true);
                SetCachedComputedColour(gameObject.GetComponent<BloodContainer>(), Tint);
            }
        }

        public void SetTint(Color color)
        {
            Tint = color;
            phys.spriteRenderer.color = color;
            foreach (Transform child in transform)
            {
                if (child.gameObject.GetComponent<SpriteRenderer>() && !child.gameObject.GetComponent<LiquidContainerController>())
                {
                    child.gameObject.GetComponent<SpriteRenderer>().color = color;
                }
            }
            if (gameObject.GetComponent<BloodContainer>() && !gameObject.GetComponent<LimbBehaviour>())
            {
                SetCachedComputedColour(gameObject.GetComponent<BloodContainer>(), color);
            }
            if (gameObject.GetComponent<DisplayBehaviour>() || gameObject.GetComponent<ThermometerBehaviour>())
            {
                if (transform.Find("Text").transform.GetComponent<HologramJitter>())
                {
                    Destroy(transform.Find("Text").transform.GetComponent<HologramJitter>());
                }
                gameObject.GetComponent<DisplayBehaviour>().TextMesh.color = color;
            }
        }

        public void SetCachedComputedColour(BloodContainer bloodContainer, Color color)
        {
            var type = typeof(BloodContainer);
            var field = type.GetField("cachedComputedColour", BindingFlags.Instance | BindingFlags.NonPublic);
            field.SetValue(bloodContainer, color);
        }

        public void SetTrue(BloodContainer bloodContainer, bool trdue)
        {
            var type = typeof(BloodContainer);
            var field = type.GetField("isComputedColourCached", BindingFlags.Instance | BindingFlags.NonPublic);
            field.SetValue(bloodContainer, true);
        }

        private void Start()
        {
            phys.ContextMenuOptions.Buttons.Add(new ContextMenuButton((Func<bool>)(() => !ColorpickerDialogBehaviour.IsOpen), "setEditableTint", "Change colour", SelectionController.Main.SelectedObjects.Count == 1 ? "Change the colour of this object" : "Change the colour of this objects", new UnityAction[1]
            {
      (UnityAction) (() => Utils.OpenColourInputDialog<NewEditableTintBehaviour>(Tint, "Pick a colour", SelectionController.Main.SelectedObjects.Count == 1 ? "Set tint for selected object" : "Set tint for selected objects", (System.Action<NewEditableTintBehaviour, Color>) ((obj, c) => obj.SetTint(c))))
            }));
            if (firstSpawned)
            {
                Tint = gameObject.GetComponent<SpriteRenderer>().color;
                firstSpawned = false;
            }
            else
            {
                SetTint(Tint);
            }
        }
    }

}

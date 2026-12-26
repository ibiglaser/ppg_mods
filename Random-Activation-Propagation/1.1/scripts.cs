using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Events;

namespace RAP
{
    public class RandomActivationPropagation
    {
        public static void Main()
        {
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "R.A.P. Machine",
                    DescriptionOverride = "Randomly gives a signal when activated.\nThe standard chance(%) is 50%.\nYou can change the chance in the item interaction menu.\nR.A.P - Random Activation Propagation",
                    CategoryOverride = ModAPI.FindCategory("Machinery"),
                    ThumbnailOverride = ModAPI.LoadSprite("sprite.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var rap = Instance.GetOrAddComponent<Rap>();
                        Instance.GetComponent<PhysicalBehaviour>().ActivationPropagationDelay = -1f;
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprite.png");
                        Instance.FixColliders();
                    }
                }
            );
        }
    }
    public class Rap : MonoBehaviour
    {
        public int procent = 50;
        public void Use()
        {
            if (procent >= UnityEngine.Random.Range(1, 101))
            {
                gameObject.GetComponent<PhysicalBehaviour>().ActivationPropagationDelay = 0f;
                Act();
            }

        }
        void Act()
        {
            BroadcastMessage("IsolatedActivation", new ActivationPropagation(this, ActivationPropagation.AllChannels[0]));
            gameObject.GetComponent<PhysicalBehaviour>().ActivationPropagationDelay = -1f;
        }
        public DialogBox dialog = (DialogBox)null;
        private void CreateContextMenuOptions()
        {
            GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("enterChance", "Change Percentage of activation chance", "Change Percentage of activation chance", () =>
            {
                dialog = DialogBoxManager.TextEntry("Enter the activation chance", "Percentage of activation chance", new DialogButton("Apply", true, new UnityAction[1]
                {
                    (UnityAction)(() =>
                    {
                        procent = Int32.Parse(dialog.EnteredText);
                        ModAPI.Notify("The chance of activation is" + procent + "percent");
                    })
                }),
                new DialogButton("Cancel", true, (UnityAction)(() => dialog.Close())));
                ;
            }));
        }
        private void Awake() => CreateContextMenuOptions();
    }
}

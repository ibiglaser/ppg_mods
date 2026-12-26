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

namespace LiquidLogic
{
    public class Mod
    {

        public static void OnLoad()
        {
            if (!Directory.Exists(@"Mods\\01STUDIO\\Liquid Logic"))
            {
                Directory.CreateDirectory(@"Mods\\01STUDIO\\Liquid Logic");

                DialogBox trailer = (DialogBox)null;
                DialogBox discordInvite = (DialogBox)null;
                trailer = DialogBoxManager.Dialog("Do you want to know what incredible(no) things this mod does?", new DialogButton[]
                {
                    new DialogButton("Let's skip this", true, () =>
                    {
                        Utility.ShowDialog(discordInvite);
                    }),
                    new DialogButton("Yes <sprite=3> ", true, () =>
                    {
                        Utility.OpenLink("https://youtu.be/f0GtmzCDYxo");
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
            ModAPI.OnItemSpawned += ModAPI_OnItemSpawned;
        }

        private static void ModAPI_OnItemSpawned(object sender, UserSpawnEventArgs e)
        {
            if (e.Instance.TryGetComponent<PersonBehaviour>(out PersonBehaviour personBehaviour))
            {
                foreach (var limb in personBehaviour.Limbs)
                {
                    limb.gameObject.GetOrAddComponent<LiquidLogicLimbBehaviour>();
                }
            }
            if (e.Instance.TryGetComponent<BloodContainer>(out BloodContainer bloodContainer))
            {
                e.Instance.GetOrAddComponent<LiquidLogicBehaviour>();
            }
        }
    }
    [RequireComponent(typeof(BloodContainer))]
    [RequireComponent(typeof(PhysicalBehaviour))]
    public class LiquidLogicBehaviour : MonoBehaviour
    {
        public BloodContainer bloodContainer;
        public PhysicalBehaviour physicalBehaviour;
        public float nativeBuoyancyModifier;

        private void Start()
        {
            bloodContainer = gameObject.GetComponent<BloodContainer>();
            physicalBehaviour = gameObject.GetComponent<PhysicalBehaviour>();
            nativeBuoyancyModifier = physicalBehaviour.BuoyancyModifier;

            if (physicalBehaviour.Properties.Buoyancy == 0)
            {
                var cloneProperties = physicalBehaviour.Properties.ShallowClone();
                cloneProperties.Buoyancy = 1;
                physicalBehaviour.Properties = cloneProperties;
            }
        }
        private void Update()
        {
            physicalBehaviour.BuoyancyModifier = nativeBuoyancyModifier * (1f - bloodContainer.ScaledLiquidAmount);
        }
    }
    [RequireComponent(typeof(LimbBehaviour))]
    [RequireComponent(typeof(PhysicalBehaviour))]
    [RequireComponent(typeof(BloodContainer))]
    public class LiquidLogicLimbBehaviour : MonoBehaviour
    {
        public BloodContainer bloodContainer;
        public PhysicalBehaviour physicalBehaviour;
        public float nativeBuoyancyModifier;
        public LimbBehaviour limbBehaviour;

        private void Start()
        {
            bloodContainer = gameObject.GetComponent<BloodContainer>();
            physicalBehaviour = gameObject.GetComponent<PhysicalBehaviour>();
            nativeBuoyancyModifier = physicalBehaviour.BuoyancyModifier;
            limbBehaviour = gameObject.GetComponent<LimbBehaviour>();
        }
        private void Update()
        {
            var circulationBehaviour = (CirculationBehaviour)bloodContainer;
            physicalBehaviour.BuoyancyModifier = nativeBuoyancyModifier * (limbBehaviour.Person.OxygenLevel + limbBehaviour.SkinMaterialHandler.RottenProgress);
        }
    }
}

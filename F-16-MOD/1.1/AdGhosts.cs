using System;
using System.Reflection;
using UnityEngine;

namespace GhostAds
{
    public static class Ads
    {
        public static void ShowAd()
        {
            if (PlayerPrefs.GetInt("ghostAdsAlreadyShowedSamolet", 0) == 0)
            {

                var dialog = (DialogBox)null;
                dialog = DialogBoxManager.Dialog("-----------------------------------------------GHOST MODS x 01 STUDIO-----------------------------------------------", new DialogButton[]
                {
                    new DialogButton("Join Discord now", false, () => OpenLink("https://discord.gg/p5yvvz3Gds")),
                    new DialogButton("Order your mod in 01 STUDIO (#custom-mods)", false, () => OpenLink("https://discord.gg/tUvF8jmbWm")),
                    new DialogButton("Close", true, () => {})
                });
                PlayerPrefs.SetInt("ghostAdsAlreadyShowedSamolet", 1);
            }
        }
        public static void OpenLink(string url)
        {
            Type type = Type.GetType("UnityEngine.Application, UnityEngine.CoreModule");
            type.GetMethod("OpenURL", BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static).Invoke(null, new object[] { url });
        }
    }
}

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
using System.Linq;
using System.Globalization;
using Utility01;
using UnityEngine.Animations;
using static DoAtTimeOnce;

namespace CWires
{
    public class Mod
    {
        private static Color WiresColor = Color.white;
        private static bool ConstantEnabled = false;
        public static void OnLoad()
        {
            Utility.ModMetaCache();
            ModAPI.RegisterInput("Open Colored Wires Menu", "open_wires_menu", KeyCode.I);
            ModAPI.RegisterInput("Enable Replace Wires Color", "repl_wires_color", KeyCode.O);
        }
        public static void Main()
        {
            ModAPI.Register<WiresInputListener>();
            ModAPI.OnWireCreated += (object sender, WireBehaviour Wire) =>
            {
                if (ConstantEnabled || InputSystem.Down("repl_wires_color"))
                {
                    Wire.SetColor(WiresColor);
                }
            };
        }
        public static void OpenMenu()
        {
            if (PlayerPrefs.GetInt("CWiresAds", 0) <= 0)
            {
                DialogBoxManager.Dialog("<size=120%><align=\"center\">Colourable Wires<color=\"red\"><color=\"white\">\n<size=100%><align=\"left\">" +
                Utility.GetTranslatedString("\n\nI ask you to watch the tutorial on how to use the mod, so you quickly figure it out and also support us!\nYou can also join us on the discord server and subscribe to Patreon or Boosty", "\n\nЯ прошу вас посмотреть туториал как использовать мод, так вы быстро разберетесь, а также поддержите нас!\nТакже вы можете присоединится к нам в дискорд сервер и подписаться на Patreon или Boosty"), new DialogButton[]
                {
                    new DialogButton(Utility.GetTranslatedString("Watch tutorial", "Смотреть туториал"), false, () => Utility.OpenLink("https://youtu.be/pHbt7i-zMbY")),
                    new DialogButton(Utility.GetTranslatedString("Discord Server", "Дискорд Сервер"), false, () => Utility.OpenLink("https://discord.gg/tUvF8jmbWm")),
                    new DialogButton("Patreon / Boosty", false, () => Utility.OpenLink("https://01studio.ru/donate")),
                    new DialogButton(Utility.GetTranslatedString("Close", "Закрыть"), true, () => {PlayerPrefs.SetInt("CWiresAds", 1); Mod.OpenMenu(); })
                });
            }
            else
            {
                DialogBoxManager.Dialog("Coloured Wires Mod Settings", new DialogButton[]
                {
                    new DialogButton("Set Color", true, () =>
                    {
                        ColorpickerDialogBehaviour Instance = ColorpickerDialogBehaviour.Instance;
                        Instance.Title.text = Utility.GetTranslatedString("Set New Wires Color", "Установить новый цвет верёвок");
                        Instance.Description.text = "";
                        Instance.Open();
                        Instance.OnApply.RemoveAllListeners();
                        Instance.OnCancel.RemoveAllListeners();
                        Instance.transform.Find("Button holder/Cancel/Title").GetComponent<TextMeshProUGUI>().text = "Close";
                        Instance.OnApply.AddListener((Color) => { WiresColor = Color; });
                    }),
                    new DialogButton("Switch Always Replace", false, () =>
                    {
                        ConstantEnabled = !ConstantEnabled;
                        ModAPI.Notify("Always Replace Now " + (ConstantEnabled ? "Active" : "Disabled"));
                    }),
                    new DialogButton("Close", true)
                });
            }
        }
    }
    public class WiresInputListener : MonoBehaviour
    {
        private void Update()
        {
            if (!Global.main.UILock)
            {
                if (InputSystem.Down("open_wires_menu"))
                {
                    Mod.OpenMenu();
                }
            }
        }
    }
}

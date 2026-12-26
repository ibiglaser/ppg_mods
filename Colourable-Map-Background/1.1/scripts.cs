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
using Ad01;
using System.Linq;
using System.Globalization;
using Utility01;

namespace ColourableMapBackground
{
    public class Mod
    {
        public static void OnLoad()
        {
            Utility.ModMetaCache(ModAPI.Metadata.MetaLocation);
            Ad.ShowAd(new Ad.Settings("ColourableBackground", "https://youtu.be/8FeUJr7LAwg", true, Utility.GetTranslatedString("I suggest you watch a very short tutorial on how to work with the mod.", "Я предлагаю вам посмотреть очень краткий туториал как работать с модом."), Utility.GetTranslatedString("I will be very glad if you join our discord server, here I can help you if there are problems with the mod!\nI will also be very glad if you support me.", "Буду очень рад если вы присоединитесь к нашему дискорд серверу, здесь я смогу помочь вам если возникнут проблемы с модом!\nТакже буду очень рад, если вы поддержите меня.")));
            ModAPI.RegisterInput($"[Colourable Map Background] Toggle Colourable Background", "toggleColourableBackground", KeyCode.J);
            ModAPI.RegisterInput("[Colourable Map Background] Change Background Color", "changeBackgroundColor", KeyCode.L);
        }
        public static void Main()
        {
            ModAPI.Register<ColourableBackgroundController>();
        }
    }
    public class ColourableBackgroundController : MonoBehaviour
    {
        private SpriteRenderer spriteRenderer;
        public static Color targetColor = Color.green;
        private bool activate = false;
        private void Start()
        {
            var greenBackground = new GameObject("backgroundColourable");
            greenBackground.transform.localScale = new Vector3(100000f, 100000f, 1f);
            spriteRenderer = greenBackground.AddComponent<SpriteRenderer>();
            spriteRenderer.color = new Color(targetColor.r, targetColor.g, targetColor.b, 0);
            spriteRenderer.sortingLayerName = "Bottom";
            spriteRenderer.sortingOrder = -2;
            spriteRenderer.sprite = Utility.LoadSprite("White.png");
        }
        public void Update()
        {
            if (InputSystem.Down("toggleColourableBackground"))
            {
                Toggle();
            }
            if (InputSystem.Down("changeBackgroundColor"))
            {
                CallSettingTargetColor();
            }
        }
        private void Toggle()
        {
            activate = !activate;
            if (activate)
            {
                Task.Run(async () => await SetBackgroundColor(targetColor));
            }
            else
            {
                Task.Run(async () => await SetBackgroundColor(new Color(targetColor.r, targetColor.g, targetColor.b, 0)));
            }
        }
        public async Task SetBackgroundColor(Color color)
        {
            var currentColor = spriteRenderer.color;
            for (float t = 0; t < 1; t += 0.02f)
            {
                await Task.Delay(10);
                spriteRenderer.color = Color.Lerp(currentColor, color, t);
            }
            if (color.a > 0)
            {
                activate = true;
            }
            else
            {
                activate = false;
            }
        }
        private void CallSettingTargetColor()
        {
            ColorpickerDialogBehaviour instance = ColorpickerDialogBehaviour.Instance;
            instance.Title.text = Utility.GetTranslatedString("Set new background color", "Установить новый цвет фона");
            instance.Description.text = "";
            instance.Open(targetColor);
            instance.OnApply.RemoveAllListeners();
            instance.OnCancel.RemoveAllListeners();
            instance.OnApply.AddListener(async (color) =>
            {
                targetColor = color;
                await Task.Run(() => SetBackgroundColor(color));
            });
        }
    }
}

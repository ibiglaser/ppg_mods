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

namespace HumanSpeecher
{
    public class Mod
    {
        public static string language = "Microsoft David Desktop";
        public static MethodInfo SpeecherMethod;
        public static MethodInfo RunMethod;
        public static Type utility = typeof(Utility);
        public static void OnLoad()
        {
            Utility.ModMetaCache(ModAPI.Metadata.MetaLocation);
            var type = Assembly.Load(File.ReadAllBytes(Path.Combine(ModAPI.Metadata.MetaLocation, @"SpeechText.dll"))).GetType("SpeechText.Main");
            SpeecherMethod = type.GetMethod("Speak", BindingFlags.Public | BindingFlags.Static);
            RunMethod = type.GetMethod("StartUtility", BindingFlags.Public | BindingFlags.Static);
            Ad.ShowAd(new Ad.Settings("HumanSpeecher", "https://youtu.be/kiQ245KnErY", true, Utility.GetTranslatedString("In order to avoid possible questions, I suggest watching a short tutorial on setting up the system for this mod to work. \nOn some systems, the mod will not work at all!", "Во избежание возможных вопросов я предлагаю посмотреть краткий туториал, по настройке системы для работы данного мода. \nНа некоторых системах мод не будет работать вовсе!"), Utility.GetTranslatedString("I will be very glad if you join our discord server, here I can help you if there are problems with the mod!", "Буду очень рад если вы присоединитесь к нашему дискорд серверу, здесь я смогу помочь вам если возникнут проблемы с модом!")));
        }
        public static void Say(string words, string language)
        {
            SpeecherMethod.Invoke(null, new object[] { words, language });
        }
        public static void Main()
        {
            ModAPI.OnItemSpawned += ModAPI_OnItemSpawned;
        }

        private static void ModAPI_OnItemSpawned(object sender, UserSpawnEventArgs e)
        {
            if (e.Instance.TryGetComponent<PersonBehaviour>(out PersonBehaviour personBehaviour))
            {
                personBehaviour.Limbs[0].gameObject.GetOrAddComponent<Speecher>();
            }
        }
        public static void RunVoiceUtility()
        {
            RunMethod.Invoke(null, new object[] { $"{Utility.modPath}\\Voice Information Tool\\Speech Voices Info.exe" });
        }
    }
    [RequireComponent(typeof(RequireComponent))]
    public class Speecher : MonoBehaviour
    {
        public PhysicalBehaviour physicalBehaviour;
        private string textToSpeech = "";
        private string language = Mod.language;
        private void Start()
        {
            physicalBehaviour = gameObject.GetComponent<PhysicalBehaviour>();
            physicalBehaviour.ContextMenuOptions.Buttons.Add(new ContextMenuButton("speechVoice", "Set text to speech", "Set text to speech", () =>
            {
                Utils.OpenTextInputDialog<Speecher>(textToSpeech == "" ? "Hello" : textToSpeech, this, (s, e) => textToSpeech = e, "Set text to speech", "Enter text");
            }));
            physicalBehaviour.ContextMenuOptions.Buttons.Add(new ContextMenuButton("speechVoiceLang", "Set speech packet to speech", "Set speech packet to speech", () =>
            {
                Utils.OpenTextInputDialog<Speecher>(Mod.language, this, (s, e) =>
                {
                    Mod.language = e;
                    language = e;
                }, "Set speech packet to speech", "Enter speech packet name");
            }));
            physicalBehaviour.ContextMenuOptions.Buttons.Add(new ContextMenuButton("speechVoiceUtility", "Get installed voices", "Get installed voices", () =>
            {
                Mod.RunVoiceUtility();
            }));
        }
        private void Use()
        {
            Mod.Say(textToSpeech, language);
        }
    }
}

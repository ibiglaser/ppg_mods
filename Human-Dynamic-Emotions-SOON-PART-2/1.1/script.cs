using UnityEngine;
using System.Collections;
using System;
using UnityEngine.Events;
using System.IO;
namespace Mod
{

    public class Mod
    {
        public static void OnLoad()
        {
            if (!Directory.Exists(@"Mods\\01STUDIO\\HDE"))
            {
                Directory.CreateDirectory(@"Mods\\01STUDIO\\HDE");
                DialogBox trailer = (DialogBox)null;
                DialogBox discordInvite = (DialogBox)null;
                trailer = DialogBoxManager.Dialog("Hello my old friend, this message was created by the mod Human Dynamic Emotions\nI want to tell you the good news - the second part is coming soon\nA huge number of things have been reworked, the animation system has been completely rewritten\nAbout 13 new emotions, all sprites were redrawn. New reactions and much more!\nDo you want to know what will be in the new part?", new DialogButton[]
                {
                    new DialogButton("No", true, () =>
                    {
                        Utility.ShowDialog(discordInvite);
                    }),
                    new DialogButton("Absolutely, let's see", true, () =>
                    {
                        Utility.OpenLink("https://www.youtube.com/watch?v=zbhz_-nY2us&list=PLuuCEOD0AqN4RxUYyG9DCk-YG2LzX8Kxu");
                        Utility.ShowDialog(discordInvite);
                    })
                });
                discordInvite = DialogBoxManager.Dialog("A huge amount of time and effort was spent on the rework, you can go to our Discord community\nor support us", new DialogButton[]
                {
                    new DialogButton("Join the community on Discord", false, () =>
                    {
                        Utility.OpenLink("https://discord.gg/tUvF8jmbWm");
                    }),
                    new DialogButton("Support Team 01 (Patreon analog)", false, () =>
                    {
                        Utility.OpenLink("https://boosty.to/dyadyushkadyadya");
                    }),
                    new DialogButton("Close forever", true, () => discordInvite.Close())
                });
                Utility.HideDialog(discordInvite);
            }
        }
        public static void Main()
        {
            DynEmoties.bleeding = ModAPI.LoadTexture("sprites/bleeding.png");
            DynEmoties.bone = ModAPI.LoadTexture("sprites/bone.png");
            DynEmoties.cry = ModAPI.LoadTexture("sprites/cry.png");
            DynEmoties.cry2 = ModAPI.LoadTexture("sprites/cry2.png");
            DynEmoties.dead = ModAPI.LoadTexture("sprites/dead.png");
            DynEmoties.flesh = ModAPI.LoadTexture("sprites/flesh.png");
            DynEmoties.nope = ModAPI.LoadTexture("sprites/nope.png");
            DynEmoties.notoxygen = ModAPI.LoadTexture("sprites/notoxygen.png");
            DynEmoties.shock = ModAPI.LoadTexture("sprites/shock.png");
            DynEmoties.simply = ModAPI.LoadTexture("sprites/simply.png");
            DynEmoties.sleepy = ModAPI.LoadTexture("sprites/asleep.png");
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Dynamic Emotions Human",
                    DescriptionOverride = "Human that expresses his feeling in whatever stuff he feels",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("sprites/HumIcon.png"),
                    AfterSpawn = (Instance) =>
                    {
                        UnityEngine.Object.Destroy(Instance.GetComponent<SyringeBehaviour>());
                        Instance.GetOrAddComponent<DynEmoties>();


                    }
                }
            );
        }
    }


    public class DynEmoties : MonoBehaviour
    {

        PersonBehaviour person;
        public static Texture2D bleeding;
        public static Texture2D cry;
        public static Texture2D cry2;
        public static Texture2D dead;
        public static Texture2D flesh;
        public static Texture2D nope;
        public static Texture2D notoxygen;
        public static Texture2D shock;
        public static Texture2D simply;
        public static Texture2D bone;
        public static Texture2D sleepy;
        public LimbBehaviour limb;
        public bool painAlways = false;
        bool crying = false;
        string animNow = "null";

        protected virtual void Start()
        {
            person = gameObject.GetComponent<PersonBehaviour>();
            limb = gameObject.GetComponent<LimbBehaviour>();
        }
        public void Update()
        {
            bool live = person.IsAlive();
            if (live == true)
            {
                if (person.OxygenLevel < 0.7)
                {
                    if (animNow != "notoxy")
                    {
                        person.SetBodyTextures(notoxygen, flesh, bone, 1);
                        animNow = "notoxy";
                    }
                }
                else if (person.Consciousness < 0.8f)
                {
                    if (animNow != "sleepy")
                    {
                        person.SetBodyTextures(sleepy, flesh, bone, 1);
                        animNow = "sleepy";
                    }
                }
                else if (person.ShockLevel > 0.5f || person.PainLevel > 0.5f)
                {
                    if (!crying)
                    {
                        StartCoroutine(Plak());
                    }
                }

                else if (!person.IsTouchingFloor & (person.ActivePose.Name == "Rest" | person.ActivePose.Name == "Fetus" | person.ActivePose.Name == "Flailing"))
                {
                    if (animNow != "notoxy")
                    {
                        person.SetBodyTextures(notoxygen, flesh, bone, 1);
                        animNow = "notoxy";
                    }

                }
                else
                {
                    if (animNow != "simply")
                    {
                        person.SetBodyTextures(simply, flesh, bone, 1);
                        animNow = "simply";
                    }
                }
            }
            else
            {
                if (animNow != "dead")
                {
                    person.SetBodyTextures(dead, flesh, bone, 1);
                    animNow = "dead";
                }
                StopAllCoroutines();
            }

        }
        IEnumerator Plak()
        {
            crying = true;
            yield return new WaitForSeconds(0.2f);
            person.SetBodyTextures(cry, flesh, bone, 1);
            yield return new WaitForSeconds(0.2f);
            person.SetBodyTextures(cry2, flesh, bone, 1);
            crying = false;
        }

    }

}

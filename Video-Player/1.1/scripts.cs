using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

namespace VideoPlayerPPG
{
    public class VideoPlay
    {
        public static void Main()
        {
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Video Player",
                    DescriptionOverride = "wow.",
                    CategoryOverride = ModAPI.FindCategory("Machinery"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("VideoBox.png");
                        Instance.FixColliders();
                        Instance.AddComponent<PlayerVideoPPG>();
                        PlayerVideoPPG.box = ModAPI.LoadSprite("VideoBox.png");
                        Instance.GetComponent<PhysicalBehaviour>().InitialMass = 66600f;
                        Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 666600f;
                        Instance.GetComponent<PhysicalBehaviour>().rigidbody.mass = 66600f;
                    }
                }
            );
        }
        public class PlayerVideoPPG : MonoBehaviour
        {
            public VideoPlayer player;
            public static Sprite box;
            public TVBeh tvbeh;
            void Start()
            {

                SpriteRenderer orig = gameObject.GetComponent<SpriteRenderer>();

                var tv = new GameObject("TV");

                tv.transform.parent = gameObject.transform;
                tv.transform.rotation = gameObject.transform.rotation;
                tv.transform.position = gameObject.transform.position;
                var spriteTVRENDER = tv.AddComponent<SpriteRenderer>();
                spriteTVRENDER.sprite = box;
                spriteTVRENDER.sortingLayerName = "Foreground";
                spriteTVRENDER.sortingOrder = orig.sortingOrder + 1;
                var video = tv.AddComponent<VideoPlayer>();
                player = video;
                player.isLooping = true;
                player.frame = 100;
                player.source = VideoSource.Url;
                player.url = "https://cdn.discordapp.com/attachments/892487570812964945/948899759991701504/Untitled.mp4";
                player.Play();
                tvbeh = tv.AddComponent<TVBeh>();
                tvbeh.url = player.url;
                tvbeh.video = player;
                gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("pause", "Pause", "Pause", new UnityAction[1]
                {
                (UnityAction) (() =>
                {
                    tvbeh.Pause();
                })
                }));
            }
            public DialogBox dialog = (DialogBox)null;
            private void CreateContextMenuOptions()
            {
                GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("enterUrl", "Play URL", "Change URL", () =>
                {
                    dialog = DialogBoxManager.TextEntry("Enter URL", "URL", new DialogButton("Apply", true, new UnityAction[1]
                    {
                    (UnityAction)(() =>
                    {

                        tvbeh.url = dialog.EnteredText;
                        ModAPI.Notify("Url apply");
                        tvbeh.ApplyURL();
                        tvbeh.active = true;
                        tvbeh.video.Play();
                    })
                    }),
                    new DialogButton("Cancel", true, (UnityAction)(() => dialog.Close())));
                    ;
                }));
            }

            private void Awake() => CreateContextMenuOptions();
        }
        public class TVBeh : MonoBehaviour
        {
            public string url;
            public VideoPlayer video;
            public bool active = true;
            public bool pause = false;
            public bool worldPause = Global.main.Paused;
            void Use()
            {
                active = !active;
                switch (active)
                {
                    case true:
                        video.Play();
                        break;
                    case false:
                        video.Stop();
                        break;
                }
            }
            public void ApplyURL()
            {
                video.url = url;
            }
            public void Pause()
            {
                pause = !pause;
                switch (pause)
                {
                    case true:
                        video.Pause();
                        break;
                    case false:
                        video.Play();
                        break;
                }
            }
            void Update()
            {
                worldPause = Global.main.Paused;
                if (worldPause == false & active == true & pause == false)
                {
                    video.playbackSpeed = Time.timeScale;
                    video.Play();
                }
                if (worldPause == true || pause == true)
                {
                    video.Pause();
                }
            }
        }
    }
}

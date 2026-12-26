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


namespace SoftZooi
{
    public class Mod
    {
        public static GameObject zooi;
        public static GameObject zooiShot;
        public static Sprite[] sprites;
        public static void OnLoad()
        {
            Utility.ModMetaCache();
            sprites = new Sprite[5];
            for (int i = 0; i < 5; i++)
            {
                sprites[i] = Utility.LoadSprite("Sprites/" + i + ".png");
            }
            LoadUnity2D();
            var bundle = AssetBundleExtractor.LoadFromFile(Utility.modPath + "\\Bundle\\zooi");
            var bundle2 = AssetBundleExtractor.LoadFromFile(Utility.modPath + "\\Bundle\\zooishot");
            zooi = AssetBundleExtractor.LoadFromBundle<GameObject>(bundle, "zooiHD");
            zooiShot = AssetBundleExtractor.LoadFromBundle<GameObject>(bundle2, "zooiShot");
            zooiShot.GetOrAddComponent<DeleteAfterTime>().Life = 5f;
            zooiShot.transform.GetChild(2).gameObject.GetOrAddComponent<AudioSourceTimeScaleBehaviour>();
            zooiShot.transform.localScale = zooiShot.transform.localScale / 4;
            foreach (var ps in zooiShot.GetComponentsInChildren<ParticleSystem>())
            {
                var colModule = ps.collision;
                colModule.collidesWith = LayerMask.GetMask(new string[] { "Bounds" });
            }
            zooi.layer = 9;
            var bounceSfx = ModAPI.LoadSound("bounce.wav");
            var bounceSfx2 = ModAPI.LoadSound("bounce2.mp3");
            var zooiProperties = UnityEngine.Object.Instantiate(ModAPI.FindPhysicalProperties("Bowling pin"));
            zooiProperties.SoftImpact = new AudioClip[] { bounceSfx2 };
            zooiProperties.HardImpact = new AudioClip[] { bounceSfx2 };
            zooiProperties.StabSound = new AudioClip[] { bounceSfx };
            zooiProperties.Softness = 1;
            zooiProperties.ShotImpact = zooiShot;
            for (int i = 0; i < 5; i++)
            {
                var bone = zooi.transform.GetChild(i);
                bone.gameObject.AddComponent<SpriteRenderer>();
                bone.gameObject.layer = 9;
                var bonePhys = bone.gameObject.GetOrAddComponent<PhysicalBehaviour>();
                bonePhys.HasOutline = false;
                bonePhys.ShowOutline = false;
                bonePhys.Properties = zooiProperties;
                bonePhys.SpawnSpawnParticles = false;
                bonePhys.DisplayBloodDecals = false;
                bonePhys.OverrideShotSounds = Array.Empty<AudioClip>();
                bonePhys.OverrideImpactSounds = Array.Empty<AudioClip>();
            }
        }
        public static void LoadUnity2D()
        {
            var director = Type.GetType("System.IO.Directory, mscorlib");
            string[] files = (string[])director.GetMethod("GetFiles", new[] { typeof(string) }).Invoke(null, new object[] { Utility.modPath + "\\Unity2D" });
            foreach (var file in files)
            {
                Debug.Log(file);
                AssHelper.Load(file);
            }
        }
        public static void Main()
        {
            ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
                NameOverride = "Soft zooi",
                DescriptionOverride = "Extremely soft and enjoyable! :)\n(For all weirdos: don't even think about shooting at zooi).",
                CategoryOverride = ModAPI.FindSpawnable("Human").Category,
                NameToOrderByOverride = "!Ultra+Cuty=Soft_Zooooi",
                ThumbnailOverride = Utility.LoadSprite("Sprites/4.png"),
                AfterSpawn = (Instance) =>
                {
                    zooiSerializator zooiSerializator = Instance.GetOrAddComponent<zooiSerializator>();
                    var zooiObject = UnityEngine.Object.Instantiate(zooi);
                    zooiObject.transform.position = Instance.transform.position;
                    zooiObject.transform.SetParent(Instance.transform);
                    foreach (Component Component in Instance.GetComponents<Component>())
                    {
                        var type = Component.GetType();
                        if (type != typeof(zooiSerializator) && type != typeof(ObjectSerialisationHelper) && type != typeof(Transform))
                        {
                            try
                            {
                                UnityEngine.Object.Destroy(Component);
                            }
                            catch
                            {
                                ModAPI.Notify(type.ToString() + "Dont WANT to be dead");
                            }
                        }
                    }
                    zooiSerializator.Springs = zooiObject.GetComponentsInChildren<SpringJoint2D>();
                    foreach (PhysicalBehaviour physicalBehaviour in zooiObject.GetComponentsInChildren(typeof(PhysicalBehaviour)))
                    {
                        Utility.InvokeAfterDelay(0, () => physicalBehaviour.gameObject.GetOrAddComponent<AudioSourceTimeScaleBehaviour>());
                        physicalBehaviour.Disintegratable = false;
                        physicalBehaviour.TrueInitialMass = physicalBehaviour.rigidbody.mass * 25;
                    }
                    PhysicalBehaviour Phys = zooiObject.transform.GetChild(4).GetComponent<PhysicalBehaviour>();
                    Phys.ContextMenuOptions.Buttons.Add(new ContextMenuButton("CHZ0OIX", "Change Frequency", "Change Joints Frequency", () =>
                    {
                        if (!DialogBox.IsAnyDialogboxOpen && !Global.ActiveUiBlock)
                        {
                            DialogBox dialog = null;
                            dialog = DialogBoxManager.TextEntry("Change Joints Frequency", $"Currently Frequency => {zooiSerializator.Springs[0].frequency}", new DialogButton[]
                            {
                                new DialogButton("Apply", true, () =>
                                {
                                    if (float.TryParse(dialog.EnteredText, out float newfrequency))
                                    {
                                        zooiSerializator.frequency = newfrequency;
                                        foreach (SpringJoint2D SpringJoint2D in zooiSerializator.Springs)
                                        {
                                            SpringJoint2D.frequency = newfrequency;
                                        }
                                    }
                                }),
                                new DialogButton("Cancel", true)
                            });
                        }
                    }));
                    Phys.ContextMenuOptions.Buttons.Add(new ContextMenuButton("CHZ0OI", "Change DampingRatio", "Change Joints DampingRatio", () =>
                    {
                        if (!DialogBox.IsAnyDialogboxOpen && !Global.ActiveUiBlock)
                        {
                            DialogBox dialog = null;
                            dialog = DialogBoxManager.TextEntry("Change Joints DampingRatio", $"Currently DampingRatio => {zooiSerializator.Springs[0].dampingRatio}", new DialogButton[]
                            {
                                new DialogButton("Apply", true, () =>
                                {
                                    if (float.TryParse(dialog.EnteredText, out float newdampingRatio))
                                    {
                                        zooiSerializator.dampingRatio = newdampingRatio;
                                        foreach (SpringJoint2D SpringJoint2D in zooiSerializator.Springs)
                                        {
                                            SpringJoint2D.dampingRatio = newdampingRatio;
                                        }
                                    }
                                }),
                                new DialogButton("Cancel", true)
                            });
                        }
                    }));
                    Instance.NoChildCollide();
                    Utility.InvokeAfterDelay(0, () => Instance.GetOrAddComponent<SerialiseInstructions>().OriginalSpawnableAsset = ModAPI.FindSpawnable("Soft zooi"));
                    if (!Instance.GetComponent<ObjectSerialisationHelper>())
                    {
                        foreach (PhysicalBehaviour physicalBehaviour in zooiObject.GetComponentsInChildren(typeof(PhysicalBehaviour)))
                        {
                            Instance.AddComponent<ObjectSerialisationHelper>().Object = physicalBehaviour.gameObject;
                        }
                    }
                    UndoControllerBehaviour.RegisterAction(new ObjectCreationAction(Instance, "Soft zooi"));
                }
            });
            Utility.InvokeAfterDelay(0, () =>
            {
                var animatedImage = Utility.GetItemButtonBehaviour(ModAPI.FindSpawnable("Soft zooi")).gameObject.AddComponent<AnimatedImage>();
                animatedImage.Sprites = sprites;
                animatedImage.TimeFrame = 0.02f;
            });
        }
    }
    public class zooiSerializator : MonoBehaviour
    {
        public SpringJoint2D[] Springs;
        public float frequency = 4;
        public float dampingRatio = 0.7f;
        private void Start()
        {
            Utility.InvokeAfterDelay(0, () =>
            {
                foreach (SpringJoint2D SpringJoint2D in Springs)
                {
                    SpringJoint2D.frequency = frequency;
                    SpringJoint2D.dampingRatio = dampingRatio;
                }
            });
        }
    }
}

using UnityEngine;
using System.Collections;
using System;
using UnityEngine.Events;
using System.Reflection;
using System.Collections.Generic;
using System.IO;
using Ad01;
using Utility01;

namespace HDE2
{
    public class Mod
    {
        public static void OnLoad()
        {
            if (!Ad.IsFolderExists(@"Mods\\01STUDIO\\HDE2"))
            {
                Ad.ShowAd(new Ad.Settings("HDE2", "https://www.youtube.com/watch?v=8we7vhy-H9E", true, "We have prepared a trailer for this long-awaited mod. Would you like to take a look? I think you'll like it.", "The first part of the mod was created by me when I was just starting to understand modding. The mod has been completely rewritten, redrawn, modified, optimized.\nI want to say thank you to everyone who worked on this mod. I also want to inform you that the mod can cause lags in weak computers, but for this I have provided an outcome.\nIn the folder People Playground/Mods/01STUDIO/HDE2/settings.json you can change the cycle time.\nThe larger it is, the less frequently the emotion will be updated, the fewer operations your computer will perform.\n\nAll this is explained in the trailer, so you can watch it by finding it on the channel."));
                Ad.CreateFolder(@"Mods\\01STUDIO\\HDE2");
                ModAPI.SerialiseJSON(new Settings(0.7f), "01STUDIO/HDE2/settings.json");
            }
        }

        public static void Main()
        {
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Human Dynamic Emotions 2",
                    DescriptionOverride = "Human that expresses his feeling in whatever stuff he feels",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("sprites/HumIcon.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var comp = Instance.GetOrAddComponent<DynamicEmotions>();
                        for (var i = 0; i < 12; i++)
                        {
                            comp.texturesEmotions.Add(new List<Sprite>());
                        }
                        comp.texturesEmotions[0].Add(ModAPI.LoadSprite("Sprites/NoEyes/1.png"));
                        comp.texturesEmotions[1].Add(ModAPI.LoadSprite("Sprites/Cry/1.png"));
                        comp.texturesEmotions[1].Add(ModAPI.LoadSprite("Sprites/Cry/2.png"));
                        comp.texturesEmotions[1].Add(ModAPI.LoadSprite("Sprites/Cry/3.png"));
                        comp.texturesEmotions[1].Add(ModAPI.LoadSprite("Sprites/Cry/4.png"));
                        comp.texturesEmotions[1].Add(ModAPI.LoadSprite("Sprites/Cry/5.png"));
                        comp.texturesEmotions[1].Add(ModAPI.LoadSprite("Sprites/Cry/6.png"));
                        comp.texturesEmotions[2].Add(ModAPI.LoadSprite("Sprites/OpenMouth/1.png"));
                        comp.texturesEmotions[3].Add(ModAPI.LoadSprite("Sprites/Simply/1.png"));
                        comp.texturesEmotions[4].Add(ModAPI.LoadSprite("Sprites/Sweating/1.png"));
                        comp.texturesEmotions[4].Add(ModAPI.LoadSprite("Sprites/Sweating/2.png"));
                        comp.texturesEmotions[4].Add(ModAPI.LoadSprite("Sprites/Sweating/3.png"));
                        comp.texturesEmotions[4].Add(ModAPI.LoadSprite("Sprites/Sweating/4.png"));
                        comp.texturesEmotions[5].Add(ModAPI.LoadSprite("Sprites/BloodMouth/1.png"));
                        comp.texturesEmotions[5].Add(ModAPI.LoadSprite("Sprites/BloodMouth/2.png"));
                        comp.texturesEmotions[5].Add(ModAPI.LoadSprite("Sprites/BloodMouth/3.png"));
                        comp.texturesEmotions[5].Add(ModAPI.LoadSprite("Sprites/BloodMouth/4.png"));
                        comp.texturesEmotions[6].Add(ModAPI.LoadSprite("Sprites/UnderWater/1.png"));
                        comp.texturesEmotions[7].Add(ModAPI.LoadSprite("Sprites/Zombie/1.png"));
                        comp.texturesEmotions[8].Add(ModAPI.LoadSprite("Sprites/Turned/1.png"));
                        comp.texturesEmotions[9].Add(ModAPI.LoadSprite("Sprites/LowBlood/1.png"));
                        comp.texturesEmotions[10].Add(ModAPI.LoadSprite("Sprites/Dead/1.png"));
                        comp.texturesEmotions[11].Add(ModAPI.LoadSprite("Sprites/Hysteria/1.png"));
                        comp.texturesEmotions[11].Add(ModAPI.LoadSprite("Sprites/Hysteria/2.png"));
                        comp.texturesEmotions[11].Add(ModAPI.LoadSprite("Sprites/Hysteria/3.png"));
                        comp.texturesEmotions[11].Add(ModAPI.LoadSprite("Sprites/Hysteria/4.png"));
                        comp.texturesEmotions[11].Add(ModAPI.LoadSprite("Sprites/Hysteria/5.png"));
                        comp.texturesEmotions[11].Add(ModAPI.LoadSprite("Sprites/Hysteria/6.png"));
                        comp.someSprites = new Sprite[] { ModAPI.LoadSprite("Sprites/damageTex.png"), ModAPI.LoadSprite("Sprites/flashTex.png"), ModAPI.LoadSprite("Sprites/boneTex.png") };
                    }
                }
            );
        }
        public class DynamicEmotions : MonoBehaviour
        {
            public List<List<Sprite>> texturesEmotions = new List<List<Sprite>>();
            public Sprite[] someSprites;
            private PersonBehaviour personBehaviour;
            private Coroutine currentCorunite;
            private DragTool dragTool;
            public RaycastHit2D ray;
            public CirculationBehaviour circulationBehaviour;
            public LimbBehaviour headLimb;
            public LimbBehaviour upperBodyLimb;
            public LimbBehaviour middleBodyLimb;
            public SpriteRenderer headRenderer;
            public float updateDelay;
            public bool oldWay = false;
            enum Emotions
            {
                NoEyes,
                Crying,
                OpenMouth,
                Simply,
                Sweating,
                BloodMouth,
                UnderWater,
                Zombie,
                Turned,
                LowBlood,
                Dead,
                Hysteria
            }
            private Emotions currentEmotion = Emotions.Simply;
            private void Start()
            {
                headRenderer = gameObject.transform.Find("Head").gameObject.GetComponent<SpriteRenderer>();
                updateDelay = ModAPI.DeserialiseJSON<Settings>("01STUDIO/HDE2/settings.json").updateDelay;
                dragTool = GameObject.FindObjectOfType<DragTool>();
                personBehaviour = gameObject.GetComponent<PersonBehaviour>();
                headLimb = personBehaviour.Limbs[0];
                upperBodyLimb = personBehaviour.Limbs[1];
                middleBodyLimb = personBehaviour.Limbs[2];
                circulationBehaviour = headLimb.CirculationBehaviour;
                StartCoroutine(UpdateCustom(updateDelay));
            }
            private IEnumerator UpdateCustom(float delay)
            {
                yield return new WaitForSeconds(delay);
                CyclUpdateEmotion();
                StartCoroutine(UpdateCustom(delay));
            }
            private void CyclUpdateEmotion()
            {
                if (personBehaviour.IsAlive())
                {
                    if (headLimb.IsZombie)
                    {
                        SetEmotion(Emotions.Zombie);
                    }
                    else if (headLimb.CirculationBehaviour.BloodFlow < 0.6f && (headLimb.CirculationBehaviour.BloodFlow + 0.2f) < 0.6f)
                    {
                        SetEmotion(Emotions.LowBlood);
                    }
                    else if (personBehaviour.OxygenLevel < 0.3f)
                    {
                        SetEmotion(Emotions.OpenMouth);
                    }
                    else if (headLimb.PhysicalBehaviour.IsUnderWater)
                    {
                        SetEmotion(Emotions.UnderWater);
                    }
                    else if (personBehaviour.Consciousness < 0.8f || headLimb.Numbness > 0.5f)
                    {
                        SetEmotion(Emotions.NoEyes);
                    }
                    else if (AttemptOpenUncharted())
                    {
                        SetEmotion(Emotions.Turned);
                    }
                    else if (HasBleeding(new LimbBehaviour[] { upperBodyLimb, middleBodyLimb }))
                    {
                        SetEmotion(Emotions.Hysteria, 0.2f);
                    }
                    else if (personBehaviour.ShockLevel > 0.5f || personBehaviour.PainLevel > 0.5f)
                    {
                        SetEmotion(Emotions.Crying);
                    }
                    else if (personBehaviour.ActivePose.Name == "Flailing" && GetTotalAirTime() > 8f)
                    {
                        SetEmotion(Emotions.Hysteria, 0.2f);
                    }
                    else if (!personBehaviour.IsTouchingFloor)
                    {
                        SetEmotion(Emotions.OpenMouth);
                    }
                    else if (dragTool.ActiveSingleSelected != null && dragTool.ActiveSingleSelected.transform.root == gameObject.transform)
                    {
                        SetEmotion(Emotions.OpenMouth);
                    }
                    else if (headLimb.InternalTemperature > 37f)
                    {
                        SetEmotion(Emotions.Sweating, 4);
                    }
                    else if (HoldingHeaveObject())
                    {
                        SetEmotion(Emotions.Sweating);
                    }
                    else if (InBottomAbyss())
                    {
                        SetEmotion(Emotions.Sweating);
                    }
                    else if (InDragToolFireArm())
                    {
                        try
                        {
                            ray = Physics2D.Raycast(dragTool.ActiveSingleSelected.transform.position, dragTool.ActiveSingleSelected.gameObject.transform.TransformDirection(dragTool.ActiveSingleSelected.gameObject.transform.localScale.x < 0 ? Vector3.left : Vector3.right), 3f);
                            if (ray.collider.gameObject.transform.root.gameObject.GetComponent<DynamicEmotions>() == this && !InHandsWeapon())
                            {
                                try
                                {
                                    if (ray.collider.gameObject.GetComponent<LimbBehaviour>().RoughClassification == LimbBehaviour.BodyPart.Head && ray.collider.gameObject.transform.root == gameObject.transform && !IsGameObjectInHands(dragTool.ActiveSingleSelected.gameObject))
                                    {
                                        SetEmotion(Emotions.Sweating);
                                    }
                                    else if (!IsGameObjectInHands(dragTool.ActiveSingleSelected.gameObject))
                                    {
                                        personBehaviour.AdrenalineLevel = 1;
                                    }
                                }
                                catch
                                {
                                    SetEmotion(70 < UnityEngine.Random.Range(0, personBehaviour.Heartbeat) ? Emotions.NoEyes : Emotions.Simply);
                                }
                            }
                            else
                            {
                                SetEmotion(70 < UnityEngine.Random.Range(0, personBehaviour.Heartbeat) ? Emotions.NoEyes : Emotions.Simply);
                            }
                        }
                        catch
                        {
                            SetEmotion(70 < UnityEngine.Random.Range(0, personBehaviour.Heartbeat) ? Emotions.NoEyes : Emotions.Simply);
                        }
                    }
                    else if (InKillZone(new LimbBehaviour[] { headLimb }, true))
                    {
                        SetEmotion(Emotions.Sweating, 1);
                    }
                    else
                    {
                        SetEmotion(70 < UnityEngine.Random.Range(0, personBehaviour.Heartbeat) ? Emotions.NoEyes : Emotions.Simply);
                    }
                }
                else
                {
                    SetEmotion(Emotions.Dead);
                }
            }
            private float GetTotalAirTime()
            {
                var type = typeof(PersonBehaviour);
                var field = type.GetField("totalAirtime", BindingFlags.Instance | BindingFlags.NonPublic);
                return (float)field.GetValue(personBehaviour);
            }
            private bool InBottomAbyss()
            {
                if (MapLoaderBehaviour.CurrentMap == MapRegistry.GetMap("cce24b21-779f-44e4-a4f5-9cc5c3fc6b18") && headLimb.transform.position.y < -1300)
                {
                    return true;
                }
                return false;
            }
            private bool InDragToolFireArm()
            {
                try
                {
                    if (dragTool.ActiveSingleSelected != null && ModAPI.FindSpawnable(dragTool.ActiveSingleSelected.gameObject.transform.root.gameObject.name).Category == ModAPI.FindCategory("Firearms"))
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                catch
                {
                    return false;
                }
            }
            private bool AttemptOpenUncharted()
            {
                try
                {
                    if (GameObject.FindObjectOfType<WhOpening>() != null || GameObject.FindObjectOfType<wh>() != null)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                catch
                {
                    return false;
                }
            }
            private bool HoldingHeaveObject()
            {
                try
                {
                    foreach (var gripObject in GetGripObjects())
                    {
                        if (gripObject.GetComponent<Rigidbody2D>().mass > 1.5f)
                        {
                            return true;
                        }
                    }
                    return false;
                }
                catch
                {
                    return false;
                }
            }
            private List<GripBehaviour> GetGripBehaviours()
            {
                try
                {
                    List<GripBehaviour> gripBehaviours = new List<GripBehaviour>();
                    gripBehaviours.Add(gameObject.transform.Find("FrontArm/LowerArmFront").gameObject.GetComponent<GripBehaviour>());
                    gripBehaviours.Add(gameObject.transform.Find("BackArm/LowerArm").gameObject.GetComponent<GripBehaviour>());
                    return gripBehaviours;
                }
                catch
                {
                    return null;
                }
            }
            private bool InHandsWeapon()
            {
                try
                {
                    foreach (var gripObject in GetGripObjects())
                    {
                        try
                        {
                            if (ModAPI.FindSpawnable(gripObject.name).Category = ModAPI.FindCategory("Firearms"))
                            {
                                return true;
                            }
                        }
                        catch
                        {
                            continue;
                        }
                    }
                }
                catch
                {
                    return false;
                }
                return false;
            }
            private List<GameObject> GetGripObjects()
            {
                List<GameObject> gripObjects = new List<GameObject>();
                try
                {
                    foreach (var gripBeh in GetGripBehaviours())
                    {
                        if (!gripBeh.GetComponent<LimbBehaviour>().IsDismembered)
                        {
                            try
                            {
                                gripObjects.Add(gripBeh.CurrentlyHolding.gameObject);
                            }
                            catch { }
                        }
                    }
                }
                catch { }
                return gripObjects;
            }
            private bool InKillZone(LimbBehaviour[] limbBehaviours, bool checkingObjectRetention = false)
            {
                try
                {
                    ExplosiveBehaviour[] explosiveBehaviours = GameObject.FindObjectsOfType<ExplosiveBehaviour>();
                    foreach (var explosiveBehaviour in explosiveBehaviours)
                    {
                        Collider2D[] colliders = Physics2D.OverlapCircleAll(explosiveBehaviour.transform.position, explosiveBehaviour.Range);
                        foreach (var limb in limbBehaviours)
                        {
                            foreach (var collider in colliders)
                            {
                                if (collider.gameObject == limb.gameObject)
                                {
                                    if (checkingObjectRetention)
                                    {
                                        if (explosiveBehaviour.gameObject == dragTool.ActiveSingleSelected.gameObject)
                                        {
                                            return true;
                                        }
                                        else
                                        {
                                            return false;
                                        }
                                    }
                                    else
                                    {
                                        return true;
                                    }
                                }
                            }
                        }
                    }
                    return false;
                }
                catch
                {
                    return false;
                }
            }
            private bool HasBleeding(LimbBehaviour[] limbBehaviours)
            {
                foreach (var limb in limbBehaviours)
                {
                    if (limb.CirculationBehaviour.BleedingRate > 0.9f || limb.CirculationBehaviour.InternalBleedingIntensity > 0.9f)
                    {
                        return true;
                    }
                }
                return false;
            }
            private void SetEmotion(Emotions emotion, float frameDelayInSecondsAnimation = 1f)
            {
                if (currentEmotion != emotion)
                {
                    StopAllCoroutines();
                    currentEmotion = emotion;
                    currentCorunite = StartCoroutine(SetAnimation(emotion, frameDelayInSecondsAnimation));
                }
            }
            private bool IsGameObjectInHands(GameObject obj)
            {
                try
                {
                    if (GetGripObjects().Contains(obj))
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                catch
                {
                    return false;
                }
            }
            private IEnumerator SetAnimation(Emotions emotion, float frameDelayInSeconds = 1f)
            {
                foreach (var sprite in GetTextures(emotion))
                {
                    if (oldWay)
                    {
                        headRenderer.sprite = sprite;
                    }
                    else
                    {
                        headRenderer.ChangeSpecificLimbSprite(sprite, someSprites[1], someSprites[2], someSprites[0]);
                    }
                    yield return new WaitForSeconds(frameDelayInSeconds);
                }
                if (currentEmotion == emotion)
                {
                    StartCoroutine(SetAnimation(currentEmotion, frameDelayInSeconds));
                }
                currentCorunite = null;
            }
            private List<Sprite> GetTextures(Emotions emotion)
            {
                switch (emotion)
                {
                    case Emotions.NoEyes: return texturesEmotions[0];
                    case Emotions.Crying: return texturesEmotions[1];
                    case Emotions.OpenMouth: return texturesEmotions[2];
                    case Emotions.Simply: return texturesEmotions[3];
                    case Emotions.Sweating: return texturesEmotions[4];
                    case Emotions.BloodMouth: return texturesEmotions[5];
                    case Emotions.UnderWater: return texturesEmotions[6];
                    case Emotions.Zombie: return texturesEmotions[7];
                    case Emotions.Turned: return texturesEmotions[8];
                    case Emotions.LowBlood: return texturesEmotions[9];
                    case Emotions.Dead: return texturesEmotions[10];
                    case Emotions.Hysteria: return texturesEmotions[11];
                }
                return null;
            }
        }
    }
    public struct Settings
    {
        public float updateDelay;
        public Settings(float updateDelay)
        {
            this.updateDelay = updateDelay;
        }
    }
}

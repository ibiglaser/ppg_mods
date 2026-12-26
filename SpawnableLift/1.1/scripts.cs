using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Events;
using System.Linq;
using UnityEngine.SceneManagement;

namespace SpawnableLift
{
    public class SpawnableLift
    {
        public static void OnLoad()
        {
            foreach (ModMetaData mod in ModLoader.LoadedMods)
            {
                if (mod.Name == "SpawnableLift")
                {
                    try
                    {
                        GameObject Subsctructure = MapRegistry.GetAllMaps().ElementAt(13).Prefab;
                        var b = Subsctructure.transform.FindChild("Lift Cabin").gameObject;
                        if (b == null)
                        {
                            mod.Active = false;
                            mod.HasErrors = true;
                            mod.Errors = "THE MOD ONLY WORKS WITH VERSION 1.23 INSTALL THE BETA VERSION IN THE STEAM SETTINGS";
                            foreach (ModEntryBehaviour mods in UnityEngine.Object.FindObjectsOfType<ModEntryBehaviour>())
                            {
                                if (mods.ModMeta.Name == "SpawnableLift")
                                {
                                    GameObject.Destroy(mods.RecompileButton);
                                }
                            }
                        }
                    }
                    catch (System.NullReferenceException)
                    {
                        mod.Active = false;
                        mod.HasErrors = true;
                        mod.Errors = "THE MOD ONLY WORKS WITH VERSION 1.23 INSTALL THE BETA VERSION IN THE STEAM SETTINGS";
                        foreach (ModEntryBehaviour mods in UnityEngine.Object.FindObjectsOfType<ModEntryBehaviour>())
                        {
                            if (mods.ModMeta.Name == "SpawnableLift")
                            {
                                GameObject.Destroy(mods.RecompileButton);
                            }
                        }
                    }
                }
            }
        }
        public static void Main()
        {
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Spawnable Lift",
                    DescriptionOverride = "Lift from Substructure Map",
                    CategoryOverride = ModAPI.FindCategory("Machinery"),
                    ThumbnailOverride = ModAPI.LoadSprite("sprite.png"),
                    AfterSpawn = (Instance) =>
                    {
                        try
                        {
                            var a = Resources.Load<Map>("Maps/Substructure/Lift Cabin");
                            GameObject Subsctructure = MapRegistry.GetAllMaps().ElementAt(13).Prefab;
                            var b = Subsctructure.transform.FindChild("Lift Cabin").gameObject;
                            var transformPos = Instance.transform.position;
                            var lift = GameObject.Instantiate(b);
                            lift.transform.position = transformPos;
                            GameObject.Destroy(Instance);
                            var slider = lift.GetComponent<SliderJoint2D>();
                            var crep = ModAPI.CreatePhysicalObject("crep", null);
                            crep.transform.position = lift.transform.position;

                            crep.transform.position = new Vector3(crep.transform.position.x, crep.transform.position.y, crep.transform.position.z);
                            crep.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezeAll;
                            slider.connectedBody = crep.GetComponent<Rigidbody2D>();
                            slider.connectedAnchor = new Vector2(0f, 0f);
                            slider.anchor = new Vector2(0f, 2.2f);
                            lift.GetComponent<PhysicalBehaviour>().Deletable = true;
                        }
                        catch (System.NullReferenceException)
                        {
                            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("error.png");
                            Instance.FixColliders();
                        }
                    }
                }
            );
        }
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Runtime.ExceptionServices;
using System.Security.Permissions;
using UnityEngine;
using UnityEngine.Events;


namespace Mod
{
    public class Mod
    {

        public static void Main()
        {
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Normal Sized Gun"),
                    NameOverride = "Inverse Teleportation",
                    DescriptionOverride = "Open inverse teleportation.",
                    CategoryOverride = ModAPI.FindCategory("Machinery"),
                    ThumbnailOverride = ModAPI.LoadSprite("sprite.png"),
                    AfterSpawn = (Instance) =>
                    {
                        UnityEngine.GameObject.Instantiate<GameObject>(Instance);
                        var b = Instance.AddComponent<ep>();

                        UnityEngine.GameObject.Instantiate<GameObject>(b.ToSpawn.Prefab, Instance.transform.position, Quaternion.identity);
                    }
                }
            );
        }
    }
}

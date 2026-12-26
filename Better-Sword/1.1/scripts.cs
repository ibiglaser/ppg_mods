using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Threading.Tasks;
using System.Linq;
using System.Reflection;
using Utility01;

namespace BetterSword
{
    public class Mod
    {
        public static void OnLoad()
        {
            Utility.ModMetaCache();
            var newProperties = ScriptableObject.Instantiate(ModAPI.FindSpawnable("Sword").Prefab.GetComponent<PhysicalBehaviour>().Properties);
            newProperties.Sharp = false;
            betterSword = newProperties;
        }
        public static PhysicalProperties betterSword;
        public static void Main()
        {
            ModAPI.Register(new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Sword"),
                NameOverride = "Better Sword",
                DescriptionOverride = "Now it's a real sword",
                CategoryOverride = ModAPI.FindCategory("Melee"),
                ThumbnailOverride = ModAPI.LoadSprite("sword.png"),
                AfterSpawn = (Instance) =>
                {
                    var needCollider = Instance.GetComponents<BoxCollider2D>()[0];
                    var slicer = Instance.GetOrAddComponent<BladeSharp>();
                    slicer.SharpCollider = needCollider;
                    slicer.PhysicalBehaviour = Instance.GetComponent<PhysicalBehaviour>();
                    slicer.PhysicalBehaviour.Properties = betterSword;
                }
            });
        }
    }
}

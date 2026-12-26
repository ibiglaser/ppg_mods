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

namespace AdamJensen
{
    public class Mod
    {
        public static void OnLoad()
        {
            Utility.ModMetaCache();
        }
        public static void Main()
        {
            ModAPI.Register(new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Human"),
                NameOverride = "Adam Jensen",
                DescriptionOverride = "Just reskin. Can toggle goggles on activate head.",
                CategoryOverride = ModAPI.FindSpawnable("Human").Category,
                ThumbnailOverride = ModAPI.LoadSprite("t1.png"),
                AfterSpawn = (Instance) =>
                {
                    var person = Instance.GetComponent<PersonBehaviour>();
                    person.SetBodyTextures(ModAPI.LoadTexture("Sprites/skin layer.png"));
                    var lb = person.Limbs[(int)Utility.LimbIdFromName.LowerBody].PhysicalBehaviour.CreateBurnableSpriteObject(ModAPI.LoadSprite("Sprites/lower body.png"));
                    lb.sortingLayerName = person.Limbs[(int)Utility.LimbIdFromName.UpperLegFront].SkinMaterialHandler.renderer.sortingLayerName;
                    lb.sortingOrder = person.Limbs[(int)Utility.LimbIdFromName.UpperLegFront].SkinMaterialHandler.renderer.sortingOrder + 1;
                    lb.transform.localPosition = new Vector3(0f, 0.02f, 0);
                    person.Limbs[(int)Utility.LimbIdFromName.UpperBody].PhysicalBehaviour.CreateBurnableSpriteObject(ModAPI.LoadSprite("Sprites/upper body.png"));
                    var goggles = person.Limbs[(int)Utility.LimbIdFromName.Head].PhysicalBehaviour.CreateBurnableSpriteObject(ModAPI.LoadSprite("Sprites/ochki.png"));
                    person.Limbs[(int)Utility.LimbIdFromName.Head].PhysicalBehaviour.CreateBurnableSpriteObject(ModAPI.LoadSprite("Sprites/hat.png"));
                    person.Limbs[0].gameObject.GetOrAddComponent<Goggles>().spriteRenderer = goggles;
                }
            });
        }
        public class Goggles : MonoBehaviour
        {
            public SpriteRenderer spriteRenderer;
            public bool Activated = false;
            private void Use()
            {
                Activated = !Activated;
                Refresh();
            }
            private void Refresh()
            {
                spriteRenderer.enabled = Activated;
            }
            private void Start()
            {
                Refresh();
            }
        }
    }
}

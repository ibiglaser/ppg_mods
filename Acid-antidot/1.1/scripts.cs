using UnityEngine;
using System.Collections;

namespace Mod
{
    public class Mod
    {
        public static void Main()
        {
            ModAPI.RegisterLiquid(Antidot.ID, new Antidot());
            ModAPI.Register(
                 new Modification()
                 {
                     OriginalItem = ModAPI.FindSpawnable("Acid Syringe"),
                     NameOverride = "Antidot to acid",
                     DescriptionOverride = "Remove all acid in limbs human.",
                     CategoryOverride = ModAPI.FindCategory("Biohazard"),
                     ThumbnailOverride = ModAPI.LoadSprite("ThumbItem.jpg"),
                     AfterSpawn = (Instance) =>
                     {
                         UnityEngine.Object.Destroy(Instance.GetComponent<SyringeBehaviour>());
                         Instance.GetOrAddComponent<AntidotSyringe>();
                     }
                 }
             );
        }
        public class AntidotSyringe : SyringeBehaviour
        {
            public override string GetLiquidID() => Antidot.ID;
        }
    }
}

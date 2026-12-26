using UnityEngine;
namespace Mod
{
    public class Antidot : Liquid
    {
        public const string ID = "Antidot acid";

        public Antidot()
        {
            Color = Color.red;
        }

        public override void OnEnterLimb(LimbBehaviour limb)
        {
            limb.CirculationBehaviour.RemoveLiquid(Liquid.GetLiquid("ACID"), limb.CirculationBehaviour.GetAmount(GetLiquid("ACID")));
            limb.CirculationBehaviour.RemoveLiquid(Liquid.GetLiquid("GORSE BLOOD"), limb.CirculationBehaviour.GetAmount(GetLiquid("GORSE BLOOD")));
        }
        public override void OnUpdate(BloodContainer container) { }
        public override void OnEnterContainer(BloodContainer container) { }
        public override void OnExitContainer(BloodContainer container) { }
    }
}

using UnityEngine;

namespace Mod
{
    public class Mod
    {
        public static void Main()
        {
            const string RedID = "R";
            ModAPI.RegisterLiquid(RedID, new Red());
            const string GreenID = "G";
            ModAPI.RegisterLiquid(GreenID, new Green());
            const string BlueID = "B";
            ModAPI.RegisterLiquid(BlueID, new Blue());
            const string BlackID = "D";
            ModAPI.RegisterLiquid(BlueID, new Black());

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Blood Flask"),
                    NameOverride = "Red Flask",
                    NameToOrderByOverride ="RGB",
                    DescriptionOverride = "<b>Red colored flask</b> \n P.S - Mix it to the other colors to get more variable shades",
                    CategoryOverride = ModAPI.FindCategory("Biohazard"),
                    ThumbnailOverride = ModAPI.LoadSprite("Red.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<FlaskBehaviour>().StartLiquid = new BloodContainer.SerialisableDistribution
                        {
                            LiquidID = RedID,
                            Amount = 2.8f
                        };
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Blood Flask"),
                    NameOverride = "Green Flask",
                    NameToOrderByOverride = "RGB",
                    DescriptionOverride = "<b>Green colored flask</b> \n P.S - Mix it to the other colors to get more variable shades",
                    CategoryOverride = ModAPI.FindCategory("Biohazard"),
                    ThumbnailOverride = ModAPI.LoadSprite("Green.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<FlaskBehaviour>().StartLiquid = new BloodContainer.SerialisableDistribution
                        {
                            LiquidID = GreenID,
                            Amount = 2.8f
                        };
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Blood Flask"),
                    NameOverride = "Blue Flask",
                    NameToOrderByOverride = "RGB",
                    DescriptionOverride = "<b>Blue colored flask</b> \n P.S - Mix it to the other colors to get more variable shades",
                    CategoryOverride = ModAPI.FindCategory("Biohazard"),
                    ThumbnailOverride = ModAPI.LoadSprite("Blue.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<FlaskBehaviour>().StartLiquid = new BloodContainer.SerialisableDistribution
                        {
                            LiquidID = BlueID,
                            Amount = 2.8f
                        };
                    }
                }
            );
        }
    }

    public class Black : Liquid
    {
        public Black()
        {
            Color = new Color(0f, 0f, 0.1f);
        }

        public override void OnEnterContainer(BloodContainer container)
        {

        }

        public override void OnEnterLimb(LimbBehaviour limb)
        {

        }

        public override void OnUpdate(BloodContainer container)
        {

        }

        public override void OnExitContainer(BloodContainer container)
        {

        }
    }
    public class Green : Liquid
    {
        public Green()
        {
            Color = new Color(0f, 1f, 0f);
        }

        public override void OnEnterContainer(BloodContainer container)
        {

        }

        public override void OnEnterLimb(LimbBehaviour limb)
        {

        }

        public override void OnUpdate(BloodContainer container)
        {

        }

        public override void OnExitContainer(BloodContainer container)
        {

        }
    }
    public class Red : Liquid
    {
        public Red()
        {
            Color = new Color(1f, 0f, 0f);
        }

        public override void OnEnterContainer(BloodContainer container)
        {

        }

        public override void OnEnterLimb(LimbBehaviour limb)
        {

        }

        public override void OnUpdate(BloodContainer container)
        {

        }

        public override void OnExitContainer(BloodContainer container)
        {

        }
    }
    public class Blue : Liquid
    {
        public Blue()
        {
            Color = new Color(0f, 0f, 1f);
        }

        public override void OnEnterContainer(BloodContainer container)
        {

        }

        public override void OnEnterLimb(LimbBehaviour limb)
        {

        }

        public override void OnUpdate(BloodContainer container)
        {

        }

        public override void OnExitContainer(BloodContainer container)
        {

        }
    }
}

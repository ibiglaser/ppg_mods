namespace Mod
{
    public class Debris
    {
        public static void Main()
        {
            if (ModAPI.FindSpawnable("Crossbow Bolt").Prefab.GetComponent<DebrisComponent>() == null)
            {
                ModAPI.FindSpawnable("Crossbow Bolt").Prefab.AddComponent<DebrisComponent>();
                ModAPI.FindSpawnable("Crystal").Prefab.AddComponent<DebrisComponent>();
            }
        }
    }
}

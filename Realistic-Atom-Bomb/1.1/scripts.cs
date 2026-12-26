using UnityEngine;

namespace Realistic
{
    public class Atom
    {
        public static GameObject atomPrefab;

        public static void Main()
        {
            ModAPI.OnItemSpawned += (sender, args) =>
            {
                if (args.Instance.GetComponent<AtomBombBehaviour>() != null)
                {
                    AtomBombBehaviour componentAtomBomb = args.Instance.GetComponent<AtomBombBehaviour>();
                    atomPrefab = componentAtomBomb.ExplosionPrefab;
                    args.Instance.AddComponent<RealisticAtomBomb>();
                }
            };
            var ds = ModAPI.FindSpawnable("RGlzY29yZA==");
            if (ds == null)
            {
                ModAPI.Register(
                    new Modification()
                    {
                        OriginalItem = ModAPI.FindSpawnable("Rod"),
                        NameOverride = "RGlzY29yZA==",
                        DescriptionOverride = "bmVlZCBhIEh1bWFu",
                        CategoryOverride = ModAPI.FindCategory("Entities"),
                        ThumbnailOverride = ModAPI.LoadSprite("discordQR.jpg"),
                        AfterSpawn = (Instance) =>
                        {
                            var f = ModAPI.LoadSound("f.wav");
                            foreach (GameObject gameObject in UnityEngine.Object.FindObjectsOfType<GameObject>())
                            {
                                if (gameObject.name == "Human")
                                {
                                    var g = gameObject.AddComponent<AudioSource>();
                                    g.clip = f;
                                    g.Play();
                                }
                            }
                            GameObject.Destroy(Instance);
                        }
                    }
                );
            }
            var yt = ModAPI.FindSpawnable("WW91dHViZQ==");
            if (yt == null)
            {
                ModAPI.Register(
                    new Modification()
                    {
                        OriginalItem = ModAPI.FindSpawnable("Rod"),
                        NameOverride = "WW91dHViZQ==",
                        DescriptionOverride = "",
                        CategoryOverride = ModAPI.FindCategory("Entities"),
                        ThumbnailOverride = ModAPI.LoadSprite("youtubeQR.jpg"),
                        AfterSpawn = (Instance) =>
                        {
                            GameObject.Destroy(Instance);
                        }
                    }
                );
            }
        }

    }
    public class RealisticAtomBomb : MonoBehaviour
    {

        public AtomBombBehaviour atomBombBeh;

        void Update()
        {
            if (gameObject.GetComponent<PhysicalBehaviour>().Temperature > 300)
            {
                atomBombBeh.Use(new ActivationPropagation());
            }
        }
        void Start()
        {
            atomBombBeh = gameObject.GetComponent<AtomBombBehaviour>();
        }
        public virtual void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.GetContact(0).normalImpulse > 200)
            {
                atomBombBeh.Use(new ActivationPropagation());
            }
        }
    }
}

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
namespace GONC
{
    public class Mod
    {
        public static void Main()
        {
            ModAPI.OnItemSpawned += ModAPI_OnItemSpawned;
        }

        private static void ModAPI_OnItemSpawned(object sender, UserSpawnEventArgs e)
        {
            if (e.Instance.TryGetComponent(out PhysicalBehaviour physicalBehaviour))
            {
                physicalBehaviour.gameObject.GetOrAddComponent<ObjectNoCollide>();
            }
            foreach (var phys in e.Instance.GetComponentsInChildren<PhysicalBehaviour>())
            {
                phys.gameObject.GetOrAddComponent<ObjectNoCollide>();
            }
        }
    }
    [SkipSerialisation]
    public class ObjectNoCollide : MonoBehaviour, Messages.IOnGripped, Messages.IOnDrop
    {
        public Transform root;
        private GripBehaviour[] gripBehaviours;
        private List<Collider2D> ignored = new List<Collider2D>();
        public void OnCollisionEnter2D(Collision2D collision2D)
        {
            if (root != null)
            {
                gripBehaviours = root.gameObject.GetComponentsInChildren<GripBehaviour>().ToArray();
                if (gripBehaviours.Length > 0)
                {
                    var currentlyHoldings = gripBehaviours.Select(a => a.CurrentlyHolding);
                    var filterCurrentlyHolding = currentlyHoldings.Where(a => a != null);
                    if (filterCurrentlyHolding.Select(a => a.gameObject).Contains(collision2D.gameObject))
                    {
                        foreach (var collider in gameObject.GetComponents<Collider2D>())
                        {
                            Physics2D.IgnoreCollision(collider, collision2D.collider, true);
                        }
                        foreach (var collider in gameObject.GetComponentsInChildren<Collider2D>())
                        {
                            Physics2D.IgnoreCollision(collider, collision2D.collider, true);
                        }
                        ignored.Add(collision2D.collider);
                    }
                    if (root.gameObject.GetComponentsInChildren<Collider2D>().Contains(collision2D.collider))
                    {
                        Physics2D.IgnoreCollision(collision2D.otherCollider, collision2D.collider, true);
                        ignored.Add(collision2D.collider);
                    }
                }
            }
        }
        public void OnDrop(GripBehaviour formerGripper)
        {
            root = null;
            for (int i = 0; i < ignored.Count; i++)
            {
                if (ignored[i] != null)
                {
                    foreach (var collider in gameObject.GetComponents<Collider2D>())
                    {
                        Physics2D.IgnoreCollision(gameObject.GetComponent<Collider2D>(), ignored[i], false);
                    }
                    foreach (var collider in gameObject.GetComponentsInChildren<Collider2D>())
                    {
                        Physics2D.IgnoreCollision(gameObject.GetComponent<Collider2D>(), ignored[i], false);
                    }
                }
            }
            ignored.Clear();
        }
        public void OnGripped(GripBehaviour gripper)
        {
            root = gripper.PhysicalBehaviour.transform.root;
        }
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using Unity;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Reflection;

namespace Mod
{

    public class Mod
    {
        public static void Main()
        {
            ModAPI.OnItemSpawned += ModAPI_OnItemSpawned;
        }

        private static void ModAPI_OnItemSpawned(object sender, UserSpawnEventArgs e)
        {
            if (e.Instance.TryGetComponent<PersonBehaviour>(out PersonBehaviour personBehaviour))
            {
                foreach (var limb in personBehaviour.Limbs)
                {
                    if (limb.RoughClassification == LimbBehaviour.BodyPart.Arms && limb.gameObject.GetComponent<BetterArmToucherHuman>() == null)
                    {
                        limb.gameObject.GetOrAddComponent<BetterArmToucherHuman>();
                    }
                }
            }
        }
    }
    public class BetterArmToucherHuman : MonoBehaviour
    {
        public DragTool dragTool;
        public HingeJoint2D hingeJoint;
        public bool joined;
        public bool recoil;
        public Collider2D connectedCollider;
        public bool dropOnDeath;
        public Preferences preferences = null;
        public PersonBehaviour personBehaviour;
        private void Awake()
        {
            personBehaviour = gameObject.GetComponent<LimbBehaviour>().Person;
            dragTool = GameObject.FindObjectOfType<DragTool>();
            dropOnDeath = true;
        }
        private void Start()
        {
            hingeJoint = null;
            joined = false;
            recoil = false;
            connectedCollider = null;
        }
        private void Update()
        {
            joined = hingeJoint == null ? false : true;
            if (!personBehaviour.IsAlive() && dropOnDeath)
            {
                Drop();
            }
            if (connectedCollider == null)
            {
                Drop();
            }
        }
        private void Use()
        {
            Drop();
        }
        private void Drop()
        {
            if (joined)
            {
                UnityEngine.Object.Destroy(hingeJoint);
                if (connectedCollider != null)
                {
                    Physics2D.IgnoreCollision(gameObject.GetComponent<Collider2D>(), connectedCollider, false);
                }
				recoil = true;
                StartCoroutine(Recoil());
            }
        }
        public IEnumerator Recoil()
        {
            yield return new WaitForSeconds(1);
            recoil = false;
        }
        private void OnCollisionEnter2D(Collision2D collision2D)
        {
            if (InputSystem.Held("activateDirect") && !gameObject.GetComponent<GripBehaviour>().isHolding && !recoil && dragTool.ActiveSingleSelected.gameObject == gameObject)
            {
                if ( joined == false && collision2D.gameObject.transform.root != gameObject.transform.root)
                {
                    joined = true;
                    if (hingeJoint == null)
                    {
                        hingeJoint = gameObject.AddComponent<HingeJoint2D>();
                        hingeJoint.connectedBody = collision2D.rigidbody;
                        var point = transform.InverseTransformPoint(collision2D.contacts[0].point);
                        hingeJoint.anchor = point;
                        hingeJoint.connectedAnchor = point;
                        connectedCollider = collision2D.collider;
                        Physics2D.IgnoreCollision(gameObject.GetComponent<Collider2D>(), connectedCollider, true);
                    }
                }
            }
        }
    }
}

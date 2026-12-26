using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

namespace Attachments01
{
    #region AttachmentLogic
    public class AttachmentAttribute : MonoBehaviour
    {
        public string attributeName;
        private bool attached;
        public LimbClassification limbClassification;
        public Vector2 offsetPosition;
        public Vector3 offsetRotation;
        public Vector2 scale;
        public PersonBehaviour personBehaviour;
        public FixedJoint2D fixedJoint;
        public Vector2 connectedAnchor;
        private PhysicalBehaviour physicalBehaviour;
        public enum LimbClassification
        {
            NoLimb,
            Head,
            UpperBody,
            MiddleBody,
            LowerBody,
            UpperArm,
            LowerArm,
            Foot
        }
        private void Start()
        {
            physicalBehaviour = gameObject.GetComponent<PhysicalBehaviour>();
            physicalBehaviour.ContextMenuOptions.Buttons.Add(new ContextMenuButton(() => attached, "detachAttribute", "Detach " + attributeName, "Detach " + attributeName, () =>
            {
                Detach();
            }));
            AttachemntsUtils.attachmentAttributes.Add(this);
            physicalBehaviour.HoldingPositions = new Vector3[] { };
            OnInitialized();
        }
        public virtual void OnInitialized()
        {
        }
        private void OnCollisionEnter2D(Collision2D collision)
        {

            if (!collision.gameObject.IsAlreadyAttached())
            {
                if (collision.gameObject.TryGetComponent<LimbBehaviour>(out LimbBehaviour limb))
                {
                    if (limb.GetLimbClassification() == limbClassification)
                    {
                        if (!attached)
                        {
                            personBehaviour = limb.Person;
                            Attach(collision.rigidbody);
                        }
                        else
                        {
                            SelfEffect(collision);
                        }
                    }
                }
            }
        }
        private void SwitchCollision(PersonBehaviour person, bool enable = false)
        {
            foreach (var limb in personBehaviour.Limbs)
            {
                Physics2D.IgnoreCollision(limb.Collider, gameObject.GetComponent<Collider2D>(), !enable);
            }
            foreach (var attachmentAttribute in AttachemntsUtils.attachmentAttributes)
            {
                Physics2D.IgnoreCollision(attachmentAttribute.gameObject.GetComponent<Collider2D>(), gameObject.GetComponent<Collider2D>(), !enable);
            }
        }
        private void Attach(Rigidbody2D rigidbody)
        {
            SwitchCollision(personBehaviour);
            var mapScale = rigidbody.transform.root.localScale * scale * rigidbody.transform.localScale;
            gameObject.transform.position = new Vector3(rigidbody.transform.position.x + offsetPosition.x * mapScale.x, rigidbody.transform.position.y + offsetPosition.y * mapScale.y);
            var rotation = gameObject.transform.rotation;
            var rotationScale = rigidbody.transform.root.localScale.x >= 0 ? 1 : 3;
            rotation.eulerAngles = new Vector3(rigidbody.transform.rotation.eulerAngles.x + offsetRotation.x, rigidbody.transform.rotation.eulerAngles.y + offsetRotation.y, rigidbody.transform.rotation.eulerAngles.z + offsetRotation.z * rotationScale);
            gameObject.transform.rotation = rotation;
            gameObject.transform.localScale = new Vector3(mapScale.x, mapScale.y, 1);
            fixedJoint = gameObject.AddComponent<FixedJoint2D>();
            fixedJoint.connectedBody = rigidbody;
            if (connectedAnchor != new Vector2(0, 0))
            {
                fixedJoint.autoConfigureConnectedAnchor = false;
                fixedJoint.connectedAnchor = connectedAnchor ;
            }
            attached = true;
            var spriteRenderers = gameObject.transform.root.GetComponentsInChildren<SpriteRenderer>().ToList();
            spriteRenderers.Add(gameObject.GetComponent<SpriteRenderer>());
            foreach (var spriteRenderer in spriteRenderers)
            {
                var rigidBodyRenderer = rigidbody.gameObject.GetComponent<SpriteRenderer>();
                spriteRenderer.sortingLayerName = rigidBodyRenderer.sortingLayerName;
                spriteRenderer.sortingOrder = rigidBodyRenderer.sortingOrder + 1;
            }
            if (gameObject.TryGetComponent<SortingGroup>(out SortingGroup sortingGroup))
            {
                var spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
                sortingGroup.sortingLayerName = spriteRenderer.sortingLayerName;
                sortingGroup.sortingOrder = spriteRenderer.sortingOrder;
            }
            OnAttach();
        }
        public virtual void SelfEffect(Collision2D collision2D)
        {
        }
        public virtual void OnAttach()
        {
        }
        public virtual void OnDetach()
        {
        }
        public void Detach()
        {
            OnDetach();
            if (fixedJoint != null)
            {
                UnityEngine.Object.Destroy(fixedJoint);
                Task.Run(async () =>
                {
                    await Task.Delay(1000);
                    if (personBehaviour != null)
                    {
                        SwitchCollision(personBehaviour, true);
                    }
                    personBehaviour = null;
                    attached = false;
                });
            }
            fixedJoint = null;
        }
        private void OnDestroy()
        {
            Detach();
            AttachemntsUtils.attachmentAttributes.Remove(this);
        }
    }
    public static class AttachemntsUtils
    {
        public static List<AttachmentAttribute> attachmentAttributes = new List<AttachmentAttribute>();
        public static bool IsAlreadyAttached(this GameObject attachment)
        {
            bool attached = false;
            foreach (var attachmentAttribute in attachmentAttributes)
            {
                if (attachmentAttribute.fixedJoint != null)
                {
                    if (attachmentAttribute.fixedJoint.connectedBody.gameObject == attachment)
                    {
                        attached = true;
                    }
                }
            }
            return attached;
        }
        public static AttachmentAttribute.LimbClassification GetLimbClassification(this LimbBehaviour limbBehaviour)
        {
            var limbName = limbBehaviour.name;
            if (limbName.Contains("Head"))
            {
                return AttachmentAttribute.LimbClassification.Head;
            }
            else if (limbName.Contains("UpperBody"))
            {
                return AttachmentAttribute.LimbClassification.UpperBody;
            }
            else if (limbName.Contains("MiddleBody"))
            {
                return AttachmentAttribute.LimbClassification.MiddleBody;
            }
            else if (limbName.Contains("LowerBody"))
            {
                return AttachmentAttribute.LimbClassification.LowerBody;
            }
            else if (limbName.Contains("UpperArm"))
            {
                return AttachmentAttribute.LimbClassification.UpperArm;
            }
            else if (limbName.Contains("LowerArm"))
            {
                return AttachmentAttribute.LimbClassification.LowerArm;
            }
            else if (limbName.Contains("Foot"))
            {
                return AttachmentAttribute.LimbClassification.Foot;
            }
            else
            {
                return AttachmentAttribute.LimbClassification.NoLimb;
            }
        }
    }
    #endregion
}

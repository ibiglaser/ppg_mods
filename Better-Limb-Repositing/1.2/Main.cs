using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#pragma warning disable CS0618
namespace BetterLimbRepositing
{
    public class Mod
    {
        public const string SettingsKeyId = "BetterLimbRepositing_Settings";
        public const string CatalogItemName = "Better Limb Repositing";
        private const string PromoPrefKey = "BetterLimbRepositing_PromoShown";
        private const string DiscordUrl = "https://discord.gg/tUvF8jmbWm";
        private const string YoutubeUrl = "https://www.youtube.com/@STUDIO-01";

        public static bool Enabled = true;
        public static bool IkChainFollow = true;
        public static bool StopOnPause = true;
        public static bool RespectJointLimits = true;
        public static bool RememberJointPositions = true;
        public static bool ResetPivotOnUnpause = false;

        private static DialogBox settingsDialog;
        private static DialogBox promoDialog;

        public static void OnLoad()
        {
            if (!InputSystem.Has(SettingsKeyId))
            {
                ModAPI.RegisterInput("Better Limb Repositing: Settings", SettingsKeyId, KeyCode.L);
            }
        }
        public static void Main()
        {
            ModAPI.OnItemSpawned += OnItemSpawned;

            Sprite thumb = ModAPI.LoadSprite("SettingsThumb.png", 1f, false);
            if (thumb == null)
            {
                thumb = ModAPI.LoadSprite("Thumb.png", 1f, false);
            }

            ModAPI.Register(new SpawnableModification
            {
                OriginalItem = ModAPI.FindSpawnable("Rod"),
                NameOverride = CatalogItemName,
                DescriptionOverride = "Open Better Limb Repositing settings",
                CategoryOverride = ModAPI.FindCategory("Entities"),
                ThumbnailOverride = thumb,
                NameToOrderByOverride = "zzz_BetterLimbRepositing",
                AfterSpawn = obj =>
                {
                    UnityEngine.Object.Destroy(obj);
                    OpenSettings();
                }
            });

            ModAPI.Register<PauseDragHook>();
            ModAPI.Register<LimbPoser>();
        }
        private static void OnItemSpawned(object sender, UserSpawnEventArgs args)
        {
            if (args.Instance == null)
            {
                return;
            }
            if (LimbPoser.Instance != null)
            {
                LimbPoser.Instance.QueueCapture(args.Instance);
            }
            else
            {
                JointCache.CaptureAll(args.Instance);
            }
        }

        public static void ToggleSettings()
        {
            if (promoDialog != null)
            {
                promoDialog.Close();
                promoDialog = null;
                return;
            }
            if (settingsDialog != null)
            {
                CloseSettings();
            }
            else if (!DialogBox.IsAnyDialogboxOpen)
            {
                OpenSettings();
            }
        }
        public static void CloseSettings()
        {
            if (settingsDialog == null)
            {
                return;
            }
            settingsDialog.Close();
            settingsDialog = null;
        }
        public static void OpenSettings()
        {
            if (PlayerPrefs.GetInt(PromoPrefKey, 0) == 0)
            {
                OpenPromo();
                return;
            }
            CloseSettings();

            string keyText = InputSystem.Has(SettingsKeyId) ? InputSystem.GetDisplayText(SettingsKeyId) : "L";
            string header = $"Better Limb Repositing\n<size=65%><color=#999999>[{keyText}] Menu  -  Shift+RMB Pivot  -  Double-Click Select All</color></size>";

            settingsDialog = DialogBoxManager.Dialog(header, new DialogButton[0]);
            settingsDialog.SetWidth(1500f);
            settingsDialog.SetHeight(760f);
            settingsDialog.DialogButtonHolder.gameObject.SetActive(false);

            settingsDialog.TextMesh.fontSize *= 1.5f;
            settingsDialog.TextMesh.alignment = TextAlignmentOptions.Center;

            VerticalLayoutGroup dialogLayout = settingsDialog.GetComponent<VerticalLayoutGroup>();
            dialogLayout.padding = new RectOffset(44, 44, 28, 32);
            dialogLayout.spacing = 18f;
            dialogLayout.childControlHeight = true;
            dialogLayout.childForceExpandHeight = false;

            LayoutElement titleLayout = settingsDialog.TextMesh.gameObject.GetOrAddComponent<LayoutElement>();
            titleLayout.preferredHeight = 110f;
            titleLayout.flexibleHeight = 0f;

            GameObject rows = new GameObject("SettingsRows", typeof(RectTransform));
            rows.transform.SetParent(settingsDialog.transform, false);

            VerticalLayoutGroup rowsLayout = rows.AddComponent<VerticalLayoutGroup>();
            rowsLayout.spacing = 12f;
            rowsLayout.childAlignment = TextAnchor.MiddleCenter;
            rowsLayout.childControlWidth = true;
            rowsLayout.childControlHeight = true;
            rowsLayout.childForceExpandWidth = true;
            rowsLayout.childForceExpandHeight = true;

            LayoutElement rowsSize = rows.AddComponent<LayoutElement>();
            rowsSize.flexibleHeight = 1f;
            rowsSize.minHeight = 440f;

            AddSettingRow(rows.transform, "Mod Enabled", () => Enabled, () =>
            {
                Enabled = !Enabled;
                JointCache.CaptureAll();
                if (LimbPoser.Instance == null)
                {
                    return;
                }
                if (!Enabled)
                {
                    LimbPoser.Instance.DisableNow();
                }
                else if (RememberJointPositions)
                {
                    LimbPoser.Instance.SnapAllToJoints();
                }
            });
            AddSettingRow(rows.transform, "Limb Follow", () => IkChainFollow, () =>
            {
                IkChainFollow = !IkChainFollow;
                if (LimbPoser.Instance != null)
                {
                    LimbPoser.Instance.EndSession();
                }
            });
            AddSettingRow(rows.transform, "Stop Movement on Pause", () => StopOnPause, () =>
            {
                StopOnPause = !StopOnPause;
            });
            AddSettingRow(rows.transform, "Respect Joint Limits", () => RespectJointLimits, () =>
            {
                RespectJointLimits = !RespectJointLimits;
            });
            AddSettingRow(rows.transform, "Remember Joint Positions", () => RememberJointPositions, () =>
            {
                RememberJointPositions = !RememberJointPositions;
                JointCache.CaptureAll();
                if (RememberJointPositions && Enabled && LimbPoser.Instance != null)
                {
                    LimbPoser.Instance.SnapAllToJoints();
                }
            });
            AddSettingRow(rows.transform, "Reset Pivot on Unpause", () => ResetPivotOnUnpause, () =>
            {
                ResetPivotOnUnpause = !ResetPivotOnUnpause;
            });

            GameObject closeBtnObj = UnityEngine.Object.Instantiate(settingsDialog.DialogButtonPrefab, settingsDialog.transform);
            LayoutElement closeSize = closeBtnObj.GetOrAddComponent<LayoutElement>();
            closeSize.minHeight = 72f;
            closeSize.preferredHeight = 72f;
            closeSize.flexibleHeight = 0f;

            Button closeBtn = closeBtnObj.GetComponent<Button>();
            closeBtn.onClick.AddListener(CloseSettings);
            TextMeshProUGUI closeText = closeBtnObj.GetComponentInChildren<TextMeshProUGUI>();
            closeText.fontSize = 38f;
            closeText.text = "Close";
        }
        private static void AddSettingRow(Transform parent, string label, Func<bool> getValue, Action toggleValue)
        {
            GameObject row = new GameObject("Row", typeof(RectTransform));
            row.transform.SetParent(parent, false);

            HorizontalLayoutGroup rowLayout = row.AddComponent<HorizontalLayoutGroup>();
            rowLayout.spacing = 24f;
            rowLayout.childAlignment = TextAnchor.MiddleLeft;
            rowLayout.childControlWidth = true;
            rowLayout.childControlHeight = true;
            rowLayout.childForceExpandWidth = false;
            rowLayout.childForceExpandHeight = true;

            GameObject lblObj = new GameObject("Label", typeof(RectTransform));
            lblObj.transform.SetParent(row.transform, false);

            TextMeshProUGUI lbl = lblObj.AddComponent<TextMeshProUGUI>();
            lbl.font = settingsDialog.TextMesh.font;
            lbl.fontSharedMaterial = settingsDialog.TextMesh.fontSharedMaterial;
            lbl.fontSize = 38f;
            lbl.color = Color.white;
            lbl.alignment = TextAlignmentOptions.MidlineLeft;
            lbl.enableWordWrapping = false;
            lbl.text = label;

            LayoutElement lblSize = lblObj.AddComponent<LayoutElement>();
            lblSize.flexibleWidth = 1f;
            lblSize.minHeight = 60f;

            GameObject btnObj = UnityEngine.Object.Instantiate(settingsDialog.DialogButtonPrefab, row.transform);
            LayoutElement btnSize = btnObj.GetOrAddComponent<LayoutElement>();
            btnSize.minWidth = 340f;
            btnSize.preferredWidth = 340f;
            btnSize.flexibleWidth = 0f;
            btnSize.minHeight = 60f;
            btnSize.preferredHeight = 60f;

            Button btn = btnObj.GetComponent<Button>();
            TextMeshProUGUI btnText = btnObj.GetComponentInChildren<TextMeshProUGUI>();
            btnText.fontSize = 36f;
            btnText.text = getValue() ? "<color=#55dd66>ON</color>" : "<color=#ee5555>OFF</color>";
            btn.onClick.AddListener(() =>
            {
                toggleValue();
                bool enabled = getValue();
                btnText.text = enabled ? "<color=#55dd66>ON</color>" : "<color=#ee5555>OFF</color>";
                ModAPI.Notify($"{label}: {(enabled ? "ON" : "OFF")}");
            });
        }
        private static void OpenPromo()
        {
            PlayerPrefs.SetInt(PromoPrefKey, 1);
            PlayerPrefs.Save();

            string message = "<size=130%>Better Limb Repositing</size>\n<color=#AAAAAA>Made by 01 Studio</color>\n\nFollow us on Discord and YouTube for more mods and updates!";
            promoDialog = DialogBoxManager.Dialog(
                message,
                new DialogButton("<color=#8891EA>Discord</color>", true, () =>
                {
                    promoDialog = null;
                    Utils.OpenURL(DiscordUrl);
                    OpenSettings();
                }),
                new DialogButton("<color=#FF5555>YouTube</color>", true, () =>
                {
                    promoDialog = null;
                    Utils.OpenURL(YoutubeUrl);
                    OpenSettings();
                }),
                new DialogButton("Close", true, () =>
                {
                    promoDialog = null;
                    OpenSettings();
                })
            );
            promoDialog.SetWidth(860f);
            promoDialog.SetHeight(320f);
        }
    }

    [SkipSerialisation]
    public class JointCache : MonoBehaviour
    {
        private struct SavedJoint
        {
            public Rigidbody2D ConnectedBody;
            public Vector2 Anchor;
            public Vector2 ConnectedAnchor;
            public float RefDiff;
            public float RefAngle;
            public bool Flipped;
            public bool AutoConfigure;
            public bool Locked;
        }

        private readonly Dictionary<HingeJoint2D, SavedJoint> savedJoints = new Dictionary<HingeJoint2D, SavedJoint>();

        public static void CaptureAll(GameObject root = null)
        {
            PersonBehaviour[] people = root != null
                ? root.GetComponentsInChildren<PersonBehaviour>(true)
                : UnityEngine.Object.FindObjectsOfType<PersonBehaviour>();
            foreach (PersonBehaviour person in people)
            {
                person.gameObject.GetOrAddComponent<JointCache>().Capture(person);
            }
        }

        public void Capture(PersonBehaviour person)
        {
            if (person == null || person.Limbs == null)
            {
                return;
            }
            bool flipped = person.transform.lossyScale.x < 0;

            foreach (LimbBehaviour limb in person.Limbs)
            {
                if (limb == null || !limb.HasJoint || limb.Joint == null || limb.Joint.connectedBody == null)
                {
                    continue;
                }

                HingeJoint2D joint = limb.Joint;
                bool hasSaved = savedJoints.TryGetValue(joint, out SavedJoint info) && info.ConnectedBody == joint.connectedBody;
                if (hasSaved)
                {
                    bool anchorChanged = (joint.anchor - info.Anchor).sqrMagnitude > 0.0001f;
                    bool lockedConnectedChanged = info.Locked && (joint.connectedAnchor - info.ConnectedAnchor).sqrMagnitude > 0.0001f;
                    if (anchorChanged || lockedConnectedChanged)
                    {
                        hasSaved = false;
                    }
                }
                if (!hasSaved)
                {
                    PoseSkeleton.ReadBasis(joint.connectedBody.transform, out float parentAngle, out _, out _);
                    PoseSkeleton.ReadBasis(joint.transform, out float childAngle, out _, out _);
                    info = new SavedJoint
                    {
                        ConnectedBody = joint.connectedBody,
                        Anchor = joint.anchor,
                        ConnectedAnchor = joint.connectedAnchor,
                        RefDiff = Mathf.DeltaAngle(parentAngle, childAngle),
                        RefAngle = joint.jointAngle,
                        Flipped = flipped,
                        AutoConfigure = joint.autoConfigureConnectedAnchor,
                        Locked = false
                    };
                }
                else if (info.Flipped != flipped)
                {
                    info.Flipped = flipped;
                    info.RefDiff = -info.RefDiff;
                    info.RefAngle = -info.RefAngle;
                }

                if (Mod.Enabled && Mod.RememberJointPositions)
                {
                    joint.autoConfigureConnectedAnchor = false;
                    joint.anchor = info.Anchor;
                    joint.connectedAnchor = info.ConnectedAnchor;
                    info.Locked = true;
                }
                else
                {
                    joint.autoConfigureConnectedAnchor = info.AutoConfigure;
                    info.Locked = false;
                }
                savedJoints[joint] = info;
            }
        }
        public bool ReadAnchors(HingeJoint2D joint, out Vector2 anchor, out Vector2 connectedAnchor)
        {
            if (joint != null && savedJoints.TryGetValue(joint, out SavedJoint info) && joint.connectedBody == info.ConnectedBody)
            {
                anchor = info.Anchor;
                connectedAnchor = info.ConnectedAnchor;
                return true;
            }
            anchor = Vector2.zero;
            connectedAnchor = Vector2.zero;
            return false;
        }
        public bool ReadAngle(HingeJoint2D joint, out float angle)
        {
            if (joint != null && joint.connectedBody != null && savedJoints.TryGetValue(joint, out SavedJoint info) && joint.connectedBody == info.ConnectedBody)
            {
                PoseSkeleton.ReadBasis(joint.connectedBody.transform, out float parentAngle, out _, out _);
                PoseSkeleton.ReadBasis(joint.transform, out float childAngle, out _, out _);
                float diff = Mathf.DeltaAngle(parentAngle, childAngle);
                angle = info.RefAngle - Mathf.DeltaAngle(info.RefDiff, diff);
                return true;
            }
            angle = 0;
            return false;
        }
    }

    internal class PoseSkeleton
    {
        public struct JointLink
        {
            public LimbBehaviour Neighbor;
            public HingeJoint2D Joint;
            public bool OnChild;
        }

        public struct JointSnapshot
        {
            public float LocalAngle;
            public float JointAngle;
            public float ActiveMin;
            public float ActiveMax;

            public static JointSnapshot Capture(LimbNode node)
            {
                return new JointSnapshot
                {
                    LocalAngle = node.LocalAngle,
                    JointAngle = node.JointAngle,
                    ActiveMin = node.ActiveMin,
                    ActiveMax = node.ActiveMax
                };
            }
            public void Restore(LimbNode node)
            {
                node.LocalAngle = LocalAngle;
                node.JointAngle = JointAngle;
                node.ActiveMin = ActiveMin;
                node.ActiveMax = ActiveMax;
            }
        }

        public class LimbNode
        {
            public LimbBehaviour Limb;
            public Transform Transform;
            public Rigidbody2D Body;
            public HingeJoint2D Joint;
            public LimbNode Parent;
            public List<LimbNode> Children = new List<LimbNode>();
            public Vector2 PivotLocal;
            public Vector2 ParentPivotLocal;
            public Vector2 WorldScale;
            public Vector2 SpriteCenter;
            public Vector2 GripLocal;
            public Vector2 WorldPos;
            public float OrigZ;
            public float WorldAngle;
            public float LocalAngle;
            public float JointSign = 1f;
            public float LimitMin;
            public float LimitMax;
            public float ActiveMin;
            public float ActiveMax;
            public float JointAngle;
            public bool JointOnChild;
            public bool HasLimits;
        }

        public class HandGrip
        {
            public LimbNode Hand;
            public Vector2 PropOffsetFromHand;
            public Vector2 GripOffsetInProp;
            public float PropAngleFromHand;
        }

        public class PropAttachment
        {
            public Transform Transform;
            public Rigidbody2D Body;
            public Vector2 OffsetInProp;
            public float AngleOffset;
            public float OrigZ;
        }

        public class PropLink
        {
            public Transform Transform;
            public Rigidbody2D Body;
            public List<HandGrip> Grips = new List<HandGrip>();
            public List<PropAttachment> Attachments = new List<PropAttachment>();
            public float OrigZ;
        }

        public PersonBehaviour Person;
        public LimbNode Root;
        public float UnitScale = 1f;

        public List<LimbNode> Nodes = new List<LimbNode>();
        public List<PropLink> Props = new List<PropLink>();

        private readonly Dictionary<Transform, LimbNode> nodeByTransform = new Dictionary<Transform, LimbNode>();

        public static bool Alive(LimbBehaviour limb)
        {
            return limb != null && limb.PhysicalBehaviour != null && !limb.PhysicalBehaviour.isDisintegrated;
        }
        public static PhysicalBehaviour HeldBy(LimbBehaviour limb)
        {
            if (limb == null || limb.GripBehaviour == null)
            {
                return null;
            }
            GripBehaviour grip = limb.GripBehaviour;
            if (grip.isHolding && grip.CurrentlyHolding != null)
            {
                return grip.CurrentlyHolding;
            }
            return null;
        }
        public static Vector2 Rotate2D(Vector2 vector, float degrees)
        {
            float radians = degrees * Mathf.Deg2Rad;
            float cos = Mathf.Cos(radians);
            float sin = Mathf.Sin(radians);
            return new Vector2(vector.x * cos - vector.y * sin, vector.x * sin + vector.y * cos);
        }
        public static void ReadBasis(Transform target, out float worldAngle, out Vector2 worldScale, out float mirrorSign)
        {
            Vector2 axisX = target.TransformVector(Vector2.right);
            Vector2 axisY = target.TransformVector(Vector2.up);
            mirrorSign = axisX.x * axisY.y - axisX.y * axisY.x < 0 ? -1f : 1f;
            float xLen = axisX.magnitude;
            float yLen = axisY.magnitude;
            worldAngle = xLen > 0.001f ? Mathf.Atan2(axisX.y * mirrorSign, axisX.x * mirrorSign) * Mathf.Rad2Deg : target.eulerAngles.z;
            worldScale = new Vector2(xLen * mirrorSign, yLen);
        }
        public static void WriteTransform(Transform target, Vector2 worldPos, float worldAngle, float origZ)
        {
            target.position = new Vector3(worldPos.x, worldPos.y, origZ);
            if (target.parent == null)
            {
                target.rotation = Quaternion.Euler(0, 0, worldAngle);
                return;
            }
            ReadBasis(target.parent, out float parentAngle, out _, out float parentSign);
            target.localRotation = Quaternion.Euler(0, 0, parentSign * Mathf.DeltaAngle(parentAngle, worldAngle));
        }
        public static Vector2 LocalToWorld(LimbNode node, Vector2 localPoint)
        {
            return node.WorldPos + Rotate2D(Vector2.Scale(localPoint, node.WorldScale), node.WorldAngle);
        }
        public static Vector2 GetPivot(LimbNode node)
        {
            return LocalToWorld(node, node.PivotLocal);
        }
        public static Vector2 WorldToNodeLocal(LimbNode node, Vector2 worldPoint)
        {
            Vector2 unrotated = Rotate2D(worldPoint - node.WorldPos, -node.WorldAngle);
            float scaleX = Mathf.Abs(node.WorldScale.x) > 0.0001f ? node.WorldScale.x : 1f;
            float scaleY = Mathf.Abs(node.WorldScale.y) > 0.0001f ? node.WorldScale.y : 1f;
            return new Vector2(unrotated.x / scaleX, unrotated.y / scaleY);
        }
        public static int SubtreeSize(LimbNode node)
        {
            if (node == null)
            {
                return 0;
            }
            int count = 0;
            foreach (LimbNode child in node.Children)
            {
                count += 1 + SubtreeSize(child);
            }
            return count;
        }
        public static LimbNode FindTipHand(LimbNode node)
        {
            LimbNode current = node;
            while (current != null && current.Children.Count == 1)
            {
                current = current.Children[0];
            }
            return current;
        }
        private static LimbBehaviour PickRoot(List<LimbBehaviour> limbs, Dictionary<LimbBehaviour, List<JointLink>> graph, bool isGorse)
        {
            LimbBehaviour best = limbs[0];
            int bestTier = 0;
            int bestDegree = -1;
            int bestDist = int.MaxValue;

            foreach (LimbBehaviour limb in limbs)
            {
                int tier = 1;
                string lowerName = limb.name.ToLower();
                if (isGorse)
                {
                    if (limb.HasBrain)
                    {
                        tier = 5;
                    }
                    else if (lowerName.Contains("head") || limb.RoughClassification == LimbBehaviour.BodyPart.Head)
                    {
                        tier = 4;
                    }
                    else if (!limb.HasJoint)
                    {
                        tier = 3;
                    }
                    else if (limb.NodeBehaviour != null && limb.NodeBehaviour.IsRoot)
                    {
                        tier = 2;
                    }
                }
                else
                {
                    if (lowerName.Contains("middlebody"))
                    {
                        tier = 5;
                    }
                    else if (!limb.HasJoint)
                    {
                        tier = 4;
                    }
                    else if (limb.NodeBehaviour != null && limb.NodeBehaviour.IsRoot)
                    {
                        tier = 3;
                    }
                    else if (limb.RoughClassification == LimbBehaviour.BodyPart.Torso)
                    {
                        tier = 2;
                    }
                }

                int degree = graph[limb].Count;
                if (tier > bestTier)
                {
                    best = limb;
                    bestTier = tier;
                    bestDegree = degree;
                    bestDist = limb.DistanceToBrain;
                }
                else if (tier == bestTier && (degree > bestDegree || (degree == bestDegree && limb.DistanceToBrain < bestDist)))
                {
                    best = limb;
                    bestDegree = degree;
                    bestDist = limb.DistanceToBrain;
                }
            }
            return best;
        }

        public bool Build(LimbBehaviour startLimb, LimbBehaviour customRoot)
        {
            if (!Alive(startLimb))
            {
                return false;
            }

            Person = startLimb.Person;
            JointCache cache = Person != null ? Person.gameObject.GetOrAddComponent<JointCache>() : null;
            if (cache != null)
            {
                cache.Capture(Person);
            }

            List<LimbBehaviour> pool = new List<LimbBehaviour>();
            if (Person != null && Person.Limbs != null && Person.Limbs.Length > 0)
            {
                foreach (LimbBehaviour limb in Person.Limbs)
                {
                    if (Alive(limb))
                    {
                        pool.Add(limb);
                    }
                }
            }
            else
            {
                pool.Add(startLimb);
            }
            if (pool.Count == 0)
            {
                return false;
            }

            Dictionary<Rigidbody2D, LimbBehaviour> byBody = new Dictionary<Rigidbody2D, LimbBehaviour>();
            Dictionary<LimbBehaviour, List<JointLink>> graph = new Dictionary<LimbBehaviour, List<JointLink>>();
            foreach (LimbBehaviour limb in pool)
            {
                graph[limb] = new List<JointLink>();
                if (limb.PhysicalBehaviour.rigidbody != null)
                {
                    byBody[limb.PhysicalBehaviour.rigidbody] = limb;
                }
            }
            foreach (LimbBehaviour limb in pool)
            {
                if (!limb.HasJoint || limb.Joint == null || limb.Joint.connectedBody == null)
                {
                    continue;
                }
                if (byBody.TryGetValue(limb.Joint.connectedBody, out LimbBehaviour other) && other != limb)
                {
                    graph[limb].Add(new JointLink { Neighbor = other, Joint = limb.Joint, OnChild = false });
                    graph[other].Add(new JointLink { Neighbor = limb, Joint = limb.Joint, OnChild = true });
                }
            }

            List<LimbBehaviour> connected = new List<LimbBehaviour>();
            HashSet<LimbBehaviour> visited = new HashSet<LimbBehaviour> { startLimb };
            Queue<LimbBehaviour> queue = new Queue<LimbBehaviour>();
            queue.Enqueue(startLimb);
            bool isGorse = false;

            while (queue.Count > 0)
            {
                LimbBehaviour current = queue.Dequeue();
                connected.Add(current);
                if (current.SpeciesIdentity == "Gorse")
                {
                    isGorse = true;
                }
                foreach (JointLink link in graph[current])
                {
                    if (visited.Add(link.Neighbor))
                    {
                        queue.Enqueue(link.Neighbor);
                    }
                }
            }

            LimbBehaviour rootLimb = customRoot != null && visited.Contains(customRoot)
                ? customRoot
                : PickRoot(connected, graph, isGorse);

            Dictionary<LimbBehaviour, LimbNode> nodeMap = new Dictionary<LimbBehaviour, LimbNode>();
            foreach (LimbBehaviour limb in connected)
            {
                nodeMap[limb] = new LimbNode
                {
                    Limb = limb,
                    Transform = limb.transform,
                    Body = limb.PhysicalBehaviour.rigidbody
                };
            }

            Root = nodeMap[rootLimb];
            HashSet<LimbBehaviour> built = new HashSet<LimbBehaviour> { rootLimb };
            queue.Enqueue(rootLimb);

            while (queue.Count > 0)
            {
                LimbBehaviour currentLimb = queue.Dequeue();
                LimbNode currentNode = nodeMap[currentLimb];
                Nodes.Add(currentNode);
                nodeByTransform[currentNode.Transform] = currentNode;
                foreach (JointLink link in graph[currentLimb])
                {
                    if (!visited.Contains(link.Neighbor) || !built.Add(link.Neighbor))
                    {
                        continue;
                    }
                    LimbNode child = nodeMap[link.Neighbor];
                    child.Parent = currentNode;
                    child.Joint = link.Joint;
                    child.JointOnChild = link.OnChild;
                    currentNode.Children.Add(child);
                    queue.Enqueue(link.Neighbor);
                }
            }

            foreach (LimbNode node in Nodes)
            {
                Vector3 pos3 = node.Transform.position;
                node.WorldPos = new Vector2(pos3.x, pos3.y);
                node.OrigZ = pos3.z;
                ReadBasis(node.Transform, out node.WorldAngle, out node.WorldScale, out _);
                SpriteRenderer spriteRenderer = node.Transform.GetComponent<SpriteRenderer>();
                node.SpriteCenter = spriteRenderer != null && spriteRenderer.sprite != null ? (Vector2)spriteRenderer.sprite.bounds.center : Vector2.zero;
            }
            UnitScale = Mathf.Max(0.1f, Mathf.Abs(Root.WorldScale.y));

            foreach (LimbNode node in Nodes)
            {
                if (node.Parent == null || node.Joint == null)
                {
                    continue;
                }
                Vector2 rawAnchor = node.Joint.anchor;
                Vector2 rawConnected = node.Joint.connectedAnchor;
                if (Mod.RememberJointPositions && cache != null && cache.ReadAnchors(node.Joint, out Vector2 savedAnchor, out Vector2 savedConnected))
                {
                    rawAnchor = savedAnchor;
                    rawConnected = savedConnected;
                }
                node.PivotLocal = node.JointOnChild ? rawAnchor : rawConnected;
                node.ParentPivotLocal = node.JointOnChild ? rawConnected : rawAnchor;
                node.JointSign = node.JointOnChild ? -1f : 1f;
                node.LocalAngle = Mathf.DeltaAngle(node.Parent.WorldAngle, node.WorldAngle);
                node.JointAngle = cache != null && cache.ReadAngle(node.Joint, out float savedAngle) ? savedAngle : node.Joint.jointAngle;
                node.HasLimits = node.Joint.useLimits;
                node.LimitMin = Mathf.Min(node.Joint.limits.min, node.Joint.limits.max);
                node.LimitMax = Mathf.Max(node.Joint.limits.min, node.Joint.limits.max);
                node.ActiveMin = node.JointAngle < node.LimitMin - 0.001f ? node.JointAngle : node.LimitMin;
                node.ActiveMax = node.JointAngle > node.LimitMax + 0.001f ? node.JointAngle : node.LimitMax;
                if (node.HasLimits && node.JointAngle >= node.LimitMin - 0.001f && node.JointAngle <= node.LimitMax + 0.001f)
                {
                    node.JointAngle = Mathf.Clamp(node.JointAngle, node.LimitMin, node.LimitMax);
                }
            }

            foreach (LimbNode node in Nodes)
            {
                if (node.Limb.GripBehaviour != null)
                {
                    node.GripLocal = node.Limb.GripBehaviour.GripPosition;
                }
                else if (node.Parent != null)
                {
                    node.GripLocal = 2f * node.SpriteCenter - node.PivotLocal;
                }
                else
                {
                    node.GripLocal = node.SpriteCenter;
                }
            }

            CaptureProps();
            Solve();
            return true;
        }
        private void CaptureProps()
        {
            foreach (LimbNode node in Nodes)
            {
                PhysicalBehaviour phys = HeldBy(node.Limb);
                if (phys == null || phys.rigidbody == null)
                {
                    continue;
                }
                Rigidbody2D body = phys.rigidbody;
                PropLink prop = null;
                foreach (PropLink existing in Props)
                {
                    if (existing.Body == body)
                    {
                        prop = existing;
                        break;
                    }
                }

                Vector2 propPos = new Vector2(body.transform.position.x, body.transform.position.y);
                ReadBasis(body.transform, out float propAngle, out _, out _);

                if (prop == null)
                {
                    prop = new PropLink
                    {
                        Transform = body.transform,
                        Body = body,
                        OrigZ = body.transform.position.z
                    };
                    foreach (FixedJoint2D fixedJoint in body.GetComponents<FixedJoint2D>())
                    {
                        Rigidbody2D otherBody = fixedJoint.connectedBody;
                        if (otherBody == null || otherBody.GetComponent<LimbBehaviour>() != null)
                        {
                            continue;
                        }
                        bool alreadyAdded = false;
                        foreach (PropAttachment existingAttachment in prop.Attachments)
                        {
                            if (existingAttachment.Body == otherBody)
                            {
                                alreadyAdded = true;
                                break;
                            }
                        }
                        if (alreadyAdded)
                        {
                            continue;
                        }
                        Vector2 attPos = new Vector2(otherBody.transform.position.x, otherBody.transform.position.y);
                        ReadBasis(otherBody.transform, out float attAngle, out _, out _);
                        prop.Attachments.Add(new PropAttachment
                        {
                            Transform = otherBody.transform,
                            Body = otherBody,
                            OffsetInProp = Rotate2D(attPos - propPos, -propAngle),
                            AngleOffset = Mathf.DeltaAngle(propAngle, attAngle),
                            OrigZ = otherBody.transform.position.z
                        });
                    }
                    Props.Add(prop);
                }

                Vector2 gripWorld = LocalToWorld(node, node.GripLocal);
                prop.Grips.Add(new HandGrip
                {
                    Hand = node,
                    PropOffsetFromHand = Rotate2D(propPos - node.WorldPos, -node.WorldAngle),
                    GripOffsetInProp = Rotate2D(gripWorld - propPos, -propAngle),
                    PropAngleFromHand = Mathf.DeltaAngle(node.WorldAngle, propAngle)
                });
            }
        }
        public LimbNode FindNode(LimbBehaviour limb)
        {
            foreach (LimbNode node in Nodes)
            {
                if (node.Limb == limb)
                {
                    return node;
                }
            }
            return null;
        }
        public int NodeDepth(LimbNode target)
        {
            int depth = 0;
            for (LimbNode node = target; node != null && node != Root; node = node.Parent)
            {
                depth++;
                if (depth > Nodes.Count)
                {
                    return int.MaxValue;
                }
            }
            return depth;
        }
        public bool TryResolveIkPair(LimbNode target, LimbBehaviour customRoot, out LimbNode upper, out LimbNode lower, out bool isFootTip, out bool isFootAnchor)
        {
            upper = null;
            lower = null;
            isFootTip = false;
            isFootAnchor = false;

            if (target == null || target == Root || target.Parent == null)
            {
                return false;
            }

            if (target.Limb.RoughClassification != LimbBehaviour.BodyPart.Head)
            {
                bool targetIsTorso = target.Limb.RoughClassification == LimbBehaviour.BodyPart.Torso;
                LimbNode parent1 = target.Parent;
                LimbNode parent2 = parent1 != null ? parent1.Parent : null;

                if (target.Children.Count == 0
                    && !targetIsTorso
                    && parent1 != null && parent1 != Root && parent1.Children.Count == 1 && parent1.Limb.RoughClassification != LimbBehaviour.BodyPart.Torso
                    && parent2 != null && parent2 != Root && parent2.Children.Count == 1 && parent2.Limb.RoughClassification != LimbBehaviour.BodyPart.Torso)
                {
                    upper = parent2;
                    lower = parent1;
                    isFootTip = true;
                    return true;
                }

                bool singleLeafOrLeaf = target.Children.Count == 0 || (target.Children.Count == 1 && target.Children[0].Children.Count == 0);
                bool validParent = parent1 != Root
                    && parent1.Children.Count == 1
                    && (targetIsTorso || parent1.Limb.RoughClassification != LimbBehaviour.BodyPart.Torso);
                if (singleLeafOrLeaf && validParent)
                {
                    upper = parent1;
                    lower = target;
                    return true;
                }
            }

            if (customRoot != null && Root.Limb == customRoot && Root.Children.Count == 1)
            {
                bool fromFootUpper = target.Parent.Parent == Root
                    && target.Parent.Children.Count == 1
                    && (target.Limb.RoughClassification != LimbBehaviour.BodyPart.Head || target.Limb.SpeciesIdentity == "Gorse");
                if (fromFootUpper)
                {
                    upper = target.Parent;
                    lower = target;
                    return true;
                }

                bool fromFootPelvis = Root.Limb.RoughClassification == LimbBehaviour.BodyPart.Legs
                    && target.Parent.Parent != null && target.Parent.Parent.Parent == Root
                    && target.Parent.Children.Count == 1 && target.Parent.Parent.Children.Count == 1;
                if (fromFootPelvis)
                {
                    upper = target.Parent.Parent;
                    lower = target.Parent;
                    isFootAnchor = true;
                    return true;
                }
            }

            return false;
        }

        public void Solve()
        {
            if (Root != null)
            {
                Propagate(Root);
            }
        }
        public void Propagate(LimbNode parent)
        {
            foreach (LimbNode child in parent.Children)
            {
                child.WorldAngle = parent.WorldAngle + child.LocalAngle;
                child.WorldPos = LocalToWorld(parent, child.ParentPivotLocal) - Rotate2D(Vector2.Scale(child.PivotLocal, child.WorldScale), child.WorldAngle);
                Propagate(child);
            }
        }
        public float RotateJoint(LimbNode node, float delta)
        {
            if (node == null || node.Parent == null)
            {
                return 0;
            }
            float applied = delta;
            if (Mod.RespectJointLimits && node.HasLimits)
            {
                float clamped = Mathf.Clamp(node.JointAngle + node.JointSign * delta, node.ActiveMin, node.ActiveMax);
                applied = node.JointSign * (clamped - node.JointAngle);
            }
            node.LocalAngle += applied;
            node.JointAngle += node.JointSign * applied;
            if (node.HasLimits)
            {
                node.ActiveMin = Mathf.Min(node.LimitMin, node.JointAngle);
                node.ActiveMax = Mathf.Max(node.LimitMax, node.JointAngle);
            }
            return applied;
        }
        public float GetBendDir(LimbNode upper, LimbNode lower, Vector2 grabLocal, LimbNode childAxis, float fallback)
        {
            if (upper == null || lower == null)
            {
                return fallback >= 0 ? 1f : -1f;
            }
            Vector2 axisPoint = childAxis != null ? GetPivot(childAxis) : LocalToWorld(lower, grabLocal);
            float bend = Vector2.SignedAngle(GetPivot(lower) - GetPivot(upper), axisPoint - GetPivot(lower));
            if (Mod.RespectJointLimits && lower.HasLimits)
            {
                float flat = lower.JointAngle - lower.JointSign * bend;
                float plus = lower.JointSign > 0 ? lower.ActiveMax - flat : flat - lower.ActiveMin;
                float minus = lower.JointSign > 0 ? flat - lower.ActiveMin : lower.ActiveMax - flat;
                if (plus > 5f && minus <= 5f)
                {
                    return 1f;
                }
                if (minus > 5f && plus <= 5f)
                {
                    return -1f;
                }
            }
            if (Mathf.Abs(bend) > 1f)
            {
                return Mathf.Sign(bend);
            }
            return fallback >= 0 ? 1f : -1f;
        }
        public void SolveTwoBone(LimbNode upper, LimbNode lower, Vector2 grabLocal, Vector2 target, float bendDir, float maxStep)
        {
            if (upper == null || lower == null || upper.Parent == null)
            {
                return;
            }

            float minDist = 0.0001f * UnitScale;
            float dirEps = 0.001f * UnitScale;
            Vector2 upperPivot = GetPivot(upper);
            Vector2 lowerPivot = GetPivot(lower);
            Vector2 startPoint = LocalToWorld(lower, grabLocal);
            float lenUpper = (lowerPivot - upperPivot).magnitude;
            float lenLower = (startPoint - lowerPivot).magnitude;
            if (lenUpper < minDist || lenLower < minDist)
            {
                return;
            }

            float distBefore = (startPoint - target).magnitude;
            if (distBefore < minDist)
            {
                return;
            }

            JointSnapshot savedUpper = JointSnapshot.Capture(upper);
            JointSnapshot savedLower = JointSnapshot.Capture(lower);
            Vector2 toTarget = target - upperPivot;
            float distToTarget = toTarget.magnitude;

            if (distToTarget >= minDist)
            {
                float curBend = Vector2.SignedAngle(lowerPivot - upperPivot, startPoint - lowerPivot);
                float clampedDist = Mathf.Clamp(distToTarget, Mathf.Abs(lenUpper - lenLower) + minDist, lenUpper + lenLower - minDist);
                float cosAngle = Mathf.Clamp((clampedDist * clampedDist - lenUpper * lenUpper - lenLower * lenLower) / (2f * lenUpper * lenLower), -1f, 1f);
                float lowerDelta = Mathf.DeltaAngle(curBend, bendDir * Mathf.Acos(cosAngle) * Mathf.Rad2Deg);
                if (Mathf.Abs(lowerDelta) > 0.0001f)
                {
                    RotateJoint(lower, lowerDelta);
                    Propagate(upper);
                }

                Vector2 newDir = LocalToWorld(lower, grabLocal) - upperPivot;
                if (newDir.magnitude > dirEps)
                {
                    float upperDelta = Vector2.SignedAngle(newDir, toTarget);
                    float movedUpper = RotateJoint(upper, upperDelta);
                    Propagate(upper.Parent);
                    if (Mathf.Abs(movedUpper - upperDelta) > 0.01f)
                    {
                        Vector2 pivotNow = GetPivot(lower);
                        Vector2 toEnd = LocalToWorld(lower, grabLocal) - pivotNow;
                        Vector2 toGoal = target - pivotNow;
                        if (toEnd.magnitude > dirEps && toGoal.magnitude > dirEps)
                        {
                            RotateJoint(lower, Vector2.SignedAngle(toEnd, toGoal));
                            Propagate(upper);
                        }
                    }
                }

                float movedU = upper.LocalAngle - savedUpper.LocalAngle;
                float movedL = lower.LocalAngle - savedLower.LocalAngle;
                float maxMoved = Mathf.Max(Mathf.Abs(movedU), Mathf.Abs(movedL));
                if ((LocalToWorld(lower, grabLocal) - target).magnitude <= distBefore + minDist && maxMoved <= maxStep)
                {
                    return;
                }

                if (maxMoved > maxStep && maxMoved > 0.0001f)
                {
                    float scale = maxStep / maxMoved;
                    savedUpper.Restore(upper);
                    savedLower.Restore(lower);
                    RotateJoint(upper, movedU * scale);
                    RotateJoint(lower, movedL * scale);
                    Propagate(upper.Parent);
                    if ((LocalToWorld(lower, grabLocal) - target).magnitude < distBefore - Mathf.Min(minDist, distBefore * 0.05f))
                    {
                        return;
                    }
                }
            }

            savedUpper.Restore(upper);
            savedLower.Restore(lower);
            Propagate(upper.Parent);

            float upperBudget = maxStep;
            float lowerBudget = maxStep;
            for (int i = 0; i < 3; i++)
            {
                Vector2 endPoint = LocalToWorld(lower, grabLocal);
                if ((target - endPoint).magnitude < minDist)
                {
                    break;
                }

                Vector2 pivotLower = GetPivot(lower);
                if (lowerBudget > 0.0001f && (endPoint - pivotLower).magnitude > dirEps && (target - pivotLower).magnitude > dirEps)
                {
                    float stepLower = RotateJoint(lower, Mathf.Clamp(Vector2.SignedAngle(endPoint - pivotLower, target - pivotLower), -lowerBudget, lowerBudget));
                    lowerBudget -= Mathf.Abs(stepLower);
                    Propagate(upper);
                }

                endPoint = LocalToWorld(lower, grabLocal);
                Vector2 pivotUpper = GetPivot(upper);
                if (upperBudget > 0.0001f && (endPoint - pivotUpper).magnitude > dirEps && (target - pivotUpper).magnitude > dirEps)
                {
                    float stepUpper = RotateJoint(upper, Mathf.Clamp(Vector2.SignedAngle(endPoint - pivotUpper, target - pivotUpper), -upperBudget, upperBudget));
                    upperBudget -= Mathf.Abs(stepUpper);
                    Propagate(upper.Parent);
                }
            }

            if ((LocalToWorld(lower, grabLocal) - target).magnitude >= distBefore - minDist)
            {
                savedUpper.Restore(upper);
                savedLower.Restore(lower);
                Propagate(upper.Parent);
            }
        }

        public void Commit(LimbNode leadHand)
        {
            List<Vector2> propPositions = new List<Vector2>();
            List<float> propAngles = new List<float>();

            foreach (PropLink prop in Props)
            {
                if (prop.Transform == null || prop.Grips.Count == 0)
                {
                    propPositions.Add(Vector2.zero);
                    propAngles.Add(0);
                    continue;
                }

                int leadIndex = 0;
                if (leadHand != null)
                {
                    for (int i = 0; i < prop.Grips.Count; i++)
                    {
                        if (prop.Grips[i].Hand == leadHand)
                        {
                            leadIndex = i;
                            break;
                        }
                    }
                }

                HandGrip lead = prop.Grips[leadIndex];
                float newAngle = lead.Hand.WorldAngle + lead.PropAngleFromHand;
                Vector2 newPos = lead.Hand.WorldPos + Rotate2D(lead.PropOffsetFromHand, lead.Hand.WorldAngle);
                propPositions.Add(newPos);
                propAngles.Add(newAngle);

                for (int i = 0; i < prop.Grips.Count; i++)
                {
                    if (i == leadIndex)
                    {
                        continue;
                    }
                    LimbNode hand = prop.Grips[i].Hand;
                    Vector2 targetGrip = newPos + Rotate2D(prop.Grips[i].GripOffsetInProp, newAngle);
                    if (hand.Parent != null && hand.Parent != Root && hand.Parent.Parent != null && hand.Parent.Children.Count == 1)
                    {
                        float bend = GetBendDir(hand.Parent, hand, hand.GripLocal, null, 1f);
                        SolveTwoBone(hand.Parent, hand, hand.GripLocal, targetGrip, bend, 180f);
                    }
                    else if (hand.Parent != null)
                    {
                        Vector2 pivot = GetPivot(hand);
                        Vector2 toTip = LocalToWorld(hand, hand.GripLocal) - pivot;
                        Vector2 toGoal = targetGrip - pivot;
                        if (toTip.magnitude >= 0.001f * UnitScale && toGoal.magnitude >= 0.001f * UnitScale)
                        {
                            RotateJoint(hand, Vector2.SignedAngle(toTip, toGoal));
                            Propagate(hand.Parent);
                        }
                    }
                }
            }

            HashSet<LimbNode> applied = new HashSet<LimbNode>();
            foreach (LimbNode node in Nodes)
            {
                CommitNode(node, applied);
            }

            for (int i = 0; i < Props.Count; i++)
            {
                PropLink prop = Props[i];
                if (prop.Transform == null)
                {
                    continue;
                }
                Vector2 propPos = propPositions[i];
                float propAngle = propAngles[i];
                WriteTransform(prop.Transform, propPos, propAngle, prop.OrigZ);
                foreach (PropAttachment attachment in prop.Attachments)
                {
                    if (attachment.Transform != null)
                    {
                        Vector2 attPos = propPos + Rotate2D(attachment.OffsetInProp, propAngle);
                        WriteTransform(attachment.Transform, attPos, propAngle + attachment.AngleOffset, attachment.OrigZ);
                    }
                }
            }

            Physics2D.SyncTransforms();

            if (Mod.StopOnPause)
            {
                foreach (LimbNode node in Nodes)
                {
                    if (node.Body != null)
                    {
                        node.Body.velocity = Vector2.zero;
                        node.Body.angularVelocity = 0;
                    }
                }
                foreach (PropLink prop in Props)
                {
                    if (prop.Body != null)
                    {
                        prop.Body.velocity = Vector2.zero;
                        prop.Body.angularVelocity = 0;
                    }
                    foreach (PropAttachment attachment in prop.Attachments)
                    {
                        if (attachment.Body != null)
                        {
                            attachment.Body.velocity = Vector2.zero;
                            attachment.Body.angularVelocity = 0;
                        }
                    }
                }
            }
        }
        private void CommitNode(LimbNode node, HashSet<LimbNode> applied)
        {
            if (node == null || node.Transform == null || !applied.Add(node))
            {
                return;
            }
            for (Transform ancestor = node.Transform.parent; ancestor != null; ancestor = ancestor.parent)
            {
                if (nodeByTransform.TryGetValue(ancestor, out LimbNode parentNode))
                {
                    CommitNode(parentNode, applied);
                }
            }
            WriteTransform(node.Transform, node.WorldPos, node.WorldAngle, node.OrigZ);
        }
    }

    [SkipSerialisation]
    [DefaultExecutionOrder(-100)]
    public class PauseDragHook : MonoBehaviour
    {
        private void Update()
        {
            if (LimbPoser.Instance != null)
            {
                LimbPoser.Instance.OnPreUpdate();
            }
        }
    }

    [SkipSerialisation]
    [DefaultExecutionOrder(200)]
    public class LimbPoser : MonoBehaviour
    {
        private enum DragMode
        {
            None,
            Root,
            Pivot,
            Ik
        }

        public static LimbPoser Instance { get; private set; }
        public bool SessionActive => skeleton != null && grabbed != null;

        private SpawnableAsset previousItem;
        private LimbBehaviour lastClickLimb;
        private LimbBehaviour sessionLimb;
        private PoseSkeleton skeleton;
        private PoseSkeleton.LimbNode grabbed;
        private PoseSkeleton.LimbNode ikUpper;
        private PoseSkeleton.LimbNode ikLower;
        private PoseSkeleton.LimbNode activeHand;
        private DragMode mode;

        private readonly Dictionary<PhysicalBehaviour, bool> suppressedOverrides = new Dictionary<PhysicalBehaviour, bool>();
        private readonly HashSet<PersonBehaviour> touchedPeople = new HashSet<PersonBehaviour>();
        private readonly Dictionary<PersonBehaviour, int> stopTicks = new Dictionary<PersonBehaviour, int>();
        private readonly Dictionary<PersonBehaviour, LimbBehaviour> pivotRoots = new Dictionary<PersonBehaviour, LimbBehaviour>();
        private readonly Dictionary<PersonBehaviour, GameObject> pivotOutlines = new Dictionary<PersonBehaviour, GameObject>();
        private readonly List<PoseSkeleton> groupSkeletons = new List<PoseSkeleton>();

        private Vector2 lastClickPos;
        private Vector2 grabPoint;
        private Vector2 grabOffset;
        private Vector2 lastMouse;
        private Vector2 startMouse;
        private Vector2 startRootPos;

        private float lastClickTime = -10f;
        private float startRootRot;
        private float rootKeyAngle;
        private float lastPivotAngle;
        private float targetAngle;
        private float bendDir = 1f;
        private float keySpeed = 1f;

        private int suppressMenuFrame = -1;
        private int preSelectedCount;

        private bool wasPaused;
        private bool dragBusy;
        private bool clickDragging;
        private bool fromFootRoot;
        private bool footLocked;
        private bool groupActive;

        private void Awake()
        {
            Instance = this;
        }
        private IEnumerator Start()
        {
            yield return null;
            if (CatalogBehaviour.Main != null)
            {
                SpawnableAsset selected = CatalogBehaviour.Main.SelectedItem;
                if (selected != null && selected.name != Mod.CatalogItemName)
                {
                    previousItem = selected;
                }
                CatalogBehaviour.Main.SelectionChanged += OnCatalogChanged;
            }
            wasPaused = Global.main != null && Global.main.Paused;
            JointCache.CaptureAll();
        }
        private void OnDestroy()
        {
            if (CatalogBehaviour.Main != null)
            {
                CatalogBehaviour.Main.SelectionChanged -= OnCatalogChanged;
            }
            ResetDragLocks();
            ClearAllPivots();
            EndSession();
            if (Instance == this)
            {
                Instance = null;
            }
        }
        private void Update()
        {
            if (Global.main == null)
            {
                return;
            }
            if (!Global.main.GetPausedMenu() && !Global.ActiveUiBlock && InputSystem.Has(Mod.SettingsKeyId) && InputSystem.Down(Mod.SettingsKeyId))
            {
                Mod.ToggleSettings();
            }
            if (!CanUsePauseInput())
            {
                return;
            }

            if (InputSystem.Held("fast") && InputSystem.Down("context"))
            {
                ToolControllerBehaviour tool = Global.main.ToolControllerBehaviour;
                LimbBehaviour hovered = null;
                if (tool != null && tool.CurrentTool is DragTool && !dragBusy && preSelectedCount <= 1)
                {
                    hovered = GetLimb(SelectionController.Main.CurrentlyUnderMouse, false);
                }
                if (hovered != null && hovered.Person != null)
                {
                    suppressMenuFrame = Time.frameCount;
                    ResetClick();
                    TogglePivotRoot(hovered);
                    HideContextMenu();
                }
            }
            CheckDoubleClick();
        }
        private void LateUpdate()
        {
            ResetDragLocks();
            if (Global.main == null)
            {
                return;
            }
            if (suppressMenuFrame == Time.frameCount)
            {
                HideContextMenu();
            }

            bool paused = Global.main.Paused;
            UpdateOutlines(paused);
            if (wasPaused && !paused)
            {
                OnUnpause();
            }
            wasPaused = paused;
            if (!paused)
            {
                return;
            }

            if (Mod.StopOnPause && CanUsePauseInput() && (InputSystem.Held("drag") || InputSystem.Held("left") || InputSystem.Held("right")))
            {
                foreach (PhysicalBehaviour selected in SelectionController.Main.SelectedObjects)
                {
                    if (selected != null && selected.TryGetComponent(out LimbBehaviour limb) && limb.Person != null)
                    {
                        StopPerson(limb.Person, false);
                        touchedPeople.Add(limb.Person);
                    }
                }
            }

            ToolControllerBehaviour tool = Global.main.ToolControllerBehaviour;
            if (!CanUsePauseInput() || tool == null || !(tool.CurrentTool is DragTool) || !InputSystem.Held("drag") || tool.CurrentTool.ActiveSingleSelected == null)
            {
                EndSession();
                return;
            }

            PhysicalBehaviour active = tool.CurrentTool.ActiveSingleSelected;
            if (!CanHandle(active))
            {
                UpdateGroupSession(SelectionController.Main.SelectedObjects, active);
                return;
            }
            if (groupActive)
            {
                EndGroupSession();
            }

            LimbBehaviour clicked = active.GetComponent<LimbBehaviour>();
            LimbBehaviour resolved = SelectionController.Main.SelectedObjects.Count > 1
                ? PickDragLimb(SelectionController.Main.SelectedObjects, clicked)
                : clicked;
            if (resolved == null)
            {
                EndSession();
                return;
            }

            Vector2 mouse = MouseWorld();
            if (sessionLimb != resolved)
            {
                BeginSession(resolved, mouse);
            }
            if (!SessionActive)
            {
                return;
            }

            UpdateSession(mouse, KeyRotateDelta());
            if (Mod.StopOnPause && skeleton.Person != null)
            {
                touchedPeople.Add(skeleton.Person);
            }
        }
        private void FixedUpdate()
        {
            if (!Mod.Enabled || Global.main == null || Global.main.Paused || stopTicks.Count == 0)
            {
                return;
            }
            List<PersonBehaviour> keys = new List<PersonBehaviour>(stopTicks.Keys);
            foreach (PersonBehaviour person in keys)
            {
                if (person == null)
                {
                    stopTicks.Remove(person);
                    continue;
                }
                StopPerson(person, true);
                int left = stopTicks[person] - 1;
                if (left <= 0)
                {
                    stopTicks.Remove(person);
                }
                else
                {
                    stopTicks[person] = left;
                }
            }
        }
        public void OnPreUpdate()
        {
            if (!CanUsePauseInput())
            {
                preSelectedCount = 0;
                dragBusy = true;
                return;
            }
            preSelectedCount = SelectionController.Main.SelectedObjects.Count;
            dragBusy = InputSystem.Held("drag") || InputSystem.Up("drag") || SessionActive || groupActive;
            if (InputSystem.Down("drag"))
            {
                ToolControllerBehaviour tool = Global.main.ToolControllerBehaviour;
                if (tool != null && tool.CurrentTool is DragTool)
                {
                    Vector2 mouse = MouseWorld();
                    EndGroupSession();
                    LockPauseDrag(mouse);
                    if (suppressedOverrides.Count == 0)
                    {
                        PrepareGroupSession(SelectionController.Main.SelectedObjects, SelectionController.Main.CurrentlyUnderMouse, mouse);
                    }
                }
            }
        }

        public void QueueCapture(GameObject root)
        {
            if (root != null)
            {
                StartCoroutine(CaptureNextFrame(root));
            }
        }
        private IEnumerator CaptureNextFrame(GameObject root)
        {
            yield return null;
            if (root != null)
            {
                JointCache.CaptureAll(root);
            }
        }
        public void SnapAllToJoints()
        {
            foreach (PersonBehaviour person in FindObjectsOfType<PersonBehaviour>())
            {
                if (person.Limbs == null || person.Limbs.Length == 0)
                {
                    continue;
                }
                person.gameObject.GetOrAddComponent<JointCache>().Capture(person);
                HashSet<LimbBehaviour> done = new HashSet<LimbBehaviour>();
                LimbBehaviour customRoot = GetPivotRoot(person);
                foreach (LimbBehaviour limb in person.Limbs)
                {
                    if (!PoseSkeleton.Alive(limb) || done.Contains(limb))
                    {
                        continue;
                    }
                    PoseSkeleton tempSkeleton = new PoseSkeleton();
                    if (tempSkeleton.Build(limb, customRoot))
                    {
                        tempSkeleton.Commit(null);
                        foreach (PoseSkeleton.LimbNode node in tempSkeleton.Nodes)
                        {
                            done.Add(node.Limb);
                        }
                    }
                }
            }
        }
        public void EndSession()
        {
            EndSingleSession();
            EndGroupSession();
        }
        public void DisableNow()
        {
            EndSession();
            ResetDragLocks();
            touchedPeople.Clear();
            stopTicks.Clear();
            ResetClick();
            UpdateOutlines(false);
        }
        private void EndSingleSession()
        {
            skeleton = null;
            grabbed = null;
            ikUpper = null;
            ikLower = null;
            activeHand = null;
            fromFootRoot = false;
            footLocked = false;
            sessionLimb = null;
            mode = DragMode.None;
            grabOffset = Vector2.zero;
            targetAngle = 0;
            rootKeyAngle = 0;
            keySpeed = 1f;
        }
        private void EndGroupSession()
        {
            groupSkeletons.Clear();
            groupActive = false;
        }

        private void OnCatalogChanged(object sender, EventArgs args)
        {
            if (CatalogBehaviour.Main == null)
            {
                return;
            }
            SpawnableAsset item = CatalogBehaviour.Main.SelectedItem;
            if (item != null && item.name == Mod.CatalogItemName)
            {
                CatalogBehaviour.Main.SetItem(previousItem != null ? previousItem : ModAPI.FindSpawnable("Human"));
                Mod.OpenSettings();
            }
            else if (item != null)
            {
                previousItem = item;
            }
        }
        private LimbBehaviour GetPivotRoot(PersonBehaviour person)
        {
            if (person != null && pivotRoots.TryGetValue(person, out LimbBehaviour root) && PoseSkeleton.Alive(root))
            {
                return root;
            }
            return null;
        }
        private void TogglePivotRoot(LimbBehaviour limb)
        {
            if (!PoseSkeleton.Alive(limb) || limb.Person == null)
            {
                return;
            }
            PersonBehaviour person = limb.Person;
            if (pivotRoots.TryGetValue(person, out LimbBehaviour existing) && existing == limb)
            {
                ClearPivot(person);
                ModAPI.Notify("Pivot center reset: default");
            }
            else
            {
                ClearPivot(person);
                pivotRoots[person] = limb;
                GameObject outline = MakeOutline(limb);
                if (outline != null)
                {
                    pivotOutlines[person] = outline;
                }
                ModAPI.Notify($"Pivot center: {limb.name}");
            }
            if (SessionActive && skeleton.Person == person)
            {
                EndSession();
            }
        }
        private void ClearPivot(PersonBehaviour person)
        {
            if (person == null)
            {
                return;
            }
            pivotRoots.Remove(person);
            if (pivotOutlines.TryGetValue(person, out GameObject outline))
            {
                if (outline != null)
                {
                    Destroy(outline);
                }
                pivotOutlines.Remove(person);
            }
        }
        private void ClearAllPivots()
        {
            foreach (GameObject outline in pivotOutlines.Values)
            {
                if (outline != null)
                {
                    Destroy(outline);
                }
            }
            pivotOutlines.Clear();
            pivotRoots.Clear();
        }
        private static GameObject MakeOutline(LimbBehaviour limb)
        {
            if (Global.main == null || Global.main.FrozenOutlineMaterial == null)
            {
                return null;
            }
            SpriteRenderer baseRenderer = limb.GetComponent<SpriteRenderer>();
            if (baseRenderer == null || baseRenderer.sprite == null || baseRenderer.sprite.texture == null)
            {
                return null;
            }

            Sprite sprite = baseRenderer.sprite;
            GameObject outline = new GameObject("CenterOutline");
            outline.AddComponent<Optout>();
            outline.layer = 16;
            outline.transform.SetParent(limb.transform, false);

            SpriteRenderer renderer = outline.AddComponent<SpriteRenderer>();
            renderer.sortingLayerName = "Top";
            renderer.sortingOrder = 32765;
            renderer.sprite = sprite;
            renderer.sharedMaterial = Global.main.FrozenOutlineMaterial;

            Vector2[] uvs = sprite.uv;
            float minU = uvs.Length > 0 ? uvs[0].x : 0;
            float minV = uvs.Length > 0 ? uvs[0].y : 0;
            foreach (Vector2 uv in uvs)
            {
                minU = Mathf.Min(minU, uv.x);
                minV = Mathf.Min(minV, uv.y);
            }

            MaterialPropertyBlock props = new MaterialPropertyBlock();
            renderer.GetPropertyBlock(props);
            props.SetVector("_AtlasTransform", new Vector4(minU, minV, sprite.rect.width / sprite.texture.width, sprite.rect.height / sprite.texture.height));
            props.SetVector("_ObjectScale", Vector4.one);
            props.SetTexture("_MainTex", sprite.texture);
            renderer.SetPropertyBlock(props);
            outline.SetActive(Global.main.Paused && Mod.Enabled);
            return outline;
        }
        private void UpdateOutlines(bool paused)
        {
            if (pivotOutlines.Count == 0 && pivotRoots.Count == 0)
            {
                return;
            }
            List<PersonBehaviour> stale = new List<PersonBehaviour>();
            foreach (KeyValuePair<PersonBehaviour, LimbBehaviour> pair in pivotRoots)
            {
                if (pair.Key == null || !PoseSkeleton.Alive(pair.Value))
                {
                    stale.Add(pair.Key);
                }
            }
            foreach (PersonBehaviour person in stale)
            {
                ClearPivot(person);
            }
            bool visible = paused && Mod.Enabled;
            foreach (GameObject outline in pivotOutlines.Values)
            {
                if (outline != null && outline.activeSelf != visible)
                {
                    outline.SetActive(visible);
                }
            }
        }

        private static bool CanUsePauseInput()
        {
            return Mod.Enabled
                && Global.main != null
                && Global.main.Paused
                && SelectionController.Main != null
                && !Global.main.UILock
                && !DialogBox.IsAnyDialogboxOpen
                && !Global.ActiveUiBlock
                && !Global.main.GetPausedMenu();
        }
        private static LimbBehaviour GetLimb(PhysicalBehaviour phys, bool requireDraggable = true)
        {
            if (phys == null || (requireDraggable && phys.GetComponentInChildren<Undraggable>() != null))
            {
                return null;
            }
            if (phys.TryGetComponent(out LimbBehaviour limb) && PoseSkeleton.Alive(limb))
            {
                return limb;
            }
            return null;
        }
        private static bool CanHandle(PhysicalBehaviour target, bool ignoreSelection = false)
        {
            LimbBehaviour targetLimb = GetLimb(target);
            if (targetLimb == null)
            {
                return false;
            }
            if (ignoreSelection)
            {
                return true;
            }
            IList<PhysicalBehaviour> selected = SelectionController.Main.SelectedObjects;
            if (selected.Count == 0 || (selected.Count == 1 && (selected[0] == null || selected[0] == target)))
            {
                return true;
            }
            PersonBehaviour singlePerson = targetLimb.Person;
            if (singlePerson == null)
            {
                return false;
            }

            List<PhysicalBehaviour> nonLimbs = null;
            foreach (PhysicalBehaviour item in selected)
            {
                if (item == null || item == target)
                {
                    continue;
                }
                if (item.TryGetComponent(out LimbBehaviour itemLimb))
                {
                    if (itemLimb.Person != singlePerson)
                    {
                        return false;
                    }
                }
                else
                {
                    if (nonLimbs == null)
                    {
                        nonLimbs = new List<PhysicalBehaviour>();
                    }
                    nonLimbs.Add(item);
                }
            }
            if (nonLimbs != null)
            {
                HashSet<PhysicalBehaviour> heldProps = CollectHeldProps(singlePerson);
                foreach (PhysicalBehaviour prop in nonLimbs)
                {
                    if (!heldProps.Contains(prop))
                    {
                        return false;
                    }
                }
            }
            return true;
        }
        private static HashSet<PhysicalBehaviour> CollectHeldProps(PersonBehaviour person)
        {
            HashSet<PhysicalBehaviour> props = new HashSet<PhysicalBehaviour>();
            if (person == null || person.Limbs == null)
            {
                return props;
            }
            foreach (LimbBehaviour limb in person.Limbs)
            {
                PhysicalBehaviour held = PoseSkeleton.HeldBy(limb);
                if (held == null || !props.Add(held) || held.rigidbody == null)
                {
                    continue;
                }
                foreach (FixedJoint2D fixedJoint in held.rigidbody.GetComponents<FixedJoint2D>())
                {
                    Rigidbody2D connected = fixedJoint.connectedBody;
                    if (connected != null && connected.GetComponent<LimbBehaviour>() == null && connected.TryGetComponent(out PhysicalBehaviour attached))
                    {
                        props.Add(attached);
                    }
                }
            }
            return props;
        }
        private void CheckDoubleClick()
        {
            if (clickDragging && InputSystem.Held("drag") && Vector2.Distance(Input.mousePosition, lastClickPos) > 10f)
            {
                ResetClick();
            }
            if (InputSystem.Up("drag"))
            {
                clickDragging = false;
            }
            if (!InputSystem.Down("drag"))
            {
                return;
            }

            ToolControllerBehaviour tool = Global.main.ToolControllerBehaviour;
            if (tool == null || !(tool.CurrentTool is DragTool) || InputSystem.Held("fast") || preSelectedCount > 1)
            {
                ResetClick();
                return;
            }
            LimbBehaviour clicked = GetLimb(SelectionController.Main.CurrentlyUnderMouse);
            if (clicked == null || clicked.Person == null)
            {
                ResetClick();
                return;
            }

            bool isDouble = lastClickLimb != null
                && lastClickLimb.Person == clicked.Person
                && Time.unscaledTime - lastClickTime <= 0.35f
                && Vector2.Distance(Input.mousePosition, lastClickPos) <= 25f;
            if (isDouble)
            {
                SelectPerson(clicked);
                ResetClick();
            }
            else
            {
                lastClickTime = Time.unscaledTime;
                lastClickLimb = clicked;
                lastClickPos = Input.mousePosition;
                clickDragging = true;
            }
        }
        private void SelectPerson(LimbBehaviour limb)
        {
            PoseSkeleton tempSkeleton = new PoseSkeleton();
            if (!tempSkeleton.Build(limb, limb.Person != null ? GetPivotRoot(limb.Person) : null))
            {
                return;
            }
            List<PhysicalBehaviour> selectable = new List<PhysicalBehaviour>();
            foreach (PoseSkeleton.LimbNode node in tempSkeleton.Nodes)
            {
                PhysicalBehaviour phys = node.Limb.PhysicalBehaviour;
                if (phys.Selectable && phys.GetComponentInChildren<Undraggable>() == null)
                {
                    selectable.Add(phys);
                }
            }
            if (selectable.Count > 0)
            {
                SelectionController.Main.Select(selectable, false);
            }
        }
        private void ResetClick()
        {
            lastClickTime = -10f;
            lastClickLimb = null;
            clickDragging = false;
        }
        private LimbBehaviour PickDragLimb(IList<PhysicalBehaviour> selected, LimbBehaviour clicked)
        {
            List<LimbBehaviour> limbs = new List<LimbBehaviour>();
            HashSet<LimbBehaviour> selectedSet = new HashSet<LimbBehaviour>();
            foreach (PhysicalBehaviour phys in selected)
            {
                LimbBehaviour limb = GetLimb(phys);
                if (limb != null && selectedSet.Add(limb))
                {
                    limbs.Add(limb);
                }
            }
            if (limbs.Count == 0)
            {
                return null;
            }
            if (limbs.Count == 1)
            {
                return limbs[0];
            }

            HashSet<LimbBehaviour> seen = new HashSet<LimbBehaviour>();
            PoseSkeleton bestSkeleton = null;
            int bestCount = -1;
            bool bestHasClick = false;
            bool bestHasRoot = false;

            foreach (LimbBehaviour start in limbs)
            {
                if (seen.Contains(start))
                {
                    continue;
                }
                PoseSkeleton candidate = new PoseSkeleton();
                if (!candidate.Build(start, start.Person != null ? GetPivotRoot(start.Person) : null))
                {
                    seen.Add(start);
                    continue;
                }

                int count = 0;
                bool hasClick = false;
                bool hasRoot = candidate.Root != null && selectedSet.Contains(candidate.Root.Limb);
                foreach (PoseSkeleton.LimbNode node in candidate.Nodes)
                {
                    seen.Add(node.Limb);
                    if (!selectedSet.Contains(node.Limb))
                    {
                        continue;
                    }
                    count++;
                    if (node.Limb == clicked)
                    {
                        hasClick = true;
                    }
                }

                bool betterSkeleton = count > bestCount;
                if (!betterSkeleton && count == bestCount)
                {
                    if (hasClick != bestHasClick)
                    {
                        betterSkeleton = hasClick;
                    }
                    else
                    {
                        betterSkeleton = hasRoot && !bestHasRoot;
                    }
                }
                if (betterSkeleton)
                {
                    bestSkeleton = candidate;
                    bestCount = count;
                    bestHasClick = hasClick;
                    bestHasRoot = hasRoot;
                }
            }
            if (bestSkeleton == null || bestSkeleton.Root == null)
            {
                return clicked;
            }

            PoseSkeleton.LimbNode bestNode = null;
            int bestDepth = int.MaxValue;
            int bestSubtree = -1;
            float bestDist = float.MaxValue;
            bool bestIsClick = false;

            foreach (PoseSkeleton.LimbNode node in bestSkeleton.Nodes)
            {
                if (!selectedSet.Contains(node.Limb))
                {
                    continue;
                }
                int depth = bestSkeleton.NodeDepth(node);
                int subtree = PoseSkeleton.SubtreeSize(node);
                float dist = clicked != null ? Vector2.Distance(node.Transform.position, clicked.transform.position) : 0;
                bool isClick = node.Limb == clicked;

                bool betterNode = depth < bestDepth;
                if (!betterNode && depth == bestDepth)
                {
                    if (isClick != bestIsClick)
                    {
                        betterNode = isClick;
                    }
                    else if (subtree != bestSubtree)
                    {
                        betterNode = subtree > bestSubtree;
                    }
                    else
                    {
                        betterNode = dist < bestDist;
                    }
                }

                if (betterNode)
                {
                    bestNode = node;
                    bestDepth = depth;
                    bestSubtree = subtree;
                    bestDist = dist;
                    bestIsClick = isClick;
                }
            }
            return bestNode != null ? bestNode.Limb : clicked;
        }
        private static void HideContextMenu()
        {
            if (Global.main == null)
            {
                return;
            }
            ToolControllerBehaviour tool = Global.main.ToolControllerBehaviour;
            if (tool != null && tool.contextMenu != null && tool.contextMenu.isOpen)
            {
                tool.contextMenu.Hide();
            }
            if (SelectionController.Main != null)
            {
                SelectionController.Main.ClearSelection();
            }
        }
        private static Vector2 MouseWorld()
        {
            Vector3 mousePos = Input.mousePosition;
            mousePos.z = -Global.main.camera.transform.position.z;
            return Global.main.camera.ScreenToWorldPoint(mousePos);
        }
        private float KeyRotateDelta()
        {
            if (InputSystem.Down("left") || InputSystem.Down("right"))
            {
                keySpeed = 1f;
            }
            if (InputSystem.Held("left") || InputSystem.Held("right"))
            {
                keySpeed += Time.unscaledDeltaTime * 15f;
            }
            float delta = (InputSystem.Held("left") ? 140f : 0) - (InputSystem.Held("right") ? 140f : 0);
            if (delta == 0)
            {
                return 0;
            }
            if (InputSystem.Held("fast"))
            {
                delta *= 3f;
            }
            return delta * Time.unscaledDeltaTime * Mathf.Clamp(keySpeed * 0.1f, 0.7f, 2.5f);
        }

        private void LockPauseDrag(Vector2 mouse)
        {
            IList<PhysicalBehaviour> selected = SelectionController.Main.SelectedObjects;
            bool fast = InputSystem.Held("fast");
            PhysicalBehaviour hovered = SelectionController.Main.CurrentlyUnderMouse;
            if (hovered != null)
            {
                bool keepSelection = fast || selected.Contains(hovered);
                if (keepSelection && !CanHandle(hovered, false))
                {
                    return;
                }
            }

            List<PhysicalBehaviour> hits = new List<PhysicalBehaviour>();
            foreach (Collider2D hit in Physics2D.OverlapPointAll(mouse))
            {
                if (hit != null && hit.TryGetComponent(out PhysicalBehaviour phys))
                {
                    hits.Add(phys);
                }
            }
            if (hovered == null)
            {
                foreach (PhysicalBehaviour phys in hits)
                {
                    if ((fast || selected.Contains(phys)) && !CanHandle(phys, false))
                    {
                        return;
                    }
                }
            }

            HashSet<PersonBehaviour> people = new HashSet<PersonBehaviour>();
            if (hovered != null)
            {
                bool keepSelection = fast || selected.Contains(hovered);
                if (CanHandle(hovered, !keepSelection) && hovered.TryGetComponent(out LimbBehaviour hoveredLimb) && hoveredLimb.Person != null)
                {
                    people.Add(hoveredLimb.Person);
                }
            }
            foreach (PhysicalBehaviour phys in hits)
            {
                bool keepSelection = fast || selected.Contains(phys);
                if (CanHandle(phys, !keepSelection) && phys.TryGetComponent(out LimbBehaviour hitLimb) && hitLimb.Person != null)
                {
                    people.Add(hitLimb.Person);
                }
            }
            if (people.Count == 0)
            {
                return;
            }

            ResetDragLocks();
            foreach (PersonBehaviour person in people)
            {
                if (person == null || person.Limbs == null)
                {
                    continue;
                }
                foreach (LimbBehaviour personLimb in person.Limbs)
                {
                    if (personLimb == null || personLimb.PhysicalBehaviour == null)
                    {
                        continue;
                    }
                    SuppressOverride(personLimb.PhysicalBehaviour);
                }
                foreach (PhysicalBehaviour prop in CollectHeldProps(person))
                {
                    SuppressOverride(prop);
                }
            }
        }
        private void SuppressOverride(PhysicalBehaviour phys)
        {
            if (suppressedOverrides.ContainsKey(phys))
            {
                return;
            }
            suppressedOverrides[phys] = phys.PauseDragOverride;
            phys.PauseDragOverride = false;
        }
        private void ResetDragLocks()
        {
            foreach (KeyValuePair<PhysicalBehaviour, bool> pair in suppressedOverrides)
            {
                if (pair.Key != null)
                {
                    pair.Key.PauseDragOverride = pair.Value;
                }
            }
            suppressedOverrides.Clear();
        }

        private void PrepareGroupSession(IList<PhysicalBehaviour> selected, PhysicalBehaviour hovered, Vector2 mouse)
        {
            EndGroupSession();
            groupActive = true;

            List<PhysicalBehaviour> candidates = new List<PhysicalBehaviour>();
            bool hoveredSelected = hovered != null && selected.Contains(hovered);
            if (hoveredSelected)
            {
                candidates.Add(hovered);
            }
            foreach (PhysicalBehaviour item in selected)
            {
                if (item != null && item != hovered)
                {
                    candidates.Add(item);
                }
            }
            if (hovered != null && !hoveredSelected)
            {
                candidates.Add(hovered);
            }
            foreach (Collider2D hit in Physics2D.OverlapPointAll(mouse))
            {
                if (hit != null && hit.TryGetComponent(out PhysicalBehaviour phys))
                {
                    candidates.Add(phys);
                }
            }

            HashSet<LimbBehaviour> covered = new HashSet<LimbBehaviour>();
            foreach (PhysicalBehaviour candidate in candidates)
            {
                AddGroupCandidate(candidate, covered);
            }
        }
        private void AddGroupCandidate(PhysicalBehaviour phys, HashSet<LimbBehaviour> covered)
        {
            if (phys == null || !phys.PauseDragOverride)
            {
                return;
            }
            LimbBehaviour limb = GetLimb(phys);
            if (limb == null || covered.Contains(limb))
            {
                return;
            }
            PoseSkeleton groupSkeleton = new PoseSkeleton();
            if (!groupSkeleton.Build(limb, limb))
            {
                return;
            }
            foreach (PoseSkeleton.LimbNode node in groupSkeleton.Nodes)
            {
                covered.Add(node.Limb);
            }
            groupSkeletons.Add(groupSkeleton);
        }
        private void UpdateGroupSession(IList<PhysicalBehaviour> selected, PhysicalBehaviour active)
        {
            if (SessionActive)
            {
                EndSingleSession();
            }
            if (!groupActive)
            {
                PrepareGroupSession(selected, active, MouseWorld());
            }
            if (groupSkeletons.Count == 0)
            {
                return;
            }

            HashSet<PhysicalBehaviour> selectedSet = new HashSet<PhysicalBehaviour>();
            foreach (PhysicalBehaviour item in selected)
            {
                if (item != null)
                {
                    selectedSet.Add(item);
                }
            }

            foreach (PoseSkeleton groupSkeleton in groupSkeletons)
            {
                if (groupSkeleton.Root == null || groupSkeleton.Root.Transform == null || !PoseSkeleton.Alive(groupSkeleton.Root.Limb))
                {
                    continue;
                }
                if (!selectedSet.Contains(groupSkeleton.Root.Limb.PhysicalBehaviour))
                {
                    continue;
                }
                Vector3 pos3 = groupSkeleton.Root.Transform.position;
                groupSkeleton.Root.WorldPos = new Vector2(pos3.x, pos3.y);
                groupSkeleton.Root.OrigZ = pos3.z;
                PoseSkeleton.ReadBasis(groupSkeleton.Root.Transform, out groupSkeleton.Root.WorldAngle, out _, out _);
                groupSkeleton.Solve();
                groupSkeleton.Commit(null);
                if (Mod.StopOnPause && groupSkeleton.Person != null)
                {
                    touchedPeople.Add(groupSkeleton.Person);
                }
            }
        }
        private void BeginSession(LimbBehaviour limb, Vector2 mouseWorld)
        {
            EndSession();
            PoseSkeleton newSkeleton = new PoseSkeleton();
            LimbBehaviour rootOverride = limb.Person != null ? GetPivotRoot(limb.Person) : null;
            if (!newSkeleton.Build(limb, rootOverride))
            {
                return;
            }
            PoseSkeleton.LimbNode node = newSkeleton.FindNode(limb);
            if (node == null)
            {
                return;
            }

            skeleton = newSkeleton;
            grabbed = node;
            sessionLimb = limb;
            keySpeed = 1f;
            startMouse = mouseWorld;
            lastMouse = mouseWorld;
            activeHand = PoseSkeleton.FindTipHand(node);

            if (node == skeleton.Root || node.Parent == null)
            {
                mode = DragMode.Root;
                startRootPos = skeleton.Root.WorldPos;
                startRootRot = skeleton.Root.WorldAngle;
                rootKeyAngle = 0;
                activeHand = null;
                skeleton.Commit(null);
                return;
            }

            if (Mod.IkChainFollow && skeleton.TryResolveIkPair(node, rootOverride, out PoseSkeleton.LimbNode upper, out PoseSkeleton.LimbNode lower, out bool isFootTip, out bool isFootAnchor))
            {
                mode = DragMode.Ik;
                ikUpper = upper;
                ikLower = lower;
                fromFootRoot = isFootAnchor;
                if (isFootAnchor)
                {
                    grabPoint = PoseSkeleton.WorldToNodeLocal(node, mouseWorld);
                    grabOffset = Vector2.zero;
                    activeHand = null;
                }
                else
                {
                    SetGrab(node, mouseWorld, (isFootTip ? 0.04f : 0.08f) * skeleton.UnitScale);
                    activeHand = isFootTip ? node : (PoseSkeleton.HeldBy(node.Limb) != null ? node : PoseSkeleton.FindTipHand(node));
                }
                bendDir = skeleton.GetBendDir(ikUpper, ikLower, GetLowerGrabPoint(), grabbed != ikLower ? grabbed : null, 1f);
                skeleton.Commit(activeHand);
                return;
            }

            mode = DragMode.Pivot;
            targetAngle = node.LocalAngle;
            Vector2 pivot = PoseSkeleton.GetPivot(node);
            Vector2 dir = mouseWorld - pivot;
            if (dir.magnitude < 0.05f * skeleton.UnitScale)
            {
                Vector2 leverLocal = (node.SpriteCenter - node.PivotLocal).magnitude >= 0.05f ? node.SpriteCenter : node.GripLocal;
                dir = PoseSkeleton.LocalToWorld(node, leverLocal) - pivot;
            }
            if (dir.magnitude < 0.01f * skeleton.UnitScale)
            {
                dir = Vector2.right;
            }
            lastPivotAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            skeleton.Commit(null);
        }
        private void SetGrab(PoseSkeleton.LimbNode node, Vector2 mouseWorld, float minLever)
        {
            Vector2 raw = PoseSkeleton.WorldToNodeLocal(node, mouseWorld);
            if ((raw - node.PivotLocal).magnitude * skeleton.UnitScale < minLever)
            {
                grabPoint = (node.GripLocal - node.PivotLocal).magnitude >= (node.SpriteCenter - node.PivotLocal).magnitude ? node.GripLocal : node.SpriteCenter;
                grabOffset = PoseSkeleton.LocalToWorld(node, grabPoint) - mouseWorld;
            }
            else
            {
                grabPoint = raw;
                grabOffset = Vector2.zero;
            }
        }
        private Vector2 GetLowerGrabPoint()
        {
            if (grabbed == ikLower)
            {
                return grabPoint;
            }
            return PoseSkeleton.WorldToNodeLocal(ikLower, PoseSkeleton.LocalToWorld(grabbed, grabPoint));
        }
        private void UpdateSession(Vector2 mouseWorld, float rotDelta)
        {
            if (skeleton == null || grabbed == null || skeleton.Root == null || grabbed.Transform == null || skeleton.Root.Transform == null)
            {
                EndSession();
                return;
            }

            Vector2 mouseDelta = mouseWorld - lastMouse;
            lastMouse = mouseWorld;

            if (mode == DragMode.Root)
            {
                rootKeyAngle += rotDelta;
                skeleton.Root.WorldPos = mouseWorld + PoseSkeleton.Rotate2D(startRootPos - startMouse, rootKeyAngle);
                skeleton.Root.WorldAngle = startRootRot + rootKeyAngle;
                skeleton.Solve();
                skeleton.Commit(null);
            }
            else if (mode == DragMode.Pivot)
            {
                UpdatePivotDrag(mouseWorld, rotDelta);
            }
            else if (mode == DragMode.Ik)
            {
                UpdateIkDrag(mouseWorld, mouseDelta, rotDelta);
            }
        }
        private void UpdatePivotDrag(Vector2 mouseWorld, float rotDelta)
        {
            float unit = skeleton.UnitScale;
            Vector2 dir = mouseWorld - PoseSkeleton.GetPivot(grabbed);
            float radius = dir.magnitude;
            if (Mathf.Abs(rotDelta) > 0.0001f)
            {
                skeleton.RotateJoint(grabbed, rotDelta);
                skeleton.Propagate(grabbed.Parent);
                targetAngle = grabbed.LocalAngle;
                if (radius > 0.02f * unit)
                {
                    lastPivotAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                }
            }
            else if (radius > 0.02f * unit)
            {
                float currentAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                float diff = Mathf.DeltaAngle(lastPivotAngle, currentAngle);
                lastPivotAngle = currentAngle;
                targetAngle += diff * Mathf.Clamp01((radius - 0.02f * unit) / (0.06f * unit));
                float step = targetAngle - grabbed.LocalAngle;
                if (Mathf.Abs(step) > 0.0001f)
                {
                    skeleton.RotateJoint(grabbed, step);
                    skeleton.Propagate(grabbed.Parent);
                }
            }
            skeleton.Commit(activeHand);
        }
        private void UpdateIkDrag(Vector2 mouseWorld, Vector2 mouseDelta, float rotDelta)
        {
            float unit = skeleton.UnitScale;
            if (Mathf.Abs(rotDelta) > 0.0001f)
            {
                if (!fromFootRoot && grabbed != ikLower && grabbed.Limb != null)
                {
                    footLocked = true;
                }
                skeleton.RotateJoint(grabbed, rotDelta);
                skeleton.Propagate(grabbed.Parent);
                Vector2 afterPoint = GetLowerGrabPoint();
                bendDir = skeleton.GetBendDir(ikUpper, ikLower, afterPoint, grabbed != ikLower ? grabbed : null, bendDir);
                grabOffset = PoseSkeleton.LocalToWorld(ikLower, afterPoint) - mouseWorld;
                skeleton.Commit(activeHand);
                return;
            }

            Vector2 lowerGrab = GetLowerGrabPoint();
            Vector2 target = mouseWorld + grabOffset;
            if ((target - PoseSkeleton.LocalToWorld(ikLower, lowerGrab)).magnitude <= 0.0001f * unit)
            {
                skeleton.Commit(activeHand);
                return;
            }

            float maxStep = Mathf.Clamp((mouseDelta.magnitude / unit) * 210f, 0.45f, 25f);
            float upperStart = ikUpper.LocalAngle;
            float lowerStart = ikLower.LocalAngle;
            float footStart = grabbed.LocalAngle;
            float lowerRotStart = ikLower.WorldAngle;
            bool freeFoot = !fromFootRoot && grabbed != ikLower && grabbed.Limb != null && !footLocked;

            if (freeFoot)
            {
                AimFoot(target, maxStep, true);
                lowerGrab = GetLowerGrabPoint();
            }

            skeleton.SolveTwoBone(ikUpper, ikLower, lowerGrab, target, bendDir, maxStep);

            if (fromFootRoot)
            {
                float lowerDelta = Mathf.DeltaAngle(lowerRotStart, ikLower.WorldAngle);
                if (Mathf.Abs(lowerDelta) > 0.001f)
                {
                    float remainingIk = Mathf.Min(Mathf.Max(0, maxStep - Mathf.Abs(ikUpper.LocalAngle - upperStart)), Mathf.Max(0, maxStep - Mathf.Abs(ikLower.LocalAngle - lowerStart)));
                    CounterRotateFoot(Mathf.Clamp(-lowerDelta, -maxStep, maxStep), remainingIk, target);
                }
            }
            if (freeFoot)
            {
                float footBudget = Mathf.Max(0, maxStep - Mathf.Abs(grabbed.LocalAngle - footStart));
                if (footBudget > 0.0001f)
                {
                    if ((PoseSkeleton.LocalToWorld(grabbed, grabPoint) - target).magnitude > 0.002f * unit)
                    {
                        AimFoot(target, footBudget, false);
                    }
                    else
                    {
                        float lowerDelta = Mathf.DeltaAngle(lowerRotStart, ikLower.WorldAngle);
                        if (Mathf.Abs(lowerDelta) > 0.001f)
                        {
                            float remainingIk = Mathf.Min(Mathf.Max(0, maxStep - Mathf.Abs(ikUpper.LocalAngle - upperStart)), Mathf.Max(0, maxStep - Mathf.Abs(ikLower.LocalAngle - lowerStart)));
                            CounterRotateFoot(Mathf.Clamp(-lowerDelta * 0.55f, -footBudget, footBudget), remainingIk, target);
                        }
                    }
                }
            }
            skeleton.Commit(activeHand);
        }
        private void AimFoot(Vector2 target, float maxStep, bool smooth)
        {
            float unit = skeleton.UnitScale;
            Vector2 ankle = PoseSkeleton.GetPivot(grabbed);
            Vector2 currentDir = PoseSkeleton.LocalToWorld(grabbed, grabPoint) - ankle;
            Vector2 desiredDir = target - ankle;
            if (currentDir.magnitude < 0.015f * unit || desiredDir.magnitude < 0.015f * unit)
            {
                return;
            }

            float delta = Vector2.SignedAngle(currentDir, desiredDir);
            if (smooth)
            {
                delta *= 0.65f * Mathf.Clamp01((desiredDir.magnitude - 0.015f * unit) / (0.04f * unit));
            }

            float step = Mathf.Clamp(delta, -maxStep, maxStep);
            if (Mathf.Abs(step) > 0.0001f)
            {
                skeleton.RotateJoint(grabbed, step);
                skeleton.Propagate(grabbed.Parent);
            }
        }
        private void CounterRotateFoot(float counterDelta, float remainingIk, Vector2 target)
        {
            if (Mathf.Abs(counterDelta) <= 0.0001f)
            {
                return;
            }

            PoseSkeleton.JointSnapshot savedFoot = PoseSkeleton.JointSnapshot.Capture(grabbed);
            PoseSkeleton.JointSnapshot savedUpper = PoseSkeleton.JointSnapshot.Capture(ikUpper);
            PoseSkeleton.JointSnapshot savedLower = PoseSkeleton.JointSnapshot.Capture(ikLower);
            float distBefore = (PoseSkeleton.LocalToWorld(grabbed, grabPoint) - target).magnitude;

            skeleton.RotateJoint(grabbed, counterDelta);
            skeleton.Propagate(grabbed.Parent);
            if (remainingIk > 0.0001f)
            {
                skeleton.SolveTwoBone(ikUpper, ikLower, GetLowerGrabPoint(), target, bendDir, remainingIk);
            }

            if ((PoseSkeleton.LocalToWorld(grabbed, grabPoint) - target).magnitude > distBefore + 0.002f * skeleton.UnitScale)
            {
                savedFoot.Restore(grabbed);
                savedUpper.Restore(ikUpper);
                savedLower.Restore(ikLower);
                skeleton.Propagate(ikUpper.Parent);
            }
        }

        private void OnUnpause()
        {
            if (Mod.Enabled && Mod.StopOnPause && touchedPeople.Count > 0)
            {
                Physics2D.SyncTransforms();
                foreach (PersonBehaviour person in touchedPeople)
                {
                    if (person == null)
                    {
                        continue;
                    }
                    StopPerson(person, true);
                    stopTicks[person] = 2;
                }
            }
            touchedPeople.Clear();
            ResetClick();
            EndSession();
            if (Mod.Enabled && Mod.ResetPivotOnUnpause && pivotRoots.Count > 0)
            {
                ClearAllPivots();
            }
        }
        private static void StopPerson(PersonBehaviour person, bool zeroMotor)
        {
            if (person == null || person.Limbs == null)
            {
                return;
            }
            foreach (LimbBehaviour limb in person.Limbs)
            {
                if (limb == null || limb.PhysicalBehaviour == null)
                {
                    continue;
                }
                Rigidbody2D body = limb.PhysicalBehaviour.rigidbody;
                if (body != null)
                {
                    body.velocity = Vector2.zero;
                    body.angularVelocity = 0;
                }
                if (zeroMotor && limb.HasJoint && limb.Joint != null)
                {
                    JointMotor2D motor = limb.Joint.motor;
                    motor.motorSpeed = 0;
                    limb.Joint.motor = motor;
                }
                PhysicalBehaviour held = PoseSkeleton.HeldBy(limb);
                if (held != null && held.rigidbody != null)
                {
                    held.rigidbody.velocity = Vector2.zero;
                    held.rigidbody.angularVelocity = 0;
                }
            }
        }
    }
}

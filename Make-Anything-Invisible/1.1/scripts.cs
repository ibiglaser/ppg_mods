using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Mod
{
    [SkipSerialisation]
    public class OriginalEffectsData : MonoBehaviour
    {
        public bool SpawnSpawnParticles;
        public bool ForceNoChargeParticles;
        public bool DisplayBloodDecals;

        public Dictionary<Transform, Vector3> OriginalScales = new Dictionary<Transform, Vector3>();
    }

    public class Mod
    {
        public static void Main()
        {
            ModAPI.OnItemSpawned += OnItemSpawned;
        }

        private static void OnItemSpawned(object sender, UserSpawnEventArgs args)
        {
            GameObject spawnedObj = args.Instance;
            if (spawnedObj == null) return;

            if (spawnedObj.TryGetComponent<BulbBehaviour>(out _)) return;

            ProcessHierarchy(spawnedObj.transform);
        }

        private static void ProcessHierarchy(Transform root)
        {
            List<Transform> allTransforms = new List<Transform>(root.GetComponentsInChildren<Transform>(true));

            foreach (Transform current in allTransforms)
            {
                if (current == null) continue;

                if (current.TryGetComponent<PhysicalBehaviour>(out var phys) && phys.ContextMenuOptions != null)
                {
                    RegisterContextMenuButtons(phys);
                }
                else
                {
                    if (current.TryGetComponent<InvisibleOptionInContextMenu>(out var invisibleOptionInContextMenu))
                    {
                        UnityEngine.Object.Destroy(invisibleOptionInContextMenu);
                    }
                }
            }
        }

        private static void RegisterContextMenuButtons(PhysicalBehaviour phys)
        {
            GameObject obj = phys.gameObject;

            phys.ContextMenuOptions.Buttons.AddRange(new ContextMenuButton[]
            {           
                new ContextMenuButton(
                    () => HasSelectionWithoutComponent<InvisibleOptionInContextMenu>(),
                    "_AddInvisibility_ContextMenuButton",
                    "Add Invisibility",
                    "Add Invisibility",
                    () => AddInvis(phys, obj)),

                new ContextMenuButton(
                    () => HasSelectionWithComponent<InvisibleOptionInContextMenu>(),
                    "_DisableInvisibility_ContextMenuButton",
                    "Disable Invisibility",
                    "Disable Invisibility",
                    () => DisableInvis(phys, obj)),

                new ContextMenuButton(
                    () => HasSelectionWithComponent<InvisibleOptionInContextMenu>(),
                    "_TogglesVisibilityInDetailView_ContextMenuButton",
                    () => {
                        if (obj.TryGetComponent<InvisibleOptionInContextMenu>(out var invis))
                        {
                            return $"{(invis.VisibleInDetailView ? "Hide" : "Show")} In Detail View";
                        }
                        return "Toggle Detail View Visibility";
                    },
                    "Toggle Detail View Visibility",
                    () => ToggleInvis(phys, obj)),

                new ContextMenuButton(
                     () => HasSelectionWithoutComponent<OriginalEffectsData>(),
                     "_HideEffects_ContextMenuButton",
                     "Hide Extra VFX",
                     "Hide Extra VFX",
                     () => HideObjectEffects(phys, obj)),

                new ContextMenuButton(
                    () => HasSelectionWithComponent<OriginalEffectsData>(),
                    "_RestoreEffects_ContextMenuButton",
                    "Restore Extra VFX",
                    "Restores previously Hided Extra VFX",
                    () => RestoreObjectEffects(phys, obj)),
                });
        }

        private static void AddInvis(PhysicalBehaviour phys, GameObject obj)
        {
            var invis = obj.GetOrAddComponent<InvisibleOptionInContextMenu>();
            invis.Invisible = true;
            invis.UpdateVisibility();
            ModAPI.Notify($"Added Invisibility To {obj.name}");
        }
        private static void DisableInvis(PhysicalBehaviour phys, GameObject obj)
        {
            if (obj.TryGetComponent<InvisibleOptionInContextMenu>(out var invis))
            {
                invis.Invisible = false;
                invis.UpdateVisibility();
                UnityEngine.Object.Destroy(invis);
                ModAPI.Notify($"Disabled Invisibility From {obj.name}");
            }
        }
        private static void ToggleInvis(PhysicalBehaviour phys, GameObject obj)
        {
            if (obj.TryGetComponent<InvisibleOptionInContextMenu>(out var invis))
            {
                invis.VisibleInDetailView = !invis.VisibleInDetailView;
                invis.UpdateVisibility();
                ModAPI.Notify($"{obj.name} Now {(invis.VisibleInDetailView ? "Visible" : "Invisible")} In Detail");
            }
        }
        private static void HideObjectEffects(PhysicalBehaviour phys, GameObject obj)
        {
            if (obj.TryGetComponent<OriginalEffectsData>(out _)) return;

            var memory = obj.AddComponent<OriginalEffectsData>();

            memory.SpawnSpawnParticles = phys.SpawnSpawnParticles;
            memory.ForceNoChargeParticles = phys.ForceNoChargeParticles;
            memory.DisplayBloodDecals = phys.DisplayBloodDecals;

            if (phys.SpawnSpawnParticles)
            {
                phys.SpawnSpawnParticles = false;
                phys.ForceNoChargeParticles = true;
                phys.DisplayBloodDecals = false;
            }

            if (obj.TryGetComponent<LimbBehaviour>(out _)) return;

            GameObject rootObj = obj.transform.root.gameObject;
            if (!rootObj.TryGetComponent<SerialiseInstructions>(out var instructions)) return;

            var transformsList = new List<Transform>(instructions.RelevantTransforms ?? Array.Empty<Transform>());
            bool listChanged = false;

            foreach (Transform child in rootObj.transform)
            {
                if (ShouldSkipAddTransform(rootObj.name, child, transformsList)) continue;

                transformsList.Add(child);
                listChanged = true;
            }

            if (listChanged)
            {
                instructions.RelevantTransforms = transformsList.ToArray();
            }

            if (instructions.RelevantTransforms == null || instructions.RelevantTransforms.Length == 0) return;

            int affectedCount = 0;
            foreach (Transform t in instructions.RelevantTransforms)
            {
                if (t == null || ShouldSkipScaleTransform(t)) continue;

                if (t.localScale != Vector3.zero)
                {
                    memory.OriginalScales[t] = t.localScale;

                    t.localScale = Vector3.zero;
                    affectedCount++;
                }
            }

            if (affectedCount > 0)
            {
                ModAPI.Notify($"Hided {affectedCount} effect(s) from {rootObj.name}");
            }
        }
        private static void RestoreObjectEffects(PhysicalBehaviour phys, GameObject obj)
        {
            if (!obj.TryGetComponent<OriginalEffectsData>(out var memory)) return;

            phys.SpawnSpawnParticles = memory.SpawnSpawnParticles;
            phys.ForceNoChargeParticles = memory.ForceNoChargeParticles;
            phys.DisplayBloodDecals = memory.DisplayBloodDecals;

            int restoredCount = 0;
            foreach (var kvp in memory.OriginalScales)
            {
                if (kvp.Key != null)
                {
                    kvp.Key.localScale = kvp.Value;
                    restoredCount++;
                }
            }

            UnityEngine.Object.Destroy(memory);

            ModAPI.Notify($"Restored {restoredCount} effect(s) and decals to {obj.name}");
        }

        private static bool HasSelectionWithComponent<T>() where T : Component =>
            SelectionController.Main != null &&
            SelectionController.Main.SelectedObjects.Any(obj => obj != null && obj.TryGetComponent<T>(out _));

        private static bool HasSelectionWithoutComponent<T>() where T : Component =>
            SelectionController.Main != null &&
            SelectionController.Main.SelectedObjects.Any(obj => obj != null && !obj.TryGetComponent<T>(out _));

        private static bool ShouldSkipAddTransform(string rootName, Transform child, List<Transform> currentList)
        {
            string name = child.name;
            return name == "Outline" || name == "glow sprite" || name.EndsWith("(Clone)") || name.StartsWith("Wire") || name.StartsWith("link") ||
                ((rootName == "Text Display" || rootName == "Holographic Display") && name.StartsWith("Text")) || child.TryGetComponent<PhysicalBehaviour>(out _) || currentList.Contains(child);
        }
        private static bool ShouldSkipScaleTransform(Transform t)
        {
            string name = t.name;
            return name == "Bright" || name == "TurretGun" || name == "edge" || name == "ray start" || name == "gauge" || name == "Outline" || name == "Hinge" ||
                t.gameObject.TryGetComponent<PhysicalBehaviour>(out _);
        }
    }
}

using System;using System.Collections;using System.Collections.Generic;using System.IO;using Unity;using UnityEngine;using UnityEngine.Events;using UnityEngine.SceneManagement;using UnityEngine.UI;

namespace Mod
{
    public class Requiem
    {
        public static void Main()
        {
			ModAPI.Register<Revert>();
			ModAPI.Register(
			new Modification()
			{
				OriginalItem = ModAPI.FindSpawnable("Human"),
				NameOverride = "Requiem human",
				DescriptionOverride = "When it is created, it saves a moment in time and when it dies or is deleted, it rolls back the time to it. Upon activating the head, it saves the current moment in time.<color=#FF002A>Don't create more than one Requiem creature at the same time, it can cause bugs or crash the game.",
				CategoryOverride = ModAPI.FindCategory("Entities"),
				ThumbnailOverride = ModAPI.LoadSprite("6.png"),
				AfterSpawn = (Instance) =>
				{
					if (Instance.transform.Find("Head").gameObject.GetComponent<Sender>() == null) { Instance.transform.Find("Head").gameObject.AddComponent<Sender>(); }
				}
			});
			ModAPI.Register(
			new Modification()
			{
				OriginalItem = ModAPI.FindSpawnable("Knife"),
				NameOverride = "Requiem Arrow",
				DescriptionOverride = "Gives Requem power to anyone he pierces",
				CategoryOverride = ModAPI.FindCategory("Melee"),
				ThumbnailOverride = ModAPI.LoadSprite("9.png"),
				AfterSpawn = (Instance) =>
				{
					if (Instance.GetComponent<Arrow>() == null) { Instance.AddComponent<Arrow>(); }
					Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("8.png", 40f); Instance.FixColliders();
				}
			});
        }
    }
	public class Arrow : MonoBehaviour
	{
		private void Lodged(Stabbing stabbing)
		{
			if (stabbing.victim.GetComponent<LimbBehaviour>() != null)
			{ if (stabbing.victim.transform.root.gameObject.GetComponent<PersonBehaviour>().IsAlive() && stabbing.victim.GetComponent<Transform>().root.Find("Head").gameObject.GetComponent<Sender>() == null) { stabbing.victim.GetComponent<Transform>().root.Find("Head").gameObject.AddComponent<Sender>(); }}
		}
	}
	public class Sender : MonoBehaviour
	{
		private bool Can = true; Coroutine VoidC;
		private void Awake() { if (Can) { ModAPI.CreateParticleEffect("Spark", this.gameObject.transform.position); } }
		private void Use()
		{
			if (Can) { ModAPI.CreateParticleEffect("Ricochet", this.gameObject.transform.position); GameObject.Find("ScriptV2").GetComponent<Revert>().QuickSave(); }
		}
		private void Start()
		{
			this.gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("Destroy loop", "Destroy loop", "Destroy loop", () =>
			{ this.SelfDestr(); }));
			if (Can) { ModAPI.CreateParticleEffect("Spark", this.gameObject.transform.position); GameObject.Find("ScriptV2").GetComponent<Revert>().QuickSave(); }
			this.gameObject.GetComponent<PhysicalBehaviour>().Disintegratable = false; this.gameObject.GetComponent<PhysicalBehaviour>().Deletable = false;
		}
		private void OnDisable()
		{
			if (Can == true) { Sender[] array = UnityEngine.Object.FindObjectsOfType<Sender>();
			for (int i = 0; i < array.Length; i++)
			{ if (array.Length >= 2) { array[i].SelfDestr(true);}
			  else { GameObject.Find("ScriptV2").GetComponent<Revert>().QuickReset(); }}}
		}
		public void SelfDestr(bool texts = false)
		{
			if (texts) { ModAPI.Notify("<color=#FF002A>DON'T TRY TO BREAK THE UNIVERSE AGAIN"); }
			this.gameObject.GetComponent<Sender>().Can = false;
			foreach (var rd in this.transform.root.GetComponentsInChildren<LimbBehaviour>())
			{ ModAPI.CreateParticleEffect("Disintegration", rd.gameObject.transform.position); }
			Destroy(this.gameObject.transform.root.gameObject);
		}
		private IEnumerator Revers()
		{
			yield return new WaitForSeconds(0.3f);
			foreach (var rd in this.transform.root.GetComponentsInChildren<LimbBehaviour>())
			{ Destroy(rd.gameObject); }
			StopCoroutine(VoidC);
		}
		public void Update()
		{
			if (!this.gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().IsAlive())
			{ if (VoidC == null) { VoidC = StartCoroutine(Revers()); }}
		}
	}
	
	public class Revert : MonoBehaviour
	{
		private static ObjectState[] SavedScene;
		private void Awake() { this.gameObject.transform.root.gameObject.name = "ScriptV2"; }
		
		public void QuickSave()
		{
			List<int> HashCheck = new List<int>();
			List<GameObject> SelectedObjects = new List<GameObject>();
			foreach (PhysicalBehaviour selectedObject in Global.main.PhysicalObjectsInWorld)
			{
				int objHash = selectedObject.GetHashCode();
				if (!HashCheck.Contains(objHash))
				{
					HashCheck.Add(objHash);
					if (selectedObject == null || selectedObject.gameObject == null) continue;
					SelectedObjects.Add(selectedObject.gameObject);
				}
			}
			Revert.SavedScene = ObjectStateConverter.Convert(SelectedObjects.ToArray(), new Vector3());
		}
		public void QuickReset()
		{
			if (Revert.SavedScene == null || Revert.SavedScene.Length <= 0) return;
				ClearButtonBehaviour clearer = FindObjectOfType<ClearButtonBehaviour>();
				if (clearer) clearer.ClearEverything();
			UndoControllerBehaviour.RegisterAction(
				(IUndoableAction)new PasteLoadAction(
					(IEnumerable<UnityEngine.Object>)ObjectStateConverter.Convert(Revert.SavedScene,
					new Vector3()), "Paste"));
		}
	}
}

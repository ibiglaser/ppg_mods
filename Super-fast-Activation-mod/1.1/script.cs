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

namespace Mod
{
    public class Mod
    {
        public static void OnLoad()
        {
            ModAPI.RegisterInput("Fast Use/Activation", "FUA", KeyCode.R);
        }
        public static void Main()
        {
            ModAPI.Register<Lol>();
        }
        public class Lol : MonoBehaviour
        {
            private void Update()
            {
                if (InputSystem.Held("FUA"))
                {
                    PhysicalBehaviour[] selectedObjects = new PhysicalBehaviour[SelectionController.Main.SelectedObjects.Count];
                    SelectionController.Main.SelectedObjects.CopyTo(selectedObjects, 0);
                    foreach (var SO in (selectedObjects))
                    {
						SO.gameObject.SendMessage("Use", (object)new ActivationPropagation(), SendMessageOptions.DontRequireReceiver);
					}
				}
            }
        }
    }
}

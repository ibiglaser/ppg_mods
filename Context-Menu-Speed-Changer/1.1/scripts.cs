using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Threading.Tasks;
using TMPro;
using UnityEngine.UI;
using System.Linq;
using System.Globalization;


namespace SpeedChangerContextMenuSlider
{
    public class Mod
    {
        public static void Main()
        {
            var contextMenu = ScrollSpeedController.contextMenuBehaviour;
            var newButton = GameObject.Instantiate(contextMenu.ButtonPrefab, contextMenu.ButtonParent);
            UnityEngine.Object.Destroy(newButton.GetComponent<TextUpdaterBehaviour>());
            newButton.transform.GetChild(0).gameObject.GetComponent<TextMeshProUGUI>().text = "Change Scroll Speed";
            newButton.GetComponent<Button>().onClick.AddListener(() =>
            {
                contextMenu.Hide();
                ScrollSpeedController.Instance.ChangeSpeed();
            });
            ModAPI.Register<ScrollSpeedController>();
        }
    }
    public class ScrollSpeedController : MonoBehaviour
    {
        public static ContextMenuBehaviour contextMenuBehaviour => (ContextMenuBehaviour)typeof(ContextMenuBehaviour).GetField("Instance", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static).GetValue(null);
        public ScrollRect scrollRect;
        public static ScrollSpeedController Instance;
        public void Start()
        {
            scrollRect = contextMenuBehaviour.gameObject.GetComponent<ScrollRect>();
            Instance = this;
            UpdateSpeed();
        }
        public float speed
        {
            get
            {
                return PlayerPrefs.GetFloat("contextMenuScrollSpeed", 16);
            }
            set
            {
                PlayerPrefs.SetFloat("contextMenuScrollSpeed", value);
                UpdateSpeed();
            }
        }
        public void UpdateSpeed()
        {
            if (scrollRect != null)
            {
                scrollRect.scrollSensitivity = speed;
            }
        }
        public void ChangeSpeed()
        {
            Utils.OpenFloatInputDialog<ScrollSpeedController>(speed, this, (s, e) =>
            {
                speed = e;
            }, "Enter target speed\n<size=70%>original: 16", $"current: {speed}");
        }
    }
}

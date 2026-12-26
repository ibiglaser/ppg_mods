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
        public static void OnLoad()
        {
            ModAPI.RegisterInput("[ETC] Increase the speed of time", "ETC_Increase", KeyCode.Y);
            ModAPI.RegisterInput("[ETC] Decrease the speed of time", "ETC_Decrease", KeyCode.U);
        }
        public static void Main()
        {
            ModAPI.Register<TimeEnviromentBehaviour>();
        }
    }
    public class TimeEnviromentBehaviour : MonoBehaviour
    {
        public TimeManager tm;
        public float timeScale = 1;
        private void Start()
        {
            GameObject.Find("Canvas/Catalog/settings/map settings/Environment/").GetComponent<Button>().onClick.AddListener(() =>
            {
                if (GameObject.FindObjectOfType<TimeManager>() == null)
                {
                    Initialize();
                }
            });
        }
        public void Initialize()
        {
            var prefab = GameObject.Find("Canvas/Catalog/Environment options/options/Viewport/Content/Number setting(Clone)");
            var obj = Instantiate(prefab);
            obj.transform.SetParent(GameObject.Find("Canvas/Catalog/Environment options/options/Viewport/Content").transform);
            obj.transform.localScale = new Vector3(1, 1, 1);
            tm = obj.AddComponent<TimeManager>();
            obj.transform.Find("Label container/Label").gameObject.GetComponent<TextMeshProUGUI>().text = "Time simulation speed";
            tm.inputField = obj.transform.Find("Box container/InputField (TMP)").GetComponent<TMP_InputField>();
            tm.timeEnviroment = this;
            tm.inputField.text = timeScale.ToString();
            tm.GetComponent<HasTooltipBehaviour>().Text = "Simulation speed modifier.";
            SetTimeScale(timeScale);
        }
        private void Update()
        {
            if (!Global.main.Paused && !Global.main.SlowMotion)
            {
                if (timeScale != Time.timeScale)
                {
                    SetTimeScale(timeScale);
                }
            }
            if (InputSystem.Held("ETC_Increase"))
            {
                SetTimeScale(timeScale + (Time.deltaTime / 3f));
                UpdateInputText();
            }
            if (InputSystem.Held("ETC_Decrease"))
            {
                SetTimeScale(timeScale - (Time.deltaTime / 3f));
                UpdateInputText();
            }
        }
        public void SetTimeScale(float timeScale)
        {
            ChangeTargetTime(timeScale);
            this.timeScale = timeScale;
        }
        public void UpdateInputText()
        {
            if (tm != null)
            {
                tm.inputField.text = timeScale.ToString();
            }
        }
        public void ChangeTargetTime(float timeScale)
        {
            var type = typeof(Global);
            var field = type.GetField("timeScaleTarget", BindingFlags.Instance | BindingFlags.NonPublic);
            field?.SetValue(Global.main, timeScale);
        }
    }
    public class TimeManager : MonoBehaviour
    {
        public TimeEnviromentBehaviour timeEnviroment;
        public TMP_InputField inputField;
        private void Start()
        {
            inputField.onSubmit.AddListener((s) => timeEnviroment.SetTimeScale(Convert.ToSingle(s)));
            inputField.onDeselect.AddListener((s) => timeEnviroment.SetTimeScale(Convert.ToSingle(s)));
        }
    }
}

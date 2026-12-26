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
        public static void Main()
        {
            GameObject.FindObjectOfType<CameraControlBehaviour>().MaxZoom = 1000000000000f;
        }
    }
}

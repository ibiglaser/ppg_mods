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
            ModAPI.Register<RetainedSeveredLimbsBehaviour>();
        }
    }
    public class RetainedSeveredLimbsBehaviour : MonoBehaviour
    {
        private void Start()
        {
            StartCoroutine(UpdateEverySecond());
        }
        private IEnumerator UpdateEverySecond()
        {
            yield return new WaitForSeconds(1);
            CyclCheck();
            StartCoroutine(UpdateEverySecond());
        }
        private void CyclCheck()
        {
            foreach (var limb in GameObject.FindObjectsOfType<LimbBehaviour>())
            {
                if (limb.ConnectedLimbs.Count == 0 || ConnectedLimbsIsDisabled(limb))
                {
                    limb.PhysicalBehaviour.HoldingPositions = new Vector3[] { new Vector3(0f, 0f, 0f) };
                }
            }
        }
        private bool ConnectedLimbsIsDisabled(LimbBehaviour limb)
        {
            int countConnectedLimbs = limb.ConnectedLimbs.Count;
            int countDisabledLimbs = 0;
            foreach (var l in limb.ConnectedLimbs)
            {
                if (!l.gameObject.activeSelf)
                {
                    countDisabledLimbs++;
                }
            }
            if (countDisabledLimbs == countConnectedLimbs)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}

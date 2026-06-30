using System;
using System.Collections;
using System.Collections.Generic;
using Severex.Core.Tools;
using TMPro;
using UnityEngine;

namespace Client.Tools
{
    public class DevelopConsole : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _developConsoleLog;

        private void Awake()
        {
#if RT_DEV
            _developConsoleLog.enabled = true;
            // DDebug.OnLog += UpdateConsoleLog;
#else
        _developConsoleLog.enabled = false;
#endif
        }

        private void UpdateConsoleLog(object info)
        {
            _developConsoleLog.text = info.ToString();
        }
    }
}

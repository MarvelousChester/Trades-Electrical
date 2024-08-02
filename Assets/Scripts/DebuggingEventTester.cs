using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace VARLab.TradesElectrical
{
    public class DebuggingEventTester : MonoBehaviour
    {
        [SerializeField] public bool InvokeEvents;

        public UnityEvent<Task> trigger;

        private void Update()
        {
            if (InvokeEvents)
            {
                trigger?.Invoke(Task.TerminateLightBox);
                InvokeEvents = false;
            }
        }
    }
}

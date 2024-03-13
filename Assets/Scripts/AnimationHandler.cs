using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace VARLab.TradesElectrical
{
    public class AnimationHandler : MonoBehaviour
    {
        [SerializeField]
        Animator anim;

        public enum AnimationSets
        {
            Set1,
            Set2
        }

        [SerializeField]
        AnimationSets animSet;
        
        public bool HasAnim;
        // Start is called before the first frame update
        public void TriggerAnim()
        {
            if (!HasAnim)
            {
                return;
            }
            anim.SetTrigger(animSet.ToString());
        }
    }
}

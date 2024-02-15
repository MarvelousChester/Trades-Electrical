using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace VARLab.DLX
{
    public class AnimationHandler : MonoBehaviour
    {
        [SerializeField]
        Animator anim;

        [SerializeField]
        bool Hasanim;
        // Start is called before the first frame update
        public void TriggerAnim()
        {
            if (!Hasanim)
            {
                return;
            }
            anim.SetBool("IsPlaced", true);
        }
    }
}

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace VARLab.TradesElectrical
{
    // Create interface
    // Each time new controller added, they have to add trigger and mountable type that way can easily add and remove the need of switch statements
    // It will just Loop into each and find what mountabletype corresponds to which controller and done  c
    
    public class MountingAnimationHandler : MonoBehaviour
    {
        /// <summary>
        /// Data class to hold animation details for drilling
        /// </summary>
        /// <remarks>
        /// Used for unity editor to easily add animation controller with associated mountable types to play animation
        /// with given trigger. 
        /// </remarks>
        [System.Serializable]
        public class BoxAnimations
        {
            public RuntimeAnimatorController MountAnimationController;
            public string AnimationTrigger;
            [Tooltip("Mountable types that will use controller")]
            public MountableName[] MountableTypes;
        }

        [field: SerializeField] public GameObject Drill { get; private set;}
        [field: SerializeField] public BoxAnimations[] AnimationControllers { get; private set; }

        private readonly Dictionary<MountableName, BoxAnimations> boxAnimationsMap = new();

        private void Start()
        {
            foreach (BoxAnimations boxAnim in AnimationControllers)
            {
                foreach (MountableName mountable in boxAnim.MountableTypes)
                {
                    boxAnimationsMap.Add(mountable, boxAnim);
                }
            }
        }

        /// <summary>
        /// Invoked by <see cref="BoxMounter.mountingFinalized"/>
        /// Adds animator to box and plays animation by given trigger string
        /// </summary>
        /// <param name="mountLoc">Mounted location of device that needs to be animated for drill</param>
        public void TriggerDrillAnimation(MountLocation mountLoc)
        {
            GameObject spawnedDrill = Instantiate(Drill, mountLoc.MountedItem.transform); // Animation requires drill to be child of  object
            spawnedDrill.name = "Power Drill";
            mountLoc.MountedItem.gameObject.AddComponent<Animator>();
            Animator animator = mountLoc.MountedItem.gameObject.GetComponent<Animator>();
            MountableName mountable = mountLoc.MountedItem.Name;
            BoxAnimations boxAnimations = boxAnimationsMap[mountable];
            animator.runtimeAnimatorController = boxAnimations.MountAnimationController;
            animator.SetTrigger(boxAnimations.AnimationTrigger);
        }
    }
}

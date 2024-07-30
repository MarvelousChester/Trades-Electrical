using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using VARLab.SCORM;
using VARLab.LTIPackage;

namespace VARLab.TradesElectrical
{
    public delegate void OnInitializeEvent();
    public class SCORMIntegrator : MonoBehaviour
    {
        public static SCORMIntegrator instance;
        public ScormManager ScormMnger;

        public UnityEvent OnInitialize;
        public static string LearnerId { get; private set; }
        public static bool Initialized { get; private set; } = false;

        private void Start()
        {
            /// Checks if deployed in WebGL AND if there is information from the LTI server Initialize via SCORM or
            /// Set learnerID and start Initialize Unity event
            if (ScormManager.IsDeployedWebGL && LearnerInfo.UserID == null)
            {
                ScormManager.Initialize();
                StartCoroutine(Startup());
            }
            else if(ScormManager.IsDeployedWebGL)
            {
                LearnerId = LearnerInfo.UserID;
                OnInitialize?.Invoke();
            }
        }

        private void Awake()
        {
            //Since this sim is using LTI disable auto initialization of scorm
            ScormMnger.InitializeOnStart = false;
            instance = this;
            LearnerId = SystemInfo.deviceUniqueIdentifier;

        }

        public IEnumerator Startup()
        {
            yield return new WaitUntil(() => ScormManager.Initialized);
            yield return new WaitForSeconds(2); // Race condition, should be a callback or a timeout-based wait until.
            InitializeData();
        }

        private void InitializeData()
        {
            // Must be set to incomplete at the start so that the LMS does not set to complete as soom as the student opens the Module
            ScormManager.SetCompletionStatus(StudentRecord.CompletionStatusType.incomplete);
            LearnerId = ScormManager.GetLearnerId();
            Initialized = true;
            OnInitialize?.Invoke();
            Debug.Log($"eConestoga Learner ID: {LearnerId}");
        }

        public static void Completed()
        {
            if (instance != null)
                instance._Completed();
        }

        private void _Completed()
        {
            ScormManager.SetCompletionStatus(StudentRecord.CompletionStatusType.completed);
        }

        public static bool IsCompleted()
        {
            if (instance == null)
                return false;

            return ScormManager.GetCompletionStatus() == StudentRecord.CompletionStatusType.completed;
        }
    }
}

using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using VARLab.LTIPackage;
using VARLab.SCORM;

namespace VARLab.TradesElectrical
{

    /// <summary>
    ///     Responsible for integrating SCORM/LTI login with the DLX runtime
    /// </summary>
    /// <remarks>
    ///     This will later be refactored into a 'LearnerSessionManager' which will
    ///     receive credentials from either LTI or SCORM, depending on the environment, 
    ///     then pass credentials to CloudSave and Analytics services for identification
    /// </remarks>
    public class SCORMIntegrator : MonoBehaviour
    {
        public static SCORMIntegrator instance;
        public ScormManager ScormManager;

        public UnityEvent<string> OnInitialize;
        public static string LearnerId { get; private set; }
        public static bool Initialized { get; private set; } = false;

        public static bool IsCompleted =>
            instance && ScormManager.GetCompletionStatus() == StudentRecord.CompletionStatusType.completed;

        private void Start()
        {
            /// Checks if deployed in WebGL AND if there is information from the LTI server Initialize via SCORM or
            /// Set learnerID and start Initialize Unity event
            if (ScormManager.IsDeployedWebGL && LearnerInfo.UserID == null)
            {
                ScormManager.Initialize();
                StartCoroutine(Startup());
            }
            else if (ScormManager.IsDeployedWebGL)
            {
                LearnerId = LearnerInfo.UserID;
                OnInitialize?.Invoke(LearnerId);
            }
        }

        private void Awake()
        {
            //Since this sim is using LTI, disable auto initialization of scorm
            ScormManager.InitializeOnStart = false;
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
            if (!ScormManager.Instance)
            {
                Debug.LogWarning("ScormManager is not available, cannot set learner ID from SCORM");
                return;
            }

            // Must be set to incomplete at the start so that the LMS does not set to complete as soom as the student opens the Module
            ScormManager.SetCompletionStatus(StudentRecord.CompletionStatusType.incomplete);
            LearnerId = ScormManager.GetLearnerId();
            Initialized = true;
            OnInitialize?.Invoke(LearnerId);
            Debug.Log($"eConestoga Learner ID: {LearnerId}");
        }

        public static void Completed()
        {
            if (!instance) { return; }
            
            instance.CompletedInternal();
        }

        private void CompletedInternal()
        {
            ScormManager.SetCompletionStatus(StudentRecord.CompletionStatusType.completed);
        }
    }
}

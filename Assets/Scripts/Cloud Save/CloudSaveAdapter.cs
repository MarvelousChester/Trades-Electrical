using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using VARLab.CloudSave;

namespace VARLab.TradesElectrical
{

    /// <summary>
    ///     Extends the <see cref="ExperienceSaveHandler"/> to provide 
    ///     DLX-specific save & load functionality to Trades Electrical.
    /// </summary>
    /// <remarks>
    ///     Currently just connects the CloudSave actions to listeners which
    ///     log to the console, however further CloudSave code will be added 
    ///     here to react to learner interaction and trigger automatic saving
    ///     & on-demand reloading of save files.
    /// </remarks>
    public class CloudSaveAdapter : ExperienceSaveHandler
    {
        private const int MaxAttempts = 5;

        public const string TradesElectricalContainer = "trades-electrical";

        public UnityEvent SaveFileNotFound = new();
        public UnityEvent SaveFileFound = new();

        public bool InternalsSyncing { private get; set; }

        private int pingAttempts = 0;

        public override void Save()
        {
            if (!InternalsSyncing)
            {
                base.Save();
            }
        }

        public void Reset()
        {
            Container = TradesElectricalContainer;
        }

        public void Start()
        {
            OnListComplete.AddListener((success) => StartCoroutine(CheckForSaveFileCallback(success)));
        }

        public void UpdateFileName(string name)
        {
            Blob = name;
        }

        private IEnumerator CheckForSaveFileCallback(bool success)
        {
            if (success) { yield break; }

            if (pingAttempts++ >= MaxAttempts)
            {
                Debug.LogError($"Unable to reach Cloud Save service after {MaxAttempts} attempts. Saving progress is disabled");
                // Maybe display this as a toast for 10s
                SaveFileNotFound?.Invoke();
            }

            yield return new WaitForSeconds(1);

            List();
        }

        public override void HandleRequestCompleted(object sender, RequestCompletedEventArgs args)
        {
            base.HandleRequestCompleted(sender, args);

            if (args == null)
            {
                return;
            }
            // Only dealing with List Request Action
            if (args.Action != RequestAction.List)
            {
                return;
            }

            // Error state check
            if (!args.Success)
            {
                return;
            }

            // Call the appropriate events
            (args.Data.Contains(Blob) ? SaveFileFound : SaveFileNotFound)?.Invoke();
        }
    }
}

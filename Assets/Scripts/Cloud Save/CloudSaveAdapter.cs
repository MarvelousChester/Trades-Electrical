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

        public const string TradesElectricalContainer = "trades-electrical";

        public UnityEvent SaveFileNotFound = new();
        public UnityEvent SaveFileFound = new();


        public void Reset()
        {
            Container = TradesElectricalContainer;
        }

        protected virtual void Start()
        {
            OnSaveComplete.AddListener((response) =>
            {
                if (response) { Debug.Log("Save successful"); }
                else { Debug.Log("Save failed"); }
            });

            OnLoadComplete.AddListener((response) =>
            {
                if (response) { Debug.Log("Load successful"); }
                else { Debug.Log("Load failed"); }
            });

            OnDeleteComplete.AddListener((response) =>
            {
                if (response) { Debug.Log("Delete successful"); }
                else { Debug.Log("Delete failed"); }
            });
        }

        public void UpdateFileName(string name)
        {
            Blob = name;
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
                Debug.LogWarning("Failed response from cloud save.");
                return;
            }

            // Call the appropriate events
            Debug.Log(args.Data);
            (args.Data.Contains(Blob) ? SaveFileFound : SaveFileNotFound)?.Invoke();

        }
    }
}

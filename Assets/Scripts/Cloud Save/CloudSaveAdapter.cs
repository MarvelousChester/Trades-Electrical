using UnityEngine;
using VARLab.CloudSave;
namespace VARLab.TradesElectrical
{
    public class CloudSaveAdapter : ExperienceSaveHandler
    {

        private void Start()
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

        private void Update()
        {
            // NOTE: The purpose of the below code is just to demonstrate
            // how to access CORE CloudSave APIs. Remove if no longer needed.
#if UNITY_EDITOR
            if (Input.GetKeyUp(KeyCode.S))
            {
                Debug.Log("Saving..");
                Save();
            }

            if (Input.GetKeyUp(KeyCode.L))
            {
                Debug.Log("Loading..");
                Load();
            }

            if (Input.GetKeyUp(KeyCode.D))
            {
                Debug.Log("Deleting..");
                Delete();
            }
#endif
        }
    }
}

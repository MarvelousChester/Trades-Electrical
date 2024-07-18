using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace VARLab.TradesElectrical
{
    public class EditMountedCableObject : MonoBehaviour
    {
        [field: SerializeField] public UnityEvent<CableMountingTask> StartEditing { get; private set; } = new();

        [SerializeField] private TaskHandler taskHandler;

        private Mountable currentMountable;
        private CableMountingTask currentlyEditingTask;

        private const int LeftMouseButtonInt = 0;

        private void Start()
        {
            gameObject.SetActive(false);
        }

        private void Update()
        {
            bool clickTakenOnUI = EventSystem.current.currentSelectedGameObject != null;

            if (Input.GetMouseButtonDown(LeftMouseButtonInt))
            {
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out RaycastHit hit) &&
                    hit.transform.TryGetComponent(out Mountable mountable) &&
                    taskHandler.CurrentTask == Task.None &&
                    !clickTakenOnUI)
                {
                    currentMountable = mountable;
                }
            }
            else if (Input.GetMouseButtonUp(LeftMouseButtonInt))
            {
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out RaycastHit hit) &&
                    hit.transform.TryGetComponent(out Mountable mountable) &&
                    mountable == currentMountable &&
                    taskHandler.CurrentTask == Task.None &&
                    !clickTakenOnUI)
                {
                    CableMountingTask mountingTask = taskHandler.MountedObjectMap[currentMountable] as CableMountingTask;
                    if (!mountingTask)
                    {
                        Debug.LogError("Invalid mounting type!");
                        return;
                    }

                    currentlyEditingTask = mountingTask;
                    StartEditing?.Invoke(currentlyEditingTask);
                }

                currentMountable = null;
            }
        }
    }

}
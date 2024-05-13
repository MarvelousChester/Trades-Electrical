using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace VARLab.TradesElectrical
{
    public class TaskButtonHandler : MonoBehaviour
    {
        [SerializeField] private Button mountOutletBoxTask;
        [SerializeField] private Button mountGangBoxTask;
        [SerializeField] private Button mountLightBoxTask;
        [SerializeField] private Button mountFanBoxTask;

        private Dictionary<Task, Button> buttonMap;
        private readonly HashSet<Task> completedTasks = new();

        private void Start()
        {
            buttonMap = new()
            {
                {Task.MountOutletBox, mountOutletBoxTask},
                {Task.MountGangBox, mountGangBoxTask},
                {Task.MountLightBox, mountLightBoxTask},
                {Task.MountFanBox, mountFanBoxTask},
            };

            foreach (Button button in buttonMap.Values)
            {
                button.onClick.AddListener(() => ButtonOnClick(button));
            }
        }

        /// <summary>
        /// Invoked by <see cref="TaskHandler.taskCompleted"/>
        /// </summary>
        public void OnTaskCompletion(Task completedTask)
        {
            completedTasks.Add(completedTask);
        }

        public void ResetButtons()
        {
            foreach (var kvp in buttonMap)
            {
                Button button = kvp.Value;
                button.image.color = Color.white;
                if (!completedTasks.Contains(kvp.Key))
                {
                    button.interactable = true;
                }
            }
        }

        private void ButtonOnClick(Button selectedButton)
        {
            selectedButton.image.color = Color.yellow;
            
            foreach (Button button in buttonMap.Values)
            {
                button.interactable = false;
            }
        }
    }
}

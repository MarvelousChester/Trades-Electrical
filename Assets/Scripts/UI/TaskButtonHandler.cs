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

        private Dictionary<UserTask, Button> buttonMap;
        private readonly HashSet<UserTask> completedTasks = new();

        private void Start()
        {
            buttonMap = new()
            {
                {UserTask.MountOutletBox, mountOutletBoxTask},
                {UserTask.MountGangBox, mountGangBoxTask},
                {UserTask.MountLightBox, mountLightBoxTask},
                {UserTask.MountFanBox, mountFanBoxTask},
            };

            foreach (Button button in buttonMap.Values)
            {
                button.onClick.AddListener(() => ButtonOnClick(button));
            }
        }

        /// <summary>
        /// Invoked by <see cref="TaskHandler.taskCompleted"/>
        /// </summary>
        public void OnTaskCompletion(UserTask completedTask)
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

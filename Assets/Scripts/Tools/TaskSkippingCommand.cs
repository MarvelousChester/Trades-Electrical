using UnityEngine;
using UnityEngine.Events;

namespace VARLab.DeveloperTools
{
    
    public class TaskSkippingCommand : MonoBehaviour, ICommand
    {
        public enum MountableTask
        {
            None = -1,           // For invalid task
            BoxMountable = 1,
            SupplyMountable = 2,
            DeviceMountable = 3
        }
        

        protected const string BoxMountableTaskName = "boxes";
        protected const string KeywordEvent = "skip";
        protected const string invalidCommandResponse = "Invalid command: please type the number 1 or type name";
        
        public string Name => "task";
        
        public string Usage => $"{Name} {KeywordEvent} <int task_number> || <string task_name>" +
                               $"(Options: 1.Boxes) ";

        public string Description => "Skip the given task name during runtime";

        [SerializeField] public UnityEvent SkipBoxMountingTask = new();
        
        public void Start()
        {
            if (CommandInterpreter.Instance == null) { return; }
            CommandInterpreter.Instance?.Add(this);
        }
        
        /// <summary>
        ///     Main entry point for the 'Tasks' command
        /// </summary>
        /// <param name="e">EventArgs which stores the command-line arguments and handles the response string </param>
        /// <returns>Boolean indicating whether the command was executed successfully.</returns>
        public bool Execute(CommandEventArgs e)
        {
            return e.Args.Length switch
            {
                _ => Parse(e.Args[1..], out e.Response), // This is what I need to od
            };
        }

        /// <summary>
        ///     Determines which tasks to skip based on the command given with option of an int or string
        /// </summary>
        /// <param name="options"></param>
        /// <param name="response"></param>
        /// <returns></returns>
        public bool Parse(string[] options, out string response)
        {
            response = this.ErrorResponse();
            Debug.Log(options);
            string taskName = string.Join(" ", options[1..]).Trim().ToLower();
            
            MountableTask task = int.TryParse(taskName, out int taskNumber) 
                ? (MountableTask)taskNumber 
                : TryParseTaskName(taskName);
            
            switch (task)
            {
                case MountableTask.None:
                    response = invalidCommandResponse;
                    break;
                case MountableTask.BoxMountable:
                    SkipBoxMountingTask?.Invoke();
                    response = "Box Mounting Task Skipped";
                    break;
                default:
                    response = invalidCommandResponse;
                    break;
            }
            return false;
        }
        
        private MountableTask TryParseTaskName(string task)
        {
            if (task == BoxMountableTaskName)
            {
                return MountableTask.BoxMountable;
            }
            
            return MountableTask.None;
        }
    }
}

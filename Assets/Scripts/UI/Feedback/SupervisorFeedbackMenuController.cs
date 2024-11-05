using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

namespace VARLab.TradesElectrical
{

    /// <summary>
    ///     The UI controller which displays task feedback in a clipboard-style panel.
    ///     
    ///     There are currently two, and soon to be three, feedback states:
    ///     
    ///     * "Supervisor" (box-mounting) feedback
    ///         The learner has completed all of the box mounting tasks, feedback is a grid with checks and crosses
    ///     * Rough-In Feedback
    ///         The learner has completed all supply cable tasks (running and terminating), 
    ///         feedback is provided in a TreeView which breaks down task and error as description or CEC code
    ///     * Final Feedback
    ///     
    /// </summary>
    public class SupervisorFeedbackMenuController : MenuController
    {
        public const string CorrectFeedbackContainerId = "ReviewFeedbackCorrectContainer";
        public const string ErrorFeedbackContainerId = "ReviewFeedbackErrorContainer";

        public const string BoxMountingFeedbackContainerId = "BoxMountingFeedback";
        public const string RoughInFeedbackContainerId = "RoughInFeedback";

        // Box Mounting Feedback element IDs
        public const string FanBoxContainerId = "FanBoxContainer";
        public const string LightBoxContainerId = "LightBoxContainer";
        public const string OutletBoxContainerId = "OutletBoxContainer";
        public const string GangBoxContainerId = "GangBoxContainer";




        private const int SupplyCablesContainerIndex = 1000;
        private const int TerminateCablesContainerIndex = 1001;

        private const int PrimaryMouseButton = 0;

        public enum FeedbackState
        {
            BoxMounting,
            RoughIn,
            Final
        }

        [Header("Context Events")]

        public UnityEvent ShowFeedbackButton = new();

        public UnityEvent ClickedOutside = new();


        [Header("Fields")]

        public FeedbackState State = FeedbackState.BoxMounting;

        [Range(250, 2000)]
        [Tooltip("Defines scroll speed when using the mouse wheel, though value seems relatively arbitrary. Changes during PlayMode are not reflected")]
        public int ScrollWheelSensitivity = 500;


        public List<BoxMountingFeedback> BoxMountingFeedbackCollection = new();

        private VisualElement boxMountingFeedbackContainer;

        private VisualElement roughInFeedbackContainer;

        /// <summary> Holds the feedback status message to display when there are incorrect answers </summary>
        private VisualElement feedbackErrorContainer;

        /// <summary> Holds the feedback status message to display when all answers are correct </summary>
        private VisualElement feedbackCorrectContainer;

        public bool IsMouseOver { get; protected set; }


        public override void Open()
        {
            base.Open();

            SetFeedbackStatus();
        }

        public override void Close()
        {
            base.Close();

            // This UI should not be responsible for showing/changing the state of the feedback button.
            // Should likely be TaskHandler's responsibility instead
            if (!AllBoxMountingTasksCorrect())
            {
                ShowFeedbackButton?.Invoke();
            }
        }

        public void Update()
        {
            CheckOutOfBoundsClick();
        }

        public override void Initialize()
        {
            Root = GetComponent<UIDocument>().rootVisualElement;

            // Sets up the click target for closing the window when clicking outside the screen
            Root.RegisterCallback<MouseOverEvent>(data => { IsMouseOver = true; }, TrickleDown.TrickleDown);
            Root.RegisterCallback<MouseOutEvent>(data => { IsMouseOver = false; }, TrickleDown.TrickleDown);


            feedbackErrorContainer = Root.Q<VisualElement>(ErrorFeedbackContainerId);
            feedbackCorrectContainer = Root.Q<VisualElement>(CorrectFeedbackContainerId);

            boxMountingFeedbackContainer = Root.Q<VisualElement>(BoxMountingFeedbackContainerId);
            roughInFeedbackContainer = Root.Q<VisualElement>(RoughInFeedbackContainerId);

            // Box Mounting feedback setup
            BoxMountingFeedbackCollection.Add(new(Root.Q<VisualElement>(FanBoxContainerId), Task.MountFanBox));
            BoxMountingFeedbackCollection.Add(new(Root.Q<VisualElement>(LightBoxContainerId), Task.MountLightBox));
            BoxMountingFeedbackCollection.Add(new(Root.Q<VisualElement>(OutletBoxContainerId), Task.MountOutletBox));
            BoxMountingFeedbackCollection.Add(new(Root.Q<VisualElement>(GangBoxContainerId), Task.MountGangBox));

            // Set all box mounting feedback values to 'false' on start
            foreach (var feedback in BoxMountingFeedbackCollection)
            {
                feedback.Update(false, false);
            }

            // Rough-In Feedback setup
            ConfigureTreeView(roughInFeedbackContainer.Q<TreeView>());

            // Sets the initial Feedback status based on the serialized State value
            SetFeedbackStatus();
        }

        /// <summary>
        ///     Uses the (legacy) Input system to check if a mouse click has occurred
        ///     outside the bounds of the feedback window while it is open.
        ///     If so, the window is closed
        /// </summary>
        private void CheckOutOfBoundsClick()
        {
            if (Input.GetMouseButtonDown(PrimaryMouseButton) && IsOpen && !IsMouseOver)
            {
                Display(false);
                ClickedOutside?.Invoke();
            }
        }


        private List<TreeViewItemData<string>> GetTaskItemContainers()
        {
            return new List<TreeViewItemData<string>>
            {
                new(SupplyCablesContainerIndex, "Supply Cables to Boxes", GetSupplyCableTasks()),
                new(TerminateCablesContainerIndex, "Terminate Cables in Boxes", GetTerminationTasks())
            };
        }

        private List<TreeViewItemData<string>> GetSupplyCableTasks()
        {
            return new List<TreeViewItemData<string>>()
            {
                GetTaskWithViolations(Task.ConnectFanBoxToGangBox),
                GetTaskWithViolations(Task.ConnectGangBoxToPanel)
            };
        }

        private List<TreeViewItemData<string>> GetTerminationTasks()
        {
            return new List<TreeViewItemData<string>>()
            {
                GetTaskWithViolations(Task.TerminateFanBox),
                GetTaskWithViolations(Task.TerminateLightBox),
                GetTaskWithViolations(Task.TerminateGangBox)
            };
        }

        private TreeViewItemData<string> GetTaskWithViolations(Task task)
        {
            return new((int)task, task.ToDescription(), GetViolations(task));
        }

        private List<TreeViewItemData<string>> GetViolations(Task task)
        {
            var violations = new List<TreeViewItemData<string>>();

            switch (task)
            {
                default:
                    //   case Task.ConnectFanBoxToGangBox:
                    // TODO use real id values instead of random numbers
                    violations.Add(new(UnityEngine.Random.Range(10000, 100000), "<b>Bond:</b> Violation: 12-510(4)"));
                    violations.Add(new(UnityEngine.Random.Range(10000, 100000), "<b>Bond:</b> Cable routing will interfere with drywall installation. Route is wasteful and expensive."));
                    break;
                    //case Task.ConnectGangBoxToPanel:
                    //    violations.Add(new(UnityEngine.Random.Range(0, 10000), "<b>Bond:</b> Violation: AB-CDE(F)"));
                    //    break;
                    //case Task.TerminateFanBox:
                    //    break;
            }
            return violations;
        }

        private void ConfigureTreeView(TreeView treeView)
        {
            // The tree view will currently contain the dummy data from the designs provided in Figma

            var items = GetTaskItemContainers();

            treeView.SetRootItems(items);

            // The "makeItem" function will be called as needed when the TreeView needs more items to render
            treeView.makeItem = () => new Label();

            // As the user scrolls through the list, the TreeView object will recycle elements created
            // by the "makeItem" and invoke the "bindItem" callback to associate the element with
            // the matching data item (specified as an index in the list)
            treeView.bindItem = (e, i) =>
            {
                var item = treeView.GetItemDataForIndex<string>(i);
                (e as Label).text = item;
            };

            treeView.selectionType = SelectionType.None;
            treeView.Rebuild();

            // Top-level items for Run Supply Cable and Terminate Cable in Boxes will start in the open position
            treeView.ExpandAll();
            // A note for the .UXML document - the ".unity-tree-view__item-toggle" selector has been set
            // to a width/height of 0/0 so as to make it invisible and therefore non-interactable.
            // This has to be done because simply setting the visibility to None removes the indenting
            // provided by the elements nested within (for some reason).
            // If expand/contract functionality is desired later on, reset the width & height values for that class (perhaps to 24x24)

            // Custom Scroll View behaviour, since the ScrollView in the UXML is read-only
            ScrollView scrollView = treeView.Q<ScrollView>();
            scrollView.mouseWheelScrollSize = ScrollWheelSensitivity;
        }


        public void SetFeedback(Task task, bool box, bool location)
        {
            BoxMountingFeedbackCollection.Find((element) => element.Task == task)?.Update(box, location);
        }

        public void EnableBoxMountingFeedback()
        {
            State = FeedbackState.BoxMounting;
            SetFeedbackStatus();
        }

        public void EnableRoughInFeedback()
        {
            State = FeedbackState.RoughIn;
            SetFeedbackStatus();
        }

        public void EnableFinalFeedback()
        {
            State = FeedbackState.Final;
            SetFeedbackStatus();
        }

        private void SetFeedbackStatus()
        {
            if (feedbackCorrectContainer == null) { return; }
            if (feedbackErrorContainer == null) { return; }
            
            if (boxMountingFeedbackContainer == null) { return; }
            if (roughInFeedbackContainer == null) { return; }

            boxMountingFeedbackContainer.style.display = DisplayStyle.None;
            roughInFeedbackContainer.style.display = DisplayStyle.None;

            switch (State)
            {
                case FeedbackState.BoxMounting:
                    boxMountingFeedbackContainer.style.display = DisplayStyle.Flex;
                    break;
                case FeedbackState.RoughIn:
                    roughInFeedbackContainer.style.display = DisplayStyle.Flex;
                    break;
                case FeedbackState.Final:
                    Debug.LogWarning("'Final' feedback not yet defined");
                    break;
            }



            // These same status containers can be used for all feedback states 
            if (AllBoxMountingTasksCorrect())
            {
                feedbackErrorContainer.style.display = DisplayStyle.None;
                feedbackCorrectContainer.style.display = DisplayStyle.Flex;
            }
            else
            {
                feedbackErrorContainer.style.display = DisplayStyle.Flex;
                feedbackCorrectContainer.style.display = DisplayStyle.None;
            }
        }

        // Should not be tracking "correctness" from in the UI
        private bool AllBoxMountingTasksCorrect()
        {
            foreach (var feedback in BoxMountingFeedbackCollection)
            {
                if (!feedback.BoxCorrect || !feedback.LocationCorrect)
                {
                    return false;
                }
            }

            return true;
        }
    }
}

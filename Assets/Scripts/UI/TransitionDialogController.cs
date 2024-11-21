using UnityEngine.Events;
using UnityEngine.UIElements;

namespace VARLab.TradesElectrical
{
    public class TransitionDialogController : MenuController
    {
        private readonly string VisibleSelectorClassName = "visible";
        private readonly string HiddenSelectorClassName = "hidden";

        // Events
        public UnityEvent ConfirmButtonPressed = new();


        private VisualElement window;
        private VisualElement dialogWindow;

        public override void Open()
        { 
            window.AddToClassList(VisibleSelectorClassName);
            window.RemoveFromClassList(HiddenSelectorClassName);
            dialogWindow.style.display = DisplayStyle.Flex; 
            Opened?.Invoke();
        }

        public override void Close()
        {
            window.RemoveFromClassList(VisibleSelectorClassName);
            window.AddToClassList(HiddenSelectorClassName);
            dialogWindow.style.display = DisplayStyle.None;
            Closed?.Invoke();
        }
        

        public override void Initialize()
        {
            
            window = Root.Q<VisualElement>(UIHelper.WindowRootId);
            dialogWindow = Root.Q<VisualElement>(UIHelper.ContentRootId);
            window.AddToClassList(HiddenSelectorClassName);

            Button confirmButton = Root.Q<Button>(UIHelper.ConfirmButtonId);

            confirmButton.clicked += () =>
            {
                // Disable button after confirmation click to avoid repeat events firing
                confirmButton.SetEnabled(false);
                ConfirmButtonPressed?.Invoke();
                Display(false);
            };
            
            Display(false);
        }
    }
}

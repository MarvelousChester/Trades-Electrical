using UnityEngine.UIElements;

namespace VARLab.TradesElectrical
{
    public class TransitionDialogController : DialogController
    {
        private readonly string VisibleSelectorClassName = "visible";
        private readonly string HiddenSelectorClassName = "hidden";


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
            base.Initialize();

            window = Root.Q<VisualElement>(UIHelper.WindowRootId);
            dialogWindow = Root.Q<VisualElement>(UIHelper.ContentRootId);
            window.AddToClassList(HiddenSelectorClassName);

            if (confirmButton != null)
            {
                // Disable button after confirmation click to avoid repeat events firing
                confirmButton.clicked += () => confirmButton.SetEnabled(false);
            }
        }
    }
}

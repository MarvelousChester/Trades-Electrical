using UnityEngine.UIElements;

namespace VARLab.TradesElectrical
{
    public class SettingsMenuController : MenuController
    {
        
        private Button closeButton;

        public override void Initialize()
        {
            closeButton = Root.Q<Button>(UIHelper.CloseButtonId);
            closeButton.clicked += () => Close();
        }
    }
}

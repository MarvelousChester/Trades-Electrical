using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

namespace VARLab.TradesElectrical
{
    public class ItemSelectionMenuController : MonoBehaviour
    {
        [SerializeField]
        private Sprite backButtonBlack;
        [SerializeField]
        private Sprite backButtonWhite;

        [SerializeField]
        private Sprite closeButtonBlack;
        [SerializeField]
        private Sprite closeButtonWhite;

        [SerializeField]
        private UnityEvent<ItemType> itemSelected;

        [SerializeField]
        private UnityEvent menuOpened;

        [SerializeField]
        private UnityEvent menuClosed;

        private VisualElement rootContainer;

        private readonly Color LightOrange = new(1.0f, 0.753f, 0.035f);
        private readonly Color LightGrey = new(0.4150943f, 0.4150943f, 0.4150943f);
        private readonly Color DarkGrey = new(0.1764706f, 0.1764706f, 0.1764706f);

        private void Start()
        {
            InitUI();
            DisplayMenu(false);
        }

        public void DisplayMenu(bool display)
        {
            if (display)
            {
                menuOpened?.Invoke();
            }
            else
            {
                menuClosed?.Invoke();
            }

            rootContainer.style.display = display ? DisplayStyle.Flex : DisplayStyle.None;
        }

        private void InitUI()
        {
            rootContainer = GetComponent<UIDocument>().rootVisualElement;

            // Close button events
            VisualElement closeButton = rootContainer.Q<VisualElement>("CloseButton");
            closeButton.RegisterCallback<MouseOverEvent>((evt) =>
            {
                closeButton.style.backgroundImage = new StyleBackground(closeButtonWhite);
            });

            closeButton.RegisterCallback<MouseOutEvent>((evt) =>
            {
                closeButton.style.backgroundImage = new StyleBackground(closeButtonBlack);
            });

            closeButton.RegisterCallback<MouseUpEvent>((evt) =>
            {
                DisplayMenu(false);
            });

            // Back button events
            VisualElement backButton = rootContainer.Q<VisualElement>("BackButton");
            backButton.RegisterCallback<MouseOverEvent>((evt) =>
            {
                backButton.style.backgroundImage = new StyleBackground(backButtonWhite);
            });

            backButton.RegisterCallback<MouseOutEvent>((evt) =>
            {
                backButton.style.backgroundImage = new StyleBackground(backButtonBlack);
            });

            // Categorized option buttons events
            rootContainer.Query<Button>().ForEach((button) =>
            {
                button.RegisterCallback<MouseDownEvent>((evt) =>
                {
                    button.style.backgroundColor = LightGrey;
                    UpdateBorderColor(button, Color.white);
                }, TrickleDown.TrickleDown);

                button.RegisterCallback<MouseUpEvent>((evt) =>
                {
                    button.style.backgroundColor = DarkGrey;
                    UpdateBorderColor(button, LightOrange);

                    switch(button.name)
                    {
                        case "Btn2GangBox":
                            itemSelected?.Invoke(ItemType.TwoGangBox);
                            DisplayMenu(false);
                            break;

                        case "BtnLightBox":
                            itemSelected?.Invoke(ItemType.LightBox);
                            DisplayMenu(false);
                            break;
                    }
                });

                button.RegisterCallback<MouseOverEvent>((evt) =>
                {
                    UpdateBorderColor(button, LightOrange);
                });

                button.RegisterCallback<MouseOutEvent>((evt) =>
                {
                    UpdateBorderColor(button, Color.black);
                });
            });
        }

        private void UpdateBorderColor(VisualElement element, Color color)
        {
            element.style.borderTopColor = color;
            element.style.borderRightColor = color;
            element.style.borderBottomColor = color;
            element.style.borderLeftColor = color;
        }
    }
}

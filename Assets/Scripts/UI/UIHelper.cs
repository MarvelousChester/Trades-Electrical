using UnityEngine;
using UnityEngine.UIElements;

namespace VARLab.TradesElectrical
{
    public static class UIHelper
    {
        public static void UpdateBorderColor(VisualElement element, Color color)
        {
            element.style.borderTopColor = color;
            element.style.borderRightColor = color;
            element.style.borderBottomColor = color;
            element.style.borderLeftColor = color;
        }
    }
}

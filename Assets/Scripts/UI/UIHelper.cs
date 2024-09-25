using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using UnityEngine;
using UnityEngine.UIElements;

namespace VARLab.TradesElectrical
{
    public static class UIHelper
    {
        // Element Identifiers

        /// <summary> Windows should use this label to identify their top-level VisualElement container </summary>
        public const string WindowRootId = "Window";

        /// <summary> Windows should use this label to indentify the content body of the window </summary>
        public const string ContentRootId = "Content";

        /// <summary> Windows should use this label to identify the "Close" button in their header bar </summary>
        public const string CloseButtonId = "BtnClose";

        /// <summary> Windows should use this label to identify the "Back" button in their navigation area </summary>
        public const string BackButtonId = "BtnBack";

        /// <summary> Windows should use this label to identify the container holding navigation buttons </summary>
        public const string NavigationContainerId = "BackBtnContainer";


        // Class Selector State Modifiers

        /// <summary> Class selector used to identify the tab navigation buttons </summary>
        public const string ClassTabButton = "tab-button";

        /// <summary> Class selector used to indicate that a tab button is currently selected </summary>
        public const string ClassTabButtonSelected = ClassTabButton + ClassSelectedSuffix;

        /// <summary> Class selector used to identify the tab container contents, related to a specific Tab Button</summary>
        public const string ClassTabContainer = "tab-container";

        /// <summary> Selector used to identify the checkmark next to the tab button label </summary>
        public const string ClassTabCheckmark = "tab-checkmark";

        /// <summary> Class selector used to idenfity individual task elements within the tab view </summary>
        public const string ClassTaskOption = "task-button";

        /// <summary> Class selector used to indicate that a task option is currently mounted </summary>
        public const string ClassTaskOptionSelected = ClassTaskOption + ClassSelectedSuffix;

        /// <summary> Class selector used to describe a status label overlay in the top-right corner of a task button </summary>
        public const string ClassStatusLabel = "status-label";

        /// <summary> 
        ///     Used as a class selector suffix to indicate elements in that 
        ///     class should be treated as "Selected" 
        /// </summary>
        public const string ClassSelectedSuffix = "__selected";



        [Obsolete("Use style selectors instead of setting style from code!")]
        public static void UpdateBorderColor(VisualElement element, Color color)
        {
            element.style.borderTopColor = color;
            element.style.borderRightColor = color;
            element.style.borderBottomColor = color;
            element.style.borderLeftColor = color;
        }

        /// <summary>
        /// Returns the Description attribute of an enum value as string
        /// </summary>
        /// <typeparam name="T">Any enum type</typeparam>
        /// <param name="value">Enum value to convert</param>
        /// <returns></returns>
        /// <exception cref="ArgumentException">Throws an exception if T is not an enum</exception>
        public static string ToDescription<T>(this T value)
        {
            if (!typeof(T).IsEnum)
            {
                throw new ArgumentException("T must be an enumerated type!");
            }

            FieldInfo field = value.GetType().GetField(value.ToString());
            var attribute = field.GetCustomAttribute<DescriptionAttribute>();
            return attribute != null ? attribute.Description : value.ToString();
        }

        /// <summary>
        ///     Iterates over a list of <paramref name="elements"/> and returns the first element
        ///     with a <see cref="VisualElement.viewDataKey"/> field matching <paramref name="data"/>
        /// </summary>
        /// <param name="elements">List of elements to search</param>
        /// <param name="data">Comparison string</param>
        /// <returns>The visual element with corresponding view data, or null</returns>
        public static VisualElement FindElementByViewData(this List<VisualElement> elements, string data)
        {
            return elements.Find(element => element.viewDataKey.Equals(data));
        }

        /// <summary>What is this doing? Can this be easily templated?</summary>
        public static ConfirmSelectionInfo GetConfirmSelectionInfo(MountableName mountable, Task task)
        {

            string mainLabelText = $"Is this location confirmed for {mountable.ToDescription()}?";
            string secondaryLabelText = $"Install {task.ToDescription()}";

            return new ConfirmSelectionInfo()
            {
                MainLabelText = mainLabelText,
                SecondaryLabelText = secondaryLabelText,
                IsPreviewing = false
            };
        }
    }
}

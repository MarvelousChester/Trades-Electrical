using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;

namespace VARLab.TradesElectrical
{
    /// <summary>
    /// Utility class that provides shared functionality and visual hierarchy for selection controllers, 
    /// such as the item selection menu and the supply cable selection menu
    /// </summary>
    public static class SelectionUIHelper
    {
        private const int UnderlineElement = 1;
        private const string ExpectedTabsContainerName = "Tabs";

        /// <summary>
        /// Gets the tab order from left to right in the main body element, based on the type of task
        /// </summary>
        /// <param name="mainBody">The main body element containing the tabs</param>
        /// <param name="typeOfTask">The type of task, which is used to construct the tab names (examples: Mount, Connect)</param>
        /// <returns>A list of tasks representing the tab order from left to right</returns>
        public static List<Task> GetTabOrderLeftToRight(VisualElement mainBody, string typeOfTask)
        {
            List<Task> tabOrder = new();
            IEnumerable<VisualElement> tabs = GetTabsEnumerableFromMainBody(mainBody);

            foreach (var tab in tabs)
            {
                string tabName = GetTabNameFromVisualElement(tab, typeOfTask);
                Enum.TryParse(tabName, out Task currentTask);
                tabOrder.Add(currentTask);
            }

            return tabOrder;
        }

        private static IEnumerable<VisualElement> GetTabsEnumerableFromMainBody(VisualElement mainBody)
        {
            return mainBody.Q<VisualElement>(ExpectedTabsContainerName)
                           .Children()
                           .Skip(UnderlineElement);
        }

        private static string GetTabNameFromVisualElement(VisualElement tab, string typeOfTask)
        {
            return typeOfTask + tab.name[..^3];
        }
    }
}

using System;
using System.ComponentModel;
using System.Reflection;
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

        /// <summary>
        /// Returns the Description attribute of an enum value as string
        /// </summary>
        /// <typeparam name="T">Any enum type</typeparam>
        /// <param name="value">Enum value to convert</param>
        /// <returns></returns>
        /// <exception cref="ArgumentException">Throws an exception if T is not an enum</exception>
        public static string ToDescription<T>(T value)
        {
            if (!typeof(T).IsEnum)
            {
                throw new ArgumentException("T must be an enumerated type!");
            }

            FieldInfo field = value.GetType().GetField(value.ToString());
            DescriptionAttribute attribute = 
                Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute)) as DescriptionAttribute;
            return attribute == null ? value.ToString() : attribute.Description;
        }
    }
}

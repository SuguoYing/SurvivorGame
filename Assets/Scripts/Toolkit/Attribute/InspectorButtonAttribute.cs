using System;
using UnityEngine;

namespace ToolKit.Attributes
{
    [AttributeUsage(AttributeTargets.Method)]
    public class InspectorButtonAttribute : PropertyAttribute
    {
        public string ButtonName { get; }

        public InspectorButtonAttribute(string buttonName = null)
        {
            ButtonName = buttonName;
        }
    }
}

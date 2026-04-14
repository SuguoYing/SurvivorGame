using System;
using UnityEngine;

namespace ToolKit.Attributes
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    public class ReadOnlyAttribute : PropertyAttribute { }
}
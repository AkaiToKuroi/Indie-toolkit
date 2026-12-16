using System;
using UnityEngine;

namespace Akaitokuroi.Indietoolkit.Editor.Attributes
{
    [AttributeUsage(AttributeTargets.Method)]
    public class GUIColorAttribute : Attribute
    {
        public Color Color { get; private set; }

        public GUIColorAttribute(float r, float g, float b)
        {
            Color = new Color(r, g, b, 1f);
        }

        public GUIColorAttribute(float r, float g, float b, float a)
        {
            Color = new Color(r, g, b, a);
        }
    }
}
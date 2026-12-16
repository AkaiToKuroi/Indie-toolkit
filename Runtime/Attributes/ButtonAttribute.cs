using System;
using UnityEngine;

namespace Akaitokuroi.Indietoolkit.Attributes
{
    [AttributeUsage(AttributeTargets.Method)]
    public class ButtonAttribute : Attribute
    {
        public string Label { get; private set; }
        public ButtonSizes Size { get; private set; }
        public float CustomHeight { get; private set; }

        public Color? Color { get; set; }

        public SdfIconType Icon { get; set; }
        public IconAlignment IconAlignment { get; set; }

        public ButtonAttribute()
        {
            Size = ButtonSizes.Small;
        }

        public ButtonAttribute(string label)
        {
            Label = label;
            Size = ButtonSizes.Small;
        }

        public ButtonAttribute(ButtonSizes size)
        {
            Size = size;
        }

        public ButtonAttribute(float height)
        {
            CustomHeight = height;
        }
    }


    public enum ButtonSizes
    {
        Small,
        Medium,
        Large,
        Gigantic
    }

    public enum IconAlignment
    {
        LeftOfText,
        RightOfText
    }

    public enum SdfIconType
    {
        None,
        Dice1Fill,
        Dice2Fill
    }
}

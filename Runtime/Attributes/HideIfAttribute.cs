using UnityEngine;

namespace Akaitokuroi.Indietoolkit.Attributes
{
    public class HideIfAttribute : PropertyAttribute
    {
        public string Condition { get; private set; }
        public object Value { get; private set; }
        public bool Animate { get; private set; }

        public HideIfAttribute(string condition, bool animate = true)
        {
            Condition = condition;
            Animate = animate;
        }

        public HideIfAttribute(string condition, object optionalValue, bool animate = true)
        {
            Condition = condition;
            Value = optionalValue;
            Animate = animate;
        }
    }
}
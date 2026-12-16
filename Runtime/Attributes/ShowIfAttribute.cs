using UnityEngine;

namespace Akaitokuroi.Indietoolkit.Attributes
{

    public class ShowIfAttribute : PropertyAttribute
    {
        public string Condition { get; private set; }
        public object Value { get; private set; }
        public bool Animate { get; private set; }

        public ShowIfAttribute(string condition, bool animate = true)
        {
            Condition = condition;
            Animate = animate;
        }

        public ShowIfAttribute(string condition, object optionalValue, bool animate = true)
        {
            Condition = condition;
            Value = optionalValue;
            Animate = animate;
        }
    }
}

using UnityEngine;

namespace Akaitokuroi.Indietoolkit.Attributes
{
    public class MinMaxSliderAttribute : PropertyAttribute
    {
        public readonly float Min;
        public readonly float Max;
        public readonly bool ShowFields;
        public readonly string RangeMember;
        public readonly string MinMember;

        public MinMaxSliderAttribute(float min, float max, bool showFields = false)
        {
            Min = min;
            Max = max;
            ShowFields = showFields;
        }

        public MinMaxSliderAttribute(string rangeMember, bool showFields = false)
        {
            RangeMember = rangeMember;
            ShowFields = showFields;
        }

        public MinMaxSliderAttribute(string minMember, float max, bool showFields = false)
        {
            MinMember = minMember;
            Max = max;
            ShowFields = showFields;
        }
    }
}

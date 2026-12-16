using UnityEngine;
namespace Akaitokuroi.Indietoolkit.Attributes
{
    public class RequiredAttribute : PropertyAttribute
    {
        public string Message { get; private set; }

        public RequiredAttribute(string message = null)
        {
            Message = message;
        }
    }
}
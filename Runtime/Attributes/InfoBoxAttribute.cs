using UnityEditor;
using UnityEngine;

namespace Akaitokuroi.Indietoolkit.Attributes
{
    public class InfoBoxAttribute : PropertyAttribute
    {
        public string message { get; private set; }
        public MessageType messageType { get; private set; }

        public string conditionBoolean { get; private set; }

        public InfoBoxAttribute(string message)
        {
            this.message = message;
            messageType = MessageType.Info;
        }

        public InfoBoxAttribute(string message, MessageType messageType)
        {
            this.message = message;
            this.messageType = messageType;
        }

        public InfoBoxAttribute(string message, MessageType messageType = MessageType.None, string conditionBoolean = null)
        {
            this.message = message;
            this.messageType = messageType;
            this.conditionBoolean = conditionBoolean;
        }

        public InfoBoxAttribute(string message, string conditionBoolean)
        {
            this.message = message;
            this.conditionBoolean = conditionBoolean;
        }
    }
}

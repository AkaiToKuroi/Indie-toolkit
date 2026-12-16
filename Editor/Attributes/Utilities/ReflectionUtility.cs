using System;
using System.Reflection;

namespace Akaitokuroi.Indietoolkit.Editor.Attributes
{
    public static class ReflectionUtility
    {
        private const BindingFlags Flags =
            BindingFlags.Instance | BindingFlags.Static |
            BindingFlags.Public | BindingFlags.NonPublic;

        /// <summary>
        /// Returns true if a member (field, property, or method) exists in the target object and sets the value parameter.
        /// </summary>
        /// <param name="target"></param>
        /// <param name="memberName"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static bool TryGetMemberValue(object target, string memberName, out object value)
        {
            value = null;
            Type type = target.GetType();

            FieldInfo field = type.GetField(memberName, Flags);
            if (field != null)
            {
                value = field.GetValue(target);
                return true;
            }

            PropertyInfo prop = type.GetProperty(memberName, Flags);
            if (prop != null && prop.CanRead)
            {
                value = prop.GetValue(target);
                return true;
            }

            MethodInfo method = type.GetMethod(memberName, Flags, null, Type.EmptyTypes, null);
            if (method != null && method.ReturnType != typeof(void))
            {
                value = method.Invoke(target, null);
                return true;
            }

            return false;
        }
    }
}
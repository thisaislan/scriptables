#if UNITY_EDITOR
using System;
using System.Reflection;
using Thisaislan.Scriptables.Editor.Utilities.DrawHelpers;
using UnityEngine;

namespace Thisaislan.Scriptables.Editor.Inspectors.Abstracts
{
    /// <summary>
    /// Custom base editor for eventful debbugable scriptables editors.
    /// Provides base methods shared.
    /// </summary>
    internal abstract class BaseEventfulScriptableDebuggableEditor<T> :  BaseTransientDataScriptableDebuggableEditor<T>  where T : UnityEngine.Object
    {
        protected const string callbacksFieldName = "callbacks";
        protected const string EmitDataErrorMessage = " Unable to emit {0}. Possible cause invalid state";

        /// <summary>
        /// Draws the list of registered runtime subscribers using reflection to find the action delegate.
        /// </summary>
        protected virtual void DrawRuntimeObserversSingleModeCard(
            ScriptableObject scriptable,
            ref Vector2 scrollPos,
            Action actionOnNotifyAll,
            bool enabled,
            Func<object> getNotifyData = null)
        {
            string messageOnNotifyError = string.Format(EmitDataErrorMessage, serializedObject.targetObject.name);

            Delegate actionDelegate = GetCallbacksDelegate(scriptable, callbacksFieldName);

            DrawSubscribersListEditorHelper.DrawRuntimeObserversListCard(
                actionDelegate: actionDelegate,
                scrollPos: ref scrollPos,
                actionOnEmitAll: actionOnNotifyAll,
                messageOnEmitError: messageOnNotifyError,
                enabled: enabled,
                getEmitData: getNotifyData);
        }

        /// <summary>
        /// Reads a private delegate field of the scriptable, searching the inheritance chain.
        /// </summary>
        /// <param name="scriptable">The scriptable that holds the field</param>
        /// <param name="fieldName">Name of the private delegate field</param>
        /// <returns>The delegate stored in the field, or null if it is not set</returns>
        protected Delegate GetCallbacksDelegate(ScriptableObject scriptable, string fieldName)
        {
            Type type = scriptable.GetType();
            FieldInfo actionField = null;

            while (type != null)
            {
                actionField = type.GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);

                if (actionField != null)
                {
                    break;
                }

                type = type.BaseType;
            }

            return actionField?.GetValue(scriptable) as Delegate;
        }

        /// <summary>
        /// Draws the UI card for multiple mode, providing an option to emit
        /// all runtime subscribers simultaneously.
        /// </summary>
        protected virtual void DrawRuntimeObserversMultipleModeCard(
            bool enabled,
            Action actionOnNotifyAll)
        {
            DrawSubscribersListEditorHelper.DrawRuntimeObserversCard(
                actionOnEmitAll: actionOnNotifyAll,
                enabled: enabled);
        }
    }
}
#endif
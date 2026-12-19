#if UNITY_EDITOR
using UnityEngine;

namespace Thisaislan.Scriptables.Editor.Abstracts.Bases
{
    /// <summary>
    /// Base class for ScriptableObjects with editor-specific debugging capabilities with transient.
    /// </summary>
    /// <remarks>
    /// Runtime data is reset around Play Mode by <see cref="Utilities.RuntimeDataResetter"/>.
    /// </remarks>
    public abstract class BaseEditorDebuggableTransientScriptable : BaseEditorDebuggableScriptable
    {
        /// <summary>
        /// Internal constructor to prevent external inheritance.
        /// Only internal classes within the assembly can inherit from this class.
        /// </summary>
        /// 
        internal BaseEditorDebuggableTransientScriptable()
        {
            // Avoid external heritage - only allow internal inheritance
        }

        /// <summary>
        /// Called when the ScriptableObject is enabled. Resets runtime data when not in play mode.
        /// </summary>
        protected virtual void OnEnable()
        {
            if (!Application.isPlaying)
            {
                ResetRuntimeDataEditorOnly();
            }
        }

        /// <summary>
        /// Called when the ScriptableObject is disabled.
        /// </summary>
        /// <remarks>
        /// Kept so subclasses that override it can keep calling the base implementation.
        /// </remarks>
        protected virtual void OnDisable()
        {
        }

        /// <summary>
        /// Sets the runtime data value.
        /// </summary>
        /// <param name="data">The data object to set</param>
        internal abstract void SetRuntimeDataEditorOnly(object data);

        /// <summary>
        /// Resets the object's runtime data to its default state.
        /// </summary>
        internal abstract void ResetRuntimeDataEditorOnly();

        /// <summary>
        /// Cleans the object's runtime data to its default state.
        /// </summary>
        internal abstract void ClearRuntimeDataEditorOnly();

        /// <summary>
        /// Gets the current runtime data value for editor display.
        /// </summary>
        /// <returns>The current runtime data object</returns>
        internal abstract object GetRuntimeDataEditorOnly();
    }
}
#endif

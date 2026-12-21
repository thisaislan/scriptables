#if UNITY_EDITOR
using Thisaislan.Scriptables.Editor.Abstracts.Bases;

namespace Thisaislan.Scriptables.Editor.Abstracts
{
    /// <summary>
    /// Generic base class for reactive ScriptableObjects with editor debugging capabilities.
    /// Provides common implementation for types that need to be observed and debugged in the editor.
    /// </summary>
    public abstract class ReactiveEditorDebuggableScriptable : BaseEditorDebuggableTransientScriptable
    {
        /// <summary>
        /// Internal constructor to prevent external inheritance.
        /// Only internal classes within the assembly can inherit from this class.
        /// </summary>
        internal ReactiveEditorDebuggableScriptable()
        {
            // Avoid external heritage - only allow internal inheritance
        }

        /// <summary>
        /// Triggers the event notifying all subscribers with current data.
        /// </summary>
        internal abstract void EmitEditorOnly();

        /// <summary>
        /// Triggers the changed subscribers using the editor previous data and the current data.
        /// </summary>
        internal abstract void EmitChangedEditorOnly();

        /// <summary>
        /// Triggers the before subscribers using the editor previous data and the current data.
        /// </summary>
        internal abstract void EmitBeforeEditorOnly();

        /// <summary>
        /// Triggers the before, changed and plain subscribers, in the order they run on Set.
        /// </summary>
        internal abstract void EmitEverythingEditorOnly();

        /// <summary>
        /// Gets the editor previous data used when emitting by hand.
        /// </summary>
        internal abstract object GetPreviousRuntimeDataEditorOnly();
    }
}
#endif
#if UNITY_EDITOR
using Thisaislan.Scriptables.Editor.Abstracts.Bases;
using UnityEditor;
using UnityEngine;

namespace Thisaislan.Scriptables.Editor.Utilities
{
    /// <summary>
    /// Resets the runtime data of every loaded transient scriptable when Play Mode starts and after it ends.
    /// </summary>
    /// <remarks>
    /// Resetting when exiting Edit Mode happens before any scene object is awakened, so every play session starts
    /// from the asset data regardless of how the previous one ended. Resetting when entering Edit Mode happens after
    /// the play session objects are destroyed, so changes made during their OnDisable or OnDestroy do not remain.
    /// </remarks>
    [InitializeOnLoad]
    internal static class RuntimeDataResetter
    {
        static RuntimeDataResetter()
        {
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
        }

        private static void OnPlayModeStateChanged(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.ExitingEditMode || state == PlayModeStateChange.EnteredEditMode)
            {
                ResetAllRuntimeData();
            }
        }

        private static void ResetAllRuntimeData()
        {
            BaseEditorDebuggableTransientScriptable[] scriptables =
                Resources.FindObjectsOfTypeAll<BaseEditorDebuggableTransientScriptable>();

            foreach (BaseEditorDebuggableTransientScriptable scriptable in scriptables)
            {
                try
                {
                    scriptable.ResetRuntimeDataEditorOnly();
                }
                catch (System.Exception e)
                {
                    Debug.LogWarning($"RuntimeDataResetter.ResetAllRuntimeData encountered an error on {scriptable.name}: {e.Message}");
                }
            }
        }
    }
}
#endif

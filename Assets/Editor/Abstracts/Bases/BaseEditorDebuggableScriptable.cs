#if UNITY_EDITOR
using UnityEngine;

namespace Thisaislan.Scriptables.Editor.Abstracts.Bases
{
    /// <summary>
    /// Base class for ScriptableObjects with editor-specific debugging capabilities.
    /// </summary>
    /// <remarks>
    /// This class and its subclasses in this folder must not declare serialized fields. They only exist in the Editor,
    /// and Unity does not strip fields of Editor-only classes from builds, which breaks the player serialization layout.
    /// Editor-only serialized fields belong in the runtime classes, inside <c>#if UNITY_EDITOR</c>, where Unity strips them.
    /// </remarks>
    public abstract class BaseEditorDebuggableScriptable : ScriptableObject
    {
    }
}
#endif

#if UNITY_EDITOR
using Thisaislan.Scriptables.Editor.Inspectors.Abstracts;
using Thisaislan.Scriptables.Editor.Abstracts;
using Thisaislan.Scriptables.Editor.Utilities;
using Thisaislan.Scriptables.Editor.Utilities.DrawHelpers;
using Thisaislan.Scriptables.Editor.Utilities.DrawHelpers.Enums;
using Thisaislan.Scriptables.Editor.Utilities.Styles;
using Thisaislan.Scriptables.Editor.Utilities.Widgets;
using UnityEditor;
using UnityEngine;

namespace Thisaislan.Scriptables.Editor.Inspectors
{
    /// <summary>
    /// Custom editor for ReactiveEditorDebuggableScriptable objects.
    /// Provides inspector GUI for reactive ScriptableObjects with runtime observer list and debugging controls.
    /// </summary>
    [CanEditMultipleObjects]
    [CustomEditor(typeof(ReactiveEditorDebuggableScriptable), true)]
    internal class ScriptableReactiveDebuggableEditor :  BaseEventfulScriptableDebuggableEditor<ReactiveEditorDebuggableScriptable>
    {
        private const float TitleSpacing = 2f;

        private const string beforeCallbacksFieldName = "beforeCallbacks";
        private const string changedCallbacksFieldName = "changedCallbacks";

        private const string SubscribersListsTitle = "Subscribers Lists";
        private const string SubscribersTitle = "Subscribers";
        private const string SubscribeTitle = "Subscribe (current)";
        private const string SubscribeChangedTitle = "SubscribeChanged (previous, current)";
        private const string SubscribeBeforeTitle = "SubscribeBefore (previous, current)";

        private const string SubscribeTitleTooltip = "Runs after the value is assigned. Receives the current value.";
        private const string SubscribeChangedTitleTooltip = "Runs after the value is assigned. Receives the previous value and the current value.";
        private const string SubscribeBeforeTitleTooltip = "Runs before the value is assigned. A real Set passes the current value and the incoming value. Emit sends Previous Data and the Live Data instead.";

        private const string SubscribeEmitAllTooltip = "Calls every Subscribe callback with the current value.";
        private const string SubscribeChangedEmitAllTooltip = "Calls every SubscribeChanged callback with Previous Data and the current value.";
        private const string SubscribeBeforeEmitAllTooltip = "Calls every SubscribeBefore callback with Previous Data and the current value.";

        private const string SubscribeRowEmitTooltip = "Calls this subscriber with the current value.";
        private const string PreviousAndCurrentRowEmitTooltip = "Calls this subscriber with Previous Data and the current value.";

        private const string EmitAllSubscribeLabel = "Emit All · Subscribe";
        private const string EmitAllSubscribeChangedLabel = "Emit All · SubscribeChanged";
        private const string EmitAllSubscribeBeforeLabel = "Emit All · SubscribeBefore";

        private const string EmitAllSubscribeMultipleTooltip = "Calls every Subscribe callback on each selected reactive.";
        private const string EmitAllSubscribeChangedMultipleTooltip = "Calls every SubscribeChanged callback on each selected reactive.";
        private const string EmitAllSubscribeBeforeMultipleTooltip = "Calls every SubscribeBefore callback on each selected reactive.";

        private const string CopyDataTooltip = "Copies the current Live Data into Previous Data.";
        private const string CopyDataMultipleTooltip = "Copies the current Live Data into Previous Data. Only fields with the same value in all selected reactives are copied.";

        private static readonly GUIContent subscribeTitleContent = new GUIContent(SubscribeTitle, SubscribeTitleTooltip);
        private static readonly GUIContent subscribeChangedTitleContent = new GUIContent(SubscribeChangedTitle, SubscribeChangedTitleTooltip);
        private static readonly GUIContent subscribeBeforeTitleContent = new GUIContent(SubscribeBeforeTitle, SubscribeBeforeTitleTooltip);

        private Vector2 subscribeScrollPos;
        private Vector2 subscribeChangedScrollPos;
        private Vector2 subscribeBeforeScrollPos;

        /// <summary>
        /// Determines whether the inspector requires constant repaints.
        /// Returns true during play mode to ensure runtime values are updated continuously.
        /// </summary>
        public override bool RequiresConstantRepaint()
        {
            return Application.isPlaying;
        }

        /// <summary>
        /// Draws the inspector GUI when a single target object is selected.
        /// Override this method to implement custom inspector logic for single-object editing.
        /// </summary>
        protected override void OnSingleTargetInspectorGUI()
        {
            ReactiveEditorDebuggableScriptable scriptable = Scriptable;

            DrawEditorHelper.DrawSpaceBetweenCards();

            DrawDataEditorHelper.DrawRuntimeDataCard(
                serializedObject: serializedObject,
                funcToGetPrintableData: ()=> SafeExecuteFuncWithFocusReset(()=> Printer.GetStringData(scriptable.GetRuntimeDataEditorOnly())),
                actionOnClear: ()=> SafeExecuteWithFocusReset(scriptable.ClearRuntimeDataEditorOnly),
                enabled: Application.isPlaying
                );

            DrawEditorHelper.DrawSpaceBetweenCards();

            DrawSubscribersListsCard(scriptable);
        }

        /// <summary>
        /// Draws one card with one list per subscriber kind, followed by the previous data and the emit to everything button.
        /// </summary>
        /// <param name="scriptable">The reactive whose subscribers are drawn</param>
        private void DrawSubscribersListsCard(ReactiveEditorDebuggableScriptable scriptable)
        {
            string messageOnEmitError = string.Format(EmitDataErrorMessage, serializedObject.targetObject.name);

            DrawEditorHelper.SetGuiEnableState(Application.isPlaying);

            DrawEditorHelper.BeginVerticalCard();

            EditorGUILayout.LabelField(SubscribersListsTitle, ScriptablesStyles.LabelTitleFieldStyle);

            EditorGUILayout.Space(TitleSpacing);

            DrawSubscribersListEditorHelper.DrawRuntimeObserversListSection(
                title: subscribeTitleContent,
                actionDelegate: GetCallbacksDelegate(scriptable, callbacksFieldName),
                scrollPos: ref subscribeScrollPos,
                actionOnEmitAll: () => SafeExecuteWithFocusReset(scriptable.EmitEditorOnly),
                emitAllTooltip: SubscribeEmitAllTooltip,
                rowEmitTooltip: SubscribeRowEmitTooltip,
                getEmitArguments: () => new object[] { scriptable.GetRuntimeDataEditorOnly() },
                messageOnEmitError: messageOnEmitError);

            EditorGUILayout.Space();

            DrawSubscribersListEditorHelper.DrawRuntimeObserversListSection(
                title: subscribeChangedTitleContent,
                actionDelegate: GetCallbacksDelegate(scriptable, changedCallbacksFieldName),
                scrollPos: ref subscribeChangedScrollPos,
                actionOnEmitAll: () => SafeExecuteWithFocusReset(scriptable.EmitChangedEditorOnly),
                emitAllTooltip: SubscribeChangedEmitAllTooltip,
                rowEmitTooltip: PreviousAndCurrentRowEmitTooltip,
                getEmitArguments: () => GetPreviousAndCurrentArguments(scriptable),
                messageOnEmitError: messageOnEmitError);

            EditorGUILayout.Space();

            DrawSubscribersListEditorHelper.DrawRuntimeObserversListSection(
                title: subscribeBeforeTitleContent,
                actionDelegate: GetCallbacksDelegate(scriptable, beforeCallbacksFieldName),
                scrollPos: ref subscribeBeforeScrollPos,
                actionOnEmitAll: () => SafeExecuteWithFocusReset(scriptable.EmitBeforeEditorOnly),
                emitAllTooltip: SubscribeBeforeEmitAllTooltip,
                rowEmitTooltip: PreviousAndCurrentRowEmitTooltip,
                getEmitArguments: () => GetPreviousAndCurrentArguments(scriptable),
                messageOnEmitError: messageOnEmitError);

            DrawSubscribersListEditorHelper.DrawPreviousDataAndEmitEverything(
                serializedObject: serializedObject,
                actionOnCopyData: () => SafeExecuteWithFocusReset(() => DrawDataEditorHelper.CopyRuntimeDataToPreviousData(serializedObject)),
                copyDataTooltip: CopyDataTooltip,
                actionOnEmitEverything: () => SafeExecuteWithFocusReset(scriptable.EmitEverythingEditorOnly));

            DrawEditorHelper.EndVerticalCard();

            DrawEditorHelper.RestoreGuiEnableState();
        }

        /// <summary>
        /// Draws the inspector GUI when multiple target objects are selected.
        /// Override this method to implement custom inspector logic for multi-object editing.
        /// </summary>
        protected override void OnMultipleTargetsInspectorGUI()
        {
            DrawEditorHelper.DrawSpaceBetweenCards();

            DrawDataEditorHelper.DrawRuntimeDataCard(
                serializedObject: serializedObject,
                enabled: Application.isPlaying,
                mode: DrawMode.Multiple,
                actionOnClear: () =>
                {
                    ExecuteOnTargets((scriptable) => SafeExecute(scriptable.ClearRuntimeDataEditorOnly));
                }
            );

            DrawEditorHelper.DrawSpaceBetweenCards();

            DrawSubscribersMultipleCard();
        }

        /// <summary>
        /// Draws one card with an emit all button per subscriber kind, followed by the previous data and the emit to everything button.
        /// </summary>
        private void DrawSubscribersMultipleCard()
        {
            DrawEditorHelper.SetGuiEnableState(Application.isPlaying);

            DrawEditorHelper.BeginVerticalCard();

            EditorGUILayout.LabelField(SubscribersTitle, ScriptablesStyles.LabelTitleFieldStyle);

            EditorGUILayout.Space();

            ButtonPalette.DrawEmitButton(
                label: EmitAllSubscribeLabel,
                action: () => ExecuteOnTargets(scriptable => SafeExecuteWithFocusReset(scriptable.EmitEditorOnly)),
                tooltip: EmitAllSubscribeMultipleTooltip);

            GUILayout.Space(DrawSubscribersListEditorHelper.ButtonsSpacing);

            ButtonPalette.DrawEmitButton(
                label: EmitAllSubscribeChangedLabel,
                action: () => ExecuteOnTargets(scriptable => SafeExecuteWithFocusReset(scriptable.EmitChangedEditorOnly)),
                tooltip: EmitAllSubscribeChangedMultipleTooltip);

            GUILayout.Space(DrawSubscribersListEditorHelper.ButtonsSpacing);

            ButtonPalette.DrawEmitButton(
                label: EmitAllSubscribeBeforeLabel,
                action: () => ExecuteOnTargets(scriptable => SafeExecuteWithFocusReset(scriptable.EmitBeforeEditorOnly)),
                tooltip: EmitAllSubscribeBeforeMultipleTooltip);

            DrawSubscribersListEditorHelper.DrawPreviousDataAndEmitEverything(
                serializedObject: serializedObject,
                actionOnCopyData: () => SafeExecuteWithFocusReset(() => DrawDataEditorHelper.CopyRuntimeDataToPreviousData(serializedObject)),
                copyDataTooltip: CopyDataMultipleTooltip,
                actionOnEmitEverything: () => ExecuteOnTargets(scriptable => SafeExecuteWithFocusReset(scriptable.EmitEverythingEditorOnly)));

            DrawEditorHelper.EndVerticalCard();

            DrawEditorHelper.RestoreGuiEnableState();
        }

        /// <summary>
        /// Gets the arguments used by the subscribers that receive the previous and the current value.
        /// </summary>
        /// <param name="scriptable">The reactive that owns the data</param>
        /// <returns>The previous data followed by the runtime data</returns>
        private object[] GetPreviousAndCurrentArguments(ReactiveEditorDebuggableScriptable scriptable)
        {
            return new object[] { scriptable.GetPreviousRuntimeDataEditorOnly(), scriptable.GetRuntimeDataEditorOnly() };
        }
    }
}
#endif

#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using Thisaislan.Scriptables.Editor.Utilities.DrawHelpers.Enums;
using Thisaislan.Scriptables.Editor.Utilities.Styles;
using Thisaislan.Scriptables.Editor.Utilities.Widgets;
using UnityEditor;
using UnityEngine;

namespace Thisaislan.Scriptables.Editor.Utilities.DrawHelpers
{
    internal static class DrawDataEditorHelper
    {
        private const string DefaultDataLabel = "Data";
        private const string EditorDataMessage = " - Persistent Data";
        private const string RuntimeDataMessage = " - Editable Once Initialized";
        private const string MultipleEditorDataMessage = " - Multiple Data";
        private const string MultipleRuntimeDataMessage = " - Multi-data. Editable Once init";
        private const string NotSerializedOrUnsupportedMessage = "Not serialized or unsupported type";
        private const string RuntimeDataFieldName = "runtimeData";
        private const string PrintRuntimeDataLabel = "Print Live Data";
        private const string ClearRuntimeDataLabel = "Clean Live Data";
        private const string DataFieldName = "data";
        private const string PrintDataLabel = "Print Stored Data";
        private const string EditorDataLabel = "Stored Data";
        private const string RuntimeDataLabel = "Live Data";
        private const string BridgeLeftButtonLabel = "▲";
        private const string BridgeRightButtonLabel = "▼";
        private const string BridgeLeftButtonTooltip = "Reset Stored Data";
        private const string BridgeRightButtonTooltip = "Reset Live Data";
        private const string PreviousDataFieldName = "previousData";
        private const string PreviousDataLabel = "Previous Data";
        private const string PreviousDataMessage = " - Editor only";
        private const string PreviousDataTooltip = "Value sent as previous when emitting the SubscribeChanged and SubscribeBefore subscribers. The current value is the Live Data above. Editor only, not used in builds.";

        private const string ArraySizePropertyPath = "Array.size";
        private const int PreviousDataIndent = 2;

        private static readonly GUIContent dataCustomLabel = new GUIContent(DefaultDataLabel);
        private static readonly HashSet<string> initializedDataProperties = new HashSet<string>();

        /// <summary>
        /// Draws a card for editor (persistent) data using a SerializedProperty.
        /// Automatically adapts to single or multiple object editing based on the provided mode
        /// or the SerializedObject state.
        /// </summary>
        /// <param name="serializedObject">The SerializedObject containing the target property.</param>
        /// <param name="actionOnModifiedProperties">Callback invoked when the property is modified and applied (only outside play mode).</param>
        /// <param name="actionOnPrint">Callback invoked when the print button is pressed (single mode only).</param>
        /// <param name="mode">Defines how the card behaves (single or multiple). If multiple objects are being edited,
        /// multiple mode is enforced automatically.</param>
        /// <returns>
        /// True if the property exists and is valid; otherwise, false.
        /// </returns>
        internal static bool DrawEditorDataCard(
            SerializedObject serializedObject,
            Action actionOnModifiedProperties,
            Func<string> funcToGetPrintableData = null,
            DrawMode mode = DrawMode.Single)
        {
            SerializedProperty dataProperty = serializedObject.FindProperty(DataFieldName);

            bool isDataPropertyNotNull = dataProperty != null;

            DrawEditorHelper.BeginVerticalCard();

            DrawEditorHelper.SetGuiEnableState(isDataPropertyNotNull);

            string message = mode == DrawMode.Multiple ? MultipleEditorDataMessage : EditorDataMessage;

            DrawDataCardHeader(EditorDataLabel, dataProperty, message);

            if (isDataPropertyNotNull)
            {
                DrawEditorData(serializedObject, dataProperty, actionOnModifiedProperties);
            }
            else
            {
                EditorGUILayout.Space();
                DrawEditorHelper.DrawMessage(NotSerializedOrUnsupportedMessage);
            }

            EditorGUILayout.Space();

            if (funcToGetPrintableData != null)
            {
                ButtonPalette.DrawPrintButton(PrintDataLabel, () =>
                {
                    string stringData = funcToGetPrintableData.Invoke();

                    if (!string.IsNullOrEmpty(stringData))
                    {
                        Printer.PrintData(EditorDataLabel, stringData);
                    }
                });
            }

            DrawEditorHelper.EndVerticalCard();

            DrawEditorHelper.RestoreGuiEnableState();

            return isDataPropertyNotNull;
        }

        /// <summary>
        /// Draws a card for runtime (mutable) data using a SerializedProperty.
        /// Automatically adapts to single or multiple object editing based on the provided mode
        /// or the SerializedObject state.
        /// </summary>
        /// <param name="serializedObject">The SerializedObject containing the target property.</param>
        /// <param name="funcToGetPrintableData">Callback invoked when the print button is pressed (single mode only).</param>
        /// <param name="actionOnClear">Callback invoked when the clear button is pressed.</param>
        /// <param name="enabled">Determines whether the UI is interactable.</param>
        /// <param name="mode">Defines how the card behaves (single or multiple). If multiple objects are being edited,
        /// multiple mode is enforced automatically.</param>
        /// <returns>
        /// True if the property exists and is valid; otherwise, false.
        /// </returns>
        internal static bool DrawRuntimeDataCard(
            SerializedObject serializedObject,
            Action actionOnClear,
            bool enabled,
            Func<string> funcToGetPrintableData = null,
            DrawMode mode = DrawMode.Single)
        {
            SerializedProperty runtimeDataProperty = serializedObject.FindProperty(RuntimeDataFieldName);

            bool isRuntimeDataPropertyNotNull = runtimeDataProperty != null;

            DrawEditorHelper.SetGuiEnableState(enabled);

            DrawEditorHelper.BeginVerticalCard();

            
            string message = mode == DrawMode.Multiple ? MultipleRuntimeDataMessage : RuntimeDataMessage;

            DrawDataCardHeader(RuntimeDataLabel, runtimeDataProperty, message);

            if (isRuntimeDataPropertyNotNull)
            {
                DrawDataProperty(runtimeDataProperty);
            }
            else
            {
                EditorGUILayout.Space();
                DrawEditorHelper.DrawMessage(NotSerializedOrUnsupportedMessage);
            }

            EditorGUILayout.Space();

            if (funcToGetPrintableData != null)
            {
                ButtonPalette.DrawPrintButton(PrintRuntimeDataLabel, () =>
                {
                    string stringData = funcToGetPrintableData.Invoke();

                    if (!string.IsNullOrEmpty(stringData))
                    {
                        Printer.PrintData(RuntimeDataLabel, stringData);
                    }
                });
            }

            ButtonPalette.DrawClearButton(ClearRuntimeDataLabel, actionOnClear);

            DrawEditorHelper.EndVerticalCard();

            DrawEditorHelper.RestoreGuiEnableState();

            return isRuntimeDataPropertyNotNull;
        }

        /// <summary>
        /// Draws the editor-only previous data, used as the previous value when emitting by hand.
        /// The title is the only foldout, closed by default. The data inside is always drawn flat.
        /// </summary>
        /// <param name="serializedObject">The SerializedObject containing the previous data property.</param>
        internal static void DrawPreviousData(SerializedObject serializedObject)
        {
            SerializedProperty previousDataProperty = serializedObject.FindProperty(PreviousDataFieldName);

            if (previousDataProperty == null)
            {
                DrawDataCardHeader(PreviousDataLabel, previousDataProperty, PreviousDataMessage);

                EditorGUILayout.Space();
                DrawEditorHelper.DrawMessage(NotSerializedOrUnsupportedMessage);

                return;
            }

            InitializeExpandedState(previousDataProperty, false);

            string propertyType = TypeNameSimplifier.GetFormattedSerializedPropertyName(previousDataProperty);
            GUIContent title = new GUIContent(PreviousDataLabel + " " + propertyType, PreviousDataTooltip);

            bool isExpanded = DrawEditorHelper.DrawFoldoutHeaderWithInfo(title, PreviousDataMessage, previousDataProperty.isExpanded);

            previousDataProperty.isExpanded = isExpanded;

            if (isExpanded)
            {
                EditorGUI.indentLevel += PreviousDataIndent;

                DrawFlatProperty(previousDataProperty, dataCustomLabel);

                EditorGUI.indentLevel -= PreviousDataIndent;
            }
        }

        /// <summary>
        /// Draws a property and all its children without any foldout.
        /// </summary>
        /// <param name="property">The property to draw.</param>
        /// <param name="label">The label of the property.</param>
        private static void DrawFlatProperty(SerializedProperty property, GUIContent label)
        {
            if (!IsDrawnAsFoldout(property))
            {
                EditorGUILayout.PropertyField(property, label, true);

                return;
            }

            EditorGUILayout.LabelField(label);

            EditorGUI.indentLevel++;

            if (property.isArray)
            {
                DrawFlatArrayElements(property);
            }
            else
            {
                DrawFlatChildren(property);
            }

            EditorGUI.indentLevel--;
        }

        private static bool IsDrawnAsFoldout(SerializedProperty property)
        {
            bool isCompoundType = property.propertyType == SerializedPropertyType.Generic
                || property.propertyType == SerializedPropertyType.Vector4
                || property.propertyType == SerializedPropertyType.Quaternion;

            return isCompoundType && property.hasVisibleChildren;
        }

        private static void DrawFlatChildren(SerializedProperty property)
        {
            SerializedProperty child = property.Copy();
            SerializedProperty endProperty = property.GetEndProperty();

            bool hasChild = child.NextVisible(true);

            while (hasChild && !SerializedProperty.EqualContents(child, endProperty))
            {
                DrawFlatProperty(child.Copy(), new GUIContent(child.displayName, child.tooltip));

                hasChild = child.NextVisible(false);
            }
        }

        private static void DrawFlatArrayElements(SerializedProperty property)
        {
            EditorGUI.BeginChangeCheck();

            EditorGUILayout.PropertyField(property.FindPropertyRelative(ArraySizePropertyPath));

            if (EditorGUI.EndChangeCheck())
            {
                // The number of rows changed, so the layout must be rebuilt before drawing the elements
                property.serializedObject.ApplyModifiedProperties();

                GUIUtility.ExitGUI();
            }

            for (int index = 0; index < property.arraySize; index++)
            {
                SerializedProperty element = property.GetArrayElementAtIndex(index);

                DrawFlatProperty(element, new GUIContent(element.displayName));
            }
        }

        /// <summary>
        /// Copies the runtime data into the previous data. When multiple objects are selected,
        /// only the fields that have the same value in all of them are copied.
        /// </summary>
        /// <param name="serializedObject">The SerializedObject containing both properties.</param>
        internal static void CopyRuntimeDataToPreviousData(SerializedObject serializedObject)
        {
            SerializedProperty runtimeDataProperty = serializedObject.FindProperty(RuntimeDataFieldName);
            SerializedProperty previousDataProperty = serializedObject.FindProperty(PreviousDataFieldName);

            if (runtimeDataProperty == null || previousDataProperty == null)
            {
                return;
            }

            CopyUnmixedValues(runtimeDataProperty, previousDataProperty);
        }

        private static void CopyUnmixedValues(SerializedProperty source, SerializedProperty destination)
        {
            if (source.propertyType != SerializedPropertyType.Generic)
            {
                if (!source.hasMultipleDifferentValues)
                {
                    destination.boxedValue = source.boxedValue;
                }

                return;
            }

            if (source.isArray)
            {
                CopyUnmixedArray(source, destination);

                return;
            }

            SerializedProperty sourceChild = source.Copy();
            SerializedProperty destinationChild = destination.Copy();
            SerializedProperty sourceEnd = source.GetEndProperty();

            bool hasChild = sourceChild.NextVisible(true);

            destinationChild.NextVisible(true);

            while (hasChild && !SerializedProperty.EqualContents(sourceChild, sourceEnd))
            {
                CopyUnmixedValues(sourceChild, destinationChild);

                hasChild = sourceChild.NextVisible(false);

                destinationChild.NextVisible(false);
            }
        }

        private static void CopyUnmixedArray(SerializedProperty source, SerializedProperty destination)
        {
            if (source.hasMultipleDifferentValues)
            {
                return;
            }

            destination.arraySize = source.arraySize;

            for (int index = 0; index < source.arraySize; index++)
            {
                CopyUnmixedValues(source.GetArrayElementAtIndex(index), destination.GetArrayElementAtIndex(index));
            }
        }

        /// <summary>
        /// Draws two small buttons horizontally centered.
        /// </summary>
        /// <param name="onLeftClick">Action for left button</param>
        /// <param name="onRightClick">Action for right button</param>
        /// <param name="enabled">Determines whether the UI is interactable.</param>
        internal static void DrawBridge(Action onLeftClick, Action onRightClick, bool enabled)
        {
            DrawEditorHelper.SetGuiEnableState(enabled);
            
            EditorGUILayout.BeginHorizontal(GUILayout.MinWidth(DrawEditorHelper.MinCardSize), GUILayout.MaxWidth(DrawEditorHelper.MaxCardSize));

            ButtonPalette.DrawButton(
                    label: BridgeLeftButtonLabel,
                    action: onLeftClick,
                    style: ScriptablesStylesColors.ButtonColorStyle.Plain,
                    tooltip: BridgeLeftButtonTooltip
                );

            ButtonPalette.DrawButton(
                label: BridgeRightButtonLabel,
                action: onRightClick,
                style: ScriptablesStylesColors.ButtonColorStyle.Plain,
                tooltip: BridgeRightButtonTooltip
            );
            
            EditorGUILayout.EndHorizontal();

            DrawEditorHelper.RestoreGuiEnableState();
        }

        private static void DrawEditorData(
            SerializedObject serializedObject,
            SerializedProperty serializedProperty,
            Action actionOnModifiedProperties)
        {
            DrawDataProperty(serializedProperty);

            if (serializedObject.ApplyModifiedProperties())
            {
                if (!Application.isPlaying)
                {
                    try
                    {
                        actionOnModifiedProperties?.Invoke();
                    }
                    catch (System.Exception e)
                    {
                        Debug.LogWarning($"DrawDataEditorHelper.DrawEditorData encountered an error: {e.Message}");
                    }
                }
            }
        }

        private static void DrawDataProperty(SerializedProperty serializedProperty)
        {
            InitializeExpandedState(serializedProperty, true);

            EditorGUI.indentLevel++;

            EditorGUILayout.PropertyField(serializedProperty, dataCustomLabel, true);

            EditorGUI.indentLevel--;
        }

        private static void InitializeExpandedState(SerializedProperty serializedProperty, bool defaultExpanded)
        {
            string propertyKey = $"{serializedProperty.serializedObject.targetObject.GetHashCode()}:{serializedProperty.propertyPath}";

            if (initializedDataProperties.Add(propertyKey))
            {
                serializedProperty.isExpanded = defaultExpanded;
            }
        }

        private static void DrawDataCardHeader(
            string label,
            SerializedProperty dataProperty,
            string message)
        {
            string propertyType = TypeNameSimplifier.GetFormattedSerializedPropertyName(dataProperty);

            DrawEditorHelper.DrawHeaderWithInfo(label + " " + propertyType, message);
        }
    }
}
#endif
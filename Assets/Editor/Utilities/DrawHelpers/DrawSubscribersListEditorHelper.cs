#if UNITY_EDITOR
using System;
using Thisaislan.Scriptables.Editor.Utilities.Styles;
using Thisaislan.Scriptables.Editor.Utilities.Widgets;
using UnityEditor;
using UnityEngine;

namespace Thisaislan.Scriptables.Editor.Utilities.DrawHelpers
{
    /// <summary>
    /// Helper class for drawing observable/delegate observer lists in the Unity Editor.
    /// Provides a table-style UI for displaying registered subscribers with target and method information.
    /// </summary>
    internal static class DrawSubscribersListEditorHelper
    {
        private const float RowHeight = 26f;
        private const float HeaderHeight = 25f;

        private static readonly GUIContent RowButtonContent = new GUIContent(string.Empty, SelectToolTipMessage);

        //  Make scroll height adapt to row size
        private const float MaxHeight = RowHeight * 8f + Spacing * 11f;
        private const float MinTargetWidth = 80;
        private const float MethodPreferredWidth = 160;
        private const float MinMethodWidth = 80f;
        private const float ButtonWidth = 80f;
        private const float Spacing = 4f;
        internal const float ButtonsSpacing = 10f;
        private const float TitleSpacing = 2f;
        private const float PreviousDataSpacing = 14f;
        private const float EmitEverythingHeight = 36f;

        //  Strings
        private const string ObjectLabel = "Object";
        private const string MethodLabel = "Method";
        private const string SelectToolTipMessage = "Select";
        private const string EmitButtonLabel = "Emit";
        private const string DefaultReactiveMethodName = "Static";
        private const string TotalLabel =  "Total: ";
        private const string ApplicationIsPlayingObserversRegisteredMessage = "Active During Play Mode";
        private const string NoSubscribersRegisteredMessage = "No subscribers registered";
        private const string RuntimeSubscribersSectionTitle = "Subscribers";
        private const string EmitAllLabel = "Emit to All";
        private const string CopyDataLabel = "Copy Data";
        private const string EmitEverythingLabel = "Emit to Everything";
        private const string EmitEverythingTooltip = "Emit to all subscribers using the custom previous data when necessary.";

        /// <summary>
        /// Draws a card with a single emit all button.
        /// </summary>
        /// <param name="actionOnEmitAll">Optional function to get data for DynamicInvoke</param>
        /// <param name="enabled">set the enable state of the card</param>
        internal static void DrawRuntimeObserversCard(
            Action actionOnEmitAll,
            bool enabled)
        {
            DrawEditorHelper.SetGuiEnableState(enabled);
            
            DrawEditorHelper.BeginVerticalCard();

            EditorGUILayout.LabelField(RuntimeSubscribersSectionTitle, ScriptablesStyles.LabelTitleFieldStyle);

            EditorGUILayout.Space();

            ButtonPalette.DrawEmitButton(EmitAllLabel, actionOnEmitAll);

            DrawEditorHelper.EndVerticalCard();

            DrawEditorHelper.RestoreGuiEnableState();
        }

        /// <summary>
        /// Draws a complete subscribers list inside a styled card container.
        /// </summary>
        /// <param name="actionDelegate">Delegate containing the registered subscribers</param>
        /// <param name="scrollPos">Reference to the scroll position (pass by reference)</param>
        /// <param name="actionOnEmitAll">Action to execute when the emit All button is clicked</param>
        /// <param name="messageOnEmitError">message to show in case of emit error</param>
        /// <param name="enabled">set the enable state of the card</param>
        /// <param name="getEmitData">Optional function to get data for DynamicInvoke</param>
        /// <param name="title">Title shown at the top of the card</param>
        internal static void DrawRuntimeObserversListCard(
            Delegate actionDelegate,
            ref Vector2 scrollPos,
            Action actionOnEmitAll,
            string messageOnEmitError,
            bool enabled,
            Func<object> getEmitData = null,
            string title = RuntimeSubscribersSectionTitle)
        {
            DrawEditorHelper.SetGuiEnableState(enabled);
            
            DrawEditorHelper.BeginVerticalCard();

            EditorGUILayout.LabelField(title, ScriptablesStyles.LabelTitleFieldStyle);
            EditorGUILayout.Space(2);

            string message = GetObserverValidationError(actionDelegate);

            if (message != null)
            {
                DrawEditorHelper.DrawMessage(message);
            }
            else
            {
                EditorGUILayout.BeginVertical(ScriptablesStyles.DarkHelpBox);

                scrollPos = DrawObserversTable(actionDelegate, scrollPos, WrapEmitData(getEmitData), messageOnEmitError, null);

                EditorGUILayout.EndVertical();
            }

            if (actionOnEmitAll != null)
            {
                EditorGUILayout.Space();

                ButtonPalette.DrawEmitButton(EmitAllLabel, actionOnEmitAll);
            }

            DrawEditorHelper.EndVerticalCard();

            DrawEditorHelper.RestoreGuiEnableState();
        }

        /// <summary>
        /// Draws one subscribers list as a distinct box with its title, table and Emit to All button.
        /// Meant to be placed inside a card that is already open and already has its enable state set.
        /// </summary>
        /// <param name="title">Title with tooltip shown at the top of the box</param>
        /// <param name="actionDelegate">Delegate containing the registered subscribers</param>
        /// <param name="scrollPos">Reference to the scroll position (pass by reference)</param>
        /// <param name="actionOnEmitAll">Action to execute when the Emit to All button is clicked</param>
        /// <param name="emitAllTooltip">Tooltip of the Emit to All button</param>
        /// <param name="rowEmitTooltip">Tooltip of the Emit button of each row</param>
        /// <param name="getEmitArguments">Function to get the arguments for DynamicInvoke on each row</param>
        /// <param name="messageOnEmitError">message to show in case of emit error</param>
        internal static void DrawRuntimeObserversListSection(
            GUIContent title,
            Delegate actionDelegate,
            ref Vector2 scrollPos,
            Action actionOnEmitAll,
            string emitAllTooltip,
            string rowEmitTooltip,
            Func<object[]> getEmitArguments,
            string messageOnEmitError)
        {
            EditorGUILayout.BeginVertical(ScriptablesStyles.DarkHelpBox);

            EditorGUILayout.LabelField(title, ScriptablesStyles.LabelTitleFieldStyle);

            EditorGUILayout.Space(TitleSpacing);

            string message = GetObserverValidationError(actionDelegate);

            if (message != null)
            {
                DrawEditorHelper.DrawMessage(message);
            }
            else
            {
                scrollPos = DrawObserversTable(actionDelegate, scrollPos, getEmitArguments, messageOnEmitError, rowEmitTooltip);
            }

            EditorGUILayout.Space();

            ButtonPalette.DrawEmitButton(EmitAllLabel, actionOnEmitAll, tooltip: emitAllTooltip);

            EditorGUILayout.EndVertical();
        }

        /// <summary>
        /// Draws the shared block under the subscribers lists: previous data, copy data and emit to everything.
        /// Meant to be placed inside a card that is already open and already has its enable state set.
        /// </summary>
        /// <param name="serializedObject">The SerializedObject containing the previous data property</param>
        /// <param name="actionOnCopyData">Action to execute when the Copy Data button is clicked</param>
        /// <param name="copyDataTooltip">Tooltip of the Copy Data button</param>
        /// <param name="actionOnEmitEverything">Action to execute when the Emit to Everything button is clicked</param>
        internal static void DrawPreviousDataAndEmitEverything(
            SerializedObject serializedObject,
            Action actionOnCopyData,
            string copyDataTooltip,
            Action actionOnEmitEverything)
        {
            EditorGUILayout.Space(PreviousDataSpacing);

            DrawDataEditorHelper.DrawPreviousData(serializedObject);

            EditorGUILayout.Space();

            ButtonPalette.DrawCopyButton(CopyDataLabel, actionOnCopyData, copyDataTooltip);

            GUILayout.Space(ButtonsSpacing);

            ButtonPalette.DrawEmitButton(EmitEverythingLabel, actionOnEmitEverything, customHeight: EmitEverythingHeight, tooltip: EmitEverythingTooltip);
        }

        /// <summary>
        /// Draws the subscribers table with headers and scrollable rows.
        /// </summary>
        /// <param name="actionDelegate">Delegate containing the registered subscribers</param>
        /// <param name="scrollPos">Current scroll position</param>
        /// <param name="getEmitArguments">Optional function to get the arguments for DynamicInvoke</param>
        /// <param name="messageOnEmitError">message to show in case of emit error</param>
        /// <param name="rowEmitTooltip">Tooltip of the Emit button of each row (defaults to the button label)</param>
        /// <returns>Updated scroll position</returns>
        private static Vector2 DrawObserversTable(Delegate actionDelegate, Vector2 scrollPos, Func<object[]> getEmitArguments, string messageOnEmitError, string rowEmitTooltip)
        {
            Delegate[] invocationList = actionDelegate.GetInvocationList();

            int numberOfObservers = invocationList.Length;
            float contentHeight = RowHeight * invocationList.Length;
            bool needsScroll = contentHeight > MaxHeight;

            DrawObserversListHeader();

            BeginObserversListBody(needsScroll, MaxHeight, contentHeight, ref scrollPos);

            DrawObserversListRows(invocationList, getEmitArguments, messageOnEmitError, rowEmitTooltip);

            EndObserversListBody(needsScroll);

            EditorGUILayout.LabelField($"{TotalLabel}{numberOfObservers}", ScriptablesStyles.LabelInfoFieldStyle, GUILayout.Height(20));

            return scrollPos;
        }

        /// <summary>
        /// Wraps the single emit data function of the card into the arguments function used by the rows.
        /// </summary>
        /// <param name="getEmitData">Optional function to get data for DynamicInvoke</param>
        /// <returns>The arguments function, or null when there is no emit data</returns>
        private static Func<object[]> WrapEmitData(Func<object> getEmitData)
        {
            if (getEmitData == null)
            {
                return null;
            }

            return () => new object[] { getEmitData() };
        }

        /// <summary>
        /// Draws the header row of the subscribers table.
        /// </summary>
        internal static void DrawObserversListHeader()
        {
            EditorGUILayout.BeginHorizontal();

            Rect headerRect = EditorGUILayout.GetControlRect(false, HeaderHeight);
            float availableWidth = headerRect.width - ButtonWidth - Spacing;

            CalculateWidths(availableWidth, out float targetWidth, out float methodWidth);

            Rect targetRect = new Rect(headerRect.x, headerRect.y, targetWidth, headerRect.height);
            Rect methodRect = new Rect(targetRect.xMax, headerRect.y, methodWidth, headerRect.height);

            EditorGUI.LabelField(targetRect, ObjectLabel, ScriptablesStyles.LabelTitleFieldStyle);
            EditorGUI.LabelField(methodRect, $"{MethodLabel}", ScriptablesStyles.LabelTitleFieldStyle);
            EditorGUILayout.EndHorizontal();

            ScriptablesStyles.DrawLine();
        }

        /// <summary>
        /// Begins the scrollable or fixed-height container for the observer rows.
        /// </summary>
        /// <param name="needsScroll">Whether scrolling is required</param>
        /// <param name="maxHeight">Maximum height when scrolling is enabled</param>
        /// <param name="contentHeight">Total content height when scrolling is disabled</param>
        /// <param name="scrollPos">Reference to the scroll position</param>
        internal static void BeginObserversListBody(bool needsScroll, float maxHeight, float contentHeight, ref Vector2 scrollPos)
        {
            if (needsScroll)
            {
                scrollPos = EditorGUILayout.BeginScrollView(scrollPos, GUILayout.Height(maxHeight));
            }
            else
            {
                EditorGUILayout.BeginVertical(GUILayout.Height(contentHeight));
            }
        }

        /// <summary>
        /// Ends the scrollable or fixed-height container for the observer list.
        /// </summary>
        /// <param name="needsScroll">Whether scrolling was enabled</param>
        internal static void EndObserversListBody(bool needsScroll)
        {
            if (needsScroll)
            {
                EditorGUILayout.EndScrollView();
            }
            else
            {
                EditorGUILayout.EndVertical();
            }
        }

        /// <summary>
        /// Draws all observer rows from the provided delegate array.
        /// </summary>
        /// <param name="invocationList">Array of delegates representing each observer</param>
        /// <param name="getEmitArguments">Optional function to get the arguments for DynamicInvoke</param>
        /// <param name="messageOnEmitError">message to show in case of emit error</param>
        /// <param name="rowEmitTooltip">Tooltip of the Emit button of each row (defaults to the button label)</param>
        internal static void DrawObserversListRows(Delegate[] invocationList, Func<object[]> getEmitArguments, string messageOnEmitError, string rowEmitTooltip)
        {
            foreach (Delegate del in invocationList)
            {
                if (del == null) continue;

                DrawObserverRow(del, getEmitArguments, messageOnEmitError, rowEmitTooltip);
            }
        }

        /// <summary>
        /// Draws a single observer row with target name, method name, and emit button.
        /// </summary>
        /// <param name="del">The delegate representing this observer</param>
        /// <param name="getEmitArguments">Optional function to get the arguments for DynamicInvoke</param>
        /// <param name="messageOnEmitError">message to show in case of emit error</param>
        /// <param name="rowEmitTooltip">Tooltip of the Emit button of this row (defaults to the button label)</param>
        internal static void DrawObserverRow(Delegate del, Func<object[]> getEmitArguments, string messageOnEmitError, string rowEmitTooltip)
        {
            string targetName = del.Target != null ? del.Target.ToString() : DefaultReactiveMethodName;
            string methodName = del.Method.Name;

            Rect rowRect = EditorGUILayout.GetControlRect(false, RowHeight);

            float availableWidth = rowRect.width - ButtonWidth - Spacing;
            CalculateWidths(availableWidth, out float targetWidth, out float methodWidth);

            Rect contentRect = new Rect(rowRect.x, rowRect.y, availableWidth, rowRect.height);

            Rect targetRect = new Rect(contentRect.x, contentRect.y, targetWidth, contentRect.height);

            // First, compute the button rect at the end
            Rect buttonRect = new Rect(rowRect.xMax - ButtonWidth, rowRect.y, ButtonWidth, rowRect.height);

            // Method width should fill available space but not overlap button
            float methodMaxWidth = buttonRect.x - Spacing - targetRect.xMax - Spacing;
            float methodActualWidth = Mathf.Min(methodWidth, methodMaxWidth);

            // Now compute method rect using the actual width
            Rect methodRect = new Rect(targetRect.xMax, contentRect.y, methodActualWidth, contentRect.height);

            DrawObserversListRowButton(contentRect, del);
            DrawObserversListRowLabels(targetRect, methodRect, targetName, methodName);
            DrawEmitButton(buttonRect, del, getEmitArguments, messageOnEmitError, rowEmitTooltip);
        }

        /// <summary>
        /// Draws the selection button that selects and pings the target object.
        /// </summary>
        /// <param name="rect">Rectangle to draw the button in</param>
        /// <param name="del">The delegate whose target will be selected</param>
        internal static void DrawObserversListRowButton(Rect rect, Delegate del)
        {
            DrawEditorHelper.SetGuiButtonColor(ScriptablesStylesColors.ButtonColorStyle.Neutral);

            //  Better style for taller rows
            if (GUI.Button(rect, RowButtonContent, ScriptablesStyles.ButtonStyle))
            {
                if (del.Target is UnityEngine.Object obj)
                {
                    Selection.activeObject = obj;
                    EditorGUIUtility.PingObject(obj);
                }
            }

            DrawEditorHelper.RestoreGuiButtonColor();
        }

        /// <summary>
        /// Draws the target name and method name labels for an observer row.
        /// </summary>
        /// <param name="targetRect">Rectangle for the target name label</param>
        /// <param name="methodRect">Rectangle for the method name label</param>
        /// <param name="targetName">The name of the target object</param>
        /// <param name="methodName">The name of the method</param>
        internal static void DrawObserversListRowLabels(
            Rect targetRect,
            Rect methodRect,
            string targetName,
            string methodName)
        {
            EditorGUI.LabelField(targetRect, $" {targetName}", ScriptablesStyles.LabelFieldStyle);
            EditorGUI.LabelField(methodRect, $"  {methodName}", ScriptablesStyles.LabelFieldStyle);
        }

        /// <summary>
        /// Draws the emit button that invokes the observer delegate.
        /// </summary>
        /// <param name="rect">Rectangle to draw the button in</param>
        /// <param name="del">The delegate to invoke</param>
        /// <param name="getEmitArguments">Optional function to get the arguments for DynamicInvoke</param>
        /// <param name="messageOnEmitError">message to show in case of emit error</param>
        /// <param name="rowEmitTooltip">Tooltip of the emit button (defaults to the button label)</param>
        internal static void DrawEmitButton(Rect rect, Delegate del, Func<object[]> getEmitArguments, string messageOnEmitError, string rowEmitTooltip)
        {
            ButtonPalette.DrawEmitButton(rect, EmitButtonLabel, () => {
                try
                {
                    if (getEmitArguments != null)
                    {
                        del.DynamicInvoke(getEmitArguments());
                    }
                    else
                    {
                        del.DynamicInvoke();
                    }
                }
                catch
                {
                    Printer.PrintError(messageOnEmitError);
                }
            }, rowEmitTooltip);
        }

        /// <summary>
        /// Calculates the target and method column widths based on available space.
        /// </summary>
        /// <param name="availableWidth">Total width available for both columns</param>
        /// <param name="targetWidth">Calculated width for the target column (output)</param>
        /// <param name="methodWidth">Calculated width for the method column (output)</param>
        internal static void CalculateWidths(float availableWidth, out float targetWidth, out float methodWidth)
        {
            if (availableWidth <= MinTargetWidth + MinMethodWidth)
            {
                targetWidth = MinTargetWidth;
                methodWidth = MinMethodWidth;
                return;
            }

            // Give method its preferred size first
            methodWidth = MethodPreferredWidth;

            // Remaining goes to target
            targetWidth = availableWidth - methodWidth;

            // If there's extra space, let method grow too
            float extraSpace = availableWidth - (MinTargetWidth + MethodPreferredWidth);

            if (extraSpace > 0)
            {
                // Split extra space (you can tweak this ratio)
                float methodExtra = extraSpace * 0.4f; // method grows a bit
                float targetExtra = extraSpace * 0.6f;

                methodWidth += methodExtra;
                targetWidth = MinTargetWidth + targetExtra;
            }

            // Final safety clamp
            methodWidth = Mathf.Max(MinMethodWidth, methodWidth);
            targetWidth = Mathf.Max(MinTargetWidth, targetWidth);
        }

        /// <summary>
        /// Validates the observer delegate and returns an error message if invalid.
        /// </summary>
        /// <param name="actionDelegate">The delegate to validate</param>
        /// <returns>Error message string, or null if the delegate is valid</returns>
        private static string GetObserverValidationError(Delegate actionDelegate)
        {
             if (!Application.isPlaying)
            {
                return ApplicationIsPlayingObserversRegisteredMessage;
            }

            if (actionDelegate == null || actionDelegate.GetInvocationList().Length == 0)
            {
                return NoSubscribersRegisteredMessage;
            }

            Delegate[] invocationList = actionDelegate.GetInvocationList();

            if (invocationList == null || invocationList.Length == 0)
            {
                return NoSubscribersRegisteredMessage;
            }

            return null;
        }
    }
}
#endif

using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

[CustomEditor(typeof(DropTable))]
public class DropTableEditor : Editor
{
    private SerializedProperty overallDropChance;
    private SerializedProperty entries;

    private ReorderableList entryList;

    private DropResult previewResult;
    private bool previewPerformed;

    private static readonly Color[] probabilityColors =
    {
        new Color(0.95f, 0.48f, 0.29f),
        new Color(0.95f, 0.75f, 0.25f),
        new Color(0.62f, 0.51f, 0.85f),
        new Color(0.55f, 0.77f, 0.38f),
        new Color(0.30f, 0.72f, 0.85f)
    };

    private void OnEnable()
    {
        overallDropChance =
            serializedObject.FindProperty("overallDropChance");

        entries =
            serializedObject.FindProperty("entries");

        if (overallDropChance == null || entries == null)
        {
            Debug.LogError(
                "DropTableEditor: Could not find required serialized properties.",
                target);

            return;
        }

        SetupEntryList();
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        if (overallDropChance == null ||
            entries == null ||
            entryList == null)
        {
            EditorGUILayout.HelpBox(
                "DropTableEditor could not initialize. Check the serialized field names.",
                MessageType.Error);

            return;
        }

        DrawHeader();

        EditorGUILayout.Space(8);

        DrawDropSettings();

        EditorGUILayout.Space(8);

        DrawEntries();

        EditorGUILayout.Space(8);

        DrawProbabilityDistribution();

        EditorGUILayout.Space(8);

        DrawValidation();

        serializedObject.ApplyModifiedProperties();

        EditorGUILayout.Space(8);

        DrawPreview();
    }

    // --------------------------------------------------
    // HEADER
    // --------------------------------------------------

    private void DrawHeader()
    {
        DropTable table = (DropTable)target;

        EditorGUILayout.BeginVertical(EditorStyles.helpBox);

        EditorGUILayout.BeginHorizontal();

        Texture icon = EditorGUIUtility.IconContent(
            "ScriptableObject Icon").image;

        GUILayout.Label(
            icon,
            GUILayout.Width(32),
            GUILayout.Height(32));

        EditorGUILayout.BeginVertical();

        EditorGUILayout.LabelField(
            table.name,
            EditorStyles.boldLabel);

        EditorGUILayout.LabelField(
            "Loot Drop Table",
            EditorStyles.miniLabel);

        EditorGUILayout.EndVertical();

        GUILayout.FlexibleSpace();

        if (GUILayout.Button("Select", GUILayout.Width(55)))
        {
            Selection.activeObject = table;
            EditorGUIUtility.PingObject(table);
        }

        EditorGUILayout.EndHorizontal();

        EditorGUILayout.EndVertical();
    }

    // --------------------------------------------------
    // DROP SETTINGS
    // --------------------------------------------------

    private void DrawDropSettings()
    {
        EditorGUILayout.LabelField(
            "Drop Configuration",
            EditorStyles.boldLabel);

        EditorGUILayout.BeginVertical(EditorStyles.helpBox);

        EditorGUILayout.PropertyField(
            overallDropChance,
            new GUIContent("Overall Drop Chance"));

        float chance = Mathf.Clamp01(
            overallDropChance.floatValue);

        Rect rect = GUILayoutUtility.GetRect(
            1, 8, GUILayout.ExpandWidth(true));

        EditorGUI.DrawRect(
            rect,
            new Color(0.18f, 0.18f, 0.18f));

        rect.width *= chance;

        EditorGUI.DrawRect(
            rect,
            new Color(0.3f, 0.75f, 0.45f));

        EditorGUILayout.EndVertical();
    }

    // --------------------------------------------------
    // ENTRY LIST
    // --------------------------------------------------

    private void SetupEntryList()
    {
        if (entries == null || !entries.isArray)
        {
            entryList = null;
            return;
        }

        entryList = new ReorderableList(
            serializedObject,
            entries,
            true,  // Draggable
            true,  // Display header
            true,  // Display add button
            true   // Display remove button
        );

        entryList.drawHeaderCallback = rect =>
        {
            int count = entries != null
                ? entries.arraySize
                : 0;

            EditorGUI.LabelField(
                rect,
                $"Loot Entries ({count})",
                EditorStyles.boldLabel);
        };

        entryList.elementHeightCallback = index =>
        {
            if (entries == null ||
                index < 0 ||
                index >= entries.arraySize)
            {
                return EditorGUIUtility.singleLineHeight + 8;
            }

            SerializedProperty entry =
                entries.GetArrayElementAtIndex(index);

            float line = EditorGUIUtility.singleLineHeight;

            if (!entry.isExpanded)
                return line + 14;

            // Header + Item + Nested Table + Weight + Quantity.
            return line * 5 + 33;
        };

        entryList.drawElementCallback = DrawEntryElement;

        entryList.onAddCallback = list =>
        {
            AddEntry();
        };

        entryList.onRemoveCallback = list =>
        {
            if (entries == null ||
                list.index < 0 ||
                list.index >= entries.arraySize)
                return;

            entries.DeleteArrayElementAtIndex(list.index);

            serializedObject.ApplyModifiedProperties();

            Repaint();
        };
    }

    private void DrawEntries()
    {
        if (entryList == null)
        {
            EditorGUILayout.HelpBox(
                "Unable to initialize the entry list.",
                MessageType.Error);

            return;
        }

        entryList.DoLayoutList();
    }

    private void DrawEntryElement(
        Rect rect,
        int index,
        bool isActive,
        bool isFocused)
    {
        if (entries == null ||
            index < 0 ||
            index >= entries.arraySize)
            return;

        SerializedProperty entry =
            entries.GetArrayElementAtIndex(index);

        SerializedProperty itemBase =
            entry.FindPropertyRelative("itemBase");

        SerializedProperty nestedTable =
            entry.FindPropertyRelative("nestedTable");

        SerializedProperty weight =
            entry.FindPropertyRelative("weight");

        SerializedProperty quantity =
            entry.FindPropertyRelative("quantityRange");

        rect.y += 2;

        float line = EditorGUIUtility.singleLineHeight;

        // ENTRY HEADER

        Rect headerRect = new Rect(
            rect.x,
            rect.y,
            rect.width,
            line + 6);

        EditorGUI.DrawRect(
            headerRect,
            new Color(0.22f, 0.22f, 0.22f));

        float centerY = headerRect.center.y;

        Rect foldoutRect = new Rect(
            rect.x + 4,
            centerY - 8,
            16,
            16);

        entry.isExpanded = EditorGUI.Foldout(
            foldoutRect,
            entry.isExpanded,
            GUIContent.none);

        string entryName = GetEntryName(
            itemBase,
            nestedTable);

        Rect iconRect = new Rect(
            rect.x + 24,
            centerY - 9,
            18,
            18);

        DrawEntryIcon(
            iconRect,
            itemBase,
            nestedTable);

        Rect nameRect = new Rect(
            rect.x + 46,
            rect.y,
            rect.width - 125,
            headerRect.height);

        EditorGUI.LabelField(
            nameRect,
            entryName,
            EditorStyles.boldLabel);

        float percentage = GetEntryPercentage(index);

        Rect percentageRect = new Rect(
            rect.xMax - 72,
            rect.y,
            68,
            headerRect.height);

        EditorGUI.LabelField(
            percentageRect,
            $"{percentage:F1}%",
            EditorStyles.miniBoldLabel);

        if (!entry.isExpanded)
            return;

        // EXPANDED CONTENT

        float y = headerRect.yMax + 6;

        Rect fieldRect = new Rect(
            rect.x + 20,
            y,
            rect.width - 24,
            line);

        EditorGUI.PropertyField(
            fieldRect,
            itemBase,
            new GUIContent("Item"));

        y += line + 3;

        fieldRect.y = y;

        EditorGUI.PropertyField(
            fieldRect,
            nestedTable,
            new GUIContent("Nested Table"));

        y += line + 3;

        fieldRect.y = y;

        EditorGUI.PropertyField(
            fieldRect,
            weight,
            new GUIContent("Weight"));

        y += line + 3;

        fieldRect.y = y;

        EditorGUI.PropertyField(
            fieldRect,
            quantity,
            new GUIContent("Quantity Range"));
    }

    // --------------------------------------------------
    // ADD ENTRY
    // --------------------------------------------------

    private void AddEntry()
    {
        serializedObject.Update();

        if (entries == null)
            return;

        int index = entries.arraySize;

        entries.arraySize++;

        SerializedProperty entry =
            entries.GetArrayElementAtIndex(index);

        entry.FindPropertyRelative("itemBase").objectReferenceValue =
            null;

        entry.FindPropertyRelative("nestedTable").objectReferenceValue =
            null;

        entry.FindPropertyRelative("weight").floatValue = 1f;

        entry.FindPropertyRelative("quantityRange").vector2IntValue =
            Vector2Int.one;

        entry.isExpanded = true;

        serializedObject.ApplyModifiedProperties();

        entryList.index = index;

        Repaint();
    }

    // --------------------------------------------------
    // ENTRY DISPLAY
    // --------------------------------------------------

    private string GetEntryName(
        SerializedProperty itemBase,
        SerializedProperty nested)
    {
        if (itemBase.objectReferenceValue is ItemBase item)
            return item.itemName;

        if (nested.objectReferenceValue != null)
            return nested.objectReferenceValue.name;

        return "Empty Entry";
    }

    private void DrawEntryIcon(
        Rect rect,
        SerializedProperty itemBase,
        SerializedProperty nested)
    {
        Texture texture = null;

        if (itemBase.objectReferenceValue is ItemBase item)
        {
            if (item.icon != null)
            {
                texture = AssetPreview.GetAssetPreview(item.icon);

                if (texture == null)
                {
                    texture = AssetPreview.GetMiniThumbnail(item.icon);
                }
            }
        }
        else if (nested.objectReferenceValue != null)
        {
            texture = EditorGUIUtility.IconContent(
                "ScriptableObject Icon").image;
        }

        if (texture != null)
        {
            GUI.DrawTexture(
                rect,
                texture,
                ScaleMode.ScaleToFit);
        }
    }

    // --------------------------------------------------
    // PROBABILITY
    // --------------------------------------------------

    private float GetTotalWeight()
    {
        if (entries == null)
            return 0f;

        float total = 0f;

        for (int i = 0; i < entries.arraySize; i++)
        {
            SerializedProperty entry =
                entries.GetArrayElementAtIndex(i);

            float weight =
                entry.FindPropertyRelative("weight").floatValue;

            Object item =
                entry.FindPropertyRelative("itemBase").objectReferenceValue;

            Object nested =
                entry.FindPropertyRelative("nestedTable").objectReferenceValue;

            if (weight <= 0f)
                continue;

            if ((item == null) == (nested == null))
                continue;

            total += weight;
        }

        return total;
    }

    private float GetEntryPercentage(int index)
    {
        float total = GetTotalWeight();

        if (total <= 0f ||
            entries == null ||
            index < 0 ||
            index >= entries.arraySize)
            return 0f;

        SerializedProperty entry =
            entries.GetArrayElementAtIndex(index);

        float weight =
            entry.FindPropertyRelative("weight").floatValue;

        return Mathf.Max(0f, weight) / total * 100f;
    }

    private void DrawProbabilityDistribution()
    {
        EditorGUILayout.LabelField(
            "Probability Distribution",
            EditorStyles.boldLabel);

        EditorGUILayout.BeginVertical(EditorStyles.helpBox);

        float total = GetTotalWeight();

        if (total <= 0f)
        {
            EditorGUILayout.HelpBox(
                "No valid entries with positive weights.",
                MessageType.Info);

            EditorGUILayout.EndVertical();
            return;
        }

        Rect barRect = GUILayoutUtility.GetRect(
            1, 18, GUILayout.ExpandWidth(true));

        float currentX = barRect.x;

        int colorIndex = 0;

        for (int i = 0; i < entries.arraySize; i++)
        {
            float percentage = GetEntryPercentage(i);

            if (percentage <= 0f)
                continue;

            float width =
                barRect.width * percentage / 100f;

            Rect segment = new Rect(
                currentX,
                barRect.y,
                width,
                barRect.height);

            EditorGUI.DrawRect(
                segment,
                probabilityColors[
                    colorIndex % probabilityColors.Length]);

            currentX += width;
            colorIndex++;
        }

        EditorGUILayout.Space(4);

        for (int i = 0; i < entries.arraySize; i++)
        {
            SerializedProperty entry =
                entries.GetArrayElementAtIndex(i);

            float percentage = GetEntryPercentage(i);

            if (percentage <= 0f)
                continue;

            string name = GetEntryName(
                entry.FindPropertyRelative("itemBase"),
                entry.FindPropertyRelative("nestedTable"));

            EditorGUILayout.LabelField(
                $"{name}: {percentage:F2}%",
                EditorStyles.miniLabel);
        }

        EditorGUILayout.EndVertical();
    }

    // --------------------------------------------------
    // VALIDATION
    // --------------------------------------------------

    private void DrawValidation()
    {
        if (entries == null)
            return;

        bool hasErrors = false;

        if (entries.arraySize == 0)
        {
            EditorGUILayout.HelpBox(
                "This Drop Table has no entries.",
                MessageType.Warning);

            hasErrors = true;
        }

        for (int i = 0; i < entries.arraySize; i++)
        {
            SerializedProperty entry =
                entries.GetArrayElementAtIndex(i);

            Object item =
                entry.FindPropertyRelative("itemBase").objectReferenceValue;

            Object nested =
                entry.FindPropertyRelative("nestedTable").objectReferenceValue;

            float weight =
                entry.FindPropertyRelative("weight").floatValue;

            if ((item == null) == (nested == null))
            {
                EditorGUILayout.HelpBox(
                    $"Entry {i}: Assign either an Item or Nested Table, but not both.",
                    MessageType.Error);

                hasErrors = true;
            }

            if (weight <= 0f)
            {
                EditorGUILayout.HelpBox(
                    $"Entry {i}: Weight must be greater than zero.",
                    MessageType.Warning);

                hasErrors = true;
            }

            if (nested == target)
            {
                EditorGUILayout.HelpBox(
                    $"Entry {i}: A Drop Table cannot reference itself.",
                    MessageType.Error);

                hasErrors = true;
            }
        }

        if (!hasErrors)
        {
            EditorGUILayout.HelpBox(
                "Drop Table configuration looks good.",
                MessageType.Info);
        }
    }

    // --------------------------------------------------
    // PREVIEW
    // --------------------------------------------------

    private void DrawPreview()
    {
        EditorGUILayout.LabelField(
            "Roll Preview",
            EditorStyles.boldLabel);

        EditorGUILayout.BeginVertical(EditorStyles.helpBox);

        if (GUILayout.Button("Roll Drop Table"))
        {
            serializedObject.ApplyModifiedProperties();

            DropTable table = (DropTable)target;

            // Do not restore Random.state.
            // Each click should produce a fresh roll.
            previewResult = table.GetRandomDrop();

            previewPerformed = true;

            Repaint();
        }

        if (previewPerformed)
        {
            if (previewResult == null)
            {
                EditorGUILayout.HelpBox(
                    "Nothing dropped.",
                    MessageType.Info);
            }
            else
            {
                EditorGUILayout.LabelField(
                    previewResult.itemBase != null
                        ? previewResult.itemBase.itemName
                        : "Missing Item",
                    EditorStyles.boldLabel);

                EditorGUILayout.LabelField(
                    $"Quantity: {previewResult.quantity}");
            }
        }

        EditorGUILayout.EndVertical();
    }
}

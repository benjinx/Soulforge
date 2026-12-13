using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(RarityAttribute))]
public class RarityDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        Color rarityColor = Color.white;

        if (property.propertyType == SerializedPropertyType.Enum)
        {
            rarityColor = RarityColors.GetColor((ItemBase.RarityType)property.intValue);
            
            Color previousColor = GUI.backgroundColor;
            GUI.backgroundColor = rarityColor;
        
            EditorGUI.PropertyField(position, property, label);
        
            GUI.backgroundColor = previousColor;
        }
        else
        {
            EditorGUI.PropertyField(position, property, label);
        }
    }
}

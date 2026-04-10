using UnityEditor;
using UnityEngine;

namespace Megastructure.GameplayTags.Editor {
    [CustomPropertyDrawer(typeof(GameplayTagDictionary.TagCountEntry))]
    public class GameplayTagEntryDrawer : PropertyDrawer {
        private const float countColumnWidth = 40;
        private const float columnSpacing = 10;

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label) {
            EditorGUI.BeginProperty(position, label, property);

            int indent = EditorGUI.indentLevel;
            EditorGUI.indentLevel = 0;
            
            SerializedProperty tagProp = property.FindPropertyRelative("tag");
            SerializedProperty countProp = property.FindPropertyRelative("count");

            Rect tagRect = new Rect(position.x, position.y,
                position.width - countColumnWidth - columnSpacing, position.height);
            Rect countRect = new Rect(position.xMax - countColumnWidth, position.y,
                countColumnWidth, position.height);

            EditorGUI.PropertyField(tagRect, tagProp, GUIContent.none);
            EditorGUI.PropertyField(countRect, countProp, GUIContent.none);
            
            EditorGUI.indentLevel = indent;
            EditorGUI.EndProperty();
        }
    }
}
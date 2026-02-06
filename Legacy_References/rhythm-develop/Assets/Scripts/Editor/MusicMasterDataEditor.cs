using System;
using UnityEditor;
using UnityEditorInternal;

namespace Editor
{
    [CustomEditor(typeof(MusicMasterData))]
    public class MusicMasterDataEditor : UnityEditor.Editor
    {
        private ReorderableList m_ReorderableList;
        
        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            var listProp = serializedObject.FindProperty("contextList");

            if (m_ReorderableList == null) 
            {
                m_ReorderableList = new ReorderableList(serializedObject, listProp);

                m_ReorderableList.elementHeight = EditorGUIUtility.singleLineHeight * 6 + 10;
                m_ReorderableList.drawElementCallback = (rect, index, active, focused) =>
                {
                    rect.height = EditorGUIUtility.singleLineHeight;
                        var element = listProp.GetArrayElementAtIndex(index);
                        var title = element.FindPropertyRelative("title");
                        EditorGUI.PropertyField(rect, title);
                        rect.y += rect.height;
                        var id = element.FindPropertyRelative("id");
                        EditorGUI.PropertyField(rect, id);
                        rect.y += rect.height;
                        var difficulty = element.FindPropertyRelative("difficulty");
                        EditorGUI.PropertyField(rect, difficulty);
                        rect.y += rect.height;
                        var musicData = element.FindPropertyRelative("musicData");
                        EditorGUI.PropertyField(rect, musicData);          
                        rect.y += rect.height;
                        var level = element.FindPropertyRelative("level");
                        EditorGUI.PropertyField(rect, level);
                        rect.y += rect.height;
                        var speed = element.FindPropertyRelative("notesSpeed");
                        EditorGUI.PropertyField(rect, speed);
                };
            }
        
            // 描画
            m_ReorderableList.DoLayoutList();

            serializedObject.ApplyModifiedProperties();
        }

        private void OnDisable()
        {
            m_ReorderableList = null;
        }
    }
}
using System;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEngine;

namespace Editor
{
    public class MusicEditor : EditorWindow
    {
        private const int TrackHeight = 150;
        private const int MinTrackWidth = 500;
        private const int TrackMargin = 5;
        private int m_Division = 4;
        
        private MusicData m_Data;
        private Vector2 m_ScrollPosition;

        [MenuItem("Window/NotesEditor")]
        private static void Open()
        {
            var window = GetWindow<MusicEditor>();
            window.Show();
        }

        [OnOpenAsset]
        public static bool OnOpenAsset(int instanceId, int line)
        {
            var asset = EditorUtility.InstanceIDToObject(instanceId);
            if (asset is MusicData data)
            {
                var window = GetWindow<MusicEditor>();
                window.Show();
                window.m_Data = data;
                return true;
            }

            return false;
        }

        private void OnInspectorUpdate()
        {
            if (Event.current != null && Event.current.type == EventType.ExecuteCommand)
            {
                if (Event.current.commandName == "Undo")
                {
                    Repaint();
                    Event.current.Use();
                }
            }

        }

        /// <summary>
        /// gui
        /// </summary>
        private void OnGUI()
        {
            using (new GUILayout.HorizontalScope())
            {
                m_Data = (MusicData) EditorGUILayout.ObjectField(m_Data, typeof(MusicData), false);

                if (m_Data == null)
                {
                    return;
                }
                
                using (var check = new EditorGUI.ChangeCheckScope())
                {
                    m_Data.audioClip = (AudioClip)EditorGUILayout.ObjectField(m_Data.audioClip, typeof(AudioClip), false);
                    m_Data.bpm = EditorGUILayout.IntField("BPM", m_Data.bpm);
                    m_Data.beat =EditorGUILayout.IntField("Beat", m_Data.beat);
                    m_Data.unit = EditorGUILayout.IntField("Unit", m_Data.unit);

                    if (check.changed)
                    {
                        m_Division = m_Data.unit;
                        var size = Mathf.RoundToInt(m_Data.audioClip.length * m_Data.bpm / 60 + 1) * m_Division;

                        if (size == 1)
                        {
                            return;
                        }
                        
                        if (m_Data.notes == null)
                        {
                            m_Data.notes = new int[size];
                        }
                        else
                        {
                            Undo.RecordObject(m_Data, "resize array");
                            Array.Resize(ref m_Data.notes, size);
                        }
                    }
                }
            }

            if (m_Data.audioClip == null)
            {
                return;
            }

            if (m_Data.bpm == 0)
            {
                return;
            }

            if (m_Data.beat == 0)
            {
                return;
            }

            var length = m_Data.audioClip.length;
            var numBar = Mathf.Round(length * m_Data.bpm / 60 / m_Data.beat);
            
            var width = Mathf.Max(position.width - 20, MinTrackWidth);
            using (var scope = new EditorGUILayout.ScrollViewScope(m_ScrollPosition))
            {
                int number = 0;
                m_ScrollPosition = scope.scrollPosition;
                for (var i = 0; i < numBar; i+=4)
                {
                    var rect = GUILayoutUtility.GetRect(width, TrackHeight + TrackMargin);
                    rect.height -= TrackMargin;
                    rect.yMin += TrackMargin;
                    rect.width -= 20;
                    rect.xMin += 20;
                    number += LayoutFourBars(number,rect, ref m_Data.notes);
                }
            }
        }

        /// <summary>
        /// 4小節表示
        /// </summary>
        private int LayoutFourBars(int number, Rect rect, ref int[] notesList)
        {
            Handles.DrawAAPolyLine(new Vector2(rect.xMin, rect.yMin), new Vector2(rect.xMax, rect.yMin));
            Handles.DrawAAPolyLine(new Vector2(rect.xMin, rect.yMax), new Vector2(rect.xMax, rect.yMax));

            var d = rect.width / (4 * m_Data.beat * m_Division);
            var x = rect.xMin;

            var e = Event.current;
            var isMouseDown = e.type == EventType.MouseDown;
            var mousePosition = e.mousePosition;

            for (var i = 0; i < 4; i++)
            {
                for (var j = 0; j < m_Data.beat && number < notesList.Length; j++)
                {
                    for (var k = 0; k < m_Division; k++)
                    {
                        var p0 = new Vector2(x, rect.yMin);
                        var p1 = new Vector2(x, rect.yMax);
                        var lineWidth = j == 0 && k == 0 ? 4 : k == 0 ? 2 : 1;
                        var color = k == 0 ? Color.white : Color.gray;
                        Handles.color = color;
                        Handles.DrawAAPolyLine(lineWidth,p0, p1);
                        Handles.color = Color.white;
                        float radius = k == 0 ? 6 : 4;
                        notesList[number] = LayoutNote(notesList[number], new Rect(x, rect.y, 10, rect.height), radius, isMouseDown, mousePosition);
                        x += d;
                        number++;
                    }
                }
            }

            return 4 * m_Data.beat * m_Division;
        }

        /// <summary>
        /// ノーツ描画
        /// </summary>
        private int LayoutNote(int current, Rect rect, float radius, bool isMouseDown, Vector2 mousePosition)
        {
            var d = rect.height / 5;
            var y = rect.yMin + d / 2;

            var inactiveColor = Color.gray;
            inactiveColor.a = 0.3f;
            var activeColor = Color.green;
            
            for (var i = 1; i <= 5; i++)
            {
                var pos = new Vector2(rect.x, y);
                Handles.color = i==current ? activeColor : inactiveColor;
                Handles.DrawSolidDisc( pos, Vector3.forward, radius);

                if (isMouseDown && (mousePosition - pos).magnitude < radius + 1)
                {
                    Undo.RecordObject(m_Data, "");
                    current = i==current ? 0: i;
                    Event.current.Use();
                    EditorUtility.SetDirty(m_Data);
                }
                
                y += d;
            }
            Handles.color = Color.white;

            return current;
        }
    }
}

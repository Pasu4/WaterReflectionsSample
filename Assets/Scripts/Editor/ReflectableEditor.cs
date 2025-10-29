using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Reflectable)), CanEditMultipleObjects]
public class ReflectableEditor : Editor
{
    private void OnSceneGUI()
    {
        Reflectable reflectable = target as Reflectable;

        if(reflectable == null) return;

        float snap = 0.1f;
        if(reflectable.TryGetComponent(out SpriteRenderer sr) && sr.sprite is Sprite sprite)
            snap = 1f / sprite.pixelsPerUnit;

        Vector3 position = reflectable.transform.position;
        position += Vector3.up * reflectable.offset;

        // Draw handle for offset
        EditorGUI.BeginChangeCheck();
        float handleSize = HandleUtility.GetHandleSize(position);
        float newOffset = Handles.Slider(
            position,
            Vector3.up,
            handleSize * 0.2f,
            Handles.ConeHandleCap,
            snap
        ).y - reflectable.transform.position.y;

        Vector3 labelPos = position + new Vector3(handleSize * 0.2f, handleSize * 0.1f, 0f);
        Handles.Label(labelPos, "Reflection Offset");

        if(EditorGUI.EndChangeCheck())
        {
            Undo.RecordObject(reflectable, "Change Reflection Offset");
            reflectable.offset = newOffset;
            EditorUtility.SetDirty(reflectable);
        }
    }


}
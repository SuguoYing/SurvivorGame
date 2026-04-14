using UnityEditor;
using UnityEngine;

namespace SurvivorGame
{
    [CustomEditor(typeof(EnemyData))]
    public class EnemyDataEditor : Editor
    {
        private const float PreviewSize = 128f;
        private const float Spacing = 10f;

        private SerializedProperty prefabProp;
        private SerializedProperty iconProp;

        private void OnEnable()
        {
            prefabProp = serializedObject.FindProperty("prefab");
            iconProp = serializedObject.FindProperty("icon");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            // 绘制默认的 Inspector（包含 enemyType 和 enemyDropList）
            DrawPropertiesExcluding(serializedObject, "m_Script", "prefab", "icon");

            EditorGUILayout.Space(Spacing);

            // 绘制 Prefab 和预览
            DrawPrefabWithPreview();

            EditorGUILayout.Space(Spacing);

            // 绘制 Icon 和预览
            DrawIconWithPreview();

            serializedObject.ApplyModifiedProperties();
        }

        private void DrawPrefabWithPreview()
        {
            EditorGUILayout.PropertyField(prefabProp);

            var prefab = prefabProp.objectReferenceValue as GameObject;
            if (prefab == null) return;

            EditorGUILayout.BeginVertical(GUI.skin.box);
            EditorGUILayout.LabelField("预制体预览", EditorStyles.boldLabel);

            var spriteRenderer = prefab.GetComponentInChildren<SpriteRenderer>();
            if (spriteRenderer != null && spriteRenderer.sprite != null)
            {
                DrawSpritePreview(spriteRenderer.sprite);

                EditorGUILayout.Space(5);
                EditorGUILayout.LabelField($"排序层: {spriteRenderer.sortingLayerName}", EditorStyles.miniLabel);
                EditorGUILayout.LabelField($"排序顺序: {spriteRenderer.sortingOrder}", EditorStyles.miniLabel);
            }
            else
            {
                EditorGUILayout.HelpBox("预制体中没有 SpriteRenderer", MessageType.Info);
            }

            EditorGUILayout.EndVertical();
        }

        private void DrawIconWithPreview()
        {
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.PropertyField(iconProp);
            
            // 如果 Icon 为空，显示"自动设置"按钮
            if (iconProp.objectReferenceValue == null)
            {
                var prefab = prefabProp.objectReferenceValue as GameObject;
                if (prefab != null && prefab.GetComponentInChildren<SpriteRenderer>() != null)
                {
                    if (GUILayout.Button("自动设置", GUILayout.Width(80)))
                    {
                        AutoSetIconFromPrefab();
                    }
                }
            }
            EditorGUILayout.EndHorizontal();

            var icon = iconProp.objectReferenceValue as Sprite;
            
            // 如果 Icon 为空，尝试从 Prefab 获取默认 Sprite 用于预览显示
            if (icon == null)
            {
                var prefab = prefabProp.objectReferenceValue as GameObject;
                if (prefab != null)
                {
                    var spriteRenderer = prefab.GetComponentInChildren<SpriteRenderer>();
                    if (spriteRenderer != null && spriteRenderer.sprite != null)
                    {
                        icon = spriteRenderer.sprite;
                        
                        EditorGUILayout.Space(5);
                        EditorGUILayout.HelpBox("Icon 为空，预览显示 Prefab 上的 Sprite（点击\"自动设置\"保存）", MessageType.Info);
                    }
                }
            }
            
            if (icon == null) return;

            EditorGUILayout.BeginVertical(GUI.skin.box);
            EditorGUILayout.LabelField("图标预览", EditorStyles.boldLabel);

            DrawSpritePreview(icon);

            EditorGUILayout.EndVertical();
        }

        private void AutoSetIconFromPrefab()
        {
            var prefab = prefabProp.objectReferenceValue as GameObject;
            if (prefab == null) return;

            var spriteRenderer = prefab.GetComponentInChildren<SpriteRenderer>();
            if (spriteRenderer == null || spriteRenderer.sprite == null)
            {
                EditorUtility.DisplayDialog("错误", "Prefab 中没有找到 SpriteRenderer 或 Sprite", "确定");
                return;
            }

            // 设置 Icon 为 Prefab 的 Sprite
            iconProp.objectReferenceValue = spriteRenderer.sprite;
            serializedObject.ApplyModifiedProperties();
            
            EditorUtility.SetDirty(target);
            AssetDatabase.SaveAssets();
            
            Debug.Log($"[<color=green>EnemyDataEditor</color>] Icon 已自动设置并保存: {target.name}");
        }

        private void DrawSpritePreview(Sprite sprite)
        {
            if (sprite == null || sprite.texture == null) return;

            var texture = sprite.texture;
            var rect = sprite.rect;

            // 计算显示尺寸
            float aspect = rect.width / rect.height;
            float width = PreviewSize;
            float height = PreviewSize;

            if (aspect > 1f)
                height = PreviewSize / aspect;
            else
                width = PreviewSize * aspect;

            // 获取绘制区域
            var drawRect = GUILayoutUtility.GetRect(width, height, GUILayout.ExpandWidth(false));

            // 计算 UV 坐标
            var uvRect = new Rect(
                rect.x / texture.width,
                rect.y / texture.height,
                rect.width / texture.width,
                rect.height / texture.height
            );

            // 绘制 Sprite
            GUI.DrawTextureWithTexCoords(drawRect, texture, uvRect);
        }
    }
}

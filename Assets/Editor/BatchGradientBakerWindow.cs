using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

public class BatchGradientBakerWindow : EditorWindow
{
    [SerializeField, ColorUsage(false, true)]
    private Color skyColor = new Color32(0xDD, 0xE6, 0xEE, 0xFF);

    [SerializeField, ColorUsage(false, true)]
    private Color equatorColor = new Color32(0xC8, 0xCC, 0xD1, 0xFF);

    [SerializeField, ColorUsage(false, true)]
    private Color groundColor = new Color32(0xB5, 0xAC, 0xA3, 0xFF);

    [SerializeField]
    private List<SceneAsset> targetScenes = new List<SceneAsset>();

    private SerializedObject serializedWindow;
    private SerializedProperty scenesProperty;
    private Vector2 scrollPos;

    [MenuItem("Tools/Lighting/Batch Gradient Baker")]
    public static void Open()
    {
        GetWindow<BatchGradientBakerWindow>("Gradient Baker");
    }

    private void OnEnable()
    {
        serializedWindow = new SerializedObject(this);
        scenesProperty = serializedWindow.FindProperty(nameof(targetScenes));
    }

    private void OnGUI()
    {
        serializedWindow.Update();
        scrollPos = EditorGUILayout.BeginScrollView(scrollPos);

        EditorGUILayout.LabelField("Environment Gradient (Trilight)", EditorStyles.boldLabel);
        skyColor = EditorGUILayout.ColorField(new GUIContent("Sky Color"), skyColor, true, false, true);
        equatorColor = EditorGUILayout.ColorField(new GUIContent("Equator Color"), equatorColor, true, false, true);
        groundColor = EditorGUILayout.ColorField(new GUIContent("Ground Color"), groundColor, true, false, true);

        if (GUILayout.Button("Copy From Active Scene"))
        {
            CopyFromActiveScene();
        }

        EditorGUILayout.Space(8);
        EditorGUILayout.PropertyField(scenesProperty, new GUIContent("Target Scenes"), true);

        EditorGUILayout.Space(8);
        EditorGUI.BeginDisabledGroup(targetScenes.Count == 0 || Lightmapping.isRunning);
        if (GUILayout.Button("Apply Gradient & Bake All", GUILayout.Height(30)))
        {
            ApplyAndBake();
        }
        EditorGUI.EndDisabledGroup();

        EditorGUILayout.EndScrollView();
        serializedWindow.ApplyModifiedProperties();
    }

    private void CopyFromActiveScene()
    {
        skyColor = RenderSettings.ambientSkyColor;
        equatorColor = RenderSettings.ambientEquatorColor;
        groundColor = RenderSettings.ambientGroundColor;
    }

    private void ApplyAndBake()
    {
        var validPaths = new List<string>();
        var seenPaths = new HashSet<string>();

        foreach (SceneAsset sceneAsset in targetScenes)
        {
            if (sceneAsset == null)
                continue;

            string path = AssetDatabase.GetAssetPath(sceneAsset);
            if (!string.IsNullOrEmpty(path) && seenPaths.Add(path))
                validPaths.Add(path);
        }

        if (validPaths.Count == 0)
            return;

        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        foreach (string path in validPaths)
        {
            var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = skyColor;
            RenderSettings.ambientEquatorColor = equatorColor;
            RenderSettings.ambientGroundColor = groundColor;
            EditorSceneManager.SaveScene(scene);
        }

        Lightmapping.BakeMultipleScenes(validPaths.ToArray());
    }
}
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

[InitializeOnLoad]
public static class RenkPatlamasiProjectSetup
{
    static RenkPatlamasiProjectSetup()
    {
        EditorApplication.delayCall += EnsureMainScene;
    }

    static void EnsureMainScene()
    {
        const string scenePath = "Assets/Scenes/Main.unity";
        if (!Directory.Exists("Assets/Scenes")) Directory.CreateDirectory("Assets/Scenes");
        if (!File.Exists(scenePath))
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var go = new GameObject("RenkPatlamasiBootstrap");
            go.AddComponent<RenkPatlamasiBootstrap>();
            EditorSceneManager.SaveScene(scene, scenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scenePath, true) };
            Debug.Log("Renk Patlamasi: Main scene created. Press Play to run.");
        }
        else if (EditorSceneManager.GetActiveScene().path == "")
        {
            EditorSceneManager.OpenScene(scenePath);
        }
    }
}

using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

namespace _Game._Scripts.Editor
{
    
    [InitializeOnLoad]
    public static class PlayModeStartScene
    {
        static PlayModeStartScene()
        {
            var scenes = EditorBuildSettings.scenes;
            EditorSceneManager.playModeStartScene = scenes.Length > 0
                ? AssetDatabase.LoadAssetAtPath<SceneAsset>(scenes[0].path)
                : null;
        }
        
    }
}
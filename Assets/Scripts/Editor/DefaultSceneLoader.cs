using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SurvivorGame
{
    [InitializeOnLoad]
    public static class DefaultSceneLoader
    {
        private const string AutoLoadMainMenuPrefKey = "AutoLoadMainMenuScene";
        
        static DefaultSceneLoader()
        {
            EditorSceneManager.activeSceneChangedInEditMode += OnSceneChanged;
            
            // 添加菜单选项
            AddMenuOption();
            
            if (IsAutoLoadEnabled())
            {
                RewriteStartScene();
            }
        }

        [MenuItem("Tools/Survivor Game/Auto Load Main Menu Scene", false, 100)]
        private static void ToggleAutoLoadMainMenu()
        {
            bool currentState = IsAutoLoadEnabled();
            bool newState = !currentState;
            EditorPrefs.SetBool(AutoLoadMainMenuPrefKey, newState);
            
            if (newState)
            {
                RewriteStartScene();
            }
            else
            {
                EditorSceneManager.playModeStartScene = null;
            }
            
            Menu.SetChecked("Tools/Survivor Game/Auto Load Main Menu Scene", newState);
        }
        
        [MenuItem("Tools/Survivor Game/Auto Load Main Menu Scene", true)]
        private static bool ToggleAutoLoadMainMenuValidate()
        {
            Menu.SetChecked("Tools/Survivor Game/Auto Load Main Menu Scene", IsAutoLoadEnabled());
            return true;
        }
        
        private static void AddMenuOption()
        {
            // 确保菜单项存在
        }
        
        private static bool IsAutoLoadEnabled()
        {
            return EditorPrefs.GetBool(AutoLoadMainMenuPrefKey, true); // 默认启用
        }

        public static void OnProjectSettingsChanged()
        {
            if (IsAutoLoadEnabled())
            {
                ActivateGameScene();
            }
        }

        private static void RewriteStartScene()
        {
            if (IsAutoLoadEnabled())
            {
                ActivateGameScene();
            }
        }

        private static void ActivateGameScene()
        {
            var mainMenuSceneName = GetMainMenuSceneName();

            if(mainMenuSceneName != null)
            {
                SceneAsset gameScene = GetAsset<SceneAsset>(mainMenuSceneName);
                if (gameScene != null)
                {
                    EditorSceneManager.playModeStartScene = gameScene;
                }
            } else
            {
                EditorSceneManager.playModeStartScene = null;
            }
        }

        private static T GetAsset<T>(string name = "") where T : Object
        {
            string[] assets = AssetDatabase.FindAssets((string.IsNullOrEmpty(name) ? "" : name + " ") + "t:" + typeof(T).Name);
            if (assets.Length > 0)
            {
                return (T)AssetDatabase.LoadAssetAtPath(AssetDatabase.GUIDToAssetPath(assets[0]), typeof(T));
            }

            return null;
        }

        private static void OnSceneChanged(Scene oldScene, Scene newScene)
        {
            if (IsAutoLoadEnabled())
            {
                RewriteStartScene();
            }
        }

        private static string GetMainMenuSceneName()
        {
            // Looking for the ProjectSettings asset in the project
            var guids = AssetDatabase.FindAssets($"t:{typeof(ProjectSettings).Name}");
            ProjectSettings projectSettings = null;

            foreach (string guid in guids)
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var asset = AssetDatabase.LoadAssetAtPath<ProjectSettings>(path);
                if (asset != null)
                {
                    projectSettings = asset;
                }
            }

            if (projectSettings != null && SceneExistsInAssets(projectSettings.MainMenuSceneName))
            {
                // If the scene specified in ProjectSettings exists, return it
                return projectSettings.MainMenuSceneName;
            }
            else if (SceneExistsInAssets("Main Menu"))
            {
                // If the default "Main Menu" scene exists, return it
                return "Main Menu";
            }
            else
            {
                // If no valid scene is found, return null
                return null;
            }
        }

        private static bool SceneExistsInAssets(string sceneName)
        {
            string[] guids = AssetDatabase.FindAssets($"t:Scene {sceneName}");
            return guids.Any(guid =>
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                return System.IO.Path.GetFileNameWithoutExtension(path) == sceneName;
            });
        }
    }
}
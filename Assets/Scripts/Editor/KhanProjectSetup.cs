using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace GTAKhan.EditorTools
{
    /// <summary>
    /// One-click project setup and APK build. Adds a "GTA KHAN" menu to the Unity menu bar.
    /// Lives in a folder named Editor, so it is never included in the phone build.
    /// </summary>
    public static class KhanProjectSetup
    {
        const string ApkPath = "Builds/GTAKhan_Stage1.apk";

        static readonly string[] SceneNames = { GameConstants.SceneIntro, GameConstants.SceneMenu, GameConstants.SceneCity };

        [MenuItem("GTA KHAN/1 - Setup Project (run this first)")]
        public static void SetupProject()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            Directory.CreateDirectory("Assets/Scenes");
            Directory.CreateDirectory("Assets/Resources/Fonts");
            AssetDatabase.Refresh();

            MakeScene(GameConstants.SceneIntro, go => go.AddComponent<IntroController>());
            MakeScene(GameConstants.SceneMenu, go => go.AddComponent<MainMenuController>());
            MakeScene(GameConstants.SceneCity, go => go.AddComponent<CityPlaceholderController>());

            EditorBuildSettingsScene[] list = new EditorBuildSettingsScene[SceneNames.Length];
            for (int i = 0; i < SceneNames.Length; i++)
                list[i] = new EditorBuildSettingsScene("Assets/Scenes/" + SceneNames[i] + ".unity", true);
            EditorBuildSettings.scenes = list;

            ConfigurePlayer();
            IncludeShaders();
            AssetDatabase.SaveAssets();

            EditorSceneManager.OpenScene("Assets/Scenes/" + GameConstants.SceneIntro + ".unity");
            EditorUtility.DisplayDialog("GTA KHAN", "Setup complete.\n\nThe Intro scene is open - press Play to test.\n\nBefore building the APK, switch the platform to Android in File > Build Profiles (or Build Settings).", "OK");
        }

        [MenuItem("GTA KHAN/2 - Build Android APK")]
        public static void BuildApk()
        {
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            {
                EditorUtility.DisplayDialog("GTA KHAN", "The active platform is not Android.\n\nOpen File > Build Profiles (or Build Settings), select Android and click Switch Platform, then run this again.", "OK");
                return;
            }
            if (EditorBuildSettings.scenes.Length == 0)
            {
                EditorUtility.DisplayDialog("GTA KHAN", "No scenes in the build. Run \"GTA KHAN > 1 - Setup Project\" first.", "OK");
                return;
            }

            Directory.CreateDirectory("Builds");
            EditorUserBuildSettings.buildAppBundle = false; // we want an .apk you can install directly

            string[] scenes = new string[EditorBuildSettings.scenes.Length];
            for (int i = 0; i < scenes.Length; i++) scenes[i] = EditorBuildSettings.scenes[i].path;

            BuildPlayerOptions opts = new BuildPlayerOptions();
            opts.scenes = scenes;
            opts.locationPathName = ApkPath;
            opts.target = BuildTarget.Android;
            opts.options = BuildOptions.None;

            BuildReport report = BuildPipeline.BuildPlayer(opts);
            if (report.summary.result == BuildResult.Succeeded)
            {
                Debug.Log("[GTA KHAN] APK built: " + Path.GetFullPath(ApkPath) + "  (" + (report.summary.totalSize / (1024 * 1024)) + " MB)");
                EditorUtility.RevealInFinder(ApkPath);
            }
            else
            {
                Debug.LogError("[GTA KHAN] Build failed: " + report.summary.result + ". Read the red errors in the Console above this line.");
            }
        }

        [MenuItem("GTA KHAN/Open Intro Scene")]
        static void OpenIntro() { OpenScene(GameConstants.SceneIntro); }
        [MenuItem("GTA KHAN/Open Main Menu Scene")]
        static void OpenMenu() { OpenScene(GameConstants.SceneMenu); }
        [MenuItem("GTA KHAN/Open City Scene")]
        static void OpenCity() { OpenScene(GameConstants.SceneCity); }

        static void OpenScene(string name)
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene("Assets/Scenes/" + name + ".unity");
        }

        // ------------------------------------------------------------------ helpers
        static void MakeScene(string name, System.Action<GameObject> addComponent)
        {
            string path = "Assets/Scenes/" + name + ".unity";
            if (File.Exists(path))
            {
                Debug.Log("[GTA KHAN] " + path + " already exists - left untouched.");
                return;
            }
            Scene s = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            GameObject go = new GameObject(name + "Controller");
            addComponent(go);
            EditorSceneManager.SaveScene(s, path);
        }

        static void ConfigurePlayer()
        {
            PlayerSettings.companyName = "Khan Studio";
            PlayerSettings.productName = GameConstants.GameTitle;
            PlayerSettings.bundleVersion = "0.1.0";
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.khanstudio.gtakhan");
            PlayerSettings.Android.bundleVersionCode = 1;

            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;

            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.OpenGLES3 });
        }

        static void IncludeShaders()
        {
            string[] names =
            {
                "Standard", "Unlit/Color",
                "Legacy Shaders/Diffuse", "Legacy Shaders/Self-Illumin/Diffuse",
                "Legacy Shaders/Particles/Additive", "Legacy Shaders/Particles/Alpha Blended"
            };

            Object gs = AssetDatabase.LoadAssetAtPath<GraphicsSettings>("ProjectSettings/GraphicsSettings.asset");
            if (gs == null)
            {
                Debug.LogWarning("[GTA KHAN] Could not open GraphicsSettings. Add the shaders under Project Settings > Graphics > Always Included Shaders by hand: " + string.Join(", ", names));
                return;
            }
            SerializedObject so = new SerializedObject(gs);
            SerializedProperty arr = so.FindProperty("m_AlwaysIncludedShaders");
            foreach (string n in names)
            {
                Shader sh = Shader.Find(n);
                if (sh == null) { Debug.LogWarning("[GTA KHAN] Shader not found: " + n + " (is this a Built-in Render Pipeline project?)"); continue; }
                bool has = false;
                for (int i = 0; i < arr.arraySize; i++)
                    if (arr.GetArrayElementAtIndex(i).objectReferenceValue == sh) { has = true; break; }
                if (has) continue;
                arr.arraySize++;
                arr.GetArrayElementAtIndex(arr.arraySize - 1).objectReferenceValue = sh;
            }
            so.ApplyModifiedProperties();
        }
    }
}

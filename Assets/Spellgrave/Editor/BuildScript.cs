using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Spellgrave.EditorTools
{
    /// <summary>Called by GameCI (buildMethod). Sets player settings, makes materials and the boot scene, builds.</summary>
    public static class BuildScript
    {
        const string ScenePath = "Assets/Spellgrave/Scenes/Main.unity";

        static string Arg(string name, string fallback = null)
        {
            var a = Environment.GetCommandLineArgs();
            for (int i = 0; i < a.Length - 1; i++) if (a[i] == name) return a[i + 1];
            return fallback;
        }

        public static void Prepare(string version)
        {
            PlayerSettings.companyName = "polemarxos";
            PlayerSettings.productName = "Spellgrave";
            // the game's icon (window, taskbar, exe)
            AssetDatabase.ImportAsset("Assets/Spellgrave/Icon/AppIcon.png", ImportAssetOptions.ForceUpdate);
            var appIcon = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Spellgrave/Icon/AppIcon.png");
            if (appIcon) PlayerSettings.SetIcons(UnityEditor.Build.NamedBuildTarget.Unknown, new[] { appIcon }, IconKind.Any);
            else Debug.LogWarning("[Build] app icon missing");
            if (!string.IsNullOrEmpty(version)) PlayerSettings.bundleVersion = version;
            PlayerSettings.colorSpace = ColorSpace.Linear;
            PlayerSettings.runInBackground = true;
            PlayerSettings.visibleInBackground = true;
            PlayerSettings.resizableWindow = true;
            PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
            PlayerSettings.defaultScreenWidth = 1920;
            PlayerSettings.defaultScreenHeight = 1080;
            PlayerSettings.usePlayerLog = true;
            PlayerSettings.SetApiCompatibilityLevel(UnityEditor.Build.NamedBuildTarget.Standalone, ApiCompatibilityLevel.NET_Standard);
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.StandaloneLinux64, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneLinux64, new[] { GraphicsDeviceType.OpenGLCore, GraphicsDeviceType.Vulkan });

            Android();
            for (int q = 0; q < QualitySettings.names.Length; q++)
            {
                QualitySettings.SetQualityLevel(q, false);
                QualitySettings.pixelLightCount = 5;
                QualitySettings.shadowDistance = 62f;
                QualitySettings.vSyncCount = 1;
            }
            QualitySettings.SetQualityLevel(QualitySettings.names.Length - 1, true);

            Materials();
            EnsureScene();
        }

        static void Android()
        {
            var T = UnityEditor.Build.NamedBuildTarget.Android; PlayerSettings.SetApplicationIdentifier(T, "com.polemarxos.spellgrave"); PlayerSettings.SetScriptingBackend(T, ScriptingImplementation.IL2CPP); PlayerSettings.SetApiCompatibilityLevel(T, ApiCompatibilityLevel.NET_Standard); PlayerSettings.SetManagedStrippingLevel(T, ManagedStrippingLevel.Low);
            PlayerSettings.Android.targetArchitectures = Arg("-emulator") != null ? AndroidArchitecture.X86_64 : AndroidArchitecture.ARM64; PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26; PlayerSettings.Android.forceInternetPermission = true; PlayerSettings.Android.renderOutsideSafeArea = true; PlayerSettings.Android.optimizedFramePacing = true;
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false); PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.Vulkan, GraphicsDeviceType.OpenGLES3 }); PlayerSettings.SetMobileMTRendering(T, true);
            foreach (GraphicsTier tier in new[] { GraphicsTier.Tier1, GraphicsTier.Tier2, GraphicsTier.Tier3 }) { var ts = UnityEditor.Rendering.EditorGraphicsSettings.GetTierSettings(BuildTargetGroup.Android, tier); ts.hdr = true; ts.hdrMode = CameraHDRMode.R11G11B10; UnityEditor.Rendering.EditorGraphicsSettings.SetTierSettings(BuildTargetGroup.Android, tier, ts); } // without it cheap phones have no glow
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation; PlayerSettings.allowedAutorotateToPortrait = false; PlayerSettings.allowedAutorotateToPortraitUpsideDown = false; PlayerSettings.allowedAutorotateToLandscapeLeft = true; PlayerSettings.allowedAutorotateToLandscapeRight = true; PlayerSettings.SplashScreen.backgroundColor = new Color(.07f, .04f, .1f);
#if UNITY_ANDROID
            Texture2D Tex(string n) { string f = "Assets/Spellgrave/Icon/" + n + ".png"; AssetDatabase.ImportAsset(f, ImportAssetOptions.ForceUpdate); return AssetDatabase.LoadAssetAtPath<Texture2D>(f); } var icon = Tex("AppIcon"); var back = Tex("AndroidBack"); var front = Tex("AndroidFront");
            void Kind(PlatformIconKind k, params Texture2D[] t) { var l = PlayerSettings.GetPlatformIcons(T, k); foreach (var i in l) i.SetTextures(t); PlayerSettings.SetPlatformIcons(T, k, l); } Kind(UnityEditor.Android.AndroidPlatformIconKind.Legacy, icon); Kind(UnityEditor.Android.AndroidPlatformIconKind.Round, icon); Kind(UnityEditor.Android.AndroidPlatformIconKind.Adaptive, back, front);
#endif
        }
        /// <summary>The permanent key from the repo's secrets. Without it Unity signs with a throwaway key: fine for a test, but the next build does not install over it.</summary>
        static void Sign()
        {
            if (int.TryParse(Arg("-androidVersionCode"), out int code) && code > 0) PlayerSettings.Android.bundleVersionCode = code; string ks = Arg("-androidKeystoreName"), pw = Arg("-androidKeystorePass"); bool own = !string.IsNullOrEmpty(ks) && File.Exists(ks) && !string.IsNullOrEmpty(pw); PlayerSettings.Android.useCustomKeystore = own;
            if (own) { PlayerSettings.Android.keystoreName = Path.GetFullPath(ks); PlayerSettings.Android.keystorePass = pw; PlayerSettings.Android.keyaliasName = Arg("-androidKeyaliasName"); PlayerSettings.Android.keyaliasPass = Arg("-androidKeyaliasPass"); } Debug.Log("[Build] signed with " + (own ? "the permanent key" : "a throwaway test key"));
        }

        /// <summary>One material per shader, so the build keeps their instancing variants.</summary>
        static void Materials()
        {
            var gs = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/GraphicsSettings.asset")[0]); var strip = gs.FindProperty("m_InstancingStripping"); if (strip != null) { strip.intValue = 2; gs.ApplyModifiedProperties(); }
            const string dir = "Assets/Spellgrave/Resources/Mats"; Directory.CreateDirectory(dir);
            foreach (var path in Directory.GetFiles("Assets/Spellgrave/Resources/Shaders", "*.shader"))
            {
                var p = path.Replace('\\', '/'); AssetDatabase.ImportAsset(p, ImportAssetOptions.ForceUpdate); var sh = AssetDatabase.LoadAssetAtPath<Shader>(p); string name = Path.GetFileNameWithoutExtension(p);
                if (!sh || ShaderUtil.ShaderHasError(sh)) { Debug.LogError("[Build] shader error in " + name); foreach (var m in ShaderUtil.GetShaderMessages(sh)) Debug.LogError($"[Build] {name}:{m.line} {m.message} {m.messageDetails}"); }
                AssetDatabase.CreateAsset(new Material(sh) { enableInstancing = name != "Post" && name != "Fx" && name != "Decal" }, $"{dir}/{name}.mat");
            }
            AssetDatabase.SaveAssets(); AssetDatabase.Refresh();
        }

        static void EnsureScene()
        {
            if (!File.Exists(ScenePath))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                EditorSceneManager.SaveScene(scene, ScenePath);
            }
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
        }

        public static void BuildCI()
        {
            string path = Arg("-customBuildPath", "build/Spellgrave.exe");
            string targetName = Arg("-buildTarget", Arg("-customBuildTarget", "StandaloneWindows64"));
            string version = Arg("-buildVersion", "0.1.0");
            var target = (BuildTarget)Enum.Parse(typeof(BuildTarget), targetName);
            if (target == BuildTarget.StandaloneLinux64 && path.EndsWith(".exe")) path = path.Substring(0, path.Length - 4) + ".x86_64";

            Prepare(version); if (target == BuildTarget.Android) { Sign(); if (!path.EndsWith(".apk")) path = Path.Combine(path, "Spellgrave.apk"); }

            var opts = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = path,
                target = target,
                options = BuildOptions.None,
            };
            var report = BuildPipeline.BuildPlayer(opts);
            Debug.Log($"[Spellgrave] build {report.summary.result} {report.summary.totalSize} bytes, {report.summary.totalErrors} errors -> {path}");
            if (report.summary.result != BuildResult.Succeeded) EditorApplication.Exit(1);

        }

        [MenuItem("Spellgrave/Prepare project")]
        public static void PrepareMenu() => Prepare(null);
    }
}

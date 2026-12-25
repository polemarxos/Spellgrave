#if UNITY_ANDROID
using System.IO;
using UnityEditor.Android;

namespace Spellgrave.EditorTools
{
    /// <summary>Adds two permissions to the Android app: vibration, and handing a downloaded update to Android's installer.</summary>
    public class InstallPermission : IPostGenerateGradleAndroidProject
    {
        public int callbackOrder => 10;
        public void OnPostGenerateGradleAndroidProject(string path)
        {
            string f = Path.Combine(path, "src", "main", "AndroidManifest.xml"); if (!File.Exists(f)) return; string xml = File.ReadAllText(f);
            foreach (var p in new[] { "android.permission.REQUEST_INSTALL_PACKAGES", "android.permission.VIBRATE" }) { int at = xml.IndexOf("<application"); if (at >= 0 && !xml.Contains(p)) xml = xml.Insert(at, "<uses-permission android:name=\"" + p + "\" />\n  "); } File.WriteAllText(f, xml);
        }
    }
}
#endif

using System;
using System.IO;
using System.Linq;
using CoreUtils;
using RogoDigital.Lipsync;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using Object = UnityEngine.Object;

namespace AddressableCore.AssetBuckets {
    [CreateAssetMenu(fileName = "Addressable VO Bucket", menuName = "Addressables/Bucket/VO Bucket", order = 1)]
    public class AddressableVOBucket : GenericAddressableBucket<LipSyncData> {
        public AsyncOperationHandle<LipSyncData> GetVOAsync(string prefix, params string[] postFixes) {
            string[] clips = ItemNames.Where(n => IsMatch(n, prefix)).ToArray();

            if (clips.Length == 0) {
                Debug.LogWarningFormat(this, "No audio clips found for " + prefix);
                return new AsyncOperationHandle<LipSyncData>();
            }

            foreach (string postFix in postFixes) {
                if (!postFix.IsNullOrEmpty() && clips.Any(c => c.Contains("-" + postFix))) {
                    string[] matchingClips = clips.Where(c => c.Contains("-" + postFix)).ToArray();
                    return Addressables.LoadAssetAsync<LipSyncData>(matchingClips.GetRandomItem());
                }
            }

            return Addressables.LoadAssetAsync<LipSyncData>(clips.GetRandomItem());
        }

        public LipSyncData Get(string prefix, params string[] postFixes) {
            string[] clips = ItemNames.Where(n => IsMatch(n, prefix)).ToArray();

            if (clips.Length == 0) {
                Debug.LogWarningFormat(this, "No audio clips found for " + prefix);
                return null;
            }

            foreach (string postFix in postFixes) {
                if (!postFix.IsNullOrEmpty() && clips.Any(c => c.Contains("-" + postFix))) {
                    string[] matchingClips = clips.Where(c => c.Contains("-" + postFix)).ToArray();
                    return LoadLipSync(matchingClips.GetRandomItem());
                }
            }

            return LoadLipSync(clips.GetRandomItem());
        }

        private static LipSyncData LoadLipSync(string address) {
            AsyncOperationHandle<LipSyncData> loadLipSync = Addressables.LoadAssetAsync<LipSyncData>(address);
            loadLipSync.Task.Wait();
            return loadLipSync.Result;
        }

        public static bool IsMatch(string text, string prefix) {
            if (text.IsNullOrEmpty() || prefix.IsNullOrEmpty()) {
                return false;
            }
            return text.Equals(prefix, StringComparison.OrdinalIgnoreCase) || text.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) && !char.IsLetterOrDigit(text[prefix.Length]);
        }

#if UNITY_EDITOR
        [NonSerialized] private Object m_BaseFolder;
        [NonSerialized] private string m_BaseFolderPath;

        private const string kVOPATH = "Assets/_VO/";

        private Object BaseFolder => UnityUtils.GetOrSet(ref m_BaseFolder, () => EDITOR_Sources.FirstOrDefault());
        private string BaseFolderPath => UnityUtils.GetOrSet(ref m_BaseFolderPath, () => BaseFolder ? UnityEditor.AssetDatabase.GetAssetPath(BaseFolder) : null);

        public override string EDITOR_GetAssetName(Object asset) {
            if (!asset) {
                return $"None ({AssetType.Name})";
            }
            string path = UnityEditor.AssetDatabase.GetAssetPath(asset);
            string number = Path.GetFileNameWithoutExtension(path);
            // Either remove the base folder path or show the full path - 'Assests/'
            string relativePath;

            if (path.StartsWith(kVOPATH)) {
                relativePath = path.Substring(kVOPATH.Length);
            } else {
                Debug.LogError($"Trying to get name of an asset not in the VO folder: {path}");
                return null;
            }

            string directory = Path.GetDirectoryName(relativePath);
            string prefix = directory.Replace('\\', '/').Trim('/').Replace('/', '.');
            return $"{prefix}.{number}";
        }
#endif
    }
}
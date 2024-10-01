using System;
using System.Collections.Generic;
using System.Linq;
using CoreUtils;
using CoreUtils.Editor;
using UnityEditor;
using UnityEditor.AddressableAssets.Settings;
using UnityEngine;
using Object = UnityEngine.Object;

namespace AddressableCore.AssetBuckets {
    public static class AddressableBucketWatcher {
        private static bool s_WillSaveAssets;
        private static BaseAddressableBucket[] s_AssetBuckets;
        private static string[] s_LastAssetBuckets;

        private static IEnumerable<BaseAddressableBucket> AssetBuckets {
            get {
                string[] newBuckets = AssetDatabase.FindAssets($"t:{nameof(BaseAddressableBucket)}");

                if (s_LastAssetBuckets == null || !newBuckets.IsEqual(s_LastAssetBuckets)) {
                    s_LastAssetBuckets = newBuckets;
                    s_AssetBuckets = newBuckets
                                     .Select(AssetDatabase.GUIDToAssetPath)
                                     .Select(AssetDatabase.LoadAssetAtPath<BaseAddressableBucket>)
                                     .ToArray();
                }

                return s_AssetBuckets;
            }
        }

        [InitializeOnLoadMethod]
        public static void Init() {
            AssetImportTracker.DelayedAssetsChanged -= OnDatabaseChanged;
            AssetImportTracker.DelayedAssetsChanged += OnDatabaseChanged;
        }

        private static void OnDatabaseChanged(AssetChanges changes) {
            if (CoreUtilsSettings.DisableAssetBucketScanning) {
                return;
            }

            // don't run this code if we're compiling/building
            if (EditorApplication.isCompiling || BuildPipeline.isBuildingPlayer) {
                return;
            }

            HashSet<string> changedDirectories = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            changes.Imported.ForEach(f => AddPath(f, changedDirectories));
            changes.Deleted.ForEach(f => AddPath(f, changedDirectories));
            changes.MovedFrom.ForEach(f => AddPath(f, changedDirectories));
            changes.MovedTo.ForEach(f => AddPath(f, changedDirectories));

            AssetBuckets.ForEach(b => FindReferencesIfChanged(b, changes, changedDirectories));
        }

        private static void FindReferencesIfChanged(BaseAddressableBucket bucket, AssetChanges changes, HashSet<string> changedDirectories) {
            if (!HasChangedReferences(bucket, changes, changedDirectories)) {
                return;
            }

            string[] sourcePaths = bucket.EDITOR_Sources.Where(o => o).Select(AssetDatabase.GetAssetPath).ToArray();
            FindReferences(bucket, sourcePaths, true);
        }

        private static bool HasChangedReferences<T>(T bucket, AssetChanges changes, HashSet<string> changedDirectories) where T : IAssetBucket {
            // Skip if bucket is null.
            if (bucket == null) {
                return false;
            }

            // Skip if bucket is updated manually.
            if (bucket.ManualUpdate) {
                return false;
            }

            // Skip if no source paths are in the changed directories.
            if (changedDirectories != null && !changedDirectories.Any(bucket.EDITOR_IsValidDirectory)) {
                return false;
            }

            // Skip if all imported files already exist in the bucket or can't be added to the bucket.
            if (changes.MovedFrom.Length == 0 && changes.MovedTo.Length == 0 && changes.Deleted.Length == 0 && changes.Imported.Length < 50) {
                if (!changes.Imported.Any(bucket.EDITOR_IsMissingOrInvalid)) {
                    return false;
                }
            }

            return true;
        }

        public static bool FindReferences(BaseAddressableBucket bucket, string[] sourcePaths = null, bool skipIfUnchanged = false) {
            sourcePaths = sourcePaths ?? bucket.EDITOR_Sources.Where(o => o).Select(AssetDatabase.GetAssetPath).ToArray();

            string filter = bucket.AssetSearchType.IsSubclassOf(typeof(Component)) ? "t:GameObject" : "t:" + bucket.AssetSearchType.Name;

            string[] FindNewPaths() =>
                AssetDatabase
                    .FindAssets(filter, sourcePaths)
                    .OrderBy(guid => guid)
                    .Select(AssetDatabase.GUIDToAssetPath)
                    .Where(p => CanBeType(p, bucket.AssetSearchType))
                    .ToArray();

            string[] newPaths = sourcePaths.Length > 0 ? FindNewPaths() : new string[] { };

            List<Object> newObjects = newPaths
                                      .Select(p => AssetDatabase.LoadAssetAtPath(p, bucket.AssetSearchType))
                                      .Where(o => o && bucket.EDITOR_CanAdd(o))
                                      .ToList();

            // Skip if the new object list is the same as the existing bucket objects.
            if (skipIfUnchanged && BucketIsUnchanged(bucket, newObjects)) {
                return false;
            }

            bucket.EDITOR_Clear();
            bucket.EDITOR_ForceAdd(newObjects);
            bucket.EDITOR_Sort(AssetGuidSorter);
            EditorUtility.SetDirty(bucket);
            SaveAssetsDelayed();
            Debug.Log($"<color=#6699cc>AssetBuckets</color>: Updated {bucket.name}", bucket);
            return true;
        }

        private static bool BucketIsUnchanged(BaseAddressableBucket bucket, List<Object> newObjects) {
            if (newObjects.Count != bucket.ItemNames.Count) {
                return false;
            }

            int i = 0;

            foreach (string entry in bucket.ItemNames) {
                if (entry != bucket.EDITOR_GetAssetName(newObjects[i])) {
                    return false;
                }
                i++;
            }

            return true;
        }

        private static void AddPath(string filePath, HashSet<string> changePaths) {
            string path = GetParentDirectory(filePath);

            while (!path.IsNullOrEmpty() && !changePaths.Contains(path)) {
                changePaths.Add(path);
                path = GetParentDirectory(path);
            }
        }

        private static string GetParentDirectory(string path) {
            int index = path.LastIndexOf('/');

            if (index <= 0) {
                return null;
            }

            return path.Substring(0, index);
        }

        private static void SaveAssetsDelayed() {
            if (s_WillSaveAssets) {
                return;
            }

            s_WillSaveAssets = true;
            EditorApplication.delayCall += SaveAssets;
        }

        private static void SaveAssets() {
            if (s_WillSaveAssets) {
                s_WillSaveAssets = false;
                AssetDatabase.SaveAssets();
            }
        }

        private static bool CanBeType(string path, Type testType) {
            Type assetType = AssetDatabase.GetMainAssetTypeAtPath(path);

            if (assetType == null) {
                return false;
            }

            if (assetType == testType || assetType.IsSubclassOf(testType)) {
                return true;
            }

            return assetType == typeof(GameObject) && typeof(Component).IsAssignableFrom(testType);
        }

        private static int AssetGuidSorter(Object a, Object b) {
            if (AssetDatabase.TryGetGUIDAndLocalFileIdentifier(a, out string aGuid, out long _) &&
                AssetDatabase.TryGetGUIDAndLocalFileIdentifier(b, out string bGuid, out long _)) {
                return string.CompareOrdinal(aGuid, bGuid);
            }

            return string.Compare(a.name, b.name, StringComparison.OrdinalIgnoreCase);
        }
    }
}
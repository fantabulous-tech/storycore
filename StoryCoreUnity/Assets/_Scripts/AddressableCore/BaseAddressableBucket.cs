using System;
using System.Collections.Generic;
using System.Linq;
using CoreUtils;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using Object = UnityEngine.Object;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.AddressableAssets.Settings;
#endif

namespace AddressableCore.AssetBuckets {
    public abstract class BaseAddressableBucket : BaseBucket, IAssetBucket {
        [SerializeField] private List<Object> m_Sources = new List<Object>();
        [SerializeField] private bool m_ManualUpdate;
        [SerializeField, ReadOnly] private List<string> m_ItemNames = new List<string>();

        public abstract Type AssetType { get; }
        public abstract Type AssetSearchType { get; }

        public bool ManualUpdate {
            get => m_ManualUpdate;
            set => m_ManualUpdate = value;
        }

        public override List<string> ItemNames => m_ItemNames;

        public override bool Has(string itemName) {
            return m_ItemNames.Any(n => n.Equals(itemName, StringComparison.OrdinalIgnoreCase));
        }

#if UNITY_EDITOR
        [NonSerialized] private List<string> m_EDITOR_SourcePaths;
        [NonSerialized] private AddressableAssetSettings m_EDITOR_Settings;
        [NonSerialized] private AddressableAssetGroup m_EDITOR_Group;

        protected AddressableAssetSettings EDITOR_Settings {
            get {
                if (!m_EDITOR_Settings) {
                    string settingsGuid = AssetDatabase.FindAssets($"t:{nameof(AddressableAssetSettings)}").FirstOrDefault();
                    m_EDITOR_Settings = AssetDatabase.LoadAssetAtPath<AddressableAssetSettings>(AssetDatabase.GUIDToAssetPath(settingsGuid));
                }

                return m_EDITOR_Settings;
            }
        }

        protected AddressableAssetGroup EDITOR_Group {
            get {
                if (!m_EDITOR_Group) {
                    m_EDITOR_Group = EDITOR_Settings.FindGroup(BucketName);
                }

                if (!m_EDITOR_Group) {
                    m_EDITOR_Group = EDITOR_Settings.CreateGroup(BucketName, false, false, true, EDITOR_Settings.DefaultGroup.Schemas);
                }

                return m_EDITOR_Group;
            }
        }

        public List<Object> EDITOR_Sources => UnityUtils.GetOrSet(ref m_Sources, () => new List<Object> { null });
        public List<string> EDITOR_SourcePaths => UnityUtils.GetOrSet(ref m_EDITOR_SourcePaths, () => EDITOR_Sources.Where(o => o).Select(AssetDatabase.GetAssetPath).ToList());
        public List<Object> EDITOR_Objects => EDITOR_Group.entries.Select(e => e.MainAsset).ToList();
        public event Action EDITOR_Updated;
        public abstract void EDITOR_Clear();
        public abstract void EDITOR_Sort(Comparison<Object> comparer);
        public abstract bool EDITOR_CanAdd(Object asset);
        public abstract void EDITOR_TryAdd(Object asset);
        public abstract void EDITOR_ForceAdd(List<Object> newObjects);
        public abstract bool EDITOR_IsMissingOrInvalid(string path);
        public abstract string EDITOR_GetAssetName(Object asset);

        public bool EDITOR_IsValidDirectory(string path) {
            return path != null && EDITOR_SourcePaths.Any(p => path.StartsWith(p, StringComparison.OrdinalIgnoreCase));
        }

        public void EDITOR_SourcesUpdated() {
            m_EDITOR_SourcePaths = null;
        }

        public void EDITOR_RaiseUpdated() {
            EDITOR_Updated?.Invoke();
        }

        private void OnValidate() {
            if (!m_EDITOR_Group) {
                m_EDITOR_Group = EDITOR_Settings.FindGroup(BucketName);
            }

            if (!m_EDITOR_Group) {
                m_EDITOR_Group = EDITOR_Settings.CreateGroup(BucketName, false, false, true, EDITOR_Settings.DefaultGroup.Schemas);
            }
        }
#endif
    }

    public abstract class GenericAddressableBucket<T> : BaseAddressableBucket where T : Object {
        public override Type AssetType => typeof(T);
        public override Type AssetSearchType => typeof(T);

        protected virtual string GetName(T asset) {
            return asset.name;
        }

        public virtual AsyncOperationHandle<T> GetAsync(string address) {
            return Addressables.LoadAssetAsync<T>(address);
        }

#if UNITY_EDITOR
        public override void EDITOR_Clear() {
            ItemNames.Clear();

            foreach (AddressableAssetEntry entry in EDITOR_Group.entries.ToList()) {
                EDITOR_Settings.RemoveAssetEntry(entry.guid);
            }
        }

        public override bool EDITOR_IsMissingOrInvalid(string path) {
            // If this is an invalid path, then this path isn't missing.
            if (!EDITOR_IsValidDirectory(path)) {
                return false;
            }

            // If the guid already exists, then this path isn't missing.
            string guid = AssetDatabase.AssetPathToGUID(path);

            T asset = AssetDatabase.LoadAssetAtPath<T>(path);

            // If we have this asset, check to see if it has become invalid
            if (EDITOR_Group.entries.Any(r => r.guid != null && r.guid.Equals(guid))) {
                return !EDITOR_CanAdd(asset);
            }
            // we don't have this asset, check if we should add it
            return EDITOR_CanAdd(asset);
        }

        public override string EDITOR_GetAssetName(Object asset) {
            return asset && asset is T typedAsset ? GetName(typedAsset) : $"None ({AssetType.Name})";
        }

        private T EDITOR_GetTypedAsset(Object asset) {
            GameObject go = asset as GameObject;

            T typedAsset;

            if (go != null && typeof(Component).IsAssignableFrom(typeof(T))) {
                // Only get the component if the type is a Component.
                typedAsset = go.GetComponent<T>();
            } else {
                // Otherwise case to the desired type (even when it's a GameObject)
                typedAsset = asset as T;
            }

            return typedAsset;
        }

        public override bool EDITOR_CanAdd(Object asset) {
            return EDITOR_GetTypedAsset(asset);
        }

        public override void EDITOR_TryAdd(Object asset) {
            T typedAsset = EDITOR_GetTypedAsset(asset);

            if (typedAsset && EDITOR_Group.entries.All(a => a.MainAsset != typedAsset)) {
                EDITOR_Add(typedAsset);
            }
        }

        public override void EDITOR_ForceAdd(List<Object> newObjects) {
            foreach (Object asset in newObjects) {
                EDITOR_Add(asset);
            }
        }

        private void EDITOR_Add(Object asset) {
            string path = AssetDatabase.GetAssetPath(asset);
            string guid = AssetDatabase.AssetPathToGUID(path);
            string address = EDITOR_GetAssetName(asset);
            EDITOR_Settings.CreateOrMoveEntry(guid, EDITOR_Group).SetAddress(address);
            ItemNames.Add(address);
        }

        public override void EDITOR_Sort(Comparison<Object> comparer) {
            // AssetEntries.Sort((a1, a2) => comparer.Invoke(a1.Asset, a2.Asset));
            // EDITOR_RaiseUpdated();
        }
#endif
    }
}
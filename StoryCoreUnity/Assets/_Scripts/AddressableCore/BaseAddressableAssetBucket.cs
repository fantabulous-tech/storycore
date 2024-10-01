using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace CoreUtils.AssetBuckets {
    public abstract class BaseAddressableAssetBucket : BaseBucket {
        [SerializeField] private List<Object> m_Sources;
        [SerializeField] private List<AssetReference> m_AssetRefs;
        [SerializeField] private bool m_ManualUpdate;

        public List<AssetReference> AssetRefs => UnityUtils.GetOrSet(ref m_AssetRefs, () => new List<AssetReference>());

        public abstract Type AssetType { get; }
        public abstract Type AssetSearchType { get; }

        public bool ManualUpdate {
            get => m_ManualUpdate;
            set => m_ManualUpdate = value;
        }

        public override string[] ItemNames => AssetRefs.Select(r => r.Name).ToArray();

        public override bool Has(string itemName) {
            return AssetRefs.Any(r => HasAsset(r, itemName));
        }

        protected virtual bool HasAsset(AssetReference reference, string searchName) {
            return reference.Name.Equals(searchName, StringComparison.OrdinalIgnoreCase);
        }

#if UNITY_EDITOR
        [NonSerialized] private List<string> m_EDITOR_SourcePaths;

        public List<Object> EDITOR_Sources => UnityUtils.GetOrSet(ref m_Sources, () => new List<Object> {null});
        public List<string> EDITOR_SourcePaths => UnityUtils.GetOrSet(ref m_EDITOR_SourcePaths, () => EDITOR_Sources.Where(o => o).Select(AssetDatabase.GetAssetPath).ToList());
        public List<Object> EDITOR_Objects => AssetRefs.Select(a => a.Asset).ToList();
        public event Action EDITOR_Updated;
        public abstract void EDITOR_Clear();
        public abstract void EDITOR_Sort(Comparison<Object> comparer);
        public abstract bool EDITOR_CanAdd(Object asset);
        public abstract void EDITOR_TryAdd(Object asset);
        public abstract void EDITOR_ForceAdd(HashSet<Object> newObjects);
        public abstract bool EDITOR_IsMissing(string path);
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
#endif
    }
}
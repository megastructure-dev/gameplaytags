using System;
using System.Collections.Generic;
using UnityEngine;

namespace Megastructure.GameplayTags {
    [Serializable]
    public class GameplayTagDictionary : ISerializationCallbackReceiver {

        [Serializable]
        public struct TagCountEntry {
            public GameplayTagScriptableObject tag;
            public int count;
        }

        [SerializeField] private List<TagCountEntry> entries = new();
        private Dictionary<GameplayTagScriptableObject, int> tags = new();
        
        public bool ContainsKey(GameplayTagScriptableObject key) => tags.ContainsKey(key);
        public bool TryGetValue(GameplayTagScriptableObject key, out int value) => tags.TryGetValue(key, out value);
        public void Add(GameplayTagScriptableObject key, int value) => tags.Add(key, value);
        public void Remove(GameplayTagScriptableObject key) => tags.Remove(key);
        public void Clear() => tags.Clear();
        public int Count => tags.Count;
        public IEnumerator<KeyValuePair<GameplayTagScriptableObject, int>> GetEnumerator() => tags.GetEnumerator();
        
        public int this[GameplayTagScriptableObject key] {
            get => tags[key];
            set => tags[key] = value;
        }
        
        public void OnBeforeSerialize() {
            // in order to modify a container's permanentTags in Edit mode, only pull entries from the underlying
            // dict when we are in Play mode - basically, source-of-truth is 'entries' in Edit mode, and 'tags'
            // in Play mode
            if (!Application.isPlaying) return;
            
            entries.Clear();
            foreach (var kvp in tags) {
                entries.Add(new TagCountEntry {tag = kvp.Key, count = kvp.Value});
            }
        }
        public void OnAfterDeserialize() {
            tags.Clear();
            foreach (var tagCountEntry in entries) {
                if (tagCountEntry.tag != null) {
                    // a new entry will default to a count of 0, so we can clamp it to a lower-bound of 1
                    tags[tagCountEntry.tag] = Mathf.Max(tagCountEntry.count, 1);
                }
            }
        }
    }
}
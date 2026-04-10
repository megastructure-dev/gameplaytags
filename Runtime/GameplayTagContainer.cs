using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

namespace Megastructure.GameplayTags {
    
    public class GameplayTagContainer : MonoBehaviour {
        // all GameplayTagContainer instances in the scene, keyed by host GameObject
        private static Dictionary<GameObject, GameplayTagContainer> containers = new();
        
        public static event Action<GameplayTagScriptableObject, GameObject> globalTagAddedCallback;
        public static event Action<GameplayTagScriptableObject, GameObject> globalTagRemovedCallback;

        // note: these are of type UnityEvent so that they can be serialized and set in-Editor
        public UnityEvent<GameplayTagScriptableObject, GameObject> tagAddedEvent;
        public UnityEvent<GameplayTagScriptableObject, GameObject> tagRemovedEvent;
        
        public UnityEvent<IEnumerable<GameplayTagScriptableObject>> multiTagsAddedEvent;
        public UnityEvent<IEnumerable<GameplayTagScriptableObject>> multiTagsRemovedEvent;

        [SerializeField]
        private GameplayTagDictionary tags = new();
        
        [SerializeField]
        private GameplayTagDictionary permanentTags = new();

        public Dictionary<GameplayTagScriptableObject, int> GetTags() {
            Dictionary<GameplayTagScriptableObject, int> allTags = new(tags.Count + permanentTags.Count);

            foreach (var kvp in tags) {
                allTags[kvp.Key] = kvp.Value;
            }

            foreach (var kvp in permanentTags) {
                allTags[kvp.Key] = kvp.Value;
            }

            return allTags;
        }

        private void OnEnable() {
            ClearTags();
            containers.Add(gameObject, this);
        }

        private void OnDisable() {
            containers.Remove(gameObject);
        }

        public static void BroadcastTagAdded(GameplayTagScriptableObject addedTag, GameObject containerHost) {
            globalTagAddedCallback?.Invoke(addedTag, containerHost);
        }

        public static void BroadcastTagRemoved(GameplayTagScriptableObject removedTag, GameObject containerHost) {
            globalTagRemovedCallback?.Invoke(removedTag, containerHost);
        }

        public static bool HasTagContainer(GameObject obj) {
            return containers.ContainsKey(obj);
        }

        public static bool TryGetTagContainer(GameObject obj, out GameplayTagContainer container) {
            container = null;
            if (obj == null) return false;
            return containers.TryGetValue(obj, out container);
        }

        public void ClearTags() {
            tags.Clear();
        }

        public bool HasTag(GameplayTagScriptableObject tagToFind) {
            if (tags.ContainsKey(tagToFind)) return true;
            if(permanentTags.ContainsKey(tagToFind)) return true;
            return false;
        }

        // TODO : update this to avoid calling GetTags(), as it allocates a merged dict each time
        public bool HasTag(string tagToFind) {
            return GetTags().Any(t => t.Key.name == tagToFind);
        }
        
        /*
         * this should be called with a tag and a predicate, and returns a bool indicating
         * whether the dict contains the tag with a value that satisfies the predicate
         *
         * ex: if(gameObject.HasTagInstances(tag, (num => num > 5))) { do something; }
         */
        public bool HasTagInstances(GameplayTagScriptableObject tagToFind, Func<int, bool> condition) {
            if (tags.TryGetValue(tagToFind, out var value) && value >= 1) {
                return condition(value);
            }
            
            if (permanentTags.TryGetValue(tagToFind, out value) && value >= 1) {
                return condition(value);
            }

            return false;
        }

        public bool HasAnyTags(IEnumerable<GameplayTagScriptableObject> tagsToFind) {
            return tagsToFind.Any(HasTag);
        }

        public bool HasEveryTag(IEnumerable<GameplayTagScriptableObject> tagsToFind) {
            return tagsToFind.All(HasTag);
        }

        public bool HasNoTags(IEnumerable<GameplayTagScriptableObject> tagsToFind) {
            return !tagsToFind.Any(HasTag);
        }

        public void AddTag(GameplayTagScriptableObject tagToAdd) {
            if (tagToAdd == null) return;

            AddOrIncrementTag(tagToAdd);
        }

        public void AddAllTags(IEnumerable<GameplayTagScriptableObject> newTags) {
            if (newTags == null || !newTags.Any()) return;

            foreach (var newTag in newTags) {
                AddOrIncrementTag(newTag);
            }
            
            multiTagsAddedEvent?.Invoke(newTags);
        }

        private void AddOrIncrementTag(GameplayTagScriptableObject tagToAdd) {
            if (tags.ContainsKey(tagToAdd)) {
                tags[tagToAdd]++;
            }
            else {
                tags.Add(tagToAdd, 1);
            }
            
            tagAddedEvent?.Invoke(tagToAdd, gameObject);
            BroadcastTagAdded(tagToAdd, gameObject);
        }

        public void RemoveTag(GameplayTagScriptableObject tagToRemove) {
            if (tagToRemove == null) return;

            RemoveOrDecrementTag(tagToRemove);
        }

        public void RemoveAllInstancesOfTag(GameplayTagScriptableObject tagToRemove) {
            if(tagToRemove == null) return;
            
            RemoveOrDecrementTag(tagToRemove, true);
        }

        public void RemoveAllTags(IEnumerable<GameplayTagScriptableObject> tagsToRemove) {
            if (tagsToRemove == null || !tagsToRemove.Any()) return;

            foreach (var tagToRemove in tagsToRemove) {
                RemoveOrDecrementTag(tagToRemove);
            }
            
            multiTagsRemovedEvent?.Invoke(tagsToRemove);
        }
        
        private void RemoveOrDecrementTag(GameplayTagScriptableObject tagToRemove, bool removeAllInstances = false) {
            if (tags.ContainsKey(tagToRemove)) {
                if (removeAllInstances) {
                    tags.Remove(tagToRemove);
                } else {
                    if (tags[tagToRemove] > 1) {
                        tags[tagToRemove]--;
                    }
                    else {
                        tags.Remove(tagToRemove);
                    }
                }
                
                tagRemovedEvent?.Invoke(tagToRemove, gameObject);
                BroadcastTagRemoved(tagToRemove, gameObject);
            }
        }

        public bool TryGetTagValue(GameplayTagScriptableObject tagToGet, out int value) {
            return tags.TryGetValue(tagToGet, out value);
        }
    }
}
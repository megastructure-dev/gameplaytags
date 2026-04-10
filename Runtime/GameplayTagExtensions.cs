using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Megastructure.GameplayTags {
    public static class GameplayTagExtensions {
        public static bool HasGameplayTagContainer(this GameObject gameObject) {
            return GameplayTagContainer.HasTagContainer(gameObject);
        }

        public static GameplayTagContainer GetGameplayTagContainer(this GameObject gameObject) {
            if (GameplayTagContainer.TryGetTagContainer(gameObject, out var container)) {
                return container;
            }

            return null;
        }

        public static void ClearTags(this GameObject gameObject) {
            if (GameplayTagContainer.TryGetTagContainer(gameObject, out var container)) {
                container.ClearTags();
            }
        }

        public static void AddTag(this GameObject gameObject, GameplayTagScriptableObject tag) {
            if (tag == null) return;
            if (GameplayTagContainer.TryGetTagContainer(gameObject, out var container)) {
                container.AddTag(tag);
            }
        }

        public static void AddAllTags(this GameObject gameObject, IEnumerable<GameplayTagScriptableObject> tags) {
            if (tags == null || !tags.Any()) return;
            if (GameplayTagContainer.TryGetTagContainer(gameObject, out var container)) {
                container.AddAllTags(tags);
            }
        }

        public static void RemoveTag(this GameObject gameObject, GameplayTagScriptableObject tag, bool removeAllInstances = false) {
            if (tag == null) return;
            if (GameplayTagContainer.TryGetTagContainer(gameObject, out var container) && container != null) {
                if (removeAllInstances) {
                    container.RemoveAllInstancesOfTag(tag);
                }
                else {
                    container.RemoveTag(tag);
                }
            }
        }
        
        public static void RemoveAllTags(this GameObject gameObject, IEnumerable<GameplayTagScriptableObject> tags) {
            if (tags == null || !tags.Any()) return;
            if (GameplayTagContainer.TryGetTagContainer(gameObject, out var container)) {
                container.RemoveAllTags(tags);
            }
        }

        public static bool HasTag(this GameObject gameObject, GameplayTagScriptableObject tag) {
            return 
                GameplayTagContainer.TryGetTagContainer(gameObject, out var container) 
                && container.HasTag(tag);
        }

        public static bool HasTag(this GameObject gameObject, string tag) {
            return
                GameplayTagContainer.TryGetTagContainer(gameObject, out var container)
                && container.HasTag(tag);
        }

        public static bool HasAnyTags(this GameObject gameObject, IEnumerable<GameplayTagScriptableObject> tags) {
            return
                GameplayTagContainer.TryGetTagContainer(gameObject, out var container)
                && container.HasAnyTags(tags);
        }
        
        public static bool HasEveryTag(this GameObject gameObject, IEnumerable<GameplayTagScriptableObject> tags) {
            return
                GameplayTagContainer.TryGetTagContainer(gameObject, out var container)
                && container.HasEveryTag(tags);
        }
        
        public static bool HasNoTags(this GameObject gameObject, IEnumerable<GameplayTagScriptableObject> tags) {
            return
                GameplayTagContainer.TryGetTagContainer(gameObject, out var container)
                && container.HasNoTags(tags);
        }

        public static bool GetTagValue(this GameObject gameObject, GameplayTagScriptableObject tag, out int value) {
            if (tag == null) 
                throw new ArgumentNullException(nameof(tag));
            
            value = 0;
            if (GameplayTagContainer.TryGetTagContainer(gameObject, out var container)) {
                return container.TryGetTagValue(tag, out value);
            }
            return false;
        }

        public static bool HasTagInstances(this GameObject gameObject, GameplayTagScriptableObject tagToFind,
            Func<int, bool> condition) {
            return
                GameplayTagContainer.TryGetTagContainer(gameObject, out var container)
                && container.HasTagInstances(tagToFind, condition);
        }
    }
}
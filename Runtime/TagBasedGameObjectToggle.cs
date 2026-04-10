using UnityEngine;

namespace Megastructure.GameplayTags { 
    public class TagBasedGameObjectToggle : MonoBehaviour {
        [SerializeField] private GameplayTagScriptableObject toggleTag;
        [SerializeField] private TagToggleBehavior toggleBehavior;
        [SerializeField] private GameObject toggleObject;

        private void OnEnable() {
            GameplayTagContainer.globalTagAddedCallback += HandleTagAdded;
            GameplayTagContainer.globalTagRemovedCallback += HandleTagRemoved;
        }

        private void OnDisable() {
            GameplayTagContainer.globalTagAddedCallback -= HandleTagAdded;
            GameplayTagContainer.globalTagRemovedCallback -= HandleTagRemoved;
        }

        public void HandleTagAdded(GameplayTagScriptableObject addedTag, GameObject tagHost) {
            if (tagHost != gameObject || addedTag != toggleTag) return;

            toggleObject.SetActive(toggleBehavior == TagToggleBehavior.ENABLE_WITH_TAG);
        }

        public void HandleTagRemoved(GameplayTagScriptableObject removedTag, GameObject tagHost) {
            if (tagHost != gameObject || removedTag != toggleTag) return;

            toggleObject.SetActive(toggleBehavior == TagToggleBehavior.DISABLE_WITH_TAG);
        }
    }
}
using UnityEngine;

namespace Megastructure.GameplayTags {
    
    /**
     * Dictates the behavior of the component based on tag addition/removal
     *
     * ENABLE_WITH_TAG : component is disabled by default / when tag is missing, and adding the tag enables it
     * DISABLE_WITH_TAG : component is enabled by default / when tag is missing, and adding the tag disables it
     */
    public enum TagToggleBehavior {
        ENABLE_WITH_TAG,
        DISABLE_WITH_TAG
    }

    public class TagBasedComponentToggle : MonoBehaviour {
        [SerializeField] private GameplayTagScriptableObject toggleTag;
        [SerializeField] private TagToggleBehavior toggleBehavior;
        [SerializeField] private Behaviour targetComponent;

        private void OnEnable() {
            GameplayTagContainer.globalTagAddedCallback += HandleTagAdded;
            GameplayTagContainer.globalTagRemovedCallback += HandleTagRemoved;
        }

        private void OnDisable() {
            GameplayTagContainer.globalTagAddedCallback -= HandleTagAdded;
            GameplayTagContainer.globalTagRemovedCallback -= HandleTagRemoved;
        }

        private void HandleTagAdded(GameplayTagScriptableObject addedTag, GameObject tagHost) {
            if (addedTag != toggleTag || tagHost != gameObject) return;

            targetComponent.enabled = toggleBehavior == TagToggleBehavior.ENABLE_WITH_TAG;
        }

        private void HandleTagRemoved(GameplayTagScriptableObject removedTag, GameObject tagHost) {
            if (removedTag != toggleTag || tagHost != gameObject) return;

            targetComponent.enabled = toggleBehavior == TagToggleBehavior.DISABLE_WITH_TAG;
        }
    }
}
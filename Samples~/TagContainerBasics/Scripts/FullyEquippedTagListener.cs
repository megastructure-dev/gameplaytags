using System;
using System.Linq;
using UnityEngine;

namespace Megastructure.GameplayTags.Samples.TagContainerBasics {
    public class FullyEquippedTagListener : MonoBehaviour {
        [SerializeField] private GameplayTagScriptableObject[] allEquipmentTags;
        [SerializeField] private GameplayTagScriptableObject fullyEquippedTag;

        private GameplayTagContainer tagContainer;

        private void OnEnable() {
            tagContainer = GetComponent<GameplayTagContainer>();
            tagContainer.tagAddedEvent.AddListener(HandleTagChanged);
            tagContainer.tagRemovedEvent.AddListener(HandleTagChanged);
            Evaluate();
        }

        private void OnDisable() {
            tagContainer.tagAddedEvent.RemoveListener(HandleTagChanged);
            tagContainer.tagRemovedEvent.RemoveListener(HandleTagChanged);
        }

        private void HandleTagChanged(GameplayTagScriptableObject changedTag, GameObject host) {
            // we only care about whether the added/removed tag is in the set we configured in the inspector
            if (allEquipmentTags.Contains(changedTag)) Evaluate();
        }

        private void Evaluate() {
            if (gameObject.HasEveryTag(allEquipmentTags)) {
                gameObject.AddTag(fullyEquippedTag);
            }
            else {
                gameObject.RemoveTag(fullyEquippedTag);
            }
        }
    }
}
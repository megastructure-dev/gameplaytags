using UnityEngine;

namespace Megastructure.GameplayTags.Samples.TagContainerBasics {
    public class SceneController : MonoBehaviour {
        [SerializeField] private GameObject playerGameObject;

        [SerializeField] private GameplayTagScriptableObject swordTag;
        [SerializeField] private GameplayTagScriptableObject shieldTag;
        [SerializeField] private GameplayTagScriptableObject onFireTag;
        [SerializeField] private GameplayTagScriptableObject healingTag;
        [SerializeField] private GameplayTagScriptableObject fullyEquippedTag;

        private GameplayTagScriptableObject[] fullyEquippedQueryTags;

        private GUIStyle headerStyle;
        private GUIStyle entryStyle;
        private GUIStyle buttonStyle;
        private bool stylesInitialized = false;

        private void Awake() {
            fullyEquippedQueryTags = new[] {swordTag, shieldTag};
        }

        private void OnGUI() {
            if(playerGameObject == null) return;
            InitGUIStyles();
            
            GUILayout.BeginArea(new Rect(20, 20, 400, 500), GUI.skin.box);
            
            GUILayout.Label("Tag Container Basics", headerStyle);
            GUILayout.Space(6);

            DrawToggleButton(swordTag);
            DrawToggleButton(shieldTag);
            DrawToggleButton(onFireTag);
            DrawToggleButton(healingTag);

            GUILayout.Space(8);
            GUILayout.Label("Queries", headerStyle);
            GUILayout.Label($"HasTag({fullyEquippedTag.name}): {playerGameObject.HasTag(fullyEquippedTag)}", entryStyle);
            GUILayout.Label($"HasAnyTags(Sword, Shield): {playerGameObject.HasAnyTags(fullyEquippedQueryTags)}", entryStyle);
            GUILayout.Label($"HasEveryTag(Sword, Shield): {playerGameObject.HasEveryTag(fullyEquippedQueryTags)}", entryStyle);
            
            GUILayout.EndArea();
        }

        private void DrawToggleButton(GameplayTagScriptableObject gameplayTag) {
            if (GUILayout.Button($"Toggle {gameplayTag.name}", buttonStyle)) {
                if (playerGameObject.HasTag(gameplayTag)) {
                    playerGameObject.RemoveTag(gameplayTag, removeAllInstances: true);
                }
                else {
                    playerGameObject.AddTag(gameplayTag);
                }
            }
        }

        private void InitGUIStyles() {
            if(stylesInitialized) return;

            headerStyle = new GUIStyle(GUI.skin.label) {
                fontStyle = FontStyle.Bold,
                fontSize = 25
            };
            entryStyle = new GUIStyle(GUI.skin.label) {
                fontSize = 17
            };
            buttonStyle = new GUIStyle(GUI.skin.button) {
                fontSize = 17
            };

            stylesInitialized = true;
        }
    }
}
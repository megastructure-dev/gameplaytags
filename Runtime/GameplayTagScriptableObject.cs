using System;
using UnityEngine;

namespace Megastructure.GameplayTags
{
    [CreateAssetMenu(menuName = "Gameplay Tags/Tag")]
    [Serializable]
    public class GameplayTagScriptableObject : ScriptableObject {
        [SerializeField]
        private GameplayTagScriptableObject _parent;
        public GameplayTagScriptableObject Parent { get { return _parent; } }

        public bool IsDescendantOf(GameplayTagScriptableObject other, int nSearchLimit = 4) {
            int i = 0;
            GameplayTagScriptableObject tag = Parent;
            while (nSearchLimit > i++)
            {
                if (!tag) return false;

                if (tag == other) return true;

                tag = tag.Parent;
            }

            return false;
        }
    }
}

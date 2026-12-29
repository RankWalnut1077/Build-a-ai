using System;
using UnityEngine;

namespace BuildAAi.Building
{
    [CreateAssetMenu(menuName = "Build a Ai/Crafting Recipe", fileName = "Recipe_")]
    public sealed class BuildAAiRecipe : ScriptableObject
    {
        [Serializable]
        public struct Ingredient
        {
            public string itemId;
            [Min(1)] public int amount;
        }

        public string recipeId;
        public string displayName;
        public Ingredient[] ingredients;
        public string outputItemId;
        [Min(1)] public int outputAmount = 1;
        [Min(0f)] public float craftingSeconds = 1f;
        [Min(0)] public int requiredTier;
    }

    /// <summary>
    /// Small deterministic crafting inventory foundation. Item IDs are stable keys
    /// and can be shared by future UI, save and network systems.
    /// </summary>
    public sealed class BuildAAiInventory : MonoBehaviour
    {
        [Serializable]
        private sealed class Entry { public string id; public int amount; }
        [SerializeField] private Entry[] startingItems = Array.Empty<Entry>();
        private readonly System.Collections.Generic.Dictionary<string, int> items =
            new System.Collections.Generic.Dictionary<string, int>();

        private void Awake()
        {
            foreach (var entry in startingItems)
                if (entry != null && !string.IsNullOrWhiteSpace(entry.id) && entry.amount > 0)
                    Add(entry.id, entry.amount);
        }

        public int Count(string id) => items.TryGetValue(id, out int amount) ? amount : 0;

        public void Add(string id, int amount)
        {
            if (string.IsNullOrWhiteSpace(id) || amount <= 0) return;
            items[id] = Count(id) + amount;
        }

        public bool CanCraft(BuildAAiRecipe recipe, int currentTier)
        {
            if (recipe == null || currentTier < recipe.requiredTier) return false;
            foreach (var ingredient in recipe.ingredients)
                if (Count(ingredient.itemId) < ingredient.amount) return false;
            return true;
        }

        public bool TryCraft(BuildAAiRecipe recipe, int currentTier)
        {
            if (!CanCraft(recipe, currentTier)) return false;
            foreach (var ingredient in recipe.ingredients)
                items[ingredient.itemId] = Count(ingredient.itemId) - ingredient.amount;
            Add(recipe.outputItemId, recipe.outputAmount);
            return true;
        }
    }
}
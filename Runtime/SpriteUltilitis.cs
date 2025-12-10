using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;




namespace GGTools.SpriteUltilitis 
{
    public static class SpriteLoader
    {
        private static readonly Dictionary<string, Sprite> spritesData = new Dictionary<string, Sprite>();
        private static readonly Dictionary<string, SpriteAtlas> atlasData = new Dictionary<string, SpriteAtlas>();

        /// <summary>
        /// Loads a sprite by name.  
        /// Returns the cached sprite if it already exists;  
        /// otherwise loads it from disk/resources and caches it.
        /// </summary>
        /// <param name="name">The name of the sprite to load.</param>
        /// <returns>The loaded Sprite, or null if not found.</returns>
        public static Sprite LoadSprite(string name) 
        {
            return spritesData.ContainsKey(name)? spritesData[name] : LoadSpriteCache(name);
        }

        /// <summary>
        /// Loads a SpriteAtlas by name.  
        /// Returns the cached atlas if it exists;  
        /// otherwise loads it from disk/resources and caches it.
        /// </summary>
        /// <param name="name">The name of the SpriteAtlas to load.</param>
        /// <returns>The loaded SpriteAtlas, or null if not found.</returns>
        public static SpriteAtlas LoadSpriteAtlas(string name) 
        {
            return atlasData.ContainsKey(name) ? atlasData[name] : LoadSpriteAtlasCache(name);
        }

        /// <summary>
        /// Loads a specific sprite inside a SpriteAtlas.  
        /// Uses the cached atlas if available;  
        /// otherwise loads and caches the atlas before retrieving the sprite.
        /// </summary>
        /// <param name="atlas">The name of the atlas containing the sprite.</param>
        /// <param name="sprite">The name of the sprite inside the atlas.</param>
        /// <returns>The loaded Sprite, or null if not found.</returns>
        public static Sprite LoadSpriteInAtlas(string atlas , string sprite)
        {
            return atlasData.ContainsKey(atlas) ? atlasData[atlas].GetSprite(sprite) : LoadSpriteAtlasCache(atlas).GetSprite(sprite);
        }

        private static SpriteAtlas LoadSpriteAtlasCache(string name)
        {
            SpriteAtlas sprite = Resources.Load<SpriteAtlas>(name);
            atlasData[name] = sprite;
            return sprite;
        }
        private static Sprite LoadSpriteCache(string name)
        {
            Sprite sprite = Resources.Load<Sprite>(name);
            spritesData[name] = sprite;
            return sprite;
        }
    }

}



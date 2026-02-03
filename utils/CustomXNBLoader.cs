using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace ProjectEclipse.Utilities
{
    public static class CustomXNBLoader
    {
        public static Texture2D LoadXNB(string releativePath, GraphicsDevice graphicsDevice, IServiceProvider services)
        {
            string rootPath = AssetHelper.GetFullExtensionPath();

            ContentManager customContent = new ContentManager(services)
            {
                RootDirectory = rootPath
            };

            try
            {
                return customContent.Load<Texture2D>(releativePath);
            }
            catch (ContentLoadException ex)
            {
                Console.WriteLine($"[CustomXNBLoader] Failed to load '{releativePath}': {ex.Message}");
                return AssetHelper.GetBlank(graphicsDevice);
            }
        }
    }
}

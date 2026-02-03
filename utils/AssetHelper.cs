/* 
 *
 * by Spanospy
 * thanks, btw
 *
 */ 

using Hacknet.Extensions;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.IO;

namespace ProjectEclipse.Utilities
{
    public class AssetHelper
    {
        public static Texture2D blank;

        public static Texture2D GetBlank(GraphicsDevice graphicsDevice)
        {
            if (blank == null || blank.IsDisposed)
            {
                blank = new Texture2D(graphicsDevice, 1, 1);
                Color[] data = new Color[1] { Color.Transparent };
                blank.SetData(data);
            }

            return blank;
        }
        public static string GetFullExtensionPath()
        {
            string extensionpath = ExtensionLoader.ActiveExtensionInfo.FolderPath;

            if (!Path.IsPathRooted(extensionpath))
            {
                extensionpath = Directory.GetCurrentDirectory() + "/" + extensionpath; //No point trying to get OS.currentInstance.screenManager.Game.Content.RootDirectory and working from there.
            }

            return extensionpath;
        }
    }
}

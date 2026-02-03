/*
*
* patch for loading custom icons to nodes
* working
*
*/

using Hacknet;
using HarmonyLib;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace ProjectEclipse.Patches
{
    [HarmonyPatch(typeof(DisplayModule), "LoadContent")]
    public class DisplayModuleIconPatch
    {
        private static void Postfix(DisplayModule __instance)
        {
            try
            {
                LoadAndAddIcon(__instance, "bdray", "Nodes/M3/1");
                LoadAndAddIcon(__instance, "android", "Nodes/android");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DisplayModulePatch] Failed to load icons: {ex}");
            }
        }

        private static void LoadAndAddIcon(DisplayModule dm, string key, string path)
        {
            if (dm.compAltIcons.ContainsKey(key))
            {
                Console.WriteLine($"[DisplayModulePatch] {key} icon already loaded, skipping...");
                return;
            }

            Texture2D texture = Utilities.CustomXNBLoader.LoadXNB(
                path,
                dm.os.screenManager.GraphicsDevice,
                dm.os.content.ServiceProvider
            );

            dm.compAltIcons.Add(key, texture);
            Console.WriteLine($"[DisplayModulePatch] {key} icon loaded!");
        }
    }
}

/*
*
* patch to block EOSDeviceScannerExe Android device scanning (see comp/AndroidComp.cs)
* working
*
*/

using HarmonyLib;
using Hacknet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.Xna.Framework;

namespace ProjectEclipse.Patches
{
    [HarmonyPatch(typeof(EOSDeviceScannerExe), "Completed")]
    public class EOSDeviceScannerSimplePatch
    {
        private static readonly HashSet<EOSDeviceScannerExe> processedInstances = new HashSet<EOSDeviceScannerExe>();
        
        [HarmonyPostfix]
        static void Postfix(EOSDeviceScannerExe __instance)
        {
            if (processedInstances.Contains(__instance))
            {
                return;
            }
            
            try
            {
                processedInstances.Add(__instance);
                
                Console.WriteLine($"[EOSDeviceScannerPatch] Filtering results immediately. Current count: {__instance.ResultTitles.Count}");
                
                if (__instance.ResultTitles.Count == 0)
                {
                    Console.WriteLine("[EOSDeviceScannerPatch] No results to filter");
                    return;
                }
                
                var filteredTitles = new List<string>();
                var filteredBodies = new List<string>();
                int originalCount = __instance.ResultTitles.Count;
                
                for (int i = 0; i < __instance.ResultTitles.Count; i++)
                {
                    string resultBody = __instance.ResultBodies[i];
                    string[] parts = resultBody.Split(' ');
                    if (parts.Length > 0)
                    {
                        string ip = parts[0];
                        Computer device = FindDeviceByIP(__instance.os, ip);
                        
                        if (device != null && IsEOSDevice(device))
                        {
                            filteredTitles.Add(__instance.ResultTitles[i]);
                            filteredBodies.Add(__instance.ResultBodies[i]);
                            Console.WriteLine($"[EOSDeviceScannerPatch] Keeping eOS device: {device.idName}");
                        }
                        else if (device != null)
                        {
                            Console.WriteLine($"[EOSDeviceScannerPatch] Filtering out non-eOS device: {device.idName}");
                        }
                    }
                }
                
                __instance.ResultTitles.Clear();
                __instance.ResultBodies.Clear();
                __instance.ResultTitles.AddRange(filteredTitles);
                __instance.ResultBodies.AddRange(filteredBodies);
                
                __instance.devicesFound = filteredTitles.Count;
                
                if (__instance.devicesFound == 0)
                {
                    __instance.isError = true;
                }
                
                Console.WriteLine($"[EOSDeviceScannerPatch] Filtered results: {originalCount} -> {__instance.devicesFound} eOS devices");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[EOSDeviceScannerPatch] Error in postfix: {ex.Message}");
            }
        }
        
        private static Computer FindDeviceByIP(OS os, string ip)
        {
            foreach (Computer comp in os.netMap.nodes)
            {
                if (comp.ip == ip)
                {
                    return comp;
                }
            }
            return null;
        }
        
        private static bool IsEOSDevice(Computer device)
        {
            bool hasEOS = device.files.root.searchForFolder("eos") != null;
            bool hasAndroidStructure = device.files.root.searchForFolder("sdcard") != null &&
                                     device.files.root.searchForFolder("system") != null &&
                                     device.files.root.searchForFolder("data") != null;
            
            if (hasAndroidStructure && !hasEOS)
            {
                return false;
            }
            
            return hasEOS;
        }
    }
    
    [HarmonyPatch(typeof(EOSDeviceScannerExe), "Update")]
    public class EOSDeviceScannerUpdateOptimizePatch
    {
        [HarmonyPostfix]
        static void Postfix(EOSDeviceScannerExe __instance, float t)
        {
            try
            {
                if (!__instance.IsComplete && __instance.timer > 3.5f && !HasEOSDevices(__instance.targetComp, __instance.os))
                {
                    Console.WriteLine("[EOSDeviceScannerPatch] No eOS devices found, forcing early completion");
                    __instance.IsComplete = true;
                    __instance.isError = true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[EOSDeviceScannerPatch] Error in Update postfix: {ex.Message}");
            }
        }
        
        private static bool HasEOSDevices(Computer targetComp, OS os)
        {
            if (targetComp.attatchedDeviceIDs == null) return false;
            
            string[] deviceIds = targetComp.attatchedDeviceIDs.Split(Utils.commaDelim, StringSplitOptions.RemoveEmptyEntries);
            
            foreach (string deviceId in deviceIds)
            {
                Computer device = Programs.getComputer(os, deviceId);
                if (device != null)
                {
                    bool hasEOS = device.files.root.searchForFolder("eos") != null;
                    bool hasAndroidStructure = device.files.root.searchForFolder("sdcard") != null &&
                                             device.files.root.searchForFolder("system") != null &&
                                             device.files.root.searchForFolder("data") != null;
                    
                    if (hasEOS && !hasAndroidStructure)
                    {
                        return true;
                    }
                }
            }
            return false;
        }
    }
}
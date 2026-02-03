/*
*
* patch for loading comp/AndroidComp.cs into the game
*
*/

using HarmonyLib;
using Hacknet;
using System;
using System.IO;
using System.Xml;
using ProjectEclipse.Computers;

namespace ProjectEclipse.Patches
{
    [HarmonyPatch(typeof(ComputerLoader), "loadComputer")]
    public class AndroidCompHarmonyPatch
    {
        [HarmonyPostfix]
        static void Postfix(string filename, bool preventAddingToNetmap, bool preventInitDaemons, object __result)
        {
 
            if (__result == null) return;

            Computer loadedComputer = __result as Computer;
            if (loadedComputer == null) return;

            if (ComputerLoader.os == null)
            {
                Console.WriteLine($"[AndroidComp] ComputerLoader.os is null, skipping androidDevice processing");
                return;
            }

            try
            {
                string xmlContent = File.ReadAllText(filename);
                if (!xmlContent.Contains("<androidDevice")) return;

                Console.WriteLine($"[AndroidComp] Processing androidDevice elements for computer {loadedComputer.idName}");

                ProcessAndroidDevices(filename, loadedComputer);
                
                Console.WriteLine($"[AndroidComp] Computer {loadedComputer.idName} attatchedDeviceIDs: '{loadedComputer.attatchedDeviceIDs}'");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[AndroidComp] Error processing androidDevice in {filename}: {ex.Message}");
                Console.WriteLine($"[AndroidComp] Stack trace: {ex.StackTrace}");
            }
        }

        private static void ProcessAndroidDevices(string filename, Computer parentComputer)
        {
            try
            {
                using (var fileStream = File.OpenRead(filename))
                using (var xmlReader = XmlReader.Create(fileStream))
                {
                    while (xmlReader.Name != "Computer" && !xmlReader.EOF)
                    {
                        xmlReader.Read();
                    }

                    if (xmlReader.EOF) return;

                    while (xmlReader.Read() && !xmlReader.EOF)
                    {
                        if (xmlReader.NodeType == XmlNodeType.Element && xmlReader.Name == "androidDevice")
                        {
                            Console.WriteLine($"[AndroidComp] Processing androidDevice for computer {parentComputer.idName}");
                            
                            try
                            {
                                Console.WriteLine($"[AndroidComp] Before AddAndroidComp - attatchedDeviceIDs: '{parentComputer.attatchedDeviceIDs}'");
                                
                                AndroidComp.AddAndroidComp(xmlReader, parentComputer, ComputerLoader.os);
                                
                                Console.WriteLine($"[AndroidComp] After AddAndroidComp - attatchedDeviceIDs: '{parentComputer.attatchedDeviceIDs}'");
                                Console.WriteLine($"[AndroidComp] Successfully processed androidDevice for {parentComputer.idName}");
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"[AndroidComp] Error in AddAndroidComp for {parentComputer.idName}: {ex.Message}");
                                Console.WriteLine($"[AndroidComp] Stack trace: {ex.StackTrace}");
                            }
                        }
                        
                        if (xmlReader.NodeType == XmlNodeType.EndElement && xmlReader.Name == "Computer")
                        {
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[AndroidComp] Error reading XML file: {ex.Message}");
                Console.WriteLine($"[AndroidComp] Stack trace: {ex.StackTrace}");
            }
        }
    }
}
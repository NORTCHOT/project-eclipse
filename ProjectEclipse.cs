using BepInEx;
using BepInEx.Hacknet;
using Hacknet;
using HarmonyLib;
using ProjectEclipse.Conditions;
using ProjectEclipse.Executables;
using System;

namespace ProjectEclipse
{
    [BepInPlugin(ModGUID, ModName, ModVer)]

    public class ProjectEclipse : HacknetPlugin
    {
        public const string ModGUID = "ProjectEclipse"; 
        public const string ModName = "ProjectEclipsePlugin";
        public const string ModVer = "1.0.0";

        public override bool Load()
        {
            Console.WriteLine("Project Eclipse Plugin loaded!");  
            Pathfinder.Action.ConditionManager.RegisterCondition<LoginFailedCondition>("PELoginFailedCond");
            Pathfinder.Port.PortManager.RegisterPort("adb", "Android Debug Bridge", 5555);
            Pathfinder.Executable.ExecutableManager.RegisterExecutable<AndroidDeviceScannerExe>("AndroidDeviceScanner");
            var harmony = new Harmony("ProjectEclipse.Patches");
            harmony.PatchAll();
            return true;
        }
    }   
}
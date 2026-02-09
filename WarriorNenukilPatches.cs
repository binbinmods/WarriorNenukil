using BepInEx;
using BepInEx.Logging;
using BepInEx.Configuration;
using HarmonyLib;
// using static Obeliskial_Essentials.Essentials;
using System;
using static WarriorNenukil.Plugin;
using static WarriorNenukil.CustomFunctions;
using static WarriorNenukil.WarriorNenukilFunctions;
using System.Collections.Generic;
using static Functions;
using UnityEngine;
// using Photon.Pun;
using TMPro;
using System.Linq;
using System.Xml.Serialization;
using System.Text.RegularExpressions;
using System.Reflection;
using System.Diagnostics;
// using Unity.TextMeshPro;

// Make sure your namespace is the same everywhere
namespace WarriorNenukil
{

    [HarmonyPatch] // DO NOT REMOVE/CHANGE - This tells your plugin that this is part of the mod

    public class WarriorNenukilPatches
    {
        public static bool devMode = false; //DevMode.Value;
        public static bool bSelectingPerk = false;
        public static bool IsHost()
        {
            return GameManager.Instance.IsMultiplayer() && NetworkManager.Instance.IsMaster();
        }




        [HarmonyPostfix]
        [HarmonyPatch(typeof(Globals), "CreateGameContent")]
        public static void CreateGameContentPostfix()
        {
            LogDebug("Patching Nenukil's class...");
            Dictionary<string, SubClassData> subclassData = Traverse.Create(Globals.Instance).Field("_SubClassSource").GetValue<Dictionary<string, SubClassData>>();
            if (subclassData.ContainsKey("engineer"))
            {
                SubClassData classData = subclassData["engineer"];
                if (OnlyWarrior.Value)
                {
                    classData.HeroClass = Enums.HeroClass.Warrior;
                }
                else if (WarriorScout.Value)
                {
                    classData.HeroClassSecondary = Enums.HeroClass.Warrior;
                }
                subclassData["engineer"] = classData;
            }
            Traverse.Create(Globals.Instance).Field("_SubClassSource").SetValue(subclassData);

            Dictionary<string, SubClassData> subclasses = Traverse.Create(Globals.Instance).Field("_SubClass").GetValue<Dictionary<string, SubClassData>>();
            if (subclasses.ContainsKey("engineer"))
            {
                SubClassData classData = subclasses["engineer"];
                if (OnlyWarrior.Value)
                {
                    LogDebug("Setting Nenukil to only be a Warrior.");
                    classData.HeroClass = Enums.HeroClass.Warrior;
                }
                else if (WarriorScout.Value)
                {
                    LogDebug("Setting Nenukil to be a Warrior/Scout.");
                    classData.HeroClassSecondary = Enums.HeroClass.Warrior;
                }
                subclasses["engineer"] = classData;
            }
            Traverse.Create(Globals.Instance).Field("_SubClass").SetValue(subclasses);
        }



    }
}
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnexpectedGuests.CustomRoles;
using UnexpectedGuests.CustomRoles.Innocent;

namespace UnexpectedGuests;

public static class KillingRolePatches
{
    public static RoleGenerationMarkers KILLER = (RoleGenerationMarkers)47;

    [HarmonyPatch]
    internal static class AddEnumToClasses
    {
        [HarmonyPatch]
        internal static class MultiPatch
        {
            [HarmonyTargetMethods]
            static IEnumerable<MethodBase> TargetMethods()
            {
                yield return AccessTools.Method(typeof(Mole), nameof(RoleData.getGenerationConstraints));
                yield return AccessTools.Method(typeof(Sniper), nameof(RoleData.getGenerationConstraints));
                yield return AccessTools.Method(typeof(Pirate), nameof(RoleData.getGenerationConstraints));
                yield return AccessTools.Method(typeof(Cannoneer), nameof(RoleData.getGenerationConstraints));
                yield return AccessTools.Method(typeof(Raider), nameof(RoleData.getGenerationConstraints));
                yield return AccessTools.Method(typeof(Enforcer), nameof(RoleData.getGenerationConstraints));
                yield return AccessTools.Method(typeof(SerialKiller), nameof(RoleData.getGenerationConstraints));
            }
            
            [HarmonyPostfix]
            static void Postfix(ref RoleGenerationConstraints __result)
            {
                __result.addMarker(KILLER);
            }
        }

        [HarmonyPatch(typeof(RoleData), nameof(RoleData.getGenerationConstraints))]
        [HarmonyPostfix]
        static void Postfix(RoleData __instance, ref RoleGenerationConstraints __result)
        {
            if(__instance.role is Roles.OIL_BARON or Roles.VIOLENT_HOST or Roles.PIRATE_CAPTAIN or Roles.HITMAN)
                __result.addMarker(KILLER);
        }
        
        [HarmonyPatch(typeof(Strangler), "generateDisguiseCharacteristics")]
        [HarmonyPostfix]
        static void PreventDeadRinger(Strangler __instance, ref DisguiseCharacteristics __result)
        {
            __result.disguise_blacklist.Add(DeadRinger.roleValue);
        }
    }
}
using System.Reflection;
using CaseCreation;
using HarmonyLib;
using UnexpectedGuests.CustomRoles;
using UnexpectedGuests.CustomRoles.Traitors;
using UnityEngine;

namespace UnexpectedGuests.Patches;

[HarmonyPatch]
public static class VisualRatioPatch
{
    private static MethodBase TargetMethod()
    {
        return AccessTools.Method(
            typeof(LeadBoardFactory),
            "finaliseBoard"
        );
    }

    [HarmonyPostfix]
    public static void Postfix(LeadBoardFactory __instance)
    {
           
        var board = __instance.board;


        if (board == null)
            return;

        // Check whether your custom role is present.
        var hasCustomRole = false;

        foreach (var entry in board.Values)
        {

            if (!entry.is_some || !entry.value.is_a)
                continue;
            
            var role = entry.value.maybe_a.value;
            var roleVal = (int)HeadHoncho.roleValue;
                
            if (role.role != (Roles)roleVal || role.getIsTainted()) 
                continue;

            var head = (HeadHoncho) role;
            
            if (head.hasAlteredRatio)
                continue;

            head.hasAlteredRatio = true;
            hasCustomRole = true;
            break;
        }

        if (!hasCustomRole)
            return;

        var visualRatio = __instance.visual_ratio;

        if (visualRatio == null)
            return;
        
        visualRatio[RoleClassifications.MEDDLER]--;
        if (visualRatio[RoleClassifications.MEDDLER] <= 0)
            Debug.LogError("HEAD HONCHO SET MEDDLER RATIO BELOW ZERO");
        visualRatio[RoleClassifications.UNDERLING]--;
        if (visualRatio[RoleClassifications.UNDERLING] <= 0)
            Debug.LogError("HEAD HONCHO SET UNDERLING RATIO BELOW ZERO");
        visualRatio[RoleClassifications.TRAITOR] += 2;
            
        AccessTools.PropertySetter(typeof(LeadBoardFactory), "visual_ratio").Invoke(__instance, [visualRatio]);
    }
}

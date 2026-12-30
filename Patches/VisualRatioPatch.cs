using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using CaseCreation;
using HarmonyLib;
using UnexpectedGuests.CustomRoles;
using UnexpectedGuests.CustomRoles.Traitors;
using UnexpectedGuests.CustomRoles.Underlings;

namespace UnexpectedGuests.Patches;

[HarmonyPatch]
public static class VisualRatioPatch
{
    private static readonly Roles[] RolesToLookFor = [HeadHoncho.roleValue,GhillieSuit.roleValue]; 
    
    [HarmonyTargetMethod]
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

        var roles = new List<IModifyRatioRole>();
        foreach (var entry in board.Values.Where(e => e.is_some && e.value.is_a))
        {
            var role = entry.value.maybe_a.value;
            
            if (!RolesToLookFor.Contains(role.role) || role.getIsTainted() || !role.is_true_self) 
                continue;


            for (var i = 0; i < RolesToLookFor.Length; i++)
            {
                if (role is not IModifyRatioRole ratioRole || ratioRole.HasModifiedRatio)
                    continue;
                
                ratioRole.HasModifiedRatio = true;
                roles.Add(ratioRole);
            }
        }

        if (roles.Count == 0)
            return;

        var visualRatio = __instance.visual_ratio;
        if (visualRatio == null)
            return;

        // I gave up trying to do it smartly here.
        foreach (var ratioModifier in roles)
        {
            ratioModifier.ModifyRatio(visualRatio); 
        }
            
        AccessTools.PropertySetter(typeof(LeadBoardFactory), "visual_ratio").Invoke(__instance, [visualRatio]);
    }
}

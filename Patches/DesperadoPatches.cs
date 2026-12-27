using System.Linq;
using GRGLib.Maybe;
using HarmonyLib;
using UnexpectedGuests.CustomRoles;
using UnexpectedGuests.CustomRoles.Underlings;
using Visual;

namespace UnexpectedGuests.Patches;

[HarmonyPatch]
public static class DesperadoPatches
{
    [HarmonyPatch(typeof(WorldVisualManager), "setUp")]
    [HarmonyPostfix]
    public static void GiveDesperadoField(WorldVisualManager __instance, AbilityVisualManager _ab_manager)
    {
        var boardManager =
            AccessTools.FieldRefAccess<WorldVisualManager, BoardVisualManager>(__instance,
                "board_manager");
        var desperadoes = boardManager.current_snapshot.board.getRolesInPlay().Values.Where(r => r is Desperado);
        foreach (var des in desperadoes)
        {
            if (des is Desperado desperado)
            {
                desperado._manager = _ab_manager.maybe();
            }
        }
    }
    
    [HarmonyPatch(typeof(AbilityVisualManager), nameof(AbilityVisualManager.cancelSelection))]
    [HarmonyPrefix]
    public static bool PreventCancel(AbilityVisualManager __instance)
    {
        var selecting = AccessTools.FieldRefAccess<AbilityVisualManager, Maybe<IHaveAbility>>(__instance,
            "selecting_role");
        if (selecting.is_some && selecting.value is Desperado { InForceMode: true })
        {
            return false;
        }

        return true;
    }
}

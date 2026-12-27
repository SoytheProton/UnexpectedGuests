using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using GRGLib.Serializable;
using HarmonyLib;
using Leads;
using Nodes.Logic;
using UnexpectedGuests.CustomRoles;
using UnexpectedGuests.CustomRoles.Innocent;
using UnexpectedGuests.CustomRoles.Meddlers;
using UnexpectedGuests.CustomRoles.Traitors;
using UnexpectedGuests.CustomRoles.Underlings;
using UnityEngine;

namespace UnexpectedGuests;

class PrimeSuspectPatches
{
    [HarmonyPatch]
    internal class RegionDataSOPatch
    {
    
        [HarmonyPatch(typeof(RegionDataSO),"getTierSets")]
        [HarmonyPrefix]
        static bool getTierSetsPatch(RegionDataSO __instance,ref List<ListStruct<RoleSetsGraph>> ___tier_up_sets)
        {
            __instance.add_modded_sets(ref ___tier_up_sets);
            return true;
        }
        [HarmonyPatch(typeof(RegionDataSO),"getSetOfTier")]
        [HarmonyPrefix]
        static bool getSetOfTierPatch(RegionDataSO __instance,ref List<ListStruct<RoleSetsGraph>> ___tier_up_sets)
        {
            __instance.add_modded_sets(ref ___tier_up_sets);
            return true;
        }
        
    }
    [HarmonyPatch]
    internal class OtherPatches
    {
        
        [HarmonyPatch(typeof(RoleSetInfoStruct),"orderRoles")]
        [HarmonyPrefix]
        static bool orderRolesPatch(ref RoleSetInfoStruct __instance)
        {
            var set_secrets = RolesSetsHelper.secrets.GetValueOrDefault(__instance.set_name,new List<Roles>());
            __instance.set_roles = __instance.set_roles.OrderBy(delegate(Roles _e)
            {
                if (set_secrets.Contains(_e))
                {
                    return 4;
                }
                int result;
                switch (_e.getClassificationFromRoleType())
                {
                    case RoleClassifications.INNOCENT:
                        result = 0;
                        break;
                    case RoleClassifications.MEDDLER:
                        result = 1;
                        break;
                    case RoleClassifications.UNDERLING:
                        result = 2;
                        break;
                    case RoleClassifications.TRAITOR:
                        result = 3;
                        break;
                    default:
                        result = -1;
                        break;
                }
                return result;
            }).ToList();
            return false;
        }
        
        
    }
}
public static class RolesSetsHelper{
    public static Dictionary<string,List<Roles>> secrets = new();

    private static void setSetRoles(this RoleSetsGraph _graph, List<Roles> roles)
    {
        roles.ForEach(delegate(Roles _r)
        {
            _graph.AddNode<SetsRoleNode>().setRole(_r);
        });
    }

    private static void setRole(this SetsRoleNode _node, Roles role)
    {
        var rolField = typeof(SetsRoleNode).GetField("role", BindingFlags.Instance | BindingFlags.NonPublic);

        if (rolField is null){
            Debug.LogError("SetsRoleNode.role field not found (via reflection).");} 
        
        rolField.SetValue(_node, role);
    }
    public static void add_modded_sets(this RegionDataSO _regionData, ref  List<ListStruct<RoleSetsGraph>>  tier_up_sets)
    {
        _regionData.register_modded_set(ref tier_up_sets,
        [
            GraveDigger.roleValue,
            DeadRinger.roleValue,
            Pessimist.roleValue,
            Roles.MOLE,
            Trapper.roleValue,
        ],"The Graveyard Shift", RoleSetsGraph.SetsType.OFFICE);
        _regionData.register_modded_set(ref tier_up_sets,
        [
            Attorney.roleValue,
            Roles.FALL_GUY,
            Forger.roleValue,
            Crook.roleValue,
            Roles.JUDGE,
        ],"Jailbreakers", RoleSetsGraph.SetsType.OFFICE);
        _regionData.register_modded_set(ref tier_up_sets,
        [
            Roles.PARTNER,
            Roles.PRIVATE_INVESTIGATOR,
            Roles.MYTHOMANIAC,
            Roles.PREACHER,
            HeadHoncho.roleValue,
        ],"Desperate Measures", RoleSetsGraph.SetsType.OFFICE);
        _regionData.register_modded_set(ref tier_up_sets,
        [
            Roles.GOSSIP,
            Roles.MAILMAN,
            Roles.CHATTER_BOX,
            Solicitor.roleValue,
            BigShot.roleValue,
        ],"The Hotline", RoleSetsGraph.SetsType.OFFICE);
        
        _regionData.register_modded_set(ref tier_up_sets,
        [
            Hiker.roleValue,
            Lepidopterist.roleValue,
            Solicitor.roleValue,
            Roles.LANDLORD,
            Roles.KINGPIN,
        ],"One Door Over", RoleSetsGraph.SetsType.OFFICE);
        
        _regionData.register_modded_set(ref tier_up_sets,
        [
            Gunsmith.roleValue,
            Roles.SAWBONES,
            Roles.SERIAL_KILLER,
            Desperado.roleValue,
            Volcanist.roleValue,
        ],"Murderous Intent", RoleSetsGraph.SetsType.OFFICE);
        
        _regionData.register_modded_set(ref tier_up_sets,
        [
            Roles.VALET,
            Roles.BIG_BLIND,
            Roles.VIP,
            Roles.VIOLENT_HOST,
            HeadHoncho.roleValue,
        ],"The One Percent", RoleSetsGraph.SetsType.CASINO);
    }

    private static RoleSetsGraph get_modded_set(List<Roles> roles, string name, 
        RoleSetsGraph.SetsType type = RoleSetsGraph.SetsType.OFFICE | RoleSetsGraph.SetsType.DOCKS | RoleSetsGraph.SetsType.CASINO,
        string differenciated_lead_name="")
    {
        var roleSetsGraph = ScriptableObject.CreateInstance<RoleSetsGraph>();
        roleSetsGraph.setSetRoles(roles);
        var typeField = typeof(RoleSetsGraph).GetField("set_type", BindingFlags.Instance | BindingFlags.NonPublic);

        if (typeField is null){
            Debug.LogError("RoleSetsGraph.set_type field not found (via reflection).");} 
        
        typeField.SetValue(roleSetsGraph, type);
        var prime_suspect_nameField = typeof(RoleSetsGraph).GetField("prime_suspect_name", BindingFlags.Instance | BindingFlags.NonPublic);

        if (prime_suspect_nameField is null){
            Debug.LogError("RoleSetsGraph.prime_suspect_name field not found (via reflection).");} 
        
        prime_suspect_nameField.SetValue(roleSetsGraph, name + " Set");
        var lead_title_suffixField = typeof(RoleSetsGraph).GetField("lead_title_suffix", BindingFlags.Instance | BindingFlags.NonPublic);

        if (lead_title_suffixField is null){
            Debug.LogError("RoleSetsGraph.lead_title_suffix field not found (via reflection).");} 
        
        lead_title_suffixField.SetValue(roleSetsGraph, ((differenciated_lead_name!="")?differenciated_lead_name:name).ToUpper());

        if (roles.Count > 5)
        {
            roleSetsGraph.SetSetSecretRoles(roles.GetRange(5, roles.Count - 5));
        }
        return roleSetsGraph;
    }

    private static void register_modded_set(this RegionDataSO _regionData, ref  List<ListStruct<RoleSetsGraph>>  tier_up_sets, List<Roles> roles, string name, 
        RoleSetsGraph.SetsType type = RoleSetsGraph.SetsType.OFFICE | RoleSetsGraph.SetsType.DOCKS | RoleSetsGraph.SetsType.CASINO,
        string differenciated_lead_name="")
    {
        tier_up_sets.First().list.RemoveAll(_graph => _graph.getSetName() == name + " Set"&& _graph.getSetRoles().Count<roles.Count);

        if (tier_up_sets.First().list.Any(_graph => _graph.getSetName() == name + " Set")) 
            return;
		
        var region = _regionData.region;
        if ((region != Regions.OFFICE || (type & RoleSetsGraph.SetsType.OFFICE) == RoleSetsGraph.SetsType.NONE) &&
            (region != Regions.CASINO || (type & RoleSetsGraph.SetsType.CASINO) == RoleSetsGraph.SetsType.NONE) &&
            (region != Regions.DOCKS || (type & RoleSetsGraph.SetsType.DOCKS) == RoleSetsGraph.SetsType.NONE)) 
            return;
        
        tier_up_sets.First().list.Add(get_modded_set(roles,name,type,differenciated_lead_name));
        Debug.Log($"Prime suspect set {name} added to region {region}");
    }

    private static void SetSetSecretRoles(this RoleSetsGraph _graph, List<Roles> roles)
    {
        secrets[_graph.getSetName()]=roles;
    }
}
using System.Collections.Generic;
using System.Reflection;
using DMF_Lib;
using HarmonyLib;
using UnexpectedGuests.CustomRoles.Innocent;
using UnexpectedGuests.CustomRoles.Meddlers;
using UnexpectedGuests.CustomRoles.Traitors;
using UnexpectedGuests.CustomRoles.Underlings;

namespace UnexpectedGuests;

public class UnexpectedGuestsPlugin : IDuperyPlugin
{
    public ID PluginID { get; } = new("soytheproton", "UnexpectedGuests");

    public Version PluginVersion { get; } = new(1, 0, 2);

    public IDictionary<ID, DependencyData> PluginDependencies { get; } = new Dictionary<ID, DependencyData>();

    public string PluginName => "Unexpected Guests";

    public string Author => "soytheproton and CrypticAurora";

    public string Description => "A handful of new roles, sets, and more for Dupery! No AI used.";

    public void PreInit(PreInitCore core, string modPath)
    {
        modPath.RegisterSpriteFromName(Pessimist.ID, core);
        modPath.RegisterSpriteFromName(BlackCat.ID, core);
        modPath.RegisterSpriteFromName(Forger.ID, core);
        modPath.RegisterSpriteFromName(Gunsmith.ID, core);
        modPath.RegisterSpriteFromName(DeadRinger.ID, core);
        modPath.RegisterSpriteFromName(BigShot.ID, core);
        modPath.RegisterSpriteFromName(Trapper.ID, core);
        modPath.RegisterSpriteFromName(TrickOrTreater.ID, core);
        modPath.RegisterSpriteFromName(HeadHoncho.ID, core);
        modPath.RegisterSpriteFromName(GraveDigger.ID, core);
        modPath.RegisterSpriteFromName(Attorney.ID, core);
        modPath.RegisterSpriteFromName(Crook.ID, core);
        modPath.RegisterSpriteFromName(Solicitor.ID, core);
        modPath.RegisterSpriteFromName(Hiker.ID, core);
        modPath.RegisterSpriteFromName(ConspiracyTheorist.ID, core);
        modPath.RegisterSpriteFromName(Desperado.ID, core);
        modPath.RegisterSpriteFromName(Volcanist.ID, core);
        modPath.RegisterSpriteFromName(Lepidopterist.ID, core);
        modPath.RegisterSpriteFromName(Toxicologist.ID, core);
        modPath.RegisterSpriteFromName(Elder.ID, core);
        modPath.RegisterSpriteFromName(TrophyHunter.ID, core);
        modPath.RegisterSpriteFromName(GhillieSuit.ID, core);
    }

    public void Init(InitCore core)
    {
        Pessimist.roleValue = InitHelper.RegisterRole(core, Pessimist.ID, new PessimistRoleFactory(), RoleClassifications.MEDDLER, Regions.OFFICE);
        BlackCat.roleValue = InitHelper.RegisterRole(core, BlackCat.ID, new BlackCatRoleFactory(), RoleClassifications.INNOCENT, Regions.OFFICE);
        Forger.roleValue = InitHelper.RegisterRole(core, Forger.ID, new ForgerRoleFactory(), RoleClassifications.UNDERLING, Regions.OFFICE, Regions.DOCKS);
        Gunsmith.roleValue = InitHelper.RegisterRole(core, Gunsmith.ID, new GunsmithRoleFactory(), RoleClassifications.MEDDLER, Regions.OFFICE);
        DeadRinger.roleValue = InitHelper.RegisterRole(core, DeadRinger.ID, new DeadringerRoleFactory(), RoleClassifications.INNOCENT, Regions.OFFICE, Regions.CASINO);
        BigShot.roleValue = InitHelper.RegisterRole(core, BigShot.ID, new BigShotRoleFactory(), RoleClassifications.TRAITOR, Regions.OFFICE);
        Trapper.roleValue = InitHelper.RegisterRole(core, Trapper.ID, new TrapperRoleFactory(), RoleClassifications.UNDERLING, Regions.OFFICE);
        TrickOrTreater.roleValue = InitHelper.RegisterRole(core, TrickOrTreater.ID, new TrickOrTreaterRoleFactory(), RoleClassifications.INNOCENT, Regions.OFFICE);
        HeadHoncho.roleValue = InitHelper.RegisterRole(core, HeadHoncho.ID, new HeadHonchoRoleFactory(), RoleClassifications.TRAITOR);
        GraveDigger.roleValue = InitHelper.RegisterRole(core, GraveDigger.ID, new GraveDiggerRoleFactory(), RoleClassifications.INNOCENT, Regions.OFFICE);
        Attorney.roleValue = InitHelper.RegisterRole(core, Attorney.ID, new AttorneyRoleFactory(), RoleClassifications.INNOCENT, Regions.OFFICE);
        Crook.roleValue = InitHelper.RegisterRole(core, Crook.ID, new CrookRoleFactory(), RoleClassifications.UNDERLING, Regions.OFFICE, Regions.CASINO);
        Solicitor.roleValue = InitHelper.RegisterRole(core, Solicitor.ID, new SolicitorRoleFactory(), RoleClassifications.MEDDLER, Regions.OFFICE);
        Hiker.roleValue = InitHelper.RegisterRole(core, Hiker.ID, new HikerRoleFactory(), RoleClassifications.INNOCENT, Regions.OFFICE);
        ConspiracyTheorist.roleValue = InitHelper.RegisterRole(core, ConspiracyTheorist.ID, new ConspiracyTheoristRoleFactory(), RoleClassifications.MEDDLER, Regions.OFFICE, Regions.DOCKS);
        Desperado.roleValue = InitHelper.RegisterRole(core, Desperado.ID, new DesperadoRoleFactory(), RoleClassifications.UNDERLING, Regions.OFFICE);
        Volcanist.roleValue = InitHelper.RegisterRole(core, Volcanist.ID, new VolcanistRoleFactory(), RoleClassifications.TRAITOR, Regions.OFFICE, Regions.DOCKS);
        Lepidopterist.roleValue = InitHelper.RegisterRole(core, Lepidopterist.ID, new LepidopteristRoleFactory());
        Toxicologist.roleValue = InitHelper.RegisterRole(core, Toxicologist.ID, new ToxicologistRoleFactory(), RoleClassifications.INNOCENT, Regions.OFFICE);
        Elder.roleValue = InitHelper.RegisterRole(core, Elder.ID, new ElderRoleFactory(), RoleClassifications.MEDDLER, Regions.OFFICE);
        TrophyHunter.roleValue = InitHelper.RegisterRole(core, TrophyHunter.ID, new TrophyHunterRoleFactory(), RoleClassifications.TRAITOR, Regions.OFFICE);
        GhillieSuit.roleValue = InitHelper.RegisterRole(core, GhillieSuit.ID, new GhillieSuitRoleFactory(), RoleClassifications.UNDERLING);
        
        var harmony = new Harmony("soytheproton");
        harmony.PatchAll(Assembly.GetExecutingAssembly());
    }

    public void PostInit(PostInitCore core)
    {
    }
}

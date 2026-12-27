using System.Collections.Generic;
using System.IO;
using System.Linq;
using DMF_Lib;
using GRGLib.Maybe;
using UnityEngine;

namespace UnexpectedGuests;

public static class InitHelper
{
    private static readonly Dictionary<ID, bool> RegisteredImages = new();
    
    public static void RegisterSpriteFromName(this string modPath, ID id, PreInitCore core)
    {
        var text = Path.Combine(modPath, "..", "mod_images", id.Name + ".png");
        if (File.Exists(text))
        {
            core.RegisterImage(id, text);
            RegisteredImages[id] = true;
            return;
        }
        Debug.LogError("File does not exist : " + text + " (complete path : " + Path.GetFullPath(text) + ")");
    }

    public static Roles RegisterRole(InitCore core, ID id, IRoleDataFactory factory,
        RoleClassifications classification, params Regions[] regions)
    {
        return RegisterRole(core, id, factory, classification, false, regions.Contains(Regions.OFFICE), regions.Contains(Regions.CASINO), regions.Contains(Regions.DOCKS));
    }
    
    public static Roles RegisterRole(InitCore core, ID id, IRoleDataFactory factory, RoleClassifications classification = RoleClassifications.INNOCENT, bool generic = true, bool office = false, bool casino = false, bool docks = false)
    {
        var dictionary = new Dictionary<ID, int>();
        if (generic || office)
        {
            dictionary[BaseGameIDs.RegionClock] = 0;
        }
        if (generic || casino)
        {
            dictionary[BaseGameIDs.RegionCasino] = 0;
        }
        if (generic || docks)
        {
            dictionary[BaseGameIDs.RegionDocks] = 0;
        }
        if (generic)
        {
            dictionary[BaseGameIDs.RegionBackAlley] = 0;
        }
        if (RegisteredImages.GetValueOrDefault(id, false))
        {
            return core.RegisterRole(id, new RoleMetaData(id.maybe(), classification, factory, dictionary));
        }
        Debug.LogError($"Could not load image for role {id}!");
        return core.RegisterRole(id, new RoleMetaData(new Maybe<ID>(), classification, factory, dictionary));
    }
}
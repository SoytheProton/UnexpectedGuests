using System;
using System.Collections.Generic;
using System.Linq;
using DMF_Lib;
using GRGLib.Extensions.Random;
using GRGLib.Maybe;
using GRGLib.Serializable;
using Save;
using UnityEngine;
using Random = System.Random;

namespace UnexpectedGuests.CustomRoles.Innocent;

public class GraveDigger : UnexpectedGuestsRoleData
{
    public GraveDigger(Random _random) : base(_random) { }
    public GraveDigger(Random _random, RoleData _true_self) : base(_random, _true_self) { }
    public GraveDigger(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }
    public GraveDigger(
        RoleDataSave _save,
        Maybe<RoleInfoSave> _info,
        Maybe<RoleDataSave> _disguise,
        Random _random,
        Func<RoleDataSave, RoleData> _from_save
    ) : base(_save, _info, _disguise, _random, _from_save)
    {
        try
        {
            var list = _save.unique_data.fromStringCommaSeperate();
            killed_address = list[0];
            killer_address = list[1];
        }
        catch (Exception ex)
        {
            Debug.LogError($"Problem loading role {role}! ({_save.unique_data}) Error: {ex}");
            killer_address = killed_address = -1;
        }
    }
    
    public override string getUniqueSaveData() => new List<int>([killed_address, killer_address]).toStringCommaSeperated();
    
    private int killed_address = -1;
    private int killer_address = -1;
    
    
    public override Roles role => roleValue;
    public static Roles roleValue;
    public static ID ID { get; } = new("UnexpectedGuests", nameof(GraveDigger));
    
    protected override Alignments getStartingAlignment() => Alignments.GOOD;
    protected override RoleClassifications getStartingClassification() => RoleClassifications.INNOCENT;

    public override string english_description =>
        $"When a {Keywords.ROLE.toString()} {TextHelper.dies}, I will {Keywords.ANNOUNCE.toString()} the {Keywords.ADDRESS.toString()} of the killer.";

    public override List<(DescriptionType, string)> english_extra_descriptions =>
    [
        (DescriptionType.SPECIAL,
            $"If there is no {Keywords.ROLE.toString()} {Keywords.DEAD.toString()}, I will {Keywords.ANNOUNCE.toString()} \"{getBlankInfoEnglish()}\" even when I am {TextHelper.lyingOrTainted}."),
        (DescriptionType.LYING_OR_TAINTED,
            $"{TextHelper.whenIAmLyingOrTainted}, I pick a random incorrect {Keywords.ADDRESS.toString()} and {Keywords.ANNOUNCE.toString()} they are the killer. I will always correctly {Keywords.ANNOUNCE.toString()} who {"died".asKeyword(Keywords.DEAD)}."),
    ];

    public override RoleGenerationConstraints getGenerationConstraints() => new([new InPlayRequireRoleGC(KillingRolePatches.KILLER, 1, DisguiseConstraintType.NEVER_IGNORE), new LeadRequireGC(KillingRolePatches.KILLER)]);

    public override bool hasInfo => true;
    public override string generateInfoString(CaseSnapshot _snap)
    {
        if (killed_address == -1 || killer_address == -1)
            return checkTranslation(loc_no_info_key, getBlankInfoEnglish);
        var declaredKiller = killer_address;

        return getInfo(killed_address, declaredKiller);
    }
    private string getInfo(int _target, int _killer)
    {
        return checkTranslationWithReplace((Func<string>) (() => getInfoEnglish(_killer.ToString(), _target.ToString())), _killer.ToString, _target.ToString);
    }

    private string getInfoEnglish(string _data_1, string _data_2) => $"#{_data_1} killed #{_data_2}!";

    private string getBlankInfoEnglish() => "There be ghosts here...";
    private string loc_no_info_key => $"{role} [no_info]";
    
    
    protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onKillAction(
        Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board,
        CaseActionPayload _payload,
        int _murdered_address,
        Maybe<RoleData> _killer)
    {
        if (dead)
            return _board;
        killed_address = _murdered_address;
        killer_address = _killer.is_some ? _killer.value.getAddress() : -1;
        if(killer_address == -1)
            Debug.LogError("GRAVE DIGGER DID NOT FIND KILLER! What.");
        
        if(tainted || lying) 
        {
            var list = _board.getRolesInPlay().Values.Where(r => r.getAddress() != killer_address && r.getAddress() != _murdered_address && r.getAddress() != address && !r.getIsDead() && !r.getIsArrested()).ToList();
            if(list.Count == 0)
                list = _board.getRolesInPlay().Values.Where(r => r.getAddress() != killer_address).ToList();
            killer_address = list.getRandomElementFromList(random).getAddress();
        }
        resetInfo();
        return _board;
    }
    
    public override bool has_hover_focus => true;
    public override bool checkHoverFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent) => _occupent.is_a && (_occupent.maybe_a.value.getAddress() == killed_address || _occupent.maybe_a.value.getAddress() == killer_address);
}

public class GraveDiggerRoleFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new GraveDigger(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new GraveDigger(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }

    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new GraveDigger(_save, new Maybe<RoleInfoSave>(), new Maybe<RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new GraveDigger(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}

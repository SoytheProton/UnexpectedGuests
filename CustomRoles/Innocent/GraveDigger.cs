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
            target_addresses = list.ToArray();
        }
        catch (Exception ex)
        {
            Debug.LogError($"Problem loading role {role}! ({_save.unique_data}) Error: {ex}");
            target_addresses = [];
        }
    }
    
    public override string getUniqueSaveData() => new List<int>(target_addresses).toStringCommaSeperated();
    
    private int[] target_addresses = new int[3];
    
    public override Roles role => roleValue;
    public static Roles roleValue;
    public static ID ID { get; } = new("UnexpectedGuests", nameof(GraveDigger));
    
    protected override Alignments getStartingAlignment() => Alignments.GOOD;
    protected override RoleClassifications getStartingClassification() => RoleClassifications.INNOCENT;

    public override string english_description =>
        $"When a {Keywords.ROLE.toString()} {TextHelper.dies}, I will {Keywords.ANNOUNCE.toString()} the {TextHelper.addresses} of {2} {TextHelper.roles}, one of which is the killer's.";

    public override List<(DescriptionType, string)> english_extra_descriptions =>
    [
        (DescriptionType.SPECIAL,
            $"If there is no {Keywords.ROLE.toString()} {Keywords.DEAD.toString()}, I will {Keywords.ANNOUNCE.toString()} \"{getBlankInfoEnglish()}\" even when I am {TextHelper.lyingOrTainted}."),
        (DescriptionType.LYING_OR_TAINTED,
            $"{TextHelper.whenIAmLyingOrTainted}, I will {Keywords.ANNOUNCE.toString()} {2} random incorrect {TextHelper.addresses}. I will always correctly {Keywords.ANNOUNCE.toString()} who {"died".asKeyword(Keywords.DEAD)}."),
    ];

    public override RoleGenerationConstraints getGenerationConstraints() => new([new InPlayRequireRoleGC(KillingRolePatches.KILLER, 1, DisguiseConstraintType.NEVER_IGNORE), new LeadRequireGC(KillingRolePatches.KILLER)]);

    public override bool hasInfo => true;
    public override string generateInfoString(CaseSnapshot _snap)
    {
        if (target_addresses.Any(i => i <= 0))
            return checkTranslation(loc_no_info_key, getBlankInfoEnglish);
        var victim = target_addresses[0];
        List<int> killers = [target_addresses[1], target_addresses[2]];
        killers.Sort();

        return getInfo(killers[0], killers[1], victim);
    }
    private string getInfo(int _target, int _target2, int _killed)
    {
        return checkTranslationWithReplace((Func<string>) (() => getInfoEnglish(_target.ToString(), _target2.ToString(), _killed.ToString())), _target.ToString, _target2.ToString, _killed.ToString);
    }

    private string getInfoEnglish(string _data_1, string _data_2, string _data_3) => $"#{_data_1} or #{_data_2} killed #{_data_3}!";

    private string getBlankInfoEnglish() => "There be ghosts here...";
    private string loc_no_info_key => $"{role} [no_info]";
    
    
    protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onKillAction(
        Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board,
        CaseActionPayload _payload,
        int _murdered_address,
        Maybe<RoleData> _killer)
    {
        if (dead || target_addresses[0] == _murdered_address)
            return _board;
        target_addresses[0] = _murdered_address;

        var killerAddress = _killer.is_some ? _killer.value.getAddress() : -1;
        if(killerAddress == -1)
            Debug.LogError("GRAVE DIGGER DID NOT FIND KILLER! What.");
        
        var list = _board.getRolesInPlay().Values.Where(r => r.getAddress() != killerAddress && r.getAddress() != address && (!r.getIsDead() || r.getAddress() == _murdered_address) && !r.getIsArrested()).ToList();
        if(list.Count <= 1)
            list = _board.getRolesInPlay().Values.Where(r => r.getAddress() != killerAddress).ToList();
        
        var rand = list.getRandomElementFromList(random);
        target_addresses[1] = rand.getAddress();
        
        if(tainted || lying) 
        {
            list.Remove(rand);
            rand = list.getRandomElementFromList(random);
            target_addresses[2] = rand.getAddress();
        }
        else
        {
            target_addresses[2] = killerAddress;
        }
        resetInfo();
        return _board;
    }
    
    public override bool has_hover_focus => true;
    public override bool checkHoverFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent) => _occupent.is_a && target_addresses.Contains(_occupent.maybe_a.value.getAddress());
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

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

public class Hiker : UnexpectedGuestsRoleData
{
    public Hiker(Random _random) : base(_random) { }
    public Hiker(Random _random, RoleData _true_self) : base(_random, _true_self) { }
    public Hiker(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }
    public Hiker(
        RoleDataSave _save,
        Maybe<RoleInfoSave> _info,
        Maybe<RoleDataSave> _disguise,
        Random _random,
        Func<RoleDataSave, RoleData> _from_save
    ) : base(_save, _info, _disguise, _random, _from_save)
    {
        _hiked = RoleHelper.tryLoadSingleValueFromUniqueData(role, _save);
    }
    private int _hiked = -1;   
    public override string getUniqueSaveData() => _hiked.ToString();
    
    public override Roles role => roleValue;
    public static Roles roleValue;
    public static ID ID { get; } = new("UnexpectedGuests", nameof(Hiker));
    
    protected override Alignments getStartingAlignment() => Alignments.GOOD;
    protected override RoleClassifications getStartingClassification() => RoleClassifications.INNOCENT;

    public override string english_description =>
        $"{TextHelper.whenInvestigatedIAnnounce} an {TextHelper.goodRole}'s {Keywords.ADDRESS.toString()} that an {TextHelper.evilRole} is {Keywords.CARDINALLY_ADJACENT.toString()} to.";

    public override List<(DescriptionType, string)> english_extra_descriptions =>
    [
        (DescriptionType.SPECIAL,
            $"If I cannot find any roles, I will {Keywords.ANNOUNCE.toString()} \"{getNoInfoEnglish()}\"."),
        (DescriptionType.LYING_OR_TAINTED,
            $"{TextHelper.whenIAmLyingOrTainted}, I will {Keywords.ANNOUNCE.toString()} a {TextHelper.evilRole}'s {Keywords.ADDRESS.toString()} that a {TextHelper.goodRole} is {Keywords.CARDINALLY_ADJACENT.toString()} to."),
    ];

    public override bool hasInfo => true;

    public override string generateInfoString(CaseSnapshot _snap)
    {
        var list = _snap.board.getRolesInPlay().Values.ToList();
        Alignments alignmentCheck;
        if (lying || tainted)
        {
            list = list.Where(r => r.getVisualAlignment() == Alignments.GOOD).ToList();
            alignmentCheck = Alignments.EVIL;
        }
        else
        {
            list = list.Where(r => r.getVisualAlignment() == Alignments.EVIL).ToList();
            alignmentCheck = Alignments.GOOD;
        }
        var targets = new List<RoleData>();
        foreach (var roleData in list)
        {
            targets.AddRange(_snap.board.getAdjacentRolesFromGridPos(roleData.getBoardPosition(), case_ref.board_size).Where(r => r.getVisualAlignment() == alignmentCheck && r.getAddress() != address));
        }

        if (targets.Count == 0)
            return checkTranslation(loc_no_info_key, getNoInfoEnglish);
        var data = targets.getRandomElementFromList(random).getAddress();
        _hiked = data;
        return checkTranslationWithData(getEnglishGood, data);
    }
    
    public override bool has_hover_focus => _hiked != -1;
    public override bool checkHoverFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent) => _occupent.is_a && _occupent.maybe_a.value.getAddress() == _hiked;


    private string getEnglishGood(string _data) => $"I hiked with #{_data}.";
    private string getNoInfoEnglish() => "Nobody wanted to hike.";
    
    private string loc_no_info_key => $"{role} [no_info]";
}

public class HikerRoleFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new Hiker(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new Hiker(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }

    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new Hiker(_save, new Maybe<RoleInfoSave>(), new Maybe<RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new Hiker(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}
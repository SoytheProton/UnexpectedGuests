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

public class Lepidopterist : UnexpectedGuestsRoleData
{
    public Lepidopterist(Random _random) : base(_random) { }
    public Lepidopterist(Random _random, RoleData _true_self) : base(_random, _true_self) { }
    public Lepidopterist(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }
    public Lepidopterist(
        RoleDataSave _save,
        Maybe<RoleInfoSave> _info,
        Maybe<RoleDataSave> _disguise,
        Random _random,
        Func<RoleDataSave, RoleData> _from_save
    ) : base(_save, _info, _disguise, _random, _from_save)
    {
        target_address = RoleHelper.tryLoadSingleValueFromUniqueData(role, _save);
    }
    private int target_address = -1;   
    public override string getUniqueSaveData() => target_address.ToString();
    
    public override Roles role => roleValue;
    public static Roles roleValue;
    public static ID ID { get; } = new("UnexpectedGuests", nameof(Lepidopterist));
    
    protected override Alignments getStartingAlignment() => Alignments.GOOD;
    protected override RoleClassifications getStartingClassification() => RoleClassifications.INNOCENT;

    public override string english_description =>
        $"{TextHelper.whenInvestigatedIAnnounce} a {TextHelper.surroundingNeighbour}'s {Keywords.ADDRESS.toString()} that is {TextHelper.lyingOrTainted}.";

    public override List<(DescriptionType, string)> english_extra_descriptions =>
    [
        (DescriptionType.LYING_OR_TAINTED,
            $"{TextHelper.whenIAmLyingOrTainted}, I will {Keywords.ANNOUNCE.toString()} a {TextHelper.surroundingNeighbour}'s {Keywords.ADDRESS.toString()} that is not {TextHelper.lyingOrTainted}."),
        (DescriptionType.SPECIAL,
            $"If I cannot find any roles satisfying these conditions, I will {Keywords.ANNOUNCE.toString()} \"{getNoInfoEnglish()}\".")
    ];
    
    public override RoleGenerationConstraints getGenerationConstraints() => new(new PositionRoleGC(GCPosition.SURROUNDING, DisguiseConstraintType.NEVER_IGNORE));

    public override bool hasInfo => true;

    public override string generateInfoString(CaseSnapshot _snap)
    {
        var surrounding = _snap.board.getSurroundingRolesFromGridPos(board_position, case_ref.board_size);

        if (lying || tainted)
            surrounding = surrounding.Where(r => !r.getIsLyingOrTainted()).ToList();
        else
            surrounding = surrounding.Where(r => r.getIsLyingOrTainted()).ToList();

        if (surrounding.Count == 0)
            return checkTranslation(loc_no_info_key, getNoInfoEnglish);
        var data = surrounding.getRandomElementFromList(random).getAddress();
        target_address = data;
        return checkTranslationWithData(getEnglishInfo, data);
    }
    
    public override bool has_hover_focus => target_address != -1;
    public override bool checkHoverFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent) => _occupent.is_a && _occupent.maybe_a.value.getAddress() == target_address;
    
    private string getEnglishInfo(string _data) => $"The butterflies flew to #{_data}!";
    private string getNoInfoEnglish() => "The butterflies are all here!";
    
    private string loc_no_info_key => $"{role} [no_info]";
}

public class LepidopteristRoleFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new Lepidopterist(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new Lepidopterist(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }

    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new Lepidopterist(_save, new Maybe<RoleInfoSave>(), new Maybe<RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new Lepidopterist(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}
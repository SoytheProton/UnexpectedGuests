using System;
using System.Collections.Generic;
using DMF_Lib;
using GRGLib.Maybe;
using GRGLib.Serializable;
using Save;
using UnityEngine;
using Random = System.Random;

namespace UnexpectedGuests.CustomRoles.Innocent;

public class Attorney : UnexpectedGuestsRoleData, IChangeReputation
{
    public Attorney(Random _random) : base(_random) { }
    public Attorney(Random _random, RoleData _true_self) : base(_random, _true_self) { }
    public Attorney(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }
    public Attorney(
        RoleDataSave _save,
        Maybe<RoleInfoSave> _info,
        Maybe<RoleDataSave> _disguise,
        Random _random,
        Func<RoleDataSave, RoleData> _from_save
    ) : base(_save, _info, _disguise, _random, _from_save)
    {
        try
        {
            hasTriggered = int.Parse(_save.unique_data) > 0;
        }
        catch (Exception ex)
        {
            Debug.LogError($"Problem loading role {role}! ({_save.unique_data}) Error: {ex}");
            hasTriggered = false;
        }
    }
    
    public override string getUniqueSaveData() => hasTriggered ? "1" : "0";

    private bool hasTriggered;
    
    public override Roles role => roleValue;
    public static Roles roleValue;
    public static ID ID { get; } = new("UnexpectedGuests", nameof(Attorney));
    
    protected override Alignments getStartingAlignment() => Alignments.GOOD;
    protected override RoleClassifications getStartingClassification() => RoleClassifications.INNOCENT;

    public override string english_description =>
        $"{TextHelper.whenInvestigated}, the next time you would lose {Keywords.REPUTATION.toString()}, I will {Keywords.ANNOUNCE.toString()} \"{getSuccessInfoEnglish()}\" and you will not lose reputation.";

    public override List<(DescriptionType, string)> english_extra_descriptions =>
    [
        (DescriptionType.SPECIAL,
            $"When I am {TextHelper.deadOrArrested}, I will not cover for you."),
        (DescriptionType.SPECIAL,
            $"If there are multiple {Keywords.TRUTHFUL.toString()} {"Attorneys".asKeyword(role)}, only one will cover for you at a time."),
        (DescriptionType.LYING_OR_TAINTED,
            $"{TextHelper.whenIAmLyingOrTainted}, you will still lose reputation and I will {Keywords.ANNOUNCE.toString()} \"{getFailInfoEnglish()}\"."),
    ];

    public override bool hasInfo => hasTriggered;

    public override string generateInfoString(CaseSnapshot _snap)
    {
        if (!hasTriggered)
        {
            Debug.LogError("ATTORNEY TRYING TO GIVE INFO BEFORE TRIGGERING!");
            return "";
        }
        return lying || tainted ? checkTranslation(loc_bad_info_key, (Func<string>)getFailInfoEnglish) : checkTranslation(loc_good_info_key, (Func<string>)getSuccessInfoEnglish);
    }

    private string getSuccessInfoEnglish() => "I defended you!";
    private string getFailInfoEnglish() => "I lost the case!";

    public int checkReputationChange(
        Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board,
        CaseActionPayload _payload,
        int _rep_change)
    {
        if (_rep_change >= 0 || dead || arrested || !investigated || hasTriggered)
            return _rep_change;
        
        hasTriggered = true;
        resetInfo();
        return lying || tainted ? _rep_change : 0;
    }
    
    private string loc_good_info_key => $"{this.role} [good_info]";
    private string loc_bad_info_key => $"{this.role} [bad_info]";
}

public class AttorneyRoleFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new Attorney(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new Attorney(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }

    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new Attorney(_save, new Maybe<RoleInfoSave>(), new Maybe<RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new Attorney(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}
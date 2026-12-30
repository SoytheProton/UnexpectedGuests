using System;
using System.Collections.Generic;
using System.Linq;
using DMF_Lib;
using GRGLib.Maybe;
using GRGLib.Serializable;
using Save;
using UnityEngine;
using Random = System.Random;

namespace UnexpectedGuests.CustomRoles.Meddlers;

public class Elder : UnexpectedGuestsRoleData, IAmClockRole
{
    public Elder(Random _random) : base(_random) { }
    public Elder(Random _random, RoleData _true_self) : base(_random, _true_self) { }
    public Elder(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }
    public Elder(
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
            investigated_at = list[0];
            triggered = list[1].intToBool();
        }
        catch (Exception ex)
        {
            Debug.LogError($"Problem loading role {role}! ({_save.unique_data}) Error: {ex}");
            investigated_at = -1;
            triggered = false;
        }
    }
    private int investigated_at = -1;
    private int hour_trigger = 8;
    private int bad_hour_trigger = 4;
    private bool triggered;
    public override string getUniqueSaveData() => $"{investigated_at},{triggered.boolToInt()}";

    public static Roles roleValue;
    public override Roles role => roleValue;
    public static ID ID { get; } = new("UnexpectedGuests", nameof(Elder));
    
    protected override Alignments getStartingAlignment() => Alignments.GOOD;
    protected override RoleClassifications getStartingClassification() => RoleClassifications.MEDDLER;
    
    
    public override string english_description => $"When you {Keywords.INVESTIGATE.toString()} me, I do not come out for another {hour_trigger} hours.";
    
    public override List<(DescriptionType, string)> english_extra_descriptions =>
    [
        (DescriptionType.SPECIAL, $"{TextHelper.whenInvestigatedIAnnounce} \"{getInfo()}\"."),
        (DescriptionType.LYING_OR_TAINTED, $"When I am {TextHelper.lying} or {TextHelper.tainted}, I come out after {bad_hour_trigger} hours instead.")
    ];

    public override RoleGenerationConstraints getGenerationConstraints() => new(RoleGenerationMarkers.HIDES);
    
    public override bool hasInfo => true;
    public override string generateInfoString(CaseSnapshot _snap) => checkTranslation(getInfo);
    private string getInfo() => "What was that sonnyboy?!";

    public override string getTruthString() => (investigated_at != -1 ? $"{TextHelper.blockedOneLocalised(investigated_at)}" + "\n" : "") + base.getTruthString();
    
    protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onInvestigationAction(
        Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board,
        CaseActionPayload _payload,
        int _investigated_address)
    {
        if (_investigated_address != address || investigated_at != -1)
            return _board;
        if (_payload is ClockCaseActionPayload clockLoad)
            investigated_at = clockLoad.hour_passed;
        else
            Debug.LogError("ELDER INVESTIGATED IN NON-CLOCK CASE!");
        return _board;
    }
    
    public override bool canBeInvestigated(
        Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board)
    {
        return triggered && base.canBeInvestigated(_board);
    }

    public Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onTimePassed(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, int _rep, int _new_time)
    {
        if (investigated_at == -1 || arrested || dead)
            return _board;
        if (_new_time >= investigated_at + (tainted || lying ? bad_hour_trigger : hour_trigger) + 2)
        {
            triggered = true;
            setInvestigatedOuter();
        }
        return _board;
    }
}

public class ElderRoleFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new Elder(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new Elder(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }

    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new Elder(_save, new Maybe<RoleInfoSave>(), new Maybe<RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new Elder(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}

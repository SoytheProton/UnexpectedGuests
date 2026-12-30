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

namespace UnexpectedGuests.CustomRoles.Meddlers;

public class Toxicologist : UnexpectedGuestsRoleData, IAmClockRole
{
    public Toxicologist(Random _random) : base(_random) { }
    public Toxicologist(Random _random, RoleData _true_self) : base(_random, _true_self) { }
    public Toxicologist(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }
    public Toxicologist(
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
            _poisoned = list[1];
            triggered = list[2].intToBool();
        }
        catch (Exception ex)
        {
            Debug.LogError($"Problem loading role {role}! ({_save.unique_data}) Error: {ex}");
            investigated_at = -1;
            _poisoned = -1;
            triggered = false;
        }
    }
    private int _poisoned = -1;   
    private int investigated_at = -1;
    private int hour_trigger = 18;
    private bool triggered;
    public override string getUniqueSaveData() => $"{investigated_at},{_poisoned},{triggered}";

    public static Roles roleValue;
    public override Roles role => roleValue;
    public static ID ID { get; } = new("UnexpectedGuests", nameof(Toxicologist));
    
    protected override Alignments getStartingAlignment() => Alignments.GOOD;
    protected override RoleClassifications getStartingClassification() => RoleClassifications.INNOCENT;
    
    
    public override string english_description => $"I poison a random {TextHelper.aliveAndNotArrested} {RoleClassifications.UNDERLING.toString()}. After the {hour_trigger}th hour, they {TextHelper.die}.\nStarts {TextHelper.investigated}.";
    
    public override List<(DescriptionType, string)> english_extra_descriptions =>
    [
        (DescriptionType.SPECIAL, $"I will still {Keywords.KILL.toString()} when I am {TextHelper.deadOrArrested}."),
        (DescriptionType.SPECIAL, $"If I cannot find any {TextHelper.underlings} to poison, I will {Keywords.ANNOUNCE.toString()} \"{getEnglishNoInfo()}\"."),
        (DescriptionType.LYING_OR_TAINTED, $"{TextHelper.whenIAmLyingOrTainted}, I will poison a random {RoleClassifications.INNOCENT.toString()} instead.")
    ];

    public override bool hasInfo => _poisoned == -2 || triggered;

    public override string generateInfoString(CaseSnapshot _snap)
    {
        if (triggered && _poisoned != -1)
        {
            return checkTranslationWithData(loc_default_info_key, getEnglishInfoString, _poisoned);
        }
        if (_poisoned != -2)
        {
            Debug.LogError("TOXICOLOGIST TRYING TO GENERATE INFO WHEN POISON DIDN'T FAIL");
            return "";
        }
        return checkTranslation(loc_no_info_key, getEnglishNoInfo);
    }
    
    private string getEnglishInfoString(string _data) => $"#{_data} was poisoned by me.";
    
    private string getEnglishNoInfo() => "There was nobody to poison.";
    private string loc_no_info_key => $"{role} [no_info]";
    
    public override bool has_truth_hover_focus => _poisoned != -1;
    public override bool checkEndHoverTruthFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent) => _occupent.is_a && _occupent.maybe_a.value.getAddress() == _poisoned;

    public override string getTruthString() => (_poisoned != -1 ? checkTranslationWithData(loc_default_truth_key, getEnglishTruthString, _poisoned) + "\n" : "") + base.getTruthString();

    private string getEnglishTruthString(string _data) => $"I poisoned #{_data}.";
    
    /*protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onInvestigationAction(
        Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board,
        CaseActionPayload _payload,
        int _investigated_address)  
    {
        if (_investigated_address != address || _poisoned > -1 || investigated_at != -1)
            return _board;
        
        if (_payload is ClockCaseActionPayload clockLoad)
            investigated_at = clockLoad.hour_passed;
        else
        {
            Debug.LogError("TOXICOLOGIST INVESTIGATED IN NON-CLOCK CASE!");
            return _board;
        }

        var roles = _board.getRolesInPlay().Values.Where(r => !r.getIsDead() && !r.getIsArrested()).ToList();
        if (lying || tainted)
            roles = roles.Where(r => r.getVisualClassification() == RoleClassifications.INNOCENT).ToList();
        else 
            roles = roles.Where(r => r.getVisualClassification() == RoleClassifications.UNDERLING).ToList();
        
        if (roles.Count == 0)
        {
            _poisoned = -2;
            return _board;
        }
        
        _poisoned = roles.getRandomElementFromList(random).getAddress();
        return _board;
    }*/
    
    protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onRoundStartAction(
        Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board,
        CaseActionPayload _payload,
        List<RoleData> _suspects)
    {
        setInvestigatedOuter();
        if (_payload is ClockCaseActionPayload clockLoad)
            investigated_at = clockLoad.hour_passed;
        else
        {
            Debug.LogError("TOXICOLOGIST INVESTIGATED IN NON-CLOCK CASE!");
            return _board;
        }
        
        var roles = _board.getRolesInPlay().Values.Where(r => !r.getIsDead() && !r.getIsArrested()).ToList();
        if (lying || tainted)
            roles = roles.Where(r => r.getVisualClassification() == RoleClassifications.INNOCENT).ToList();
        else 
            roles = roles.Where(r => r.getVisualClassification() == RoleClassifications.UNDERLING).ToList();
        
        if (roles.Count == 0)
        {
            _poisoned = -2;
            return _board;
        }
        
        _poisoned = roles.getRandomElementFromList(random).getAddress();
        return _board;
    }

    public Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onTimePassed(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, int _rep, int _new_time)
    {
        if (investigated_at == -1 || _poisoned <= -1 || arrested || dead)
            return _board;
        if (_new_time >= investigated_at + hour_trigger)
        {
            triggered = true;
            case_ref.killAddress(_poisoned, this);
        }
        return _board;
    }
}

public class ToxicologistRoleFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new Toxicologist(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new Toxicologist(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }

    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new Toxicologist(_save, new Maybe<RoleInfoSave>(), new Maybe<RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new Toxicologist(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}

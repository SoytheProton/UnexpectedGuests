using System;
using System.Collections.Generic;
using DMF_Lib;
using GRGLib.Maybe;
using GRGLib.Serializable;
using Save;
using UnityEngine;
using Random = System.Random;

namespace UnexpectedGuests.CustomRoles.Innocent;

public class TrickOrTreater : UnexpectedGuestsRoleData, IHaveRoleAbility, IAmClockRole
{
    public TrickOrTreater(Random _random) : base(_random) { }
    public TrickOrTreater(Random _random, RoleData _true_self) : base(_random, _true_self) { }
    public TrickOrTreater(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }
    public TrickOrTreater(
        RoleDataSave _save,
        Maybe<RoleInfoSave> _info,
        Maybe<RoleDataSave> _disguise,
        Random _random,
        Func<RoleDataSave, RoleData> _from_save
    ) : base(_save, _info, _disguise, _random, _from_save)
    {
        target_address = RoleHelper.tryLoadSingleValueFromUniqueData(role, _save);
    }
    private int hour_trigger = 12;
    private bool triggered;
    
    private int target_address = -1;
    public override Roles role => roleValue;
    public static Roles roleValue;
    public static ID ID { get; } = new("UnexpectedGuests", nameof(TrickOrTreater));

    public override string english_name => "Trick-or-Treater";

    protected override Alignments getStartingAlignment() => Alignments.GOOD;
    protected override RoleClassifications getStartingClassification() => RoleClassifications.INNOCENT;
    
    
    public override string english_description => $"{Keywords.ABILITY.toStringCap()}: Pick an {Keywords.ALIVE.toString()} {Keywords.UNINVESTIGATED.toString()} {Keywords.ROLE.toString()}. If they are {Alignments.GOOD.toString()}, I will {Keywords.ANNOUNCE.toString()} \"{getEnglishGood("")}\". Otherwise, I will {Keywords.ANNOUNCE.toString()} \"{getEnglishEvil("")}\".\nAfter the {hour_trigger}th hour, I {Keywords.INVESTIGATE.toString()} myself and {Keywords.ANNOUNCE.toString()} \"{getEnglishInvestigation()}\".";
    
    public override List<(DescriptionType, string)> english_extra_descriptions =>
    [
        (DescriptionType.LYING_OR_TAINTED, $"{TextHelper.whenIAmLyingOrTainted}, I will always {Keywords.ANNOUNCE.toString()} the message opposite of its actual {Keywords.ALIGNMENT.toString()}. I will always {Keywords.INVESTIGATE.toString()} myself after the {hour_trigger}th hour.")
    ];
    
    public override bool hasInfo => target_address != -1 || triggered;
    public override string generateInfoString(CaseSnapshot _snap)
    {
        if (target_address == -1)
        {
            if (triggered)
                return checkTranslation(loc_investigate_key, getEnglishInvestigation);
            Debug.LogError($"Trying to get info before choice has been made! {role}!");
            return "";
        }

        var alignment = _snap.board.getRolesInPlay()[target_address].getVisualAlignment() == Alignments.GOOD;
        if (lying || tainted)
            alignment = !alignment;
        return getInfo(target_address, alignment);
    }
    
    private string getInfo(int _target, bool isGood) => isGood ? checkTranslationWithData(loc_good_info_key, getEnglishGood, _target) : checkTranslationWithData(loc_bad_info_key, getEnglishEvil, _target);
    private string getEnglishGood(string _data) => $"#{_data} gave me candy!";
    private string getEnglishEvil(string _data) => $"#{_data} was too scary!";
    private string getEnglishInvestigation() => "Trick or Treat!";
    
    private string loc_good_info_key => $"{role} [info_good]";
    private string loc_bad_info_key => $"{role} [info_bad]";
    private string loc_investigate_key => $"{role} [investigate]";
    
    protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onAbilityUsedAction(
        Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board,
        CaseActionPayload _payload,
        int _ability_user_address,
        List<int> _target_addresses)
    {
        if (_ability_user_address == address)
            target_address = _target_addresses[0];
        return _board;
    }
    
    public bool abilityExhausted => ability_exhausted;
    public int numberTargets => 1;
    
    public string getAbilityPrompt() => checkTranslation(loc_default_ability_prompt_key, GetAbilityPromptEnglish);
    private string GetAbilityPromptEnglish() => $"Select one {Keywords.ALIVE.toString()} {Keywords.UNINVESTIGATED.toString()} {Keywords.ROLE.toString()}.";
    
    public bool validateTarget(RoleData _roll_candidate)
    {
        return _roll_candidate.getAddress() != address && !_roll_candidate.getIsDead() && !_roll_candidate.getIsInvestigated();
    }

    public bool allowSelfTarget => false;
    
    public Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onTimePassed(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, int _rep, int _new_time)
    {
        if (_new_time >= hour_trigger && !triggered && !arrested && !dead && !investigated)
        {
            triggered = true;
            setInvestigatedOuter();
        }
        return _board;
    }
}

public class TrickOrTreaterRoleFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new TrickOrTreater(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new TrickOrTreater(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }

    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new TrickOrTreater(_save, new Maybe<RoleInfoSave>(), new Maybe<RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new TrickOrTreater(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}

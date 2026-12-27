using System;
using System.Collections.Generic;
using DMF_Lib;
using GRGLib.Maybe;
using GRGLib.Serializable;
using Save;
using UnityEngine;
using Random = System.Random;

namespace UnexpectedGuests.CustomRoles.Innocent;

public class TrickOrTreater : UnexpectedGuestsRoleData, IHaveRoleAbility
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
    
    private int target_address = -1;
    public override Roles role => roleValue;
    public static Roles roleValue;
    public static ID ID { get; } = new("UnexpectedGuests", nameof(TrickOrTreater));

    public override string english_name => "Trick-or-Treater";

    protected override Alignments getStartingAlignment() => Alignments.GOOD;
    protected override RoleClassifications getStartingClassification() => RoleClassifications.INNOCENT;
    
    
    public override string english_description => $"{Keywords.ABILITY.toStringCap()}: Pick an {Keywords.ALIVE.toString()} {Keywords.UNINVESTIGATED.toString()} {Keywords.ROLE.toString()}. If they are {Alignments.GOOD.toString()}, I will {Keywords.ANNOUNCE.toString()} \"{getEnglishGood("")}\". Otherwise, I will {Keywords.ANNOUNCE.toString()} \"{getEnglishEvil("")}\".";
    
    public override List<(DescriptionType, string)> english_extra_descriptions =>
    [
        (DescriptionType.LYING_OR_TAINTED, $"{TextHelper.whenIAmLyingOrTainted}, I will always {Keywords.ANNOUNCE.toString()} the message opposite of its actual {Keywords.ALIGNMENT.toString()}.")
    ];
    
    public override RoleGenerationConstraints getGenerationConstraints() => new(RoleGenerationMarkers.HAS_ABILITY, new InPlayRequireRoleGC(RoleGenerationMarkers.INVESTIGATION_BLOCKER, 2, DisguiseConstraintType.NEVER_IGNORE));
    
    public override bool hasInfo => target_address != -1;
    public override string generateInfoString(CaseSnapshot _snap)
    {
        if (target_address == -1)
        {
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
    
    private string loc_good_info_key => $"{role} [info_good]";
    private string loc_bad_info_key => $"{role} [info_bad]";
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

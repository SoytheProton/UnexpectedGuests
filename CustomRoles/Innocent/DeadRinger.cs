using System;
using System.Collections.Generic;
using DMF_Lib;
using GRGLib.Maybe;
using GRGLib.Serializable;
using Save;
using UnityEngine;
using Random = System.Random;

namespace UnexpectedGuests.CustomRoles.Innocent;

public class DeadRinger : UnexpectedGuestsRoleData, IHaveRoleAbility
{
    public DeadRinger(Random _random) : base(_random) { }
    public DeadRinger(Random _random, RoleData _true_self) : base(_random, _true_self) { }
    public DeadRinger(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }
    public DeadRinger(
        RoleDataSave _save,
        Maybe<RoleInfoSave> _info,
        Maybe<RoleDataSave> _disguise,
        Random _random,
        Func<RoleDataSave, RoleData> _from_save
    ) : base(_save, _info, _disguise, _random, _from_save)
    {
    }
    
    private int target_address = -1;
    private bool override_has_info;
    
    public override Roles role => roleValue;
    public static Roles roleValue;
    public static ID ID { get; } = new("UnexpectedGuests", nameof(DeadRinger));
    
    protected override Alignments getStartingAlignment() => Alignments.GOOD;
    protected override RoleClassifications getStartingClassification() => RoleClassifications.INNOCENT;
    
    
    public override string english_description => $"{Keywords.ABILITY.toStringCap()}: Pick a {Keywords.DEAD.toString()} {Keywords.ROLE.toString()}.\nIf the selected {Keywords.ROLE.toString()} is {TextHelper.lyingOrTainted} or their {Keywords.APPEARANCE.toString()} is {Alignments.EVIL.toString()}, I {Keywords.ANNOUNCE.toString()} \"{GetInfoEnglish()}\", otherwise I {Keywords.PRETEND.toString()} to be their {Keywords.APPEARANCE.toString()}.";
    
    public override List<(DescriptionType, string)> english_extra_descriptions =>
    [
        (DescriptionType.LYING_OR_TAINTED, $"{TextHelper.whenIAmLyingOrTainted} I always {Keywords.ANNOUNCE.toString()} \"{GetInfoEnglish()}\"")
    ];
    
    public override RoleGenerationConstraints getGenerationConstraints() => new(RoleGenerationMarkers.HAS_ABILITY, [
        new AvoidSuspectRoleGC(Roles.ACCOUNTANT, Roles.SCRAMBLER),
        new InPlayRequireRoleGC(KillingRolePatches.KILLER, 1, DisguiseConstraintType.NEVER_IGNORE), 
        new LeadRequireGC(KillingRolePatches.KILLER)
    ]);
    
    public override bool hasInfo => override_has_info;
    public override string generateInfoString(CaseSnapshot _snap) => checkTranslation(GetInfoEnglish);
    private string GetInfoEnglish() => "I don't understand...";
    
    protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onAbilityUsedAction(
        Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board,
        CaseActionPayload _payload,
        int _ability_user_address,
        List<int> _target_addresses)
    {
        if (_ability_user_address != address || disguise.is_some) 
            return _board;
        target_address = _target_addresses[0];
        var roleData = _board.getRolesInPlay()[target_address];
        if (has_bad_info || roleData.getIsLying() || roleData.getIsTainted() || (roleData.getDisguise().is_some && roleData.getDisguise().value.getVisualAlignment() == Alignments.EVIL))
        {
            override_has_info = true;
            return _board;
        }
        overrideWithNewDisguise(roleData.getVisualRole().role, _set_true_self: true);
        return _board;
    }
    
    public bool abilityExhausted => ability_exhausted;
    public int numberTargets => 1;
    
    public string getAbilityPrompt() => checkTranslation(loc_default_ability_prompt_key, GetAbilityPromptEnglish);
    private string GetAbilityPromptEnglish() => $"Select one {Keywords.DEAD.toString()} {Keywords.ROLE.toString()}.";
    
    public bool validateTarget(RoleData _roll_candidate)
    {
        return _roll_candidate.getAddress() != address && _roll_candidate.getIsDead();
    }

    public bool allowSelfTarget => false;
}

public class DeadringerRoleFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new DeadRinger(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new DeadRinger(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }

    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new DeadRinger(_save, new Maybe<RoleInfoSave>(), new Maybe<RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new DeadRinger(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}

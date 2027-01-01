using System;
using System.Collections.Generic;
using DMF_Lib;
using GRGLib.Maybe;
using GRGLib.Serializable;
using HarmonyLib;
using Save;
using UnityEngine;
using Visual;
using Random = System.Random;

namespace UnexpectedGuests.CustomRoles.Underlings;

public class Desperado : UnexpectedGuestsRoleData, IHaveRoleAbility
{
    public Desperado(Random _random) : base(_random) { }
    public Desperado(Random _random, RoleData _true_self) : base(_random, _true_self) { }
    public Desperado(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }
    public Desperado(
        RoleDataSave _save,
        Maybe<RoleInfoSave> _info,
        Maybe<RoleDataSave> _disguise,
        Random _random,
        Func<RoleDataSave, RoleData> _from_save
    ) : base(_save, _info, _disguise, _random, _from_save)
    {
        target_address = RoleHelper.tryLoadSingleValueFromUniqueData(role, _save);
    }

    public Maybe<AbilityVisualManager> _manager = new();
    public bool InForceMode;
    private int target_address = -1;
    
    private const int RepLoss = 2;
    
    public override Roles role => roleValue;
    public static Roles roleValue;
    public static ID ID { get; } = new("UnexpectedGuests", nameof(Desperado));

    protected override Alignments getStartingAlignment() => Alignments.EVIL;
    protected override RoleClassifications getStartingClassification() => RoleClassifications.UNDERLING;
    
    
    public override string english_description => $"{Keywords.ABILITY.toStringCap()}: Pick an {Keywords.ALIVE.toString()} {Keywords.UNARRESTED.toString()} {Keywords.ROLE.toString()}. I {Keywords.KILL.toString()} them. If they were {Alignments.GOOD.toString()}, you lose {RepLoss} {Keywords.REPUTATION.toString()}.\nWhen {TextHelper.arrested}, I force you to use my {Keywords.ABILITY.toString()}. {TextHelper.iLieAndPretendSuspected}.";
    
    public override List<(DescriptionType, string)> english_extra_descriptions =>
    [
        (DescriptionType.SPECIAL, $"When I am {TextHelper.tainted}, I do not force you to use my {Keywords.ABILITY.toString()} and my {Keywords.ABILITY.toString()} does nothing.")
    ];
    
    protected override DisguiseCharacteristics generateDisguiseCharacteristics(Case _case_ref) => CaseHelper.getGoodDisguise(DisguiseTarget.SUSPECTED);
    public override RoleGenerationConstraints getGenerationConstraints() => new([new ClassificationRatioGC(RoleClassifications.UNDERLING, 2), new AvoidSuspectRoleGC(Roles.ACCOUNTANT, Roles.SCRAMBLER)]);
    
    protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onAbilityUsedAction(
        Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board,
        CaseActionPayload _payload,
        int _ability_user_address,
        List<int> _target_addresses)
    {
        if (tainted || _ability_user_address != address || disguise.is_some)
            return _board;
        target_address = _target_addresses[0];
        
        var role = _board.getRolesInPlay()[target_address];
        if (role.getVisualAlignment() == Alignments.GOOD)
        {
            switch (_payload)
            {
                case ClockCaseActionPayload caseActionPayload1 when case_ref is ClockCase caseRef1:
                    caseRef1.setReputationExternally(caseActionPayload1.reputation - RepLoss);
                    break;
                case DocksCaseActionPayload caseActionPayload2 when case_ref is DocksCase caseRef2:
                    caseRef2.setReputationExternally(caseActionPayload2.reputation - RepLoss);
                    break;
                default:
                    Debug.LogError("Desperado found in a case with no valid payload/case type");
                    break;
            }
        }
        case_ref.killAddress(target_address, this);
        ability_exhausted = true;
        return _board;
    }
    
    protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onArrestAction(
        Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board,
        CaseActionPayload _payload,
        int _arrested_address)
    {
        if (tainted || _arrested_address != address)
            return _board;
        
        if (!_manager.is_some)
        {
            Debug.LogError("DESPERADO CANNOT ACCESS VISUAL MANAGER! Patch failed!");
            return _board;
        }
        
        setDisguise(new Maybe<RoleData>());
        if (abilityExhausted)
            ability_exhausted = false;

        if (case_ref.checkForSolvedCase())
            return _board;

        InForceMode = true;
        var manager = _manager.value;
        var board_manager = AccessTools.FieldRefAccess<AbilityVisualManager, BoardVisualManager>(manager, "board_manager");
        var ability =
            AccessTools.FieldRefAccess<BoardVisualManager, Action<int, List<int>>>(board_manager,
                "ability");
        manager.attemptRoleAbility(this, address, delegate(List<int> _t)
        {
            ability(address, _t);
        }, delegate
        {
        }, delegate
        {
        });
        return _board;
    }
    
    public bool abilityExhausted => ability_exhausted;
    public int numberTargets => 1;
    
    public string getAbilityPrompt() => checkTranslation(loc_default_ability_prompt_key, GetAbilityPromptEnglish);
    private string GetAbilityPromptEnglish() => $"Select one {Keywords.ALIVE.toString()} {Keywords.UNARRESTED.toString()} {Keywords.ROLE.toString()}.";
    
    public bool validateTarget(RoleData _roll_candidate) => !_roll_candidate.getIsDead() && !_roll_candidate.getIsArrested();

    public bool allowSelfTarget => true;
    
    public override bool has_truth_hover_focus => target_address != -1;
    public override bool checkEndHoverTruthFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent) => _occupent.is_a && _occupent.maybe_a.value.getAddress() == target_address;
    public override string getTruthString() => (target_address != -1 ? $"{TextHelper.killedOneLocalised(target_address)}" + "\n" : "") + base.getTruthString();
}

public class DesperadoRoleFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new Desperado(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new Desperado(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }

    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new Desperado(_save, new Maybe<RoleInfoSave>(), new Maybe<RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new Desperado(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}

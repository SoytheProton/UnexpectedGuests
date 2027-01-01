using System;
using System.Collections.Generic;
using System.Linq;
using DMF_Lib;
using GRGLib.Extensions.Collections;
using GRGLib.Maybe;
using GRGLib.Serializable;
using Save;
using UnityEngine;
using Random = System.Random;

namespace UnexpectedGuests.CustomRoles.Traitors;

public class TrophyHunter : UnexpectedGuestsRoleData, IAmClockRole
{
    public TrophyHunter(Random _random) : base(_random) { }
    public TrophyHunter(Random _random, RoleData _true_self) : base(_random, _true_self) { }
    public TrophyHunter(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }
    public TrophyHunter(
        RoleDataSave _save,
        Maybe<RoleInfoSave> _info,
        Maybe<RoleDataSave> _disguise,
        Random _random,
        Func<RoleDataSave, RoleData> _from_save
    ) : base(_save, _info, _disguise, _random, _from_save)
    {
        try
        {
            _killed = _save.unique_data.fromStringCommaSeperate();
        }
        catch (Exception ex)
        {
            Debug.LogError($"Problem loading role {role}! ({_save.unique_data}) Error: {ex}");
            _killed = [];
        }
    }
    
    private int hour_trigger = 10;
    private bool triggered;
    
    private readonly List<int> _killed = [];
    public override string getUniqueSaveData() => _killed.toStringCommaSeperated();
    
    public override Roles role => roleValue;
    public static Roles roleValue;
    public static ID ID { get; } = new("UnexpectedGuests", nameof(TrophyHunter));

    protected override Alignments getStartingAlignment() => Alignments.EVIL;
    protected override RoleClassifications getStartingClassification() => RoleClassifications.TRAITOR;
    
    public override string english_description => $"After the {hour_trigger}th hour if I am not {Keywords.DEAD.toString()} or {TextHelper.arrested}, I {Keywords.KILL.toString()} all {TextHelper.investigated} {TextHelper.roles}.\n{TextHelper.iLieAndPretendNotInPlay}.";
    
    protected override DisguiseCharacteristics generateDisguiseCharacteristics(Case _case_ref) => CaseHelper.getGoodDisguise(DisguiseTarget.NOT_IN_PLAY);
    public override RoleGenerationConstraints getGenerationConstraints() => new(KillingRolePatches.KILLER);
    
    public override bool has_truth_hover_focus => _killed.Count > 0;
    public override bool checkEndHoverTruthFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent) => _occupent.is_a && _killed.Contains(_occupent.maybe_a.value.getAddress());

    public override string getTruthString() => (_killed.Count > 0 ? TextHelper.killedManyLocalised(_killed) + "\n" : "") + base.getTruthString();

    public Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onTimePassed(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, int _rep, int _new_time)
    {
        if (_new_time >= hour_trigger && !triggered && !arrested && !dead && !tainted)
        {
            triggered = true;
            var roles = _board.getRolesInPlay().Values.Where(r => r.getIsInvestigated()).ToList();
            foreach (var killed in roles.Select(r => r.getAddress()))
            {
                case_ref.killAddress(killed, this);
                _killed.add(killed);
            }
        }
        return _board;
    }
}

public class TrophyHunterRoleFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new TrophyHunter(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new TrophyHunter(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }

    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new TrophyHunter(_save, new Maybe<RoleInfoSave>(), new Maybe<RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new TrophyHunter(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}

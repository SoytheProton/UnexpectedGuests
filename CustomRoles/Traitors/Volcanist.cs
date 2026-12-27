using System;
using System.Collections.Generic;
using System.Linq;
using DMF_Lib;
using GRGLib.Maybe;
using GRGLib.Serializable;
using Save;
using UnityEngine;
using Random = System.Random;

namespace UnexpectedGuests.CustomRoles.Traitors;

public class Volcanist : UnexpectedGuestsRoleData
{
    public Volcanist(Random _random) : base(_random) { }
    public Volcanist(Random _random, RoleData _true_self) : base(_random, _true_self) { }
    public Volcanist(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }
    public Volcanist(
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
    
    private readonly List<int> _killed = [];
    public override string getUniqueSaveData() => _killed.toStringCommaSeperated();
    
    public override Roles role => roleValue;
    public static Roles roleValue;
    public static ID ID { get; } = new("UnexpectedGuests", nameof(Volcanist));

    protected override Alignments getStartingAlignment() => Alignments.EVIL;
    protected override RoleClassifications getStartingClassification() => RoleClassifications.TRAITOR;
    
    public override string english_description => $"I {Keywords.KILL.toString()} all {TextHelper.adjacentNeighbours} of any {Keywords.ROLE.toString()} you try to {Keywords.ARREST.toString()}. {TextHelper.iLieAndPretendNotInPlay}.";
    
    public override List<(DescriptionType, string)> english_extra_descriptions =>
    [
        (DescriptionType.SPECIAL, $"When I am {TextHelper.arrested}, {Keywords.DEAD.toString()}, or {TextHelper.tainted}, I do not {Keywords.KILL.toString()}.")
    ];
    
    protected override DisguiseCharacteristics generateDisguiseCharacteristics(Case _case_ref) => CaseHelper.getGoodDisguise(DisguiseTarget.NOT_IN_PLAY);
    public override RoleGenerationConstraints getGenerationConstraints() => new(KillingRolePatches.KILLER);
    
    public override bool has_truth_hover_focus => _killed.Count > 0;
    public override bool checkEndHoverTruthFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent) => _occupent.is_a && _killed.Contains(_occupent.maybe_a.value.getAddress());

    public override string getTruthString() => (_killed.Count > 0 ? TextHelper.killedManyLocalised(_killed) + "\n" : "") + base.getTruthString();
    
    protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onArrestAction(
        Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board,
        CaseActionPayload _payload,
        int _arrested_address)
    {
        if (tainted || (dead || arrested) && !case_ref.hasMarkerQuirk(CaseQuirks.HAUNTED))
            return _board;
        var roles = _board.getAdjacentRolesFromGridPos(_board.getRolesInPlay()[_arrested_address].getBoardPosition(), case_ref.board_size).Where(r => !r.getIsDead());
        foreach (var var in roles.Select(r => r.getAddress()))
        {
            case_ref.killAddress(var, this);
            _killed.Add(var);
        }
        return _board;
    }
}

public class VolcanistRoleFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new Volcanist(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new Volcanist(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }

    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new Volcanist(_save, new Maybe<RoleInfoSave>(), new Maybe<RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new Volcanist(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}

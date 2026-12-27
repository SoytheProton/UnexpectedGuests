using System;
using System.Collections.Generic;
using DMF_Lib;
using GRGLib.Maybe;
using GRGLib.Serializable;
using Save;
using UnityEngine;
using Random = System.Random;

namespace UnexpectedGuests.CustomRoles.Meddlers;

public class Pessimist : UnexpectedGuestsRoleData
{
    public Pessimist(Random _random) : base(_random) { }
    public Pessimist(Random _random, RoleData _true_self) : base(_random, _true_self) { }
    public Pessimist(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }
    public Pessimist(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, Random _random, Func<RoleDataSave, RoleData> _from_save) : base(_save, _info, _disguise, _random, _from_save) { }


    public static Roles roleValue;
    public override Roles role => roleValue;
    public static ID ID { get; } = new("UnexpectedGuests", nameof(Pessimist));
    
    protected override Alignments getStartingAlignment() => Alignments.GOOD;
    protected override RoleClassifications getStartingClassification() => RoleClassifications.MEDDLER;
    
    public override string english_description => $"{TextHelper.whenInvestigated}, I {Keywords.KILL.toString()} myself. I {Keywords.PRETEND.toString()} to be an {RoleClassifications.INNOCENT.toString()} {TextHelper.notInPlayRole}.";
    
    public override List<(DescriptionType, string)> english_extra_descriptions => [(DescriptionType.LYING_OR_TAINTED, TextHelper.whenIAmTainted + ", I do not change my behaviour.")];

    protected override DisguiseCharacteristics generateDisguiseCharacteristics(Case _case_ref) => CaseHelper.getInnocentDisguise(DisguiseTarget.NOT_IN_PLAY);
    
    public override RoleGenerationConstraints getGenerationConstraints() => new(new SuspectRequireRoleGC(KillingRolePatches.KILLER));

    private Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> doPessimism(
        Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board)
    {
        _board = case_ref.killAddress(address, this).board;
        return _board;
    }
    
    protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onInvestigationAction(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CaseActionPayload _payload, int _investigated_address)
    {
        return _investigated_address == address ? doPessimism(_board) : base.onInvestigationAction(_board, _payload, _investigated_address);
    }
    
    protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onRoundStartAfterDisguiseAction(
        Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board,
        CaseActionPayload _payload,
        List<RoleData> _suspects)
    {
        return disguise.value.getIsInvestigated() ? doPessimism(_board) : base.onRoundStartAfterDisguiseAction(_board, _payload, _suspects);
    }
}

public class PessimistRoleFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new Pessimist(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new Pessimist(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }

    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new Pessimist(_save, new Maybe<RoleInfoSave>(), new Maybe<RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new Pessimist(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}

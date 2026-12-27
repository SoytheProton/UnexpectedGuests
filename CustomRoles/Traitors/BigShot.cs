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

public class BigShot : UnexpectedGuestsRoleData
{
    public BigShot(Random _random) : base(_random) { }
    public BigShot(Random _random, RoleData _true_self) : base(_random, _true_self) { }
    public BigShot(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }
    public BigShot(
        RoleDataSave _save,
        Maybe<RoleInfoSave> _info,
        Maybe<RoleDataSave> _disguise,
        Random _random,
        Func<RoleDataSave, RoleData> _from_save
    ) : base(_save, _info, _disguise, _random, _from_save)
    {
    }
    
    public override Roles role => roleValue;
    public static Roles roleValue;
    public static ID ID { get; } = new("UnexpectedGuests", nameof(BigShot));

    protected override Alignments getStartingAlignment() => Alignments.EVIL;
    protected override RoleClassifications getStartingClassification() => RoleClassifications.TRAITOR;
    
    public override string english_description => $"I obscure anyone else not {Keywords.CARDINALLY_ADJACENT.toString()} to the {LocationTypes.CLOCK_TOWER.toString()}. I add a {LocationTypes.CLOCK_TOWER.toString()} on the {Keywords.BOARD.toString()} when I am {Keywords.SUSPECTED.toString()}.\nStarts {TextHelper.investigated}.";
    
    public override List<(DescriptionType, string)> english_extra_descriptions =>
    [
        (DescriptionType.SPECIAL, $"I do not {Keywords.LIE.toString()} or {Keywords.PRETEND.toString()}."),
        (DescriptionType.SPECIAL, $"I do not {TextHelper.unobscure} any roles, even when I am {TextHelper.deadOrArrested}.")
    ];

    public override RoleGenerationConstraints getGenerationConstraints() => new(RoleGenerationMarkers.OBSCURES, new SuspectLocationGC(LocationTypes.CLOCK_TOWER));

    protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onRoundStartAction(
        Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board,
        CaseActionPayload _payload,
        List<RoleData> _suspects)
    {
        setInvestigatedOuter();
        if (tainted)
            return _board;
        var clockTower = _board.getLocationsInPlay()[LocationTypes.CLOCK_TOWER].getBoardPosition();
        var roles = _board.getRolesInPlay().Values;
        foreach (var roleData in roles.Where(r => !r.getBoardPosition().isAdjacent(clockTower) && r.getBoardPosition() != board_position))
        {
            roleData.setObscured(true);
        }

        return base.onRoundStartAction(_board, _payload, _suspects);
    }
    
    protected override bool isLiar() => false;
}

public class BigShotRoleFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new BigShot(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new BigShot(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }

    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new BigShot(_save, new Maybe<RoleInfoSave>(), new Maybe<RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new BigShot(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}

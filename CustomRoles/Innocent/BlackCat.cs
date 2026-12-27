using System;
using System.Collections.Generic;
using System.Linq;
using DMF_Lib;
using GRGLib.Maybe;
using GRGLib.Serializable;
using Save;
using UnityEngine;
using Random = System.Random;

namespace UnexpectedGuests.CustomRoles.Innocent;

public class BlackCat : UnexpectedGuestsRoleData
{
    public BlackCat(Random _random) : base(_random) { }
    public BlackCat(Random _random, RoleData _true_self) : base(_random, _true_self) { }
    public BlackCat(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }
    public BlackCat(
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
    public static ID ID { get; } = new("UnexpectedGuests", nameof(BlackCat));
    
    protected override Alignments getStartingAlignment() => Alignments.GOOD;
    protected override RoleClassifications getStartingClassification() => RoleClassifications.INNOCENT;

    public override string english_description =>
        $"While there is an {TextHelper.aliveAndNotArrested} {RoleClassifications.UNDERLING.toString()} {Keywords.SURROUNDING.toString()} me, I hiss. Otherwise, I purr.";

    public override List<(DescriptionType, string)> english_extra_descriptions =>
    [
        (DescriptionType.LYING_OR_TAINTED,
            $"{TextHelper.whenIAmLyingOrTainted}, I will purr if there is an {TextHelper.aliveAndNotArrested} {RoleClassifications.UNDERLING.toString()} {Keywords.SURROUNDING.toString()} me and hiss otherwise."),
    ];

    // public override RoleGenerationConstraints getGenerationConstraints() => new(new BlackCatGC());

    public override bool hasInfo => true;
    public override string generateInfoString(CaseSnapshot _snap)
    {
        var anyUnderlings = _snap.board.getSurroundingRolesFromGridPos(board_position, case_ref.board_size)
            .Any(r => r.getVisualClassification() == RoleClassifications.UNDERLING && !r.getIsDead() && !r.getIsArrested());
        bool isHissing;
        if ((!anyUnderlings && (tainted || lying)) || (anyUnderlings && !tainted && !lying))
            isHissing = true;
        else 
            isHissing = false;
        return checkTranslation(GetInfoEnglish(isHissing).ToString);
    }
    private string GetInfoEnglish(bool hasEvil) => hasEvil ? "*HISS!!!*" : "*purr*";
    
    protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onArrestAction(
        Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board,
        CaseActionPayload _payload,
        int _arrested_address)
    {
        if (dead)
            return _board;
        resetInfo();
        return base.onArrestAction(_board, _payload, _arrested_address);
    }

    protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onKillAction(
        Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board,
        CaseActionPayload _payload,
        int _murdered_address,
        Maybe<RoleData> _killer)
    {
        if (dead)
            return _board;
        resetInfo();
        return base.onKillAction(_board, _payload, _murdered_address, _killer);
    }
    
    public override bool has_hover_focus => true;
    public override bool checkHoverFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent) => _occupent.is_a && board_position.getSurroundingPositions().Contains(_position);
}

public class BlackCatRoleFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new BlackCat(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new BlackCat(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }

    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new BlackCat(_save, new Maybe<RoleInfoSave>(), new Maybe<RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new BlackCat(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}

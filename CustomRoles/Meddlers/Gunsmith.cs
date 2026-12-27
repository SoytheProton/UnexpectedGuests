using System;
using System.Collections.Generic;
using DMF_Lib;
using GRGLib.Maybe;
using GRGLib.Serializable;
using Save;
using UnityEngine;
using Random = System.Random;

namespace UnexpectedGuests.CustomRoles.Meddlers;

public class Gunsmith : UnexpectedGuestsRoleData
{
    public Gunsmith(Random _random) : base(_random) { }
    public Gunsmith(Random _random, RoleData _true_self) : base(_random, _true_self) { }
    public Gunsmith(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }
    public Gunsmith(
        RoleDataSave _save,
        Maybe<RoleInfoSave> _info,
        Maybe<RoleDataSave> _disguise,
        Random _random,
        Func<RoleDataSave, RoleData> _from_save
    ) : base(_save, _info, _disguise, _random, _from_save)
    {
        _killed = RoleHelper.tryLoadSingleValueFromUniqueData(role, _save);
    }
    private int _killed = -1;   
    public override string getUniqueSaveData() => _killed.ToString();

    public static Roles roleValue;
    public override Roles role => roleValue;
    public static ID ID { get; } = new("UnexpectedGuests", nameof(Gunsmith));
    
    protected override Alignments getStartingAlignment() => Alignments.GOOD;
    protected override RoleClassifications getStartingClassification() => RoleClassifications.MEDDLER;
    
    
    public override string english_description => $"{TextHelper.whenInvestigated}, I {Keywords.KILL.toString()} the next {Keywords.ROLE.toString()} you {Keywords.INVESTIGATE.toString()} that is {TextHelper.lyingOrTainted}. I {Keywords.PRETEND.toString()} to be a {Keywords.SUSPECTED.toString()} {Alignments.GOOD.toString()} {Keywords.ROLE.toString()}.";
    
    public override List<(DescriptionType, string)> english_extra_descriptions =>
    [
        (DescriptionType.SPECIAL, $"When I am {TextHelper.deadOrArrested}, I do not {Keywords.KILL.toString()}."),
        (DescriptionType.LYING_OR_TAINTED, $"When I am {TextHelper.tainted}, I {Keywords.KILL.toString()} the next {Keywords.ROLE.toString()} you {Keywords.INVESTIGATE.toString()} that is {Keywords.TRUTHFUL.toString()}.")
    ];
    
    protected override DisguiseCharacteristics generateDisguiseCharacteristics(Case _case_ref) => CaseHelper.getGoodDisguise(DisguiseTarget.SUSPECTED);
    public override RoleGenerationConstraints getGenerationConstraints() => new(KillingRolePatches.KILLER);

    public override bool hasInfo => false;
    public override string generateInfoString(CaseSnapshot _snap) => "";
    
    public override bool has_truth_hover_focus => _killed != -1;
    public override bool checkEndHoverTruthFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent) => _occupent.is_a && _occupent.maybe_a.value.getAddress() == _killed;

    public override string getTruthString() => (_killed != -1 ? $"{TextHelper.killedOneLocalised(_killed)}" + "\n" : "") + base.getTruthString();
    
    protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onInvestigationAction(
        Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board,
        CaseActionPayload _payload,
        int _investigated_address)  
    {
        if (!investigated || _investigated_address == address || _killed != -1 || dead || arrested)
            return _board;
        var data = _board.getRolesInPlay()[_investigated_address];
        if ((data.getIsLyingOrTainted() && getIsLyingOrTainted()) || (!data.getIsLyingOrTainted() && !getIsLyingOrTainted()))
            return _board;
        _killed = _investigated_address;
        case_ref.killAddress(_investigated_address, this.maybe<RoleData>());
        return _board;
    }
}

public class GunsmithRoleFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new Gunsmith(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new Gunsmith(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }

    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new Gunsmith(_save, new Maybe<RoleInfoSave>(), new Maybe<RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new Gunsmith(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}

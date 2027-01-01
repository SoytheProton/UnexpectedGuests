using System;
using System.Collections.Generic;
using System.Linq;
using DMF_Lib;
using GRGLib.Extensions;
using GRGLib.Extensions.Random;
using GRGLib.Maybe;
using GRGLib.Serializable;
using Save;
using UnityEngine;
using Random = System.Random;

namespace UnexpectedGuests.CustomRoles.Underlings;

public class Trapper : UnexpectedGuestsRoleData
{
    public Trapper(Random _random) : base(_random) { }
    public Trapper(Random _random, RoleData _true_self) : base(_random, _true_self) { }
    public Trapper(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }
    public Trapper(
        RoleDataSave _save,
        Maybe<RoleInfoSave> _info,
        Maybe<RoleDataSave> _disguise,
        Random _random,
        Func<RoleDataSave, RoleData> _from_save
    ) : base(_save, _info, _disguise, _random, _from_save)
    {
        try
        {
            _trapped = _save.unique_data.fromStringCommaSeperate();
        }
        catch (Exception ex)
        {
            Debug.LogError($"Problem loading role {role}! ({_save.unique_data}) Error: {ex}");
            _trapped = [];
        }
    }
    
    private static int _trapLimit = 2;
    private static int _defaultTrapChance = 50;
    private readonly List<int> _trapped = [];
    public override string getUniqueSaveData() => _trapped.toStringCommaSeperated();
    
    public override Roles role => roleValue;
    public static Roles roleValue;
    public static ID ID { get; } = new("UnexpectedGuests", nameof(Trapper));

    protected override Alignments getStartingAlignment() => Alignments.EVIL;
    protected override RoleClassifications getStartingClassification() => RoleClassifications.UNDERLING;
    
    public override string english_description => $"I randomly trap {1} to {_trapLimit} {TextHelper.innocentRoles} that are {Keywords.SURROUNDING.toString()} me. When they are {TextHelper.investigated}, I {Keywords.KILL.toString()} them. {TextHelper.iLieAndPretendSuspected}.";
    
    public override List<(DescriptionType, string)> english_extra_descriptions =>
    [
        (DescriptionType.SPECIAL, $"I {Keywords.KILL.toString()} {TextHelper.roles} that start {TextHelper.investigated}."),
        (DescriptionType.SPECIAL, $"When I am {TextHelper.arrested}, {Keywords.DEAD.toString()}, or {TextHelper.tainted}, I do not {Keywords.KILL.toString()}.")
    ];
    
    protected override DisguiseCharacteristics generateDisguiseCharacteristics(Case _case_ref) => CaseHelper.getGoodDisguise(DisguiseTarget.SUSPECTED);
    
    public override RoleGenerationConstraints getGenerationConstraints() => new(KillingRolePatches.KILLER,new PositionRoleGC(RoleClassifications.INNOCENT, GCPosition.SURROUNDING, DisguiseConstraintType.ALWAYS_IGNORE));
    
    public override bool has_truth_hover_focus => _trapped.Count > 0;
    public override bool checkEndHoverTruthFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent) => _occupent.is_a && _trapped.Contains(_occupent.maybe_a.value.getAddress());
    
    public override string getTruthString() => (_trapped.Count > 0 ? checkTranslationWithData(getEnglishTruthString, CaseHelper.getSimpleMultiAddress(_trapped)) + "\n" : "") + base.getTruthString();

    private string getEnglishTruthString(string _data) => $"I trapped {_data}.";
    
    protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onRoundStartAction(
        Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board,
        CaseActionPayload _payload,
        List<RoleData> _suspects)
    {
        if (tainted)
            return _board;
        var list = _board.getSurroundingRolesFromGridPos(board_position, case_ref.board_size).Where(_r => _r.getVisualClassification().equalToAny(RoleClassifications.INNOCENT)).ToList();
        if (list.Count == 0)
        {
            Debug.LogError($"{role} could not find a valid role to trap.");
            return _board;
        }

        for (var i = 0; i < _trapLimit; i++)
        {
            var rand = list.getRandomElementFromList(random);
            _trapped.Add(rand.getAddress());
            if (rand.getIsInvestigated())
                case_ref.killAddress(rand.getAddress(), this);
            list.Remove(rand);
            if(list.Count == 0 || random.Next(0, 100) >= _defaultTrapChance)
                break;
        }
        
        return base.onRoundStartAction(_board, _payload, _suspects);
    }

    protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onInvestigationAction(
        Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CaseActionPayload _payload,
        int _investigated_address)
    {
        if (tainted || arrested || dead || _trapped.Count == 0 || !_trapped.Contains(_investigated_address))
            return _board;
        _board = case_ref.killAddress(_investigated_address, this).board;
        return base.onInvestigationAction(_board, _payload, _investigated_address);
    }
}

public class TrapperRoleFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new Trapper(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new Trapper(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }

    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new Trapper(_save, new Maybe<RoleInfoSave>(), new Maybe<RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new Trapper(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}

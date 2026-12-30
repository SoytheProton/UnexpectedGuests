using System;
using System.Collections.Generic;
using System.Linq;
using DMF_Lib;
using GRGLib.Extensions.Random;
using GRGLib.Maybe;
using GRGLib.Serializable;
using Save;
using UnityEngine;
using Random = System.Random;

namespace UnexpectedGuests.CustomRoles.Underlings;

public class Crook : UnexpectedGuestsRoleData
{
    public Crook(Random _random) : base(_random) { }
    public Crook(Random _random, RoleData _true_self) : base(_random, _true_self) { }
    public Crook(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }
    public Crook(
        RoleDataSave _save,
        Maybe<RoleInfoSave> _info,
        Maybe<RoleDataSave> _disguise,
        Random _random,
        Func<RoleDataSave, RoleData> _from_save
    ) : base(_save, _info, _disguise, _random, _from_save)
    {
        try
        {
            _converted = _save.unique_data.fromStringCommaSeperate();
        }
        catch (Exception ex)
        {
            Debug.LogError($"Problem loading role {role}! ({_save.unique_data}) Error: {ex}");
            _converted = [];
        }
    }
    
    private readonly List<int> _converted = [];
    public override string getUniqueSaveData() => _converted.toStringCommaSeperated();
    
    public override Roles role => roleValue;
    public static Roles roleValue;
    public static ID ID { get; } = new("UnexpectedGuests", nameof(Crook));

    protected override Alignments getStartingAlignment() => Alignments.EVIL;
    protected override RoleClassifications getStartingClassification() => RoleClassifications.UNDERLING;
    
    public override string english_description => $"When I am {TextHelper.arrested}, I turn an {Keywords.CARDINALLY_ADJACENT.toString()} {TextHelper.innocentRole} {Alignments.EVIL.toString()}. {TextHelper.iLieAndPretendSuspected}.";
    
    public override List<(DescriptionType, string)> english_extra_descriptions =>
    [        
        (DescriptionType.SPECIAL, $"I will always be {Keywords.CARDINALLY_ADJACENT.toString()} to at least 1 {TextHelper.innocentRole}."),
        (DescriptionType.SPECIAL, $"I cannot convert {Keywords.DEAD.toString()} or {TextHelper.arrested} {TextHelper.roles}."),
        (DescriptionType.SPECIAL, $"When I am {TextHelper.killed} or {TextHelper.tainted}, I cannot convert.")
    ];
    
    protected override DisguiseCharacteristics generateDisguiseCharacteristics(Case _case_ref) => CaseHelper.getGoodDisguise(DisguiseTarget.SUSPECTED);
    
    public override RoleGenerationConstraints getGenerationConstraints() => new(new PositionRoleGC(RoleClassifications.INNOCENT, GCPosition.ADJACENT, DisguiseConstraintType.ALWAYS_IGNORE));
    
    public override bool has_truth_hover_focus => _converted.Count > 0;
    public override bool checkEndHoverTruthFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent) => _occupent.is_a && _converted.Contains(_occupent.maybe_a.value.getAddress());

    public override string getTruthString() => (_converted.Count > 0 ? checkTranslationWithData(getEnglishTruthString, CaseHelper.getSimpleMultiAddress(_converted)) + "\n" : "") + base.getTruthString();

    private string getEnglishTruthString(string _data) => $"I made {_data} evil.";
    
    protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onArrestAction(
        Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board,
        CaseActionPayload _payload,
        int _arrested_address)
    {
        if (tainted || dead || _arrested_address != address)
            return _board;

        var potentialConverts = _board.getAdjacentRolesFromGridPos(board_position, case_ref.board_size).Where(r =>
            r.getVisualClassification() == RoleClassifications.INNOCENT && r.getVisualAlignment() == Alignments.GOOD &&
            !r.getIsArrested() && !r.getIsDead()).ToList();

        if (potentialConverts.Count == 0)
            return _board;
        var data = potentialConverts.getRandomElementFromList(random);
        data.setAlignment(Alignments.EVIL);
        _converted.Add(data.getAddress());
        return _board;
    }
}

public class CrookRoleFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new Crook(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new Crook(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }

    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new Crook(_save, new Maybe<RoleInfoSave>(), new Maybe<RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new Crook(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}

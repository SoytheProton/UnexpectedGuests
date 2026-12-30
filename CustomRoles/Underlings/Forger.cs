using System;
using System.Collections.Generic;
using DMF_Lib;
using GRGLib.Maybe;
using GRGLib.Serializable;
using Save;
using UnityEngine;
using Random = System.Random;

namespace UnexpectedGuests.CustomRoles.Underlings;

public class Forger : UnexpectedGuestsRoleData
{
    public Forger(Random _random) : base(_random) { }
    public Forger(Random _random, RoleData _true_self) : base(_random, _true_self) { }
    public Forger(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }
    public Forger(
        RoleDataSave _save,
        Maybe<RoleInfoSave> _info,
        Maybe<RoleDataSave> _disguise,
        Random _random,
        Func<RoleDataSave, RoleData> _from_save
    ) : base(_save, _info, _disguise, _random, _from_save)
    {
        try
        {
            _forged = _save.unique_data.fromStringCommaSeperate();
        }
        catch (Exception ex)
        {
            Debug.LogError($"Problem loading role {role}! ({_save.unique_data}) Error: {ex}");
            _forged = [];
        }
    }
    
    private static int _defaultForgeChance = 50;
    private readonly List<int> _forged = [];
    public override string getUniqueSaveData() => _forged.toStringCommaSeperated();
    
    public override Roles role => roleValue;
    public static Roles roleValue;
    public static ID ID { get; } = new("UnexpectedGuests", nameof(Forger));

    protected override Alignments getStartingAlignment() => Alignments.EVIL;
    protected override RoleClassifications getStartingClassification() => RoleClassifications.UNDERLING;
    
    public override string english_description => $"I might {Keywords.REVEAL.toString()} any {Keywords.ROLE.toString()} you {Keywords.ARREST.toString()} as a {role.toString()}. {TextHelper.iLieAndPretendSuspected}.";
    
    public override List<(DescriptionType, string)> english_extra_descriptions =>
    [
        (DescriptionType.SPECIAL, $"When I am {TextHelper.arrested}, {Keywords.DEAD.toString()}, or {TextHelper.tainted}, I do not forge.")
    ];
    
    protected override DisguiseCharacteristics generateDisguiseCharacteristics(Case _case_ref) => CaseHelper.getGoodDisguise(DisguiseTarget.SUSPECTED);
    public override RoleGenerationConstraints getGenerationConstraints() => new(new ClassificationRatioGC(RoleClassifications.UNDERLING, 2));
    
    public override bool has_truth_hover_focus => _forged.Count > 0;
    public override bool checkEndHoverTruthFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent) => _occupent.is_a && _forged.Contains(_occupent.maybe_a.value.getAddress());

    public override string getTruthString() => (_forged.Count > 0 ? checkTranslationWithData(getEnglishTruthString, CaseHelper.getSimpleMultiAddress(_forged)) + "\n" : "") + base.getTruthString();

    private string getEnglishTruthString(string _data) => $"I forged {_data}.";
    
    protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onArrestAction(
        Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board,
        CaseActionPayload _payload,
        int _arrested_address)
    {
        if (tainted || dead || arrested || random.Next(0, 100) >= _defaultForgeChance)
            return _board;
        var data = _board.getRolesInPlay()[_arrested_address];
        if (!data.canBeArrested(_board))
            return _board;
        // data.setDisguise(this.maybe<RoleData>());
        // data.setTainted(true);
        data.setOverrideRevealRole(role);
        _forged.Add(_arrested_address);
        return _board;
    }
}

public class ForgerRoleFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new Forger(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new Forger(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }

    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new Forger(_save, new Maybe<RoleInfoSave>(), new Maybe<RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new Forger(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}

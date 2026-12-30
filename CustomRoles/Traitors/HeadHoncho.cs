using System;
using System.Collections.Generic;
using System.Linq;
using DMF_Lib;
using GRGLib.Maybe;
using GRGLib.Serializable;
using Save;
using UnexpectedGuests.GenerationContraints;
using UnityEngine;
using Random = System.Random;

namespace UnexpectedGuests.CustomRoles.Traitors;

public class HeadHoncho : UnexpectedGuestsRoleData, IModifyRatioRole
{
    public HeadHoncho(Random _random) : base(_random) { }
    public HeadHoncho(Random _random, RoleData _true_self) : base(_random, _true_self) { }
    public HeadHoncho(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }
    public HeadHoncho(
        RoleDataSave _save,
        Maybe<RoleInfoSave> _info,
        Maybe<RoleDataSave> _disguise,
        Random _random,
        Func<RoleDataSave, RoleData> _from_save
    ) : base(_save, _info, _disguise, _random, _from_save)
    {
        try
        {
            _traitored = _save.unique_data.fromStringCommaSeperate();
        }
        catch (Exception ex)
        {
            Debug.LogError($"Problem loading role {role}! ({_save.unique_data}) Error: {ex}");
            _traitored = [];
        }
    }

    private bool _hasAlteredRatio;
    
    private readonly List<int> _traitored = [];
    public override string getUniqueSaveData() => _traitored.toStringCommaSeperated();
    
    public override Roles role => roleValue;
    public static Roles roleValue;
    public static ID ID { get; } = new("UnexpectedGuests", nameof(HeadHoncho));

    protected override Alignments getStartingAlignment() => Alignments.EVIL;
    protected override RoleClassifications getStartingClassification() => RoleClassifications.TRAITOR;
    
    public override string english_description => $"I {Keywords.TRANSFORM.toString()} one {TextHelper.meddlerRole} and one {TextHelper.underlingRole} into {Keywords.NOT_IN_PLAY.toString()} {"Traitors".asKeyword(RoleClassifications.TRAITOR)}. An extra {2} {"Traitors".asKeyword(RoleClassifications.TRAITOR)} are {Keywords.SUSPECTED.toString()}.\n{TextHelper.iLieAndPretend} to be a {Keywords.NOT_IN_PLAY.toString()} {RoleClassifications.MEDDLER.toString()}. ";
    
    public override List<(DescriptionType, string)> english_extra_descriptions =>
    [
        (DescriptionType.SPECIAL,
            $"When I am {Keywords.IN_PLAY.toString()}, I will edit the ratio."),
    ];
    
    public override int execution_order => CaseHelper.FIRST_IN_ORDER;

    protected override DisguiseCharacteristics generateDisguiseCharacteristics(Case _case_ref) => new(DisguiseTarget.NOT_IN_PLAY, [RoleClassifications.MEDDLER], []);

    public override RoleGenerationConstraints getGenerationConstraints() => new([new SuspectRequireRoleGC(RoleClassifications.TRAITOR, 3, true), new TransformToClassGC(role, RoleClassifications.UNDERLING, RoleClassifications.TRAITOR), new TransformToClassGC(role, RoleClassifications.MEDDLER, RoleClassifications.TRAITOR)]);

    protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onRoundStartAction(
        Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board,
        CaseActionPayload _payload,
        List<RoleData> _suspects)
    {
        if (tainted)
            return _board;
        var traitors = _board.getRolesInPlay().Values.ToList().FindAll(_e => _e.getTrueClassification() == RoleClassifications.TRAITOR && _e.role != role);
        if (traitors.Count < 2)
        {
            Debug.LogError("COULD NOT FIND ENOUGH TRAITORS! Case generation should have failed!");
            return _board;
        }
        
        _traitored.Clear();
        for(var i = 0; i < 2; i++)
        {
            var traitor = traitors.First();
            _traitored.Add(traitor.getAddress());
            traitors.Remove(traitor);
        } 
        return _board;
    }
    
    public override string getTruthString()
    {
        return (_traitored.Count < 2 ? "" : checkTranslationWithReplace(() => englishTransformed(_traitored[0].ToString(), _traitored[1].ToString()), _traitored[0].ToString, _traitored[1].ToString) + "\n") + base.getTruthString();
    }
    
    private static string englishTransformed(string _d1, string _d2)
    {
        return $"I turned #{_d1} and #{_d2} into {"Traitors".asKeyword(RoleClassifications.TRAITOR)}.";
    }
    
    public override bool has_truth_hover_focus => _traitored.Count < 2;
    public override bool checkEndHoverTruthFocus( CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent) => _occupent.is_a && _traitored.Contains(_occupent.maybe_a.value.getAddress());

    public override List<RevealLineSettings> getRevealLines(CaseSnapshot _snap)
    {
        return _traitored.Count < 2 ? getRevealLineToTargets(RevealLineColour.PURPLE, _snap, _traitored) : base.getRevealLines(_snap);
    }

    public bool HasModifiedRatio { get => _hasAlteredRatio; set => _hasAlteredRatio = value; }
    
    public void ModifyRatio(Dictionary<RoleClassifications, int> visualRatio)
    {
        visualRatio[RoleClassifications.MEDDLER]--;
        if (visualRatio[RoleClassifications.MEDDLER] <= 0)
            Debug.LogError("HEAD HONCHO SET MEDDLER RATIO BELOW ZERO");
        visualRatio[RoleClassifications.UNDERLING]--;
        if (visualRatio[RoleClassifications.UNDERLING] <= 0)
            Debug.LogError("HEAD HONCHO SET UNDERLING RATIO BELOW ZERO");
        visualRatio[RoleClassifications.TRAITOR] += 2;
    }
}

public class HeadHonchoRoleFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new HeadHoncho(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new HeadHoncho(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }

    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new HeadHoncho(_save, new Maybe<RoleInfoSave>(), new Maybe<RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new HeadHoncho(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}
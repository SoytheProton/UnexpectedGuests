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

namespace UnexpectedGuests.CustomRoles.Meddlers;

public class ConspiracyTheorist : UnexpectedGuestsRoleData
{
    public ConspiracyTheorist(Random _random) : base(_random) { }
    public ConspiracyTheorist(Random _random, RoleData _true_self) : base(_random, _true_self) { }
    public ConspiracyTheorist(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }
    public ConspiracyTheorist(
        RoleDataSave _save,
        Maybe<RoleInfoSave> _info,
        Maybe<RoleDataSave> _disguise,
        Random _random,
        Func<RoleDataSave, RoleData> _from_save
    ) : base(_save, _info, _disguise, _random, _from_save)
    {
        try
        {
            var saved = _save.unique_data.fromStringCommaSeperate();
            target_address = saved[0];
            has_triggered = saved[1].intToBool();
        }
        catch (Exception ex)
        {
            Debug.LogError($"Problem loading role {role}! ({_save.unique_data}) Error: {ex}");
            target_address = -1;
            has_triggered = false;
        }
    }
    private static int _defaultChance = 50;
    
    private int target_address = -1;   
    private bool has_triggered;   
    public override string getUniqueSaveData() => $"{target_address},{has_triggered.boolToInt()}";
    
    public override Roles role => roleValue;
    public static Roles roleValue;
    public static ID ID { get; } = new("UnexpectedGuests", nameof(ConspiracyTheorist));
    
    protected override Alignments getStartingAlignment() => Alignments.GOOD;
    protected override RoleClassifications getStartingClassification() => RoleClassifications.MEDDLER;

    public override string english_description =>
        $"I pick a {Keywords.ROLE.toString()}'s {Keywords.ADDRESS.toString()}. They might be {Alignments.EVIL.toString()}. If they aren't {Alignments.EVIL.toString()}, I become {Alignments.EVIL.toString()}. {TextHelper.whenInvestigated}, I {Keywords.ANNOUNCE.toString()} my {Keywords.TARGET.toString()}.";

    public override List<(DescriptionType, string)> english_extra_descriptions =>
    [
        (DescriptionType.SPECIAL,
            $"I have a 50% chance of picking an {TextHelper.evilRole} as my {Keywords.TARGET.toString()}."),
        (DescriptionType.LYING_OR_TAINTED,
            $"{TextHelper.whenIAmLyingOrTainted}, I do not change my {Keywords.ALIGNMENT.toString()}.")
    ];

    public override bool hasInfo => true;

    public override string generateInfoString(CaseSnapshot _snap)
    {
        return checkTranslationWithData(getEnglishInfo, target_address);
    }
    
    public override bool has_hover_focus => target_address != -1;
    public override bool checkHoverFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent) => _occupent.is_a && _occupent.maybe_a.value.getAddress() == target_address;
    
    private string getEnglishInfo(string _data) => $"#{_data} is working with the Syndicate!";
    
    public override string getTruthString() => is_true_self ? has_triggered ? checkTranslation(loc_evil_truth_key, getEvilTruthEnglish) : checkTranslation(loc_good_truth_key, getGoodTruthEnglish) : base.getTruthString();
    private string getGoodTruthEnglish() => "I knew it!";
    private string getEvilTruthEnglish() => "I drove myself insane!";
    
    private string loc_good_truth_key => $"{role} [good]";
    private string loc_evil_truth_key => $"{role} [evil]";

    protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onRoundStartAction(
        Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board,
        CaseActionPayload _payload,
        List<RoleData> _suspects)
    {
        var list = _board.getRolesInPlay().Values.Where(r => r.getAddress() != address).ToList();
        list = random.Next(0, 100) >= _defaultChance ? list.Where(r => r.getVisualAlignment() == Alignments.EVIL).ToList() : list.Where(r => r.getVisualAlignment() == Alignments.GOOD).ToList();
        var data = list.getRandomElementFromList(random);
        if (data.getVisualAlignment() != Alignments.EVIL && !tainted && !lying)
        {
            alignment = Alignments.EVIL;
            has_triggered = true;
            if (!is_true_self)
                true_self.value.setAlignment(Alignments.EVIL);
        }
        target_address = data.getAddress();
        return _board;
    }
}

public class ConspiracyTheoristRoleFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new ConspiracyTheorist(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new ConspiracyTheorist(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }

    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new ConspiracyTheorist(_save, new Maybe<RoleInfoSave>(), new Maybe<RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new ConspiracyTheorist(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}
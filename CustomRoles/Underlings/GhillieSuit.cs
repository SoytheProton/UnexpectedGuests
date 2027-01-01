using System;
using System.Collections.Generic;
using DMF_Lib;
using GRGLib.Maybe;
using GRGLib.Serializable;
using Save;
using UnityEngine;
using Random = System.Random;

namespace UnexpectedGuests.CustomRoles.Underlings;

public class GhillieSuit : UnexpectedGuestsRoleData, IModifyRatioRole
{
    public GhillieSuit(Random _random) : base(_random) { }
    public GhillieSuit(Random _random, RoleData _true_self) : base(_random, _true_self) { }
    public GhillieSuit(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }
    public GhillieSuit(
        RoleDataSave _save,
        Maybe<RoleInfoSave> _info,
        Maybe<RoleDataSave> _disguise,
        Random _random,
        Func<RoleDataSave, RoleData> _from_save
    ) : base(_save, _info, _disguise, _random, _from_save)
    {
    }
    
    private bool _hasAlteredRatio;
    
    public override Roles role => roleValue;
    public static Roles roleValue;
    public static ID ID { get; } = new("UnexpectedGuests", nameof(GhillieSuit));

    protected override Alignments getStartingAlignment() => Alignments.EVIL;
    protected override RoleClassifications getStartingClassification() => RoleClassifications.UNDERLING;
    
    public override string english_description => $"I appear as an {RoleClassifications.INNOCENT.toString()} in the ratio. {TextHelper.iLieAndPretendSuspected}. A random number of extra {TextHelper.underlings} are {Keywords.SUSPECTED.toString()} when I am {Keywords.SUSPECTED.toString()}.";
    
    public override List<(DescriptionType, string)> english_extra_descriptions =>
    [       
        (DescriptionType.SPECIAL, $"When I am {TextHelper.tainted}, I will not modify the ratio.")
    ];
    
    protected override DisguiseCharacteristics generateDisguiseCharacteristics(Case _case_ref) => CaseHelper.getGoodDisguise(DisguiseTarget.SUSPECTED);
    
    public override RoleGenerationConstraints getGenerationConstraints() => new([new ClassificationRatioGC(RoleClassifications.UNDERLING, 3), new SuspectRequireRoleGC(RoleClassifications.UNDERLING, random.Next(0, 3))]);
    
    public bool HasModifiedRatio { get => _hasAlteredRatio; set => _hasAlteredRatio = value; }
    
    public void ModifyRatio(Dictionary<RoleClassifications, int> visualRatio)
    {
        visualRatio[RoleClassifications.UNDERLING]--;
        if (visualRatio[RoleClassifications.UNDERLING] <= 0)
            Debug.LogError("GHILLIE SUIT SET UNDERLING RATIO BELOW ZERO");
        visualRatio[RoleClassifications.INNOCENT]++;
    }
}

public class GhillieSuitRoleFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new GhillieSuit(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new GhillieSuit(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }

    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new GhillieSuit(_save, new Maybe<RoleInfoSave>(), new Maybe<RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new GhillieSuit(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using DMF_Lib;
using GRGLib.Maybe;
using GRGLib.Serializable;
using Save;
using UnityEngine;
using Random = System.Random;

namespace UnexpectedGuests.CustomRoles.Meddlers;

public class Solicitor : UnexpectedGuestsRoleData
{
    public Solicitor(Random _random) : base(_random) { }
    public Solicitor(Random _random, RoleData _true_self) : base(_random, _true_self) { }
    public Solicitor(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }
    public Solicitor(
        RoleDataSave _save,
        Maybe<RoleInfoSave> _info,
        Maybe<RoleDataSave> _disguise,
        Random _random,
        Func<RoleDataSave, RoleData> _from_save
    ) : base(_save, _info, _disguise, _random, _from_save)
    {
        stopped_investigation = RoleHelper.tryLoadSingleValueFromUniqueData(role, _save);
    }
    private int stopped_investigation = -1;
    // this isn't saved because it doesn't actually do a lot if it is. No point.
    private bool reset_invest = true;
    public override string getUniqueSaveData() => stopped_investigation.ToString();

    public static Roles roleValue;
    public override Roles role => roleValue;
    public static ID ID { get; } = new("UnexpectedGuests", nameof(Solicitor));
    
    protected override Alignments getStartingAlignment() => Alignments.GOOD;
    protected override RoleClassifications getStartingClassification() => RoleClassifications.MEDDLER;
    
    
    public override string english_description => $"When you {Keywords.INVESTIGATE.toString()} a {TextHelper.surroundingNeighbour} while I am {TextHelper.investigated}, an extra hour passes. If I am {Keywords.UNINVESTIGATED.toString()}, I will stop any {Keywords.SURROUNDING.toString()} {"investigation".asKeyword(Keywords.INVESTIGATE)} and make you {Keywords.INVESTIGATE.toString()} me instead.";
    
    public override List<(DescriptionType, string)> english_extra_descriptions =>
    [
        (DescriptionType.SPECIAL, $"{TextHelper.whenInvestigatedIAnnounce} \"{getInfo()}\"."),
        (DescriptionType.SPECIAL, $"When I redirect your {"investigation".asKeyword(Keywords.INVESTIGATE)}, I will ignore any {"investigation".asKeyword(Keywords.INVESTIGATE)} blockers."),
        (DescriptionType.LYING_OR_TAINTED, $"When I am {TextHelper.lying}, {TextHelper.tainted}, {Keywords.DEAD.toString()}, or {TextHelper.arrested}, no extra time will pass when {TextHelper.investigating} {TextHelper.surroundingNeighbours}. I will still redirect your {"investigation".asKeyword(Keywords.INVESTIGATE)} when I am {TextHelper.lyingOrTainted}.")
    ];

    public override RoleGenerationConstraints getGenerationConstraints() => new(new PositionRoleGC(GCPosition.SURROUNDING, DisguiseConstraintType.NEVER_IGNORE));
    
    public override bool hasInfo => true;
    public override string generateInfoString(CaseSnapshot _snap) => checkTranslation(getInfo);
    private string getInfo() => "Hello!";
    
    public override bool has_truth_hover_focus => stopped_investigation != -1;
    public override bool checkEndHoverTruthFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent) => _occupent.is_a && _occupent.maybe_a.value.getAddress() == stopped_investigation;

    public override string getTruthString() => (stopped_investigation != -1 ? $"{TextHelper.blockedOneLocalised(stopped_investigation)}" + "\n" : "") + base.getTruthString();
    
    protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onInvestigationAction(
        Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board,
        CaseActionPayload _payload,
        int _investigated_address)  
    {
        if (reset_invest)
        {
            reset_invest = false;
            _board.getRolesInPlay().Values.ToList().ForEach(_r => _r.setCanBeInvestigated($"#R_{role}", true));
            if (_investigated_address == stopped_investigation)
            {
                var data = _board.getRolesInPlay()[_investigated_address];
                data.setInvestigatedOuter();
            }
        }

        if (dead || arrested)
            return _board;
        
        var addresses = _board.getSurroundingRolesFromGridPos(board_position, case_ref.board_size).Select(r => r.getAddress());
        if (!addresses.Contains(_investigated_address))
            return _board;
        
        if (investigated)
        {
            if (tainted || lying || case_ref is not ClockCase clock_case)
                return _board; 
            return clock_case.waitTime().board;
        }

        var roleData = _board.getRolesInPlay()[_investigated_address];
        roleData.setCanBeInvestigated($"#R_{role}", false);
        roleData.uninvestigateOuter();
        reset_invest = true;
        stopped_investigation = _investigated_address;
        
        setInvestigatedOuter(true);
        return _board;
    }
}

public class SolicitorRoleFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new Solicitor(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new Solicitor(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }

    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new Solicitor(_save, new Maybe<RoleInfoSave>(), new Maybe<RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new Solicitor(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}

using System.Collections.Generic;
using System.Linq;
using CaseCreation;
using GRGLib.Extensions.Collections;
using GRGLib.Extensions.Random;
using GRGLib.Maybe;
using Leads;
using UnityEngine;
using Random = System.Random;

namespace UnexpectedGuests.GenerationContraints;

public class TransformToClassGC : 
    AdvancedGenerationConstraint,
    ITransformationGenerationConstraint,
    ISuspectListRatioGenerationConstraint, 
    IModifyEditorRatio
{
    public RoleClassifications to_transform;
    public RoleClassifications transform_to;
    private Roles self;
    public Maybe<Roles> transformed = new();

    public TransformToClassGC(
        Roles _self,
        RoleClassifications _to_trans,
        RoleClassifications _trans_to)
    {
        self = _self;
        to_transform = _to_trans;
        transform_to = _trans_to;
    }

    public bool canBeAddedAsRoleClue(
        Roles _role,
        ClueTypes _type,
        List<Roles> _unforced,
        Dictionary<ClueTypes, List<Roles>> _forced)
    {
        return true;
    }

    public List<Roles> filterRoleForClues(
        List<Roles> _roles,
        ClueTypes _type,
        Roles _self,
        ClueTypes _self_type,
        List<Roles> _unforced,
        Dictionary<ClueTypes, List<Roles>> _forced)
    {
        return _roles;
    }

    public HashSet<Roles> addToLeadRoles(
        Roles _role,
        HashSet<Roles> _lead_roles,
        List<Roles> _potential,
        Random _rng)
    {
        return _lead_roles;
    }

    public bool tryTransformation(
        List<ChainMarker<Roles>> _can_transform,
        List<ChainMarker<Roles>> _in_play_roles,
        Random _rng,
        InPlayListFactory _factory,
        out Maybe<(ChainMarker<Roles>, Roles)> _to_transform)
    {
        var list = _factory.getSuspectList().Where(_r => _r != self && _r.getClassificationFromRoleType() == transform_to && _factory.getEmptyRole(_r).getVisualClassification() == transform_to && !_in_play_roles.Any(_ipr => _ipr.data == _r)).ToList();
        if (list.Count == 0)
        {
            _to_transform = new Maybe<(ChainMarker<Roles>, Roles)>();
            return false;
        }
        var rep = list.getRandomElementFromList(_rng);
        var maybe = _can_transform.firstIfSome(_m =>
        {
            if (_m.data.getClassificationFromRoleType() != to_transform)
                return false;
            return !_m.from.is_some || _factory.getEmptyRole(_m.from.value.data).generation_constraint.canReplaceInPlayRole(_factory.getEmptyRole(rep), _m, new Maybe<ChainMarker<Roles>>(), _factory);
        });
        if (!maybe.is_some)
        {
            _to_transform = new Maybe<(ChainMarker<Roles>, Roles)>();
            return false;
        }
        transformed = rep.maybe();
        _to_transform = (maybe.value, rep).maybe<(ChainMarker<Roles>, Roles)>();
        return true;
    }

    public Maybe<Roles> getRoleTransformed(Roles _self, CaseSnapshot _snap)
    {
        return new Maybe<Roles>();
    }

    public Maybe<ValidationError> checkTransformationError(
        CaseType _type,
        Roles _self,
        List<Roles> _in_play,
        CaseSnapshot _snap)
    {
        return new Maybe<ValidationError>();
    }

    public Dictionary<RoleClassifications, int> modifySuspectRatio(
        Dictionary<RoleClassifications, int> _current,
        Dictionary<RoleClassifications, int> _ratio,
        SuspectListFactory _factory)
    {
        _current.increaseOrCreate(transform_to, 1);
        return _current;
    }

    public override bool validateDisguise(
        RoleData _role,
        Vector2Int _board_size,
        bool _bad_info,
        Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board,
        List<RoleData> _suspects)
    {
        return true;
    }

    public Dictionary<RoleClassifications, int> getModification()
    {
        throw new System.NotImplementedException();
    }
}
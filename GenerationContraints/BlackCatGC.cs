using System.Collections.Generic;
using System.Linq;
using CaseCreation;
using GRGLib.Maybe;
using UnityEngine;

namespace UnexpectedGuests.GenerationContraints;

public class BlackCatGC() : PositionRoleGC(RoleClassifications.UNDERLING, GCPosition.NOT_SURROUNDING,
    DisguiseConstraintType.IGNORE_WHEN_LYING)
{
    public override GenerationConstraintPriority position_priority => BlackCatEnum.ULTRA_LOW;
    
    public override bool validateDisguise(
        RoleData _role,
        Vector2Int _board_size,
        bool _bad_info,
        Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board,
        List<RoleData> _suspects)
    {
        if (!_bad_info)
            return base.validateDisguise(_role, _board_size, _bad_info, _board, _suspects);
        var surroundingRoles = _board.getSurroundingRolesFromGridPos(_role.getBoardPosition(), _board_size);
        return surroundingRoles.Any(r => r.getVisualClassification() == RoleClassifications.UNDERLING) && base.validateDisguise(_role, _board_size, _bad_info, _board, _suspects);
    }
}

public static class BlackCatEnum
{
    public static GenerationConstraintPriority ULTRA_LOW = (GenerationConstraintPriority) (-50);
}
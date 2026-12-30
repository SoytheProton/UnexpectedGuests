using System.Collections.Generic;

namespace UnexpectedGuests.CustomRoles;

public interface IModifyRatioRole
{
    public bool HasModifiedRatio { get; set; }
    
    public void ModifyRatio(Dictionary<RoleClassifications, int> visualRatio) {}
}
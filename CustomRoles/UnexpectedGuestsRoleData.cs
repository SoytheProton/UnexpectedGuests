using System;
using System.Text;
using GRGLib.Maybe;
using GRGLib.Serializable;
using Save;
using UnityEngine;
using Random = System.Random;

namespace UnexpectedGuests.CustomRoles;

public abstract class UnexpectedGuestsRoleData : RoleData
{
    public override string english_name => AddSpacesToSentence(GetType().Name, true);

    
    protected UnexpectedGuestsRoleData(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags)
    {
    }

    protected UnexpectedGuestsRoleData(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, Random _random, Func<RoleDataSave, RoleData> _from_save) : base(_save, _info, _disguise, _random, _from_save)
    {
    }

    protected UnexpectedGuestsRoleData(Random _random) : base(_random)
    {
    }

    protected UnexpectedGuestsRoleData(Random _random, RoleData _true_self) : base(_random, _true_self)
    {
    }

    public override bool hasInfo => false;

    public override string generateInfoString(CaseSnapshot _snap) => "";

    public override string getUniqueSaveData() => "";
    
    private static string AddSpacesToSentence(string text, bool preserveAcronyms)
    {
        if (string.IsNullOrWhiteSpace(text))
            return string.Empty;
        var newText = new StringBuilder(text.Length * 2);
        newText.Append(text[0]);
        for (var i = 1; i < text.Length; i++)
        {
            if (char.IsUpper(text[i]))
                if ((text[i - 1] != ' ' && !char.IsUpper(text[i - 1])) ||
                    (preserveAcronyms && char.IsUpper(text[i - 1]) && 
                     i < text.Length - 1 && !char.IsUpper(text[i + 1])))
                    newText.Append(' ');
            newText.Append(text[i]);
        }
        return newText.ToString();
    }

    public static int boolToInt(bool boolean)
    {
        return boolean ? 1 : 0;
    }

    public static bool intToBool(int integer)
    {
        return integer > 0;
    } 
}
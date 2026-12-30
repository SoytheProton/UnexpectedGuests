namespace UnexpectedGuests;

public static class BoolIntConversion
{
    public static int boolToInt(this bool boolean)
    {
        return boolean ? 1 : 0;
    }

    public static bool intToBool(this int integer)
    {
        return integer > 0;
    } 
}
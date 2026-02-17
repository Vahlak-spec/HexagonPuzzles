using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class Utile
{
    public static ColorEnum GetNextEnum(ColorEnum colorEnum)
    {
        switch (colorEnum)
        {
            case ColorEnum.Green:
                return ColorEnum.Red;
            case ColorEnum.Red:
                return ColorEnum.Yellow;
            case ColorEnum.Yellow:
                return ColorEnum.Green;
        }

        return ColorEnum.None;
    }
}

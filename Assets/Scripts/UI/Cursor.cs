using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class AdjustedMousePosition
{
    public static Vector2 mousePosition { get { return screenPosOffset(); } }

    public static Vector2 screenPosOffset()
    {
        Vector2 retValue = Input.mousePosition;

        retValue.x -= (Screen.width / 2);
        retValue.y -= (Screen.height / 2);

        return retValue;
    }
}

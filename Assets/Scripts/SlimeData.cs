using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class SlimeData
{

    public static int fireStat;
    public static int waterStat;
    public static int earthStat;
    public static int lightingStat;
    public static int woodStat;
    


    public static void ResetStats()
    {
        fireStat = 0; waterStat = 0; earthStat = 0; lightingStat = 0; woodStat = 0;
    }
}

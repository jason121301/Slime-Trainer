using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class SlimeData
{

    public static int fireStat;
    public static int waterStat;
    public static int earthStat;
    public static int lightningStat;
    public static int woodStat;



    public static void ResetStats()
    {
        fireStat = 200; waterStat = 200; earthStat = 200; lightningStat = 200; woodStat = 200;
    }
}

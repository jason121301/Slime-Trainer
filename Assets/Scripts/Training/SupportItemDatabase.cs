using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SupportItemDatabase", menuName = "Database/Support Item Database")]
public class SupportItemDatabase : ScriptableObject
{
    public List<SupportItem> supportItems;
}
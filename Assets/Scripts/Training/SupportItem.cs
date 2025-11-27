using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct SupportItem
{
    public string name;
    public ElementType elementType;
    public string description;
    public float masteryBonus;
    public float trainingBonus;
    public List<ElementValue> elementBonus;
    public List<ElementValue> appearanceProbability;
    public GameObject image;
}

public enum ElementType
{
    Fire,
    Water,
    Lightning,
    Wood,
    Earth
}

[System.Serializable]
public struct ElementValue
{
    public ElementType element;
    public float value;
}
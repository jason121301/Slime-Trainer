using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;


public class TrainingManager : MonoBehaviour
{
    [SerializeField] UIManager uiManager;
    [SerializeField] private SupportItemDatabase supportDatabase;
    public string[] supportItemNames;
    private SupportItem[] supportItems;
    private Dictionary<ElementType, List<SupportItem>> supportItemLocation
        = new Dictionary<ElementType, List<SupportItem>>
        {
            { ElementType.Fire,      new List<SupportItem>() },
            { ElementType.Water,     new List<SupportItem>() },
            { ElementType.Lightning, new List<SupportItem>() },
            { ElementType.Wood,      new List<SupportItem>() },
            { ElementType.Earth,     new List<SupportItem>() }
        };

    // Start is called before the first frame update
    void Start()
    {
        List<SupportItem> selected = new List<SupportItem>();

        foreach (var name in supportItemNames)
        {
            var match = supportDatabase.supportItems.Find(i => i.name == name);
            if (!string.IsNullOrEmpty(match.name))
                selected.Add(match);
        }

        supportItems = selected.ToArray();
        SlimeData.ResetStats();
        uiManager.InitItemObjects(supportItems);
        EndTurn();

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void EndTurn()
    {

        foreach (var item in supportItemLocation)
        {
            item.Value.Clear();
        }

        foreach (SupportItem item in supportItems)
        {
            ElementType chosen = GetRandomElement(item);
            supportItemLocation[chosen].Add(item);
        }
        foreach (ElementType element in Enum.GetValues(typeof(ElementType)))
        {
            CloseTrainingPrediction(element);
        }
        uiManager.UpdateItemsLocation(supportItemLocation);
        uiManager.UpdateUI();
    }

    public void ShowTrainingPrediction(ElementType element) 
    {
        uiManager.ShowPrediction(element, CalculateTraining(element));
    
    }

    public void CloseTrainingPrediction(ElementType element)
    {
        uiManager.ClosePrediction(element);
    }

    public int CalculateTraining(ElementType element)
    {
        float total_training = 1;
        float total_master = 1;
        float total_bonus = 0;
        // Update to use a proper formula based training
        foreach (SupportItem item in supportItemLocation[element])
        {
            total_training += item.trainingBonus / 100;
            if (item.elementType == element)
            {
                total_master *= ((100 + item.masteryBonus) / 100);
            }
            foreach (ElementValue bonus in item.elementBonus)
            {
                if (bonus.element == element)
                {
                    total_bonus += bonus.value;
                }
            }

        }

        int total_increase = Mathf.RoundToInt((20 + total_bonus) * total_training * total_master);
        Debug.Log("total_training " + total_training);
        Debug.Log("total_master " + total_master);
        Debug.Log("total_bonus " + total_bonus);
        Debug.Log("total_increase " + total_increase);
        return total_increase;
    }

    public void TrainFire()
    {

        SlimeData.fireStat += CalculateTraining(ElementType.Fire);
        EndTurn();
    }

    public void TrainWater()
    {
        SlimeData.waterStat += CalculateTraining(ElementType.Water);
        EndTurn();

    }

    public void TrainWood()
    {
        SlimeData.woodStat += CalculateTraining(ElementType.Wood);
        EndTurn();

    }

    public void TrainEarth()
    {
        SlimeData.earthStat += CalculateTraining(ElementType.Earth) ;
        EndTurn();

    }

    public void TrainLighting()
    {
        SlimeData.lightningStat += CalculateTraining(ElementType.Lightning);
        EndTurn();
    }

    private ElementType GetRandomElement(SupportItem item)
    {
        float total = 0f;

        // First sum up all weights
        foreach (var e in item.appearanceProbability)
            total += e.value;

        float rnd = UnityEngine.Random.Range(0f, total);
        float cumulative = 0f;

        foreach (var e in item.appearanceProbability)
        {
            cumulative += e.value;
            if (rnd <= cumulative)
                return e.element;
        }
        return item.appearanceProbability[0].element;
    }
}

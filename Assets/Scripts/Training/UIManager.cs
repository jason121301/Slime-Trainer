using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI fireText;
    [SerializeField] private TextMeshProUGUI waterText;
    [SerializeField] private TextMeshProUGUI woodText;
    [SerializeField] private TextMeshProUGUI lightningText;
    [SerializeField] private TextMeshProUGUI earthText;
    [SerializeField] private GameObject canvas;
    [SerializeField] private ElementType[] elementTypes;
    [SerializeField] private GameObject[] predictionTextObjects;

    private Dictionary<ElementType, GameObject> predictionText; private Dictionary<SupportItem, GameObject> supportItemObjects = new Dictionary<SupportItem, GameObject>();
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void Awake()
    {
        predictionText = new Dictionary<ElementType, GameObject>();
        for (int i = 0; i < elementTypes.Length; i++)
        {
            predictionText[elementTypes[i]] = predictionTextObjects[i];
        }
    }

    public void InitItemObjects(SupportItem[] supportItems) 
    {
        foreach (SupportItem item in supportItems) 
        {
            // Make sure the item has a prefab
            if (item.image == null)
            {
                Debug.LogWarning($"SupportItem {item.name} has no image assigned!");
                continue;
            }

            GameObject newItem = Instantiate(item.image);

            newItem.transform.SetParent(canvas.transform, false);

            newItem.transform.localPosition = Vector3.zero;
            newItem.transform.localScale = Vector3.one;

            supportItemObjects[item] = newItem;
        }
    }

    public void UpdateItemsLocation(Dictionary<ElementType, List<SupportItem>> supportItemLocation)
    {
        Dictionary<ElementType, Vector2> elementPositions = new Dictionary<ElementType, Vector2>()
        {
            { ElementType.Fire,      new Vector2(-250f, -150f) },
            { ElementType.Water,     new Vector2(125f, -150f) },
            { ElementType.Wood,      new Vector2(-125f, -150f) },
            { ElementType.Lightning, new Vector2(250f, -150f) },
            { ElementType.Earth,     new Vector2(0f, -150f) }
        };

        float maxOffset = 50f; 

        foreach (var kvp in supportItemLocation)
        {
            ElementType element = kvp.Key;
            List<SupportItem> items = kvp.Value;

            if (!elementPositions.TryGetValue(element, out Vector2 basePos))
                continue;

            for (int i = 0; i < items.Count; i++)
            {
                SupportItem item = items[i];

                // Get or create the GameObject
                if (!supportItemObjects.TryGetValue(item, out GameObject obj))
                {
                    if (item.image == null) continue;
                    obj = Instantiate(item.image, canvas.transform);
                    supportItemObjects[item] = obj;
                }

                // Generate a random position within a circle of radius maxOffset
                Vector2 randomOffset = Random.insideUnitCircle * maxOffset;
                Vector2 finalPos = basePos + randomOffset;

                // Set position
                RectTransform rt = obj.GetComponent<RectTransform>();
                if (rt != null)
                    rt.anchoredPosition = finalPos;
                else
                    obj.transform.position = finalPos;
            }
        }
    }

    public void UpdateUI()
    {
        fireText.text = SlimeData.fireStat.ToString();
        waterText.text = SlimeData.waterStat.ToString();
        woodText.text = SlimeData.woodStat.ToString();
        lightningText.text = SlimeData.lightningStat.ToString();
        earthText.text = SlimeData.earthStat.ToString();
    }

    public void ShowPrediction(ElementType type, int value)
    {
        predictionText[type].GetComponent<TextMeshProUGUI>().text = "+" + value.ToString();
        predictionText[type].SetActive(true);
    }

    public void ClosePrediction(ElementType type)
    {
        predictionText[type].SetActive(false);
    }

    private IEnumerator SpinCoroutine(Transform objTransform, Vector3 targetPoint, float speed, bool clockwise)
    {
        while (true)
        {
            float direction = clockwise ? -1f : 1f;
            objTransform.RotateAround(targetPoint, Vector3.forward, direction * speed * Time.deltaTime);
            yield return null;
        }
    }
}

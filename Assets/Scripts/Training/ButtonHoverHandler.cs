using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ButtonHoverHandler : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Button button;
    [SerializeField] private Color normalColor;
    [SerializeField] private Color hoverColor;
    [SerializeField] private ElementType element;
    [SerializeField] private TrainingManager trainingManager;

    private Image buttonImage;

    private void Awake()
    {
        if (button == null) button = GetComponent<Button>();
        buttonImage = button.GetComponent<Image>();

        // Ensure default color
        if (buttonImage != null)
            buttonImage.color = normalColor;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (buttonImage != null)
        {
            buttonImage.color = hoverColor;
            trainingManager.ShowTrainingPrediction(element);
        }

    }

    // Called when mouse or pointer exits the button
    public void OnPointerExit(PointerEventData eventData)
    {
        if (buttonImage != null) {
            buttonImage.color = normalColor;
            trainingManager.CloseTrainingPrediction(element);
        }

    }
}

using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
public class TextOutlineButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler //Lets access to Ipointer
{
    private TextMeshProUGUI tmpText;

    void Start()
    {
        // getting TMP component
        tmpText = GetComponentInChildren<TextMeshProUGUI>();

        // outline from text is off
        SetOutlineState(false);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        SetOutlineState(true); // when mouse hover
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        SetOutlineState(false); // removes mouse when exit
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        SetOutlineState(true); // when clicked, outline still stays
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        // If mouse is still over the button after releasing, keep hover state
        if (RectTransformUtility.RectangleContainsScreenPoint(transform as RectTransform, eventData.position, eventData.pressEventCamera))
        {
            SetOutlineState(true);
        }
        else
        {
            SetOutlineState(false);
        }
    }

    private void SetOutlineState(bool active)
    {
        if (tmpText != null)
        {
            // html typa code outline
            tmpText.outlineWidth = active ? 0.5f : 0f;
        }
    }
}
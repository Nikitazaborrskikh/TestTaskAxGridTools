using UnityEngine;
using UnityEngine.UI;

public class SlotItemView : MonoBehaviour
{
    public RectTransform Rect => (RectTransform)transform;
   [SerializeField] private Image image;

    public int ItemId { get; private set; }

    public void Set(int id, Sprite sprite)
    {
        ItemId = id;
        image.sprite = sprite;
    }
}
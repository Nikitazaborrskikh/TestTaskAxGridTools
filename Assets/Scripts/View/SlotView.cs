using AxGrid;
using AxGrid.Base;
using AxGrid.Model;
using AxGrid.Path;
using UnityEngine;
using UnityEngine.UI;

public class SlotView : MonoBehaviourExtBind
{
    [Header("Layout")]
    [SerializeField] private RectTransform viewport;  
    [SerializeField] private RectTransform content;    
    [SerializeField] private float itemStep = 180f;   
    [SerializeField] private SlotItemView[] items;   

    [Header("Content")]
    [SerializeField] private Sprite[] sprites;

    [Header("Spin")]
    [SerializeField] private float maxSpeed = 1600f;
    [SerializeField] private float slowSpeed = 250f;

    [Header("Start Center")]
    [SerializeField] private int startCenterIndex = 5;

    private CPath _path;
    private float _speed;
    private bool _spinning;
    private int _nextSpriteIndex;

    [OnStart]
    private void Init()
    {
        content.anchoredPosition = Vector2.zero;
       
        for (int i = 0; i < items.Length; i++)
        {
            var p = items[i].Rect.anchoredPosition;
            p.y = -i * itemStep;
            items[i].Rect.anchoredPosition = p;

            SetSpriteById(items[i], i);
        }
        _nextSpriteIndex = items.Length;
        
        CenterOnIndex(startCenterIndex);
    }

    private void CenterOnIndex(int index)
    {
        if (items == null || items.Length == 0) return;
        index = Mathf.Clamp(index, 0, items.Length - 1);
        
        float viewCenterWorldY = viewport.TransformPoint(viewport.rect.center).y;
        float itemCenterWorldY = items[index].Rect.TransformPoint(items[index].Rect.rect.center).y;

        float deltaWorldY = viewCenterWorldY - itemCenterWorldY;

        var pos = content.position;
        pos.y += deltaWorldY;
        content.position = pos;
    }

    [Bind("OnSlotSpinBegin")]
    private void OnSpinBegin()
    {
        _spinning = true;

        _path?.StopPath();
        _path = CPath.Create()
            .EasingQuadEaseIn(0.8f, 0f, maxSpeed, v => _speed = v);
    }

    [Bind("OnSlotStopBegin")]
    private void OnStopBegin()
    {
        _path?.StopPath();
        
        _path = CPath.Create()
            .EasingQuadEaseOut(0.9f, _speed, slowSpeed, v => _speed = v)
            .Action(() =>
            {
                var snap = CalcSnapToCenterWorld();
                float from = content.position.y;
                float to = from + snap.deltaWorldY;

                _path?.StopPath();
                _path = CPath.Create()
                    .EasingQuadEaseOut(0.25f, from, to, y =>
                    {
                        var pos = content.position;
                        pos.y = y;
                        content.position = pos;
                    })
                    .Action(() =>
                    {
                        _speed = 0f;
                        _spinning = false;
                        Settings.Invoke("OnSlotStopped", snap.id);
                    });
            });
    }

    [OnUpdate]
    private void Tick()
    {
        _path?.Update(Time.deltaTime);

        if (!_spinning) return;

        float dy = _speed * Time.deltaTime;
        MoveContentDown(dy);
        for (int k = 0; k < 5; k++)
            RecycleBottomToTop();
    }

  
    private void MoveContentDown(float dy)
    {
        var p = content.anchoredPosition;
        p.y -= dy;
        content.anchoredPosition = p;
    }
    
    private void RecycleBottomToTop()
    {
        if (items == null || items.Length == 0) return;

        float bottomWorldY = viewport.TransformPoint(new Vector3(0f, viewport.rect.yMin, 0f)).y;
        
        float stepWorld = itemStep * content.lossyScale.y;
        
        float marginWorld = stepWorld * 0.6f;

        SlotItemView lowest = null;   
        SlotItemView highest = null;  
        float lowestY = float.MaxValue;
        float highestY = float.MinValue;

        for (int i = 0; i < items.Length; i++)
        {
            float y = items[i].Rect.TransformPoint(items[i].Rect.rect.center).y;

            if (y < lowestY) { lowestY = y; lowest = items[i]; }
            if (y > highestY) { highestY = y; highest = items[i]; }
        }
        
        if (lowest != null && highest != null && lowestY < bottomWorldY - marginWorld)
        {
            var pos = lowest.Rect.anchoredPosition;
            pos.y = highest.Rect.anchoredPosition.y + itemStep;
            lowest.Rect.anchoredPosition = pos;

            SetSpriteById(lowest, _nextSpriteIndex++);
        }
    }

    private void SetSpriteById(SlotItemView it, int id)
    {
        if (sprites == null || sprites.Length == 0) return;
        it.Set(id, sprites[id % sprites.Length]);
    }
    
    private (SlotItemView nearest, int id, float deltaWorldY) CalcSnapToCenterWorld()
    {
        float centerWorldY = viewport.TransformPoint(viewport.rect.center).y;

        SlotItemView best = null;
        float bestAbs = float.MaxValue;

        for (int i = 0; i < items.Length; i++)
        {
            var it = items[i];
            float itemCenterWorldY = it.Rect.TransformPoint(it.Rect.rect.center).y;
            float ad = Mathf.Abs(itemCenterWorldY - centerWorldY);

            if (ad < bestAbs)
            {
                bestAbs = ad;
                best = it;
            }
        }

        float bestCenterWorldY2 = best.Rect.TransformPoint(best.Rect.rect.center).y;
        float delta = centerWorldY - bestCenterWorldY2;

        return (best, best.ItemId, delta);
    }

    [OnDisable]
    private void OnDisable()
    {
        _path?.StopPath();
        _path = null;
        _spinning = false;
        _speed = 0f;
    }
}


using System;
using TMPro;
using UnityEngine;

public class MahjongTile : MonoBehaviour
{
    [SerializeField] private SpriteRenderer body;
    [SerializeField] private TMP_Text label;

    public Vector3Int GridPos { get; private set; }  // x,y в половинках клетки, z = слой
    public int FaceId { get; private set; }
    public bool IsFree { get; private set; }
    public bool IsSelected { get; private set; }

    public Action<MahjongTile> Clicked;

    private Color faceColor = Color.white;
    private Vector3 basePosition;

    public void Init(Vector3Int gridPos, Vector3 worldPos, int sortingOrder)
    {
        GridPos = gridPos;
        basePosition = worldPos;
        transform.position = worldPos;
        body.sortingOrder = sortingOrder;
        label.GetComponent<MeshRenderer>().sortingOrder = sortingOrder + 1;
    }

    public void SetFace(int faceId, int faceCount)
    {
        FaceId = faceId;
        faceColor = Color.HSVToRGB((float)faceId / faceCount, 0.45f, 1f);
        label.text = (faceId + 1).ToString();
        label.color = Color.black;
        Refresh();
    }

    public void SetFree(bool free) { IsFree = free; Refresh(); }

    public void SetSelected(bool selected)
    {
        IsSelected = selected;
        transform.position = basePosition + (selected ? new Vector3(0f, 0.15f, 0f) : Vector3.zero);
        Refresh();
    }

    private void Refresh()
    {
        Color c = faceColor;
        if (!IsFree) c *= 0.55f;          // заблокированные кости темнее
        if (IsSelected) c = Color.Lerp(c, Color.yellow, 0.5f);
        c.a = 1f;
        body.color = c;
    }

    private void OnMouseDown() => Clicked?.Invoke(this);
}
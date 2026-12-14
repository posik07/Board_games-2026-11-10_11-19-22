using System;
using TMPro;
using UnityEngine;

public enum TileKind { Normal, Bonus, Penalty }

public class MahjongTile : MonoBehaviour
{
    public const int BonusSteps = 3;     // золотая кость: прыжок вперёд
    public const int PenaltySteps = 2;   // голубая кость: шаги назад

    [SerializeField] private SpriteRenderer body;
    [SerializeField] private TMP_Text label;

    public Vector3Int GridPos { get; private set; }
    public int FaceId { get; private set; }
    public TileKind Kind { get; private set; }
    public bool IsFree { get; private set; }
    public bool IsSelected { get; private set; }

    public Action<MahjongTile> Clicked;
    public Action<MahjongTile> HoverEnter;
    public Action<MahjongTile> HoverExit;

    private Color baseColor = Color.white;
    private Vector3 basePosition;
    private bool hovered;

    public void Init(Vector3Int gridPos, Vector3 worldPos, int sortingOrder)
    {
        GridPos = gridPos;
        basePosition = worldPos;
        transform.position = worldPos;
        body.sortingOrder = sortingOrder;
        var mr = label.GetComponent<MeshRenderer>();
        if (mr != null) mr.sortingOrder = sortingOrder + 1;
    }

    public void SetFace(int faceId, int faceCount, TileKind kind)
    {
        FaceId = faceId;
        Kind = kind;

        switch (kind)
        {
            case TileKind.Bonus:
                baseColor = new Color(1f, 0.84f, 0.2f);
                label.text = "+" + BonusSteps;
                break;
            case TileKind.Penalty:
                baseColor = new Color(0.55f, 0.8f, 1f);
                label.text = "-" + PenaltySteps;
                break;
            default:
                baseColor = Color.HSVToRGB((float)faceId / faceCount, 0.45f, 1f);
                label.text = (faceId + 1).ToString();
                break;
        }
        label.color = Color.black;
        Refresh();
    }

    public void SetFree(bool free) { IsFree = free; Refresh(); }
    public void SetSelected(bool selected) { IsSelected = selected; Refresh(); }

    private void Refresh()
    {
        Color c = baseColor;
        if (!IsFree) c *= 0.55f;                       // заблокированные темнее
        if (IsSelected) c = Color.Lerp(c, Color.white, 0.55f);
        c.a = 1f;
        body.color = c;
    }

    private void Update()
    {
        float lift = IsSelected ? 0.15f : (hovered && IsFree ? 0.07f : 0f);
        Vector3 target = basePosition + new Vector3(0f, lift, 0f);
        transform.position = Vector3.Lerp(transform.position, target, Time.unscaledDeltaTime * 14f);
    }

    private void OnMouseDown() => Clicked?.Invoke(this);
    private void OnMouseEnter() { hovered = true; HoverEnter?.Invoke(this); }
    private void OnMouseExit()  { hovered = false; HoverExit?.Invoke(this); }
}
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class SkillTreeController : MonoBehaviour
{
    List<SkillNode> nodes = new List<SkillNode>();
    [SerializeField] SkillTreeUIHandler uiHandler;
    [SerializeField] RectTransform nodeParent;
    [SerializeField] Transform lineParent;
    [SerializeField] GameObject linePrefab;

    [Header("移動制限")]
    [SerializeField] float maxX = 500f;
    [SerializeField] float minX = -500f;
    [SerializeField] float maxY = 500f;
    [SerializeField] float minY = -500f;

    [Header("ズーム")]
    [SerializeField] float zoomSpeed = 0.1f;
    [SerializeField] float minZoom = 0.5f;
    [SerializeField] float maxZoom = 2f;
    

    static readonly float lineOffset = 62.5f;     // 前提ノードの方向に自身のノードからこれだけずらす

    bool isDragging = false;
    Vector2 dragOffset = Vector2.zero;

    void Awake()
    {
        nodes.AddRange(GetComponentsInChildren<SkillNode>());
        uiHandler.OnRelease += OnRelease;

        // 前提ノードとの間に線を引く
        foreach(var node in nodes)
        {
            // ノードを押したときにUI更新
            node.OnClick += OnNodeClick;
            if(node.Prerequisite == null) continue;

            Vector3 nodePosition = lineParent.InverseTransformPoint(node.transform.position);
            Vector3 prerequisitePosition = lineParent.InverseTransformPoint(node.Prerequisite.transform.position);
            Vector2 dir = ((Vector2)(nodePosition - prerequisitePosition)).normalized;

            GameObject line = Instantiate(linePrefab, lineParent);
            RectTransform rt = line.GetComponent<RectTransform>();
            rt.localPosition = nodePosition - (Vector3)(dir * lineOffset);
            rt.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);
        }

        // 初期ズーム
        nodeParent.localScale = minZoom * Vector3.one;
    }

    void OnDestroy()
    {
        if (uiHandler != null) uiHandler.OnRelease -= OnRelease;
        foreach (var node in nodes)
            if (node != null) node.OnClick -= OnNodeClick;
    }

    void OnNodeClick(SkillNode node) => uiHandler.SetNode(node);
    void OnRelease(SkillNode node) => UpdatePrerequisites();

    /// <summary>
    /// 前提ノードの状態を更新
    /// </summary>
    public void UpdatePrerequisites()
    {
        foreach(var node in nodes)
        {
            // すでに解放済みならスキップ
            if(node.CurrentState == SkillNode.State.Released) continue;

            // 前提条件を確認
            if(node.InUnlock()) 
            {
                node.ChangeState(SkillNode.State.Unlocked);
            }
        }
    }

    void Update()
    {
        // ドラックでノードを移動させる
        if(Mouse.current.leftButton.isPressed)
        {
            RectTransform parentRect = nodeParent.parent as RectTransform;
            
            // ここでマウス位置を取得
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                parentRect,
                Mouse.current.position.ReadValue(),
                null,
                out Vector2 mousePos);

            // ドラッグ開始時にオフセットを計算
            if(!isDragging)
            {
                isDragging = true;
                dragOffset = nodeParent.anchoredPosition - mousePos;
            }

            // オフセットを適用して新しい位置を計算
            Vector2 newPos = mousePos + dragOffset;

            // 移動範囲を制限
            newPos.x = Mathf.Clamp(newPos.x, minX, maxX);
            newPos.y = Mathf.Clamp(newPos.y, minY, maxY);

            nodeParent.anchoredPosition = newPos;
        }
        else
        {
            isDragging = false;
        }

        // マウスホイールでズーム
        float scroll = Mouse.current.scroll.ReadValue().y;
        if(scroll != 0) nodeParent.localScale *= 1 + scroll * zoomSpeed;
        float scale = nodeParent.localScale.x;
        scale = Mathf.Clamp(scale, minZoom, maxZoom);
        nodeParent.localScale = Vector3.one * scale;
    }
}
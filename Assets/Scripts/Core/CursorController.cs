
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

public class CursorController : VirtualMouseInput
{
    // 再表示時のY位置（0=下端, 0.5=中央）
    const float ShowPositionYRatio = 0.3f;

    /// <summary>
    /// カーソルの表示/非表示を切り替える
    /// </summary>
    /// <param name="visible">表示するか</param>
    public void SetVisibility(bool visible)
    {
        bool restorePosition = visible && !cursorGraphic.enabled;
        bool useMousePosition = restorePosition && IsMouseActive();
        Vector2 mousePosition = useMousePosition ? Mouse.current.position.ReadValue() : Vector2.zero;

        enabled = visible;
        Cursor.visible = false;
        cursorGraphic.enabled = visible;

        // 再表示時、マウス使用中は再配置せずマウス位置に合わせ、それ以外は定位置に置く
        if (restorePosition)
        {
            if (useMousePosition)
            {
                SetCursorPosition(mousePosition);
            }
            else
            {
                MoveCursorToScreenCenter();
            }
        }
    }

    // 直近の入力がマウスか（ゲームパッド未接続、またはマウスの方が新しい）
    static bool IsMouseActive()
    {
        if (Mouse.current == null) return false;
        return Gamepad.current == null || Mouse.current.lastUpdateTime >= Gamepad.current.lastUpdateTime;
    }

    // マウス操作時も仮想カーソルをマウス位置に追従させる
    void Update()
    {
        if (!cursorGraphic.enabled) return;

        Mouse mouse = Mouse.current;
        if (mouse == null || mouse.delta.ReadValue() == Vector2.zero) return;

        SetCursorPosition(mouse.position.ReadValue());
    }

    /// <summary>
    /// 画面中央にカーソルを移動する
    /// </summary>
    void MoveCursorToScreenCenter()
    {
        SetCursorPosition(new Vector2(Screen.width * 0.5f, Screen.height * ShowPositionYRatio));
    }

    /// <summary>
    /// cursor再配置用（画面座標）
    /// </summary>
    /// <param name="screenPosition"></param>
    void SetCursorPosition(Vector2 screenPosition)
    {
        Canvas canvas = cursorGraphic.GetComponentInParent<Canvas>();

        if (virtualMouse != null)
        {
            InputState.Change(virtualMouse.position, screenPosition);
        }

        if (cursorTransform == null)
        {
            return;
        }

        CanvasScaler canvasScaler = cursorGraphic.GetComponentInParent<CanvasScaler>();
        if (canvas != null && canvasScaler != null)
        {
            float scaleX = canvas.pixelRect.xMax / canvasScaler.referenceResolution.x;
            float scaleY = canvas.pixelRect.yMax / canvasScaler.referenceResolution.y;
            screenPosition = new Vector2(screenPosition.x / scaleX, screenPosition.y / scaleY);
        }

        cursorTransform.anchoredPosition = screenPosition;
    }
}

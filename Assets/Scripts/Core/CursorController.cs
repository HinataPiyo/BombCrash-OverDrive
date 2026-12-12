
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

public class CursorController : VirtualMouseInput
{

    private void Start()
    {
        bool isVisible = !(GameManager.Instance.State == GameState.Playing || GameManager.Instance.State == GameState.SceneChange);
        SetVisibility(isVisible);
    }

    public void SetVisibility(bool visible)
    {
        // 再表示時は中央に置く
        if (visible && !cursorGraphic.enabled)
        {
            MoveCursorToScreenCenter();
        }

        Cursor.visible = visible;
        cursorGraphic.enabled = visible;
    }

    private void MoveCursorToScreenCenter()
    {
        Canvas canvas = cursorGraphic.GetComponentInParent<Canvas>();
        Vector2 screenPosition = canvas != null
            ? canvas.pixelRect.center
            : new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);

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

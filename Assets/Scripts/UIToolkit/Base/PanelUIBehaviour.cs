using UnityEngine;
using UnityEngine.UIElements;

public abstract class PanelUIBehaviour : MonoBehaviour
{
    protected virtual PanelRenderer Panel => GetComponent<PanelRenderer>();

    protected virtual void OnEnable()
    {
        Panel.RegisterUIReloadCallback(ReloadUI);
    }

    protected virtual void OnDisable()
    {
        Panel.UnregisterUIReloadCallback(ReloadUI);
        ClearUI();
    }

    void ReloadUI(PanelRenderer panel, VisualElement root, int version)
    {
        ClearUI();
        OnUIReload(panel, root, version);
    }

    protected abstract void OnUIReload(PanelRenderer panel, VisualElement root, int version);
    protected abstract void ClearUI();
}

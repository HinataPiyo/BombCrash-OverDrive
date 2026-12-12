using UnityEngine;
using UnityEngine.UI;

public abstract class TransitionButtonBase : MonoBehaviour
{
    Button btn;

    void Awake()
    {
        btn = GetComponent<Button>();
        btn.onClick.AddListener(ButtonOnClick);

        Initialize();
    }

    void OnDestroy()
    {
        if (btn != null) btn.onClick.RemoveListener(ButtonOnClick);
        Cleanup();
    }

    protected virtual void Initialize() { }
    protected virtual void Cleanup() { }

    protected abstract void ButtonOnClick();
}
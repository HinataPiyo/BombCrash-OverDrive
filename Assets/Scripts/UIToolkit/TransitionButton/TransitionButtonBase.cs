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

    protected virtual void Initialize() { }

    protected abstract void ButtonOnClick();
}
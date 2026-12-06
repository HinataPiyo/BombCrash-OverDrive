using UnityEngine;
using UnityEngine.UI;

public abstract class TransitionButtonBase : MonoBehaviour
{
    Button btn;

    void Awake()
    {
        btn = GetComponent<Button>();
        btn.onClick.AddListener(ButtonOnClick);
    }

    protected abstract void ButtonOnClick();
}
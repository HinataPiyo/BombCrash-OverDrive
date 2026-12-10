using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IconUI : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI count;
    [SerializeField] Image icon;
    [SerializeField] Animator anim;

    public void SetCount(string c) { count.text = c; }
    public void SetIcon(Sprite s) { icon.sprite = s; }


    public void Initialize(string c, Sprite s)
    {
        SetCount(c);
        SetIcon(s);
        gameObject.SetActive(false);
    }

    public void PopupAnimation()
    {
        gameObject.SetActive(true);
        anim.SetTrigger("popup");
    }
}
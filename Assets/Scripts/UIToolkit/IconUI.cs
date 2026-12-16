using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IconUI : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI count;
    [SerializeField] Image icon;
    [SerializeField] Animator anim;

    Transform trackingTarget;
    Vector2 offset;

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

    public void PopupAnimation(Transform target, Vector2 off)
    {
        trackingTarget = target;
        offset = off;
        PopupAnimation();
    }

    void Update()
    {
        if(trackingTarget != null)
            transform.position = trackingTarget.position + (Vector3)offset;
    }
}
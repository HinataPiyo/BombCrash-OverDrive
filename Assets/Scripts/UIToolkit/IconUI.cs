using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IconUI : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI count;
    [SerializeField] Image icon;

    public void SetCount(string c) { count.text = c; }
    public void SetIcon(Sprite s) { icon.sprite = s; }
}
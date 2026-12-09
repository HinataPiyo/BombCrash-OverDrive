using TMPro;
using UnityEngine;

public class TextUI : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI text;

    public void SetText(string t) => text.text = t;
}
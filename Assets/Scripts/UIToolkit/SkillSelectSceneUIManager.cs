using UnityEngine;
using UnityEngine.UIElements;

public class SkillSelectSceneUIManager : MonoBehaviour
{
    public static SkillSelectSceneUIManager I { get; private set; }
    UIDocument uiDoc;

    void Awake()
    {
        if(I == null) I = this;

        uiDoc = GetComponent<UIDocument>();
    }

    /// <summary>
    /// パネルを表示するかどうか
    /// </summary>
    public void DisplayPanel(bool display)
    {
        uiDoc.enabled = display;
    }
}
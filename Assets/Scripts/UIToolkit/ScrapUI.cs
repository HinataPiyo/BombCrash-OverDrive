using TMPro;
using UnityEngine;

public class ScrapUI : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI text;

    void OnEnable()
    {
        ScrapResource.OnChange += UpdateScrapView;
        UpdateScrapView();
    }

    void UpdateScrapView()
    {
        // int型で0の場合表示されないので0を明示的に表示
        if(ScrapResource.Get() == 0)
            text.text = "0";
        else
            text.text = ScrapResource.GetString();
    }

    void OnDisable()
    {
        ScrapResource.OnChange -= UpdateScrapView;
    }
}
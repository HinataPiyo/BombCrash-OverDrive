using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TransferCodeUIController : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI createdCode;
    [SerializeField] TMP_InputField codeInput;
    [SerializeField] Button createButton;       // コード生成
    [SerializeField] Button loadButton;       // コード読み込み

    void OnEnable()
    {
        createdCode.text = "";
        codeInput.text = "";
        
        createButton.onClick.AddListener(OnCreate);
        loadButton.onClick.AddListener(OnLoad);
    }

    void OnDisable()
    {
        createButton.onClick.RemoveListener(OnCreate);
        loadButton.onClick.RemoveListener(OnLoad);
    }

    void OnCreate()
    {   
        createdCode.text = TransferCodeCodec.Encode(GameManager.Instance.CreateSaveData());
    }

    void OnLoad()
    {
        if (!TransferCodeCodec.TryDecode(codeInput.text, out PlayerSaveData data, out string error))
        {
            Debug.LogWarning(error);
            return;
        }

        if (GameManager.Instance.ImportPlayerData(data))
            Debug.Log("引継ぎデータを読み込みました。");
        else
            Debug.LogWarning("引継ぎデータを読み込めませんでした。");
    }
}
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

/// <summary>
/// 画面上のgoto-homeボタンを押下したら確認画面
/// そこではいかいいえのボタンを押す
/// 確認画面ではGameStateをPausedにする
/// </summary>
public class GoToHomePanelController : PanelUIBehaviour
{
    GameManager gameManager;
    Button homeButton;
    Button yesButton;
    Button noButton;
    VisualElement confirmation;
    InputAction openConfirmationAction;
    bool isShowing;

    protected override void OnEnable()
    {
        base.OnEnable();
        Subscribe();
        openConfirmationAction = new InputAction("OpenHomeConfirmation", InputActionType.Button);
        openConfirmationAction.AddBinding("<Keyboard>/escape");
        openConfirmationAction.AddBinding("<Gamepad>/start");
        openConfirmationAction.performed += OnOpenConfirmation;
        openConfirmationAction.Enable();
    }

    void Start()
    {
        Subscribe();
        if (gameManager == null)
        {
            Debug.LogError("GameManager is required for the home confirmation panel.", this);
            enabled = false;
        }
    }

    protected override void OnDisable()
    {
        if (openConfirmationAction != null)
        {
            openConfirmationAction.performed -= OnOpenConfirmation;
            openConfirmationAction.Disable();
            openConfirmationAction.Dispose();
            openConfirmationAction = null;
        }

        if (gameManager != null)
        {
            gameManager.OnGameStateChanged -= OnGameStateChanged;
            if (isShowing && gameManager.State == GameState.Paused)
                gameManager.ChangeState(GameState.Playing);
        }

        isShowing = false;
        gameManager = null;
        base.OnDisable();
    }

    void Subscribe()
    {
        if (gameManager != null) return;
        gameManager = GameManager.Instance;
        if (gameManager == null) return;

        gameManager.OnGameStateChanged += OnGameStateChanged;
        UpdateHomeButton();
    }

    protected override void OnUIReload(PanelRenderer panel, VisualElement root, int version)
    {
        homeButton = root.Q<VisualElement>("goto-home")?.Q<Button>();
        confirmation = root.Q<VisualElement>("goto-home-confirmation");
        yesButton = confirmation?.Q<Button>("yes-button");
        noButton = confirmation?.Q<Button>("no-button");

        if (homeButton == null || confirmation == null || yesButton == null || noButton == null)
        {
            Debug.LogError("Home confirmation UI is missing a required element.", this);
            CloseConfirmation();
            return;
        }

        homeButton.clicked += ShowConfirmation;
        yesButton.clicked += ReturnHome;
        noButton.clicked += CloseConfirmation;
        confirmation.style.display = isShowing ? DisplayStyle.Flex : DisplayStyle.None;
        UpdateHomeButton();
    }

    protected override void ClearUI()
    {
        if (homeButton != null) homeButton.clicked -= ShowConfirmation;
        if (yesButton != null) yesButton.clicked -= ReturnHome;
        if (noButton != null) noButton.clicked -= CloseConfirmation;
        homeButton = null;
        yesButton = null;
        noButton = null;
        confirmation = null;
    }

    void ShowConfirmation()
    {
        if (gameManager == null || gameManager.State != GameState.Playing || isShowing) return;
        if (homeButton == null || confirmation == null || yesButton == null || noButton == null)
        {
            Debug.LogError("Home confirmation UI is not ready.", this);
            return;
        }

        isShowing = true;
        confirmation.style.display = DisplayStyle.Flex;
        gameManager.ChangeState(GameState.Paused);
    }

    void OnOpenConfirmation(InputAction.CallbackContext context)
    {
        ShowConfirmation();
    }

    void CloseConfirmation()
    {
        bool wasShowing = isShowing;
        isShowing = false;
        if (confirmation != null) confirmation.style.display = DisplayStyle.None;

        if (wasShowing && gameManager != null && gameManager.State == GameState.Paused)
            gameManager.ChangeState(GameState.Playing);
        else
            UpdateHomeButton();
    }

    void ReturnHome()
    {
        if (!isShowing || gameManager == null || gameManager.State != GameState.Paused) return;
        if (SceneChangeManager.Instance == null)
        {
            Debug.LogError("SceneChangeManager is required to return home.", this);
            return;
        }

        SceneChangeManager.Instance.ChangeScene(SceneChangeManager.SceneName.Home);
    }

    void OnGameStateChanged(GameState state)
    {
        if (isShowing && state != GameState.Paused)
        {
            isShowing = false;
            if (confirmation != null) confirmation.style.display = DisplayStyle.None;
        }
        UpdateHomeButton();
    }

    void UpdateHomeButton()
    {
        if (homeButton != null)
            homeButton.SetEnabled(gameManager != null && gameManager.State == GameState.Playing && !isShowing);
    }
}
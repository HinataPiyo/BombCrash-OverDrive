using UnityEngine;

public class LightAnimation : MonoBehaviour
{
    [SerializeField] Animator anim;
    bool isAnimating;
    EnemySpawnController spawnController;
    bool started;

    void OnEnable()
    {
        if (started) Subscribe();
    }

    void Start()
    {
        started = true;
        Subscribe();
    }

    void Subscribe()
    {
        spawnController = EnemySpawnController.Instance;
        spawnController.OnDamage += OnDamage;
    }

    void OnDisable()
    {
        if (spawnController != null) spawnController.OnDamage -= OnDamage;
    }

    void OnDamage(Vector2 position, float damage, bool hasTakenDamage)
    {
        if(!isAnimating)
        {
            anim.SetTrigger("Damage");
            isAnimating = true;
        }
    }

    /// <summary>
    /// アニメーション終了時に呼ばれる
    /// </summary>
    public void OnAnimationEnd()
    {
        isAnimating = false;
    }
}
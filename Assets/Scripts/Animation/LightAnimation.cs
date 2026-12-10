using UnityEngine;

public class LightAnimation : MonoBehaviour
{
    [SerializeField] Animator anim;
    bool isAnimating;

    void Start()
    {
        EnemySpawnController.Instance.OnDamage += (pos, dmg) => OnDamage();
    }

    void OnDamage()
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
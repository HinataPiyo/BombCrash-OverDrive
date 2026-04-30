using UnityEngine;

[RequireComponent(typeof(DamageHandler))]
public class EnemyController : MonoBehaviour
{
    DamageHandler damageHandler;
    Animator anim;

    void Awake()
    {
        damageHandler = GetComponent<DamageHandler>();
        anim = GetComponentInChildren<Animator>();
        damageHandler.Initialize(10f, HitAnimation);
    }

    void HitAnimation() => anim.SetTrigger("Hit");

}
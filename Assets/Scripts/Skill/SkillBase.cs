using UnityEngine;

public interface ICircleDamageable {
    Collider2D GetCircleCollider();
    Collider2D[] GetCircleAllColliders();
}

public interface IActivatable {
    void Activate();
    void Deactivate();
}
/// <summary>
/// スキルの基底クラス
/// </summary>
public class SkillBase : MonoBehaviour
{
    
}
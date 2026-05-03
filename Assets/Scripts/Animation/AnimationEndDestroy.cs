using UnityEngine;

public class AnimationEndDestroy : MonoBehaviour
{
    public void DestroyParent() => Destroy(transform.parent.gameObject); 
}
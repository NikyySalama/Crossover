using UnityEngine;

public class UIAnimationSoundTrigger : MonoBehaviour
{
    // Called by Animation Events on the same GameObject as the Animator.
    public void LevelTextShrinking()
    {
        ActionsManager.Instance?.LevelTextShrinking();
    }
}

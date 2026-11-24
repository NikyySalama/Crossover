using UnityEngine;

public class PlayerImpactEffects : MonoBehaviour
{
    [SerializeField]
    private ParticleSystem defeatParticlesPrefab;

    [SerializeField]
    private Vector3 impactOffset = new Vector3(0f, 0.25f, 0f);

    private void Start()
    {
        if (ActionsManager.Instance != null)
        {
            ActionsManager.Instance.OnGameOver += PlayDefeatImpact;
        }
    }

    private void OnDestroy()
    {
        if (ActionsManager.Instance != null)
        {
            ActionsManager.Instance.OnGameOver -= PlayDefeatImpact;
        }
    }

    private void PlayDefeatImpact()
    {
        Instantiate(defeatParticlesPrefab, transform.position + impactOffset, Quaternion.identity);
    }
}

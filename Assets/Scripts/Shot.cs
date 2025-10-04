using UnityEngine;

public class Shot : MonoBehaviour
{
    public float timeToLive = 5f;
    private float _lifeTimer;

    private void Update()
    {
        _lifeTimer += Time.deltaTime;

        if (_lifeTimer >= timeToLive)
        {
            Destroy(gameObject);
        }
    }
}

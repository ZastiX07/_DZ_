using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private Platform _mainPlatform;
    [SerializeField] private GameObject _cubePrefab;
    [SerializeField] private Vector2 _spawnAreaSize = new Vector2(5f, 5f);
    [SerializeField] private float _spawnHeight = 5f;
    [SerializeField] private float _cooldown = 1.5f;

    private void Start()
    {
        InvokeRepeating(nameof(SpawnRandom), 0f, _cooldown);
    }

    private void SpawnRandom()
    {
        int count = Random.Range(1, 4);
        Spawn(count);
    }

    public void Spawn(int count)
    {
        for (int i = 0; i < count; i++)
        {
            Vector3 randomPosition = GetRandomSpawnPosition();
            Instantiate(_cubePrefab, randomPosition, Quaternion.identity);
        }
    }

    private Vector3 GetRandomSpawnPosition()
    {
        Vector3 randomPos = new Vector3(
            Random.Range(-_spawnAreaSize.x, _spawnAreaSize.x),
            _spawnHeight,
            Random.Range(-_spawnAreaSize.y, _spawnAreaSize.y)
        );

        Vector3 platformPos = _mainPlatform.transform.position;

        return platformPos + randomPos;
    }
}
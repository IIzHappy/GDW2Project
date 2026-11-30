using UnityEngine;

[CreateAssetMenu(fileName = "Enemy Spawner", menuName = "New Enemy Spawner")]
[System.Serializable]
public class EnemySpawner : ScriptableObject
{
    [SerializeField] GameObject _enemy;
    [SerializeField] bool _isBoss;

    public virtual void SpawnEnemy(Vector3 position)
    {
        GameObject enemy = Instantiate(_enemy, position, Quaternion.identity, enemyManager.Instance.gameObject.transform);
        enemyManager.Instance.EnemySpawned(_isBoss);
        enemy.GetComponent<EnemyController>()._isBoss = _isBoss;
    }
}

using System.Collections.Generic;
using UnityEngine;

namespace SyriaLiberation.World
{
    public class TrafficAndPedestrianSpawner : MonoBehaviour
    {
        [Header("الحدود لتحسين الأداء")]
        public Transform player;
        public float activeRadius = 110f;
        public int maxActiveVehicles = 14;
        public int maxActivePedestrians = 20;

        [Header("نماذج أولية (Prefabs)")]
        public List<GameObject> vehiclePrefabs = new();
        public List<GameObject> pedestrianPrefabs = new();
        public List<Transform> roadWaypoints = new();
        public List<Transform> sidewalkWaypoints = new();

        private readonly List<GameObject> _spawnedVehicles = new();
        private readonly List<GameObject> _spawnedPedestrians = new();
        private float _timer;

        private void Update()
        {
            if (player == null) return;

            _timer += Time.deltaTime;
            if (_timer < 1.5f) return;
            _timer = 0f;

            CleanupDistant(_spawnedVehicles);
            CleanupDistant(_spawnedPedestrians);

            TrySpawn(vehiclePrefabs, roadWaypoints, _spawnedVehicles, maxActiveVehicles);
            TrySpawn(pedestrianPrefabs, sidewalkWaypoints, _spawnedPedestrians, maxActivePedestrians);
        }

        private void CleanupDistant(List<GameObject> pool)
        {
            for (int i = pool.Count - 1; i >= 0; i--)
            {
                var go = pool[i];
                if (go == null) { pool.RemoveAt(i); continue; }

                if (Vector3.Distance(player.position, go.transform.position) > activeRadius * 1.35f)
                {
                    Destroy(go);
                    pool.RemoveAt(i);
                }
            }
        }

        private void TrySpawn(List<GameObject> prefabs, List<Transform> points, List<GameObject> pool, int maxCount)
        {
            if (pool.Count >= maxCount || prefabs.Count == 0 || points.Count == 0) return;

            Transform wp = points[Random.Range(0, points.Count)];
            float dist = Vector3.Distance(player.position, wp.position);
            if (dist < 25f || dist > activeRadius) return;

            GameObject prefab = prefabs[Random.Range(0, prefabs.Count)];
            GameObject instance = Instantiate(prefab, wp.position, wp.rotation);
            pool.Add(instance);
        }
    }
}

using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class SpiderSpawner : MonoBehaviour
{
    public DrivingSurfaceManager DrivingSurfaceManager;
    public PackageSpawner PackageSpawner;   // referencia al spawner del paquete
    public SpiderBehaviour Spider;
    public GameObject SpiderPrefab;

    [Tooltip("Distancia mínima en metros entre la araña y el paquete")]
    public float MinDistanceFromPackage = 0.5f;
    public int MaxAttempts = 20;

    public void SpawnSpider(ARPlane plane)
    {
        var position = FindPositionAwayFromPackage(plane);

        var clone = Instantiate(SpiderPrefab);
        clone.transform.position = position;
        Spider = clone.GetComponent<SpiderBehaviour>();
    }

    private Vector3 FindPositionAwayFromPackage(ARPlane plane)
    {
        Vector3 candidate = PackageSpawner.FindRandomLocation(plane);

        // Si no hay paquete todavía, cualquier posición vale.
        if (PackageSpawner == null || PackageSpawner.Package == null)
            return candidate;

        Vector3 packagePos = PackageSpawner.Package.transform.position;

        for (int i = 0; i < MaxAttempts; i++)
        {
            candidate = PackageSpawner.FindRandomLocation(plane);

            // Distancia solo en el plano (ignora la altura).
            var a = new Vector2(candidate.x, candidate.z);
            var b = new Vector2(packagePos.x, packagePos.z);
            if (Vector2.Distance(a, b) >= MinDistanceFromPackage)
                return candidate;
        }

        // Si tras varios intentos no hay sitio (plano pequeño), usa la última.
        return candidate;
    }

    private void Update()
    {
        var lockedPlane = DrivingSurfaceManager.LockedPlane;
        if (lockedPlane != null && Spider == null)
        {
            SpawnSpider(lockedPlane);
        }
    }
}
using UnityEngine;

public class NeonRidgeBootstrap : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void CreateVerticalSlice()
    {
        var bootstrap = new GameObject("Neon Ridge Bootstrap").AddComponent<NeonRidgeBootstrap>();
        bootstrap.Build();
    }

    private Transform bike;

    private void Build()
    {
        RenderSettings.ambientLight = new Color(0.32f, 0.23f, 0.20f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.72f, 0.32f, 0.18f);
        RenderSettings.fogDensity = 0.006f;

        CreateLight();
        CreateWorld();
        bike = CreateBike();
        CreateCamera();
        CreateEnemies();

        var hud = gameObject.AddComponent<NeonRidgeHud>();
        hud.player = bike;
    }

    private void CreateLight()
    {
        var lightObject = new GameObject("Sun");
        var light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.color = new Color(1f, 0.62f, 0.38f);
        light.intensity = 1.35f;
        lightObject.transform.rotation = Quaternion.Euler(42f, -32f, 0f);
    }

    private void CreateWorld()
    {
        CreateCube("Badlands", new Vector3(0f, -0.5f, 0f), new Vector3(260f, 1f, 260f),
            new Color(0.42f, 0.16f, 0.08f));

        for (int i = -2; i <= 2; i++)
        {
            CreateCube("Canyon West " + i, new Vector3(-55f + i * 4f, 16f, i * 38f),
                new Vector3(18f, 32f, 70f), new Color(0.25f, 0.075f, 0.045f));
            CreateCube("Canyon East " + i, new Vector3(55f - i * 4f, 16f, i * 38f),
                new Vector3(18f, 32f, 70f), new Color(0.25f, 0.075f, 0.045f));
        }

        for (int z = -100; z < 140; z += 28)
        {
            CreateNeonTower(new Vector3(-42f - Random.Range(0f, 10f), 0f, z), 18f + Random.Range(0f, 18f),
                new Color(0f, 0.85f, 1f));
            CreateNeonTower(new Vector3(42f + Random.Range(0f, 10f), 0f, z + 12f), 16f + Random.Range(0f, 16f),
                new Color(1f, 0.15f, 0.55f));
        }

        for (int i = 0; i < 30; i++)
        {
            var wreck = CreateCube("Scrap Wreck " + i,
                new Vector3(Random.Range(-24f, 24f), 0.5f, Random.Range(-90f, 120f)),
                new Vector3(Random.Range(1f, 4f), Random.Range(0.5f, 2f), Random.Range(2f, 7f)),
                new Color(Random.Range(0.08f, 0.22f), Random.Range(0.08f, 0.16f), Random.Range(0.08f, 0.12f)));
            wreck.transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), Random.Range(-8f, 8f));
        }
    }

    private void CreateNeonTower(Vector3 position, float height, Color neon)
    {
        CreateCube("Scrap Tower", position + Vector3.up * (height * 0.5f),
            new Vector3(Random.Range(5f, 10f), height, Random.Range(5f, 10f)),
            new Color(0.12f, 0.13f, 0.16f));

        var sign = CreateCube("Neon Sign", position + new Vector3(0f, height * 0.55f, -5f),
            new Vector3(0.25f, 2f, 7f), neon);
        sign.transform.localScale = new Vector3(0.25f, 2f, 7f);
        sign.GetComponent<Renderer>().material.EnableKeyword("_EMISSION");
        sign.GetComponent<Renderer>().material.SetColor("_EmissionColor", neon * 2f);
    }

    private Transform CreateBike()
    {
        var root = new GameObject("Player Outlaw Bike");
        root.transform.position = new Vector3(0f, 1f, 0f);
        var body = CreateCube("Bike Frame", root.transform.position + Vector3.up * 0.15f,
            new Vector3(1.2f, 0.55f, 3.2f), new Color(0.08f, 0.09f, 0.12f), root.transform);
        body.GetComponent<Collider>().enabled = false;

        for (int i = -1; i <= 1; i += 2)
        {
            var wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            wheel.name = i < 0 ? "Rear Wheel" : "Front Wheel";
            wheel.transform.SetParent(root.transform);
            wheel.transform.position = root.transform.position + new Vector3(0f, -0.15f, i * 1.25f);
            wheel.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
            wheel.transform.localScale = new Vector3(0.85f, 0.16f, 0.85f);
            wheel.GetComponent<Renderer>().material.color = Color.black;
        }

        var rb = root.AddComponent<Rigidbody>();
        rb.mass = 160f;
        rb.drag = 0.35f;
        rb.angularDrag = 5f;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        root.AddComponent<BoxCollider>().size = new Vector3(1.2f, 0.7f, 3.2f);
        root.AddComponent<BikeController>();
        root.AddComponent<BikeCombat>();
        return root.transform;
    }

    private void CreateCamera()
    {
        var cameraObject = new GameObject("Main Camera");
        var camera = cameraObject.AddComponent<Camera>();
        camera.tag = "MainCamera";
        camera.fieldOfView = 68f;
        cameraObject.transform.position = bike.position + new Vector3(0f, 5f, -9f);
        var follow = cameraObject.AddComponent<CameraFollow>();
        follow.target = bike;
        cameraObject.AddComponent<AudioListener>();
    }

    private void CreateEnemies()
    {
        for (int i = 0; i < 5; i++)
        {
            var enemy = CreateCube("Sand Raider " + i,
                new Vector3(Random.Range(-18f, 18f), 1f, Random.Range(18f, 80f)),
                new Vector3(1.5f, 1f, 2.8f), new Color(0.22f, 0.11f, 0.08f));
            var rb = enemy.AddComponent<Rigidbody>();
            rb.mass = 100f;
            rb.drag = 0.4f;
            rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            var raider = enemy.AddComponent<EnemyRaider>();
            raider.Initialize(bike);
        }
    }

    private GameObject CreateCube(string name, Vector3 position, Vector3 scale, Color color,
        Transform parent = null)
    {
        var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.name = name;
        cube.transform.position = position;
        cube.transform.localScale = scale;
        if (parent != null) cube.transform.SetParent(parent);
        cube.GetComponent<Renderer>().material.color = color;
        return cube;
    }
}

public class NeonRidgeHud : MonoBehaviour
{
    public Transform player;

    private void OnGUI()
    {
        if (player == null) return;
        var combat = player.GetComponent<BikeCombat>();
        var rigidbody = player.GetComponent<Rigidbody>();
        GUI.Box(new Rect(20, 20, 260, 92), "NEON RIDGE // OUTLAW RUN");
        GUI.Label(new Rect(35, 48, 230, 22), "Hull Integrity: " + (combat != null ? combat.health.ToString() : "N/A"));
        GUI.Label(new Rect(35, 72, 230, 22), "Speed: " + (rigidbody != null ? (rigidbody.velocity.magnitude * 3.6f).ToString("0") : "0") + " km/h");
        GUI.Label(new Rect(Screen.width - 290, 20, 270, 92), "W/S Accelerate  |  A/D Steer\nSHIFT Boost  |  SPACE Brake\nMOUSE1 Fire");
        GUI.Label(new Rect(Screen.width * 0.5f - 120f, Screen.height - 48f, 240f, 30f), "OBJECTIVE: SURVIVE THE RAIDER AMBUSH");
    }
}

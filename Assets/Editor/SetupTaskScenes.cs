using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class SetupTaskScenes
{
    [MenuItem("Tools/Setup All 3D Physics Task Scenes")]
    public static void BuildAllScenes()
    {
        BuildTask1Scene();
        BuildTask2Scene();
        BuildTask3Scene();
        BuildTask4Scene();
        RegisterBuildScenes();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    public static void RegisterBuildScenes()
    {
        string[] paths =
        {
            "Assets/Task1_Explosion3D/Task1_Explosion3D.unity",
            "Assets/Task2_DragAndDrop3D/Task2_DragAndDrop3D.unity",
            "Assets/Task3_WreckingBall3D/Task3_WreckingBall3D.unity",
            "Assets/Task4_Car3D/Task4_Car3D.unity"
        };

        var scenes = new EditorBuildSettingsScene[paths.Length];
        for (int i = 0; i < paths.Length; i++)
            scenes[i] = new EditorBuildSettingsScene(paths[i], true);

        EditorBuildSettings.scenes = scenes;
    }

    static Scene CreateBaseScene(out Camera mainCam)
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        mainCam = Camera.main;
        if (mainCam != null)
        {
            mainCam.transform.position = new Vector3(0f, 5f, -12f);
            mainCam.transform.LookAt(new Vector3(0f, 1.5f, 0f));
        }

        var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.position = Vector3.zero;
        ground.transform.localScale = new Vector3(5f, 1f, 5f);

        return scene;
    }

    static void BuildTask1Scene()
    {
        Scene scene = CreateBaseScene(out _);

        for (int y = 0; y < 3; y++)
        {
            for (int x = -1; x <= 1; x++)
            {
                for (int z = -1; z <= 1; z++)
                {
                    if (x == 0 && z == 0 && y == 0) continue;
                    var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    cube.name = $"Box_{x}_{y}_{z}";
                    cube.transform.position = new Vector3(x * 1.4f, 0.55f + y * 1.1f, z * 1.4f);
                    cube.AddComponent<Rigidbody>().mass = 1f;
                }
            }
        }

        var explosion = new GameObject("Explosion3D");
        explosion.transform.position = new Vector3(0f, 0.5f, 0f);
        explosion.AddComponent<Explosion3D>();

        EditorSceneManager.SaveScene(scene, "Assets/Task1_Explosion3D/Task1_Explosion3D.unity");
    }

    static void BuildTask2Scene()
    {
        Scene scene = CreateBaseScene(out Camera cam);
        if (cam != null)
            cam.gameObject.AddComponent<PhysicsDragAndDrop3D>();

        for (int i = 0; i < 6; i++)
        {
            var obj = GameObject.CreatePrimitive(i % 2 == 0 ? PrimitiveType.Cube : PrimitiveType.Sphere);
            obj.name = "DraggableObject_" + i;
            obj.transform.position = new Vector3((i - 2.5f) * 1.8f, 1.2f + (i % 3), 0f);
            var rb = obj.AddComponent<Rigidbody>();
            rb.mass = 1.5f;
            rb.linearDamping = 0.5f;
            rb.angularDamping = 1.5f;
        }

        EditorSceneManager.SaveScene(scene, "Assets/Task2_DragAndDrop3D/Task2_DragAndDrop3D.unity");
    }

    static void BuildTask3Scene()
    {
        Scene scene = CreateBaseScene(out Camera cam);
        if (cam != null)
        {
            cam.transform.position = new Vector3(0f, 5f, -15f);
            cam.transform.LookAt(new Vector3(0f, 3f, 0f));
        }

        var platform = GameObject.CreatePrimitive(PrimitiveType.Cube);
        platform.name = "MovingPlatform";
        platform.transform.position = new Vector3(0f, 8f, 0f);
        platform.transform.localScale = new Vector3(2.5f, 0.4f, 1.5f);
        platform.AddComponent<Rigidbody>().isKinematic = true;
        platform.AddComponent<MovingPlatform3D>();
        platform.AddComponent<WreckingBallChain3D>();

        for (int y = 0; y < 4; y++)
        {
            for (int x = -1; x <= 1; x++)
            {
                var block = GameObject.CreatePrimitive(PrimitiveType.Cube);
                block.name = $"WallBlock_{x}_{y}";
                block.transform.position = new Vector3(x * 1.1f, 0.5f + y * 1.05f, 0f);
                block.AddComponent<Rigidbody>().mass = 1f;
            }
        }

        EditorSceneManager.SaveScene(scene, "Assets/Task3_WreckingBall3D/Task3_WreckingBall3D.unity");
    }

    static void BuildTask4Scene()
    {
        Scene scene = CreateBaseScene(out Camera cam);
        if (cam != null)
        {
            cam.transform.position = new Vector3(0f, 4.5f, -13f);
            cam.transform.LookAt(new Vector3(0f, 1.2f, 0f));
        }

        var ramp = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ramp.name = "Ramp";
        ramp.transform.position = new Vector3(8f, 0.35f, 0f);
        ramp.transform.rotation = Quaternion.Euler(0f, 0f, 12f);
        ramp.transform.localScale = new Vector3(4f, 0.3f, 4f);

        var carRoot = new GameObject("MotorCar3D");
        carRoot.transform.position = new Vector3(0f, 1.2f, 0f);

        var chassis = GameObject.CreatePrimitive(PrimitiveType.Cube);
        chassis.name = "Chassis";
        chassis.transform.SetParent(carRoot.transform, false);
        chassis.transform.localPosition = new Vector3(0f, 0.3f, 0f);
        chassis.transform.localScale = new Vector3(3.2f, 0.6f, 1.6f);
        var carRb = chassis.AddComponent<Rigidbody>();
        carRb.mass = 10f;

        var cabin = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cabin.name = "Cabin";
        cabin.transform.SetParent(chassis.transform, false);
        cabin.transform.localPosition = new Vector3(-0.1f, 0.85f, 0f);
        cabin.transform.localScale = new Vector3(0.5f, 0.8f, 0.85f);
        Object.DestroyImmediate(cabin.GetComponent<Collider>());

        var wheelMat = new PhysicsMaterial("WheelGrip")
        {
            dynamicFriction = 1f,
            staticFriction = 1f,
            bounciness = 0f
        };
        AssetDatabase.CreateAsset(wheelMat, "Assets/Task4_Car3D/WheelGrip.physicsMaterial");

        Vector3[] wheelOffsets =
        {
            new Vector3(-1.1f, -0.1f,  0.95f),
            new Vector3( 1.1f, -0.1f,  0.95f),
            new Vector3(-1.1f, -0.1f, -0.95f),
            new Vector3( 1.1f, -0.1f, -0.95f)
        };

        var joints = new HingeJoint[wheelOffsets.Length];
        for (int i = 0; i < wheelOffsets.Length; i++)
        {
            var wheel = new GameObject("Wheel_" + i);
            wheel.transform.SetParent(carRoot.transform, false);
            wheel.transform.localPosition = wheelOffsets[i];

            var col = wheel.AddComponent<SphereCollider>();
            col.radius = 0.45f;
            col.sharedMaterial = wheelMat;

            var visual = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            visual.name = "WheelVisual";
            Object.DestroyImmediate(visual.GetComponent<Collider>());
            visual.transform.SetParent(wheel.transform, false);
            visual.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            visual.transform.localScale = new Vector3(0.9f, 0.18f, 0.9f);

            wheel.AddComponent<Rigidbody>().mass = 2f;

            var joint = wheel.AddComponent<HingeJoint>();
            joint.connectedBody = carRb;
            joint.axis = new Vector3(0f, 0f, -1f);
            joint.enableCollision = false;
            joints[i] = joint;
        }

        var motorCar = carRoot.AddComponent<MotorCar3D>();
        motorCar.motorWheels = joints;

        EditorSceneManager.SaveScene(scene, "Assets/Task4_Car3D/Task4_Car3D.unity");
    }
}

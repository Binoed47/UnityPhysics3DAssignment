using UnityEngine;

public class WreckingBallChain3D : MonoBehaviour
{
    public Rigidbody platformAnchor;
    public int linkCount = 7;
    public float linkLength = 0.6f;
    public float linkMass = 10f;

    public float ballRadius = 0.9f;
    public float ballMass = 25f;
    public Material chainMaterial;
    public Material ballMaterial;

    void Start()
    {
        if (platformAnchor == null)
            platformAnchor = GetComponent<Rigidbody>();

        if (platformAnchor != null)
            BuildChain();
    }

    void BuildChain()
    {
        Rigidbody prev = platformAnchor;
        Vector3 anchorWorld = platformAnchor.transform.position - new Vector3(0f, 0.25f, 0f);

        for (int i = 0; i < linkCount; i++)
        {
            var link = new GameObject("ChainLink_" + i);
            link.transform.position = anchorWorld - new Vector3(0f, linkLength * 0.5f, 0f);

            var visual = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            visual.name = "Visual";
            Destroy(visual.GetComponent<Collider>());
            visual.transform.SetParent(link.transform, false);
            visual.transform.localScale = new Vector3(0.18f, linkLength * 0.5f, 0.18f);
            if (chainMaterial != null)
                visual.GetComponent<Renderer>().sharedMaterial = chainMaterial;

            var col = link.AddComponent<CapsuleCollider>();
            col.radius = 0.09f;
            col.height = linkLength;

            var rb = link.AddComponent<Rigidbody>();
            rb.mass = linkMass;
            rb.linearDamping = 0.1f;
            rb.angularDamping = 0.3f;
            rb.solverIterations = 12;
            rb.solverVelocityIterations = 6;

            Vector3 prevAnchor = i == 0
                ? platformAnchor.transform.InverseTransformPoint(anchorWorld)
                : new Vector3(0f, -linkLength * 0.5f, 0f);

            AttachJoint(link, prev, new Vector3(0f, linkLength * 0.5f, 0f), prevAnchor);
            prev = rb;
            anchorWorld -= new Vector3(0f, linkLength, 0f);
        }

        var ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        ball.name = "WreckingBall";
        ball.transform.position = anchorWorld - new Vector3(0f, ballRadius, 0f);
        ball.transform.localScale = Vector3.one * (ballRadius * 2f);

        if (ballMaterial != null)
            ball.GetComponent<Renderer>().sharedMaterial = ballMaterial;

        var ballRb = ball.AddComponent<Rigidbody>();
        ballRb.mass = ballMass;
        ballRb.linearDamping = 0.05f;
        ballRb.angularDamping = 0.1f;
        ballRb.solverIterations = 12;
        ballRb.solverVelocityIterations = 6;

        AttachJoint(ball, prev, new Vector3(0f, 0.5f, 0f), new Vector3(0f, -linkLength * 0.5f, 0f));
    }

    static void AttachJoint(GameObject obj, Rigidbody target, Vector3 localAnchor, Vector3 connectedAnchor)
    {
        var joint = obj.AddComponent<ConfigurableJoint>();
        joint.connectedBody = target;
        joint.autoConfigureConnectedAnchor = false;
        joint.anchor = localAnchor;
        joint.connectedAnchor = connectedAnchor;

        joint.xMotion = ConfigurableJointMotion.Locked;
        joint.yMotion = ConfigurableJointMotion.Locked;
        joint.zMotion = ConfigurableJointMotion.Locked;
        joint.angularXMotion = ConfigurableJointMotion.Free;
        joint.angularYMotion = ConfigurableJointMotion.Free;
        joint.angularZMotion = ConfigurableJointMotion.Free;

        joint.projectionMode = JointProjectionMode.PositionAndRotation;
        joint.projectionDistance = 0.01f;
        joint.projectionAngle = 1f;
        joint.enableCollision = false;
    }
}

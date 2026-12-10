using UnityEngine;
using UnityEngine.InputSystem;

public class PhysicsDragAndDrop3D : MonoBehaviour
{
    public LayerMask draggableLayers = ~0;
    public float springStrength = 350f;
    public float springDamper = 35f;
    public float dragLinearDamping = 8f;
    public float dragAngularDamping = 10f;
    [Range(0f, 1f)] public float releaseSpinKeep = 0.25f;
    public float scrollDistanceSpeed = 0.01f;
    public float minGrabDistance = 1.5f;
    public float maxGrabDistance = 30f;

    public LayerMask attractionLayers = ~0;
    public float attractionRadius = 8f;
    public float attractionForce = 40f;
    public float attractionDamping = 4f;
    public float defaultAttractionDepth = 10f;

    Camera cam;
    Rigidbody anchorRb;
    SpringJoint springJoint;
    Rigidbody grabbedRb;
    float prevLinearDamping;
    float prevAngularDamping;
    float grabDistance;
    Vector3 attractionPoint;
    bool attracting;

    void Awake()
    {
        cam = Camera.main;

        var anchor = new GameObject("DragAnchor3D");
        anchor.transform.SetParent(transform);
        anchorRb = anchor.AddComponent<Rigidbody>();
        anchorRb.isKinematic = true;
        anchorRb.useGravity = false;
    }

    void Update()
    {
        if (cam == null) cam = Camera.main;
        if (cam == null || Mouse.current == null) return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
            TryGrab();
        else if (Mouse.current.leftButton.wasReleasedThisFrame)
            Release();

        if (grabbedRb != null)
        {
            float scroll = Mouse.current.scroll.ReadValue().y;
            if (Mathf.Abs(scroll) > 0.01f)
                grabDistance = Mathf.Clamp(grabDistance + scroll * scrollDistanceSpeed, minGrabDistance, maxGrabDistance);
        }

        attracting = Mouse.current.rightButton.isPressed;
        if (attracting)
        {
            Ray ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());
            attractionPoint = Physics.Raycast(ray, out RaycastHit hit, maxGrabDistance, attractionLayers)
                ? hit.point
                : ray.GetPoint(defaultAttractionDepth);
        }
    }

    void FixedUpdate()
    {
        if (grabbedRb != null)
        {
            Ray ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());
            anchorRb.MovePosition(ray.GetPoint(grabDistance));
        }

        if (!attracting) return;

        Collider[] hits = Physics.OverlapSphere(attractionPoint, attractionRadius, attractionLayers);
        foreach (var col in hits)
        {
            var rb = col.attachedRigidbody;
            if (rb == null || rb.isKinematic) continue;

            Vector3 dir = attractionPoint - rb.worldCenterOfMass;
            float dist = dir.magnitude;
            if (dist < 0.05f) continue;

            float falloff = Mathf.Clamp01(dist / attractionRadius);
            Vector3 pull = dir.normalized * (attractionForce * (0.35f + 0.65f * falloff));
            Vector3 damp = -rb.linearVelocity * attractionDamping;
            rb.AddForce(pull + damp, ForceMode.Acceleration);
            rb.angularVelocity *= Mathf.Clamp01(1f - attractionDamping * Time.fixedDeltaTime);
        }
    }

    void TryGrab()
    {
        Ray ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());
        if (!Physics.Raycast(ray, out RaycastHit hit, maxGrabDistance, draggableLayers))
            return;

        var rb = hit.rigidbody;
        if (rb == null || rb.isKinematic)
            return;

        grabbedRb = rb;
        grabDistance = hit.distance;

        prevLinearDamping = grabbedRb.linearDamping;
        prevAngularDamping = grabbedRb.angularDamping;
        grabbedRb.linearDamping = dragLinearDamping;
        grabbedRb.angularDamping = dragAngularDamping;
        grabbedRb.WakeUp();

        anchorRb.transform.position = hit.point;

        springJoint = anchorRb.gameObject.AddComponent<SpringJoint>();
        springJoint.autoConfigureConnectedAnchor = false;
        springJoint.anchor = Vector3.zero;
        springJoint.connectedBody = grabbedRb;
        springJoint.connectedAnchor = grabbedRb.transform.InverseTransformPoint(hit.point);
        springJoint.spring = springStrength;
        springJoint.damper = springDamper;
        springJoint.maxDistance = 0f;
        springJoint.minDistance = 0f;
    }

    void Release()
    {
        if (springJoint != null)
        {
            Destroy(springJoint);
            springJoint = null;
        }

        if (grabbedRb != null)
        {
            grabbedRb.linearDamping = prevLinearDamping;
            grabbedRb.angularDamping = prevAngularDamping;
            grabbedRb.angularVelocity *= releaseSpinKeep;
            grabbedRb = null;
        }
    }

    void OnDrawGizmos()
    {
        if (!attracting) return;
        Gizmos.color = new Color(0.2f, 0.8f, 1f, 0.5f);
        Gizmos.DrawWireSphere(attractionPoint, attractionRadius);
    }
}

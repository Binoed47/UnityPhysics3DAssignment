using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Explosion3D : MonoBehaviour
{
    public Sprite explosionSprite;
    public float duration = 0.75f;
    public float explosionForce = 800f;
    public float explosionRadius = 6f;
    public LayerMask affectedLayers = ~0;

    public float upwardsModifier = 1f;
    public bool continuousDuringDuration;
    public bool explodeOnStart;
    public Key triggerKey = Key.Space;

    bool exploding;

    void Start()
    {
        if (explodeOnStart)
            Explode();
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current[triggerKey].wasPressedThisFrame)
            Explode();
    }

    public void Explode()
    {
        if (!exploding)
            StartCoroutine(ExplodeRoutine());
    }

    IEnumerator ExplodeRoutine()
    {
        exploding = true;

        var visual = new GameObject("ExplosionVisual");
        visual.transform.position = transform.position;

        var sr = visual.AddComponent<SpriteRenderer>();
        sr.sprite = explosionSprite != null ? explosionSprite : MakeFallbackSprite();
        Color baseColor = new Color(1f, 0.55f, 0.1f, 1f);
        sr.color = baseColor;

        if (!continuousDuringDuration)
            PushBodies(1f);

        float elapsed = 0f;
        float maxScale = explosionRadius * 0.6f;

        while (elapsed < duration)
        {
            float t = elapsed / duration;

            if (continuousDuringDuration)
                PushBodies(Time.deltaTime / duration);

            if (Camera.main != null)
                visual.transform.rotation = Camera.main.transform.rotation;

            visual.transform.localScale = Vector3.one * Mathf.Lerp(0.3f, maxScale, Mathf.Sin(t * Mathf.PI * 0.5f));

            Color c = baseColor;
            c.a = Mathf.Lerp(1f, 0f, t);
            sr.color = c;

            elapsed += Time.deltaTime;
            yield return null;
        }

        Destroy(visual);
        exploding = false;
    }

    void PushBodies(float scale)
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, explosionRadius, affectedLayers);
        foreach (var col in hits)
        {
            var rb = col.attachedRigidbody;
            if (rb == null || rb.isKinematic) continue;

            rb.AddExplosionForce(explosionForce * scale, transform.position, explosionRadius, upwardsModifier, ForceMode.Impulse);
        }
    }

    static Sprite MakeFallbackSprite()
    {
        int size = 64;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Vector2 center = new Vector2(size * 0.5f, size * 0.5f);
        float r = size * 0.5f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), center) / r;
                float a = Mathf.Pow(Mathf.Clamp01(1f - d), 1.5f);
                tex.SetPixel(x, y, Color.Lerp(new Color(1f, 0.3f, 0f, a), new Color(1f, 0.95f, 0.4f, a), a));
            }
        }

        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 32f);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.4f, 0f, 0.7f);
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}

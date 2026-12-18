using UnityEngine;
using UnityEngine.UI;

// Shade Verse — Unity port (procedural, single-file bootstrap).
// Honest scope: a playable Unity re-creation of the web original's core
// (3D web-swinging through a night city, collect light), not a 1:1 asset port.
// No prefabs/scenes to break: everything is built in code at runtime.
public class ShadeVerseGame : MonoBehaviour
{
    Rigidbody rb; Transform player; LineRenderer rope;
    Vector3 anchor; bool swinging; float ropeLength; int score; float timeLeft = 90f; bool over;
    Text hud; Transform[] orbs; bool[] taken;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        if (FindObjectOfType<ShadeVerseGame>() != null) return;
        new GameObject("ShadeVerseGame").AddComponent<ShadeVerseGame>();
    }

    Material Mat(Color c) { var m = new Material(Shader.Find("Standard")); m.color = c; return m; }

    void Start()
    {
        RenderSettings.fog = true; RenderSettings.fogColor = new Color(0.02f,0.02f,0.05f);
        RenderSettings.fogDensity = 0.008f; RenderSettings.ambientLight = new Color(0.25f,0.28f,0.4f);
        var sun = new GameObject("Moon").AddComponent<Light>();
        sun.type = LightType.Directional; sun.intensity = 0.9f;
        sun.transform.rotation = Quaternion.Euler(50f,-30f,0f);

        // City: two rows of towers forming a swing canyon (+Z forward)
        var rng = new System.Random(42);
        var dark = Mat(new Color(0.05f,0.06f,0.10f));
        var lit  = Mat(new Color(0.10f,0.12f,0.20f));
        for (int i = 0; i < 60; i++)
        {
            foreach (float side in new[]{-14f, 14f})
            {
                float h = 18f + (float)rng.NextDouble() * 30f;
                var b = GameObject.CreatePrimitive(PrimitiveType.Cube);
                b.transform.position = new Vector3(side + (float)(rng.NextDouble()*4-2), h/2f, i*16f);
                b.transform.localScale = new Vector3(10f, h, 12f);
                b.GetComponent<Renderer>().material = (i % 3 == 0) ? lit : dark;
            }
        }
        var ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ground.transform.position = new Vector3(0,-1f,480f);
        ground.transform.localScale = new Vector3(60f,2f,1000f);
        ground.GetComponent<Renderer>().material = Mat(new Color(0.03f,0.03f,0.05f));

        // Light orbs to collect
        orbs = new Transform[40]; taken = new bool[40];
        var orbMat = Mat(new Color(1f,0.85f,0.3f)); orbMat.EnableKeyword("_EMISSION");
        orbMat.SetColor("_EmissionColor", new Color(1f,0.7f,0.2f));
        for (int i = 0; i < orbs.Length; i++)
        {
            var o = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Destroy(o.GetComponent<Collider>());
            o.transform.position = new Vector3((float)(rng.NextDouble()*16-8), 10f+(float)rng.NextDouble()*14f, 30f+i*22f);
            o.transform.localScale = Vector3.one * 1.4f;
            o.GetComponent<Renderer>().material = orbMat;
            orbs[i] = o.transform;
        }

        // Player
        var p = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        p.name = "Player"; player = p.transform;
        p.transform.position = new Vector3(0, 16f, 0);
        p.GetComponent<Renderer>().material = Mat(new Color(0.9f,0.15f,0.25f));
        rb = p.AddComponent<Rigidbody>(); rb.mass = 1f; rb.drag = 0.05f;
        rb.velocity = new Vector3(0, 0, 14f);
        rope = p.AddComponent<LineRenderer>(); rope.positionCount = 2;
        rope.startWidth = rope.endWidth = 0.06f; rope.enabled = false;
        rope.material = Mat(Color.white);

        // Camera
        if (Camera.main == null) new GameObject("Main Camera").AddComponent<Camera>().tag = "MainCamera";
        Camera.main.backgroundColor = new Color(0.01f,0.01f,0.04f);
        Camera.main.farClipPlane = 300f;

        // HUD
        var canvas = new GameObject("Canvas").AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.gameObject.AddComponent<CanvasScaler>();
        hud = new GameObject("HUD").AddComponent<Text>();
        hud.transform.SetParent(canvas.transform, false);
        hud.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        hud.fontSize = 28; hud.color = Color.white; hud.alignment = TextAnchor.UpperCenter;
        var rt = hud.rectTransform; rt.anchorMin = new Vector2(0,1); rt.anchorMax = new Vector2(1,1);
        rt.offsetMin = new Vector2(0,-110); rt.offsetMax = new Vector2(0,-10);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R)) { UnityEngine.SceneManagement.SceneManager.LoadScene(0); return; }
        if (over) { hud.text = "Time! Score " + score + "  —  press R to swing again"; return; }
        timeLeft -= Time.deltaTime; if (timeLeft <= 0f) { over = true; return; }

        float steer = Input.GetAxis("Horizontal");
        rb.AddForce(new Vector3(steer * 30f, 0, 6f), ForceMode.Acceleration);

        bool hold = Input.GetKey(KeyCode.Space) || Input.GetMouseButton(0) || Input.touchCount > 0;
        if (hold && !swinging)
        {
            // Anchor: ahead, above, toward nearest tower side
            anchor = new Vector3(player.position.x * 0.4f, 32f, player.position.z + 20f);
            ropeLength = Vector3.Distance(player.position, anchor);
            swinging = true; rope.enabled = true;
        }
        if (!hold && swinging) { swinging = false; rope.enabled = false; rb.velocity *= 1.05f; }

        for (int i = 0; i < orbs.Length; i++)
        {
            if (taken[i]) continue;
            orbs[i].Rotate(0, 90f * Time.deltaTime, 0);
            if (Vector3.Distance(player.position, orbs[i].position) < 2.2f)
            { taken[i] = true; orbs[i].gameObject.SetActive(false); score++; timeLeft += 2f; }
        }
        hud.text = "Shade Verse   Light " + score + "/" + orbs.Length +
                   "   Time " + Mathf.CeilToInt(timeLeft) + "\nHold SPACE / tap to swing — release to fly — A/D steer — R restart";
    }

    void FixedUpdate()
    {
        if (rb.velocity.magnitude > 38f) rb.velocity = rb.velocity.normalized * 38f;
        if (player.position.y < 2f) rb.velocity = new Vector3(rb.velocity.x, Mathf.Abs(rb.velocity.y) * 0.6f + 4f, rb.velocity.z);
        if (!swinging) return;
        // True pendulum: rope length is fixed, it can only pull, never push.
        Vector3 offset = player.position - anchor;
        if (offset.magnitude > ropeLength)
        {
            Vector3 dir = offset.normalized;
            player.position = anchor + dir * ropeLength;
            float radial = Vector3.Dot(rb.velocity, dir);
            if (radial > 0f) rb.velocity -= dir * radial;
        }
        rope.SetPosition(0, player.position + Vector3.up);
        rope.SetPosition(1, anchor);
    }

    void LateUpdate()
    {
        var cam = Camera.main; if (cam == null) return;
        Vector3 want = player.position + new Vector3(0, 5f, -13f);
        cam.transform.position = Vector3.Lerp(cam.transform.position, want, 1f - Mathf.Exp(-5f * Time.deltaTime));
        cam.transform.LookAt(player.position + new Vector3(0, 1f, 10f));
    }
}

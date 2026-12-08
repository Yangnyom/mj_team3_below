using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class RescueSignal : MonoBehaviour
{
    PlayerMovement_drone player;
    DroneHP hp;
    TMP_Text prompt;
    GameObject panel;
    bool sending, cleared;

    void Start()
    {
        SetupSummit();

        player = FindFirstObjectByType<PlayerMovement_drone>();

        if (player == null)
        {
            enabled = false;
            return;
        }

        hp = player.GetComponent<DroneHP>();

        var canvasObject = new GameObject(
            "Rescue UI",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster)
        );

        var canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(640, 360);

        prompt = Label(
            canvasObject.transform,
            "Rescue prompt",
            new Vector2(0, -135),
            new Vector2(600, 45),
            17
        );

        prompt.gameObject.SetActive(false);

        panel = new GameObject(
            "Game Clear Panel",
            typeof(RectTransform),
            typeof(Image)
        );

        panel.transform.SetParent(canvasObject.transform, false);

        var rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;

        panel.GetComponent<Image>().color =
            new Color(.04f, .05f, .08f, .94f);

        Label(
            panel.transform,
            "Game clear",
            new Vector2(0, 45),
            new Vector2(600, 75),
            42
        ).text = "GAME CLEAR";

        Label(
            panel.transform,
            "Signal sent",
            new Vector2(0, -12),
            new Vector2(600, 45),
            19
        ).text = "DISTRESS SIGNAL TRANSMITTED";

        Label(
            panel.transform,
            "Return",
            new Vector2(0, -85),
            new Vector2(600, 45),
            17
        ).text = "Press ENTER to return to title";

        panel.SetActive(false);
    }

    void SetupSummit()
    {
        var sr = GetComponent<SpriteRenderer>();

        sr.sprite = LoadArt("Tower", new Vector2(.5f, 0));
        sr.transform.localScale = Vector3.one;
        sr.sortingOrder = 20;

        var tower = sr.sprite;

        if (tower != null)
        {
            float scale = 10.8f / tower.bounds.size.y;

            var child = new GameObject("Tower Artwork");

            child.transform.SetParent(transform, false);

            child.transform.localPosition =
                new Vector3(0, GroundY() - transform.position.y - 1f, 0);

            child.transform.localScale = Vector3.one * scale;

            var r = child.AddComponent<SpriteRenderer>();
            r.sprite = tower;
            r.sortingOrder = 20;

            sr.enabled = false;
        }

        float radioX = transform.position.x;

Barrier("Summit_Rubble_1", "LowBarrier", radioX + 8f, 4.5f, 6.0f);
Barrier("Summit_Rubble_2", "HighBarrier", radioX - 8f, 8.5f, 6.0f);
Barrier("Summit_Rubble_3", "LowBarrier", radioX - 18f, 5.4f, 6.0f);

        Spawn("Zyra", -28f, 26.6f);
        Spawn("Voidgrub", -38f, 35.5f);
        Spawn("Zyra", -48f, 26.6f);
    }

    Sprite LoadArt(string name, Vector2 pivot)
    {
        var tex = Resources.Load<Texture2D>("DronePolish/" + name);

        if (tex == null)
            return null;

        tex.filterMode = FilterMode.Point;

        return Sprite.Create(
            tex,
            new Rect(0, 0, tex.width, tex.height),
            pivot,
            100
        );
    }

    float GroundY()
    {
        var platform = GameObject.Find("Summit_RockPlatform");

        var c = platform != null
            ? platform.GetComponent<Collider2D>()
            : null;

        return c != null
            ? c.bounds.max.y - .04f
            : 25.235f;
    }

    void Barrier(string name, string art, float x, float h, float w)
    {
        var old = GameObject.Find(name);

        if (old != null)
            old.SetActive(false);

        var go = new GameObject(name + " New");

        go.transform.position = new Vector3(x, GroundY() - 1f, -1);

        var r = go.AddComponent<SpriteRenderer>();

        r.sprite = LoadArt(art, new Vector2(.5f, 0));
        r.sortingOrder = 10;

        if (r.sprite != null)
        {
            go.transform.localScale = new Vector3(
                w / r.sprite.bounds.size.x,
                h / r.sprite.bounds.size.y,
                1
            );
        }

        if (r.sprite != null)
        {
            var b = r.sprite.bounds;
            var tex = r.sprite.texture;

            const int columns = 24;

            Color32[] pixels = null;

            if (tex.isReadable)
{
    pixels = tex.GetPixels32();
}

            var points =
                new System.Collections.Generic.List<Vector2>();

            float left = b.min.x + b.size.x * .04f;
            float right = b.max.x - b.size.x * .04f;

            points.Add(new Vector2(left, b.min.y));

            for (int i = 0; i < columns; i++)
            {
                float a = Mathf.Lerp(
                    left,
                    right,
                    i / (float)columns
                );

                float d = Mathf.Lerp(
                    left,
                    right,
                    (i + 1f) / columns
                );

                float top = b.min.y + b.size.y * .85f;

                if (pixels != null)
                {
                    int x0 = Mathf.Clamp(
                        Mathf.FloorToInt(
                            (a - b.min.x) / b.size.x * tex.width
                        ),
                        0,
                        tex.width - 1
                    );

                    int x1 = Mathf.Clamp(
                        Mathf.CeilToInt(
                            (d - b.min.x) / b.size.x * tex.width
                        ),
                        x0 + 1,
                        tex.width
                    );

                    int highest = 0;

                    for (int y = tex.height - 1; y >= 0; y--)
                    {
                        bool found = false;

                        // CS0136 ���� ����: x�� pixelX�� ����
                        for (int pixelX = x0; pixelX < x1; pixelX++)
                        {
                            if (pixels[y * tex.width + pixelX].a > 128)
                            {
                                found = true;
                                break;
                            }
                        }

                        if (found)
                        {
                            highest = y + 1;
                            break;
                        }
                    }

                    top = b.min.y + b.size.y *
                        Mathf.Max(.06f, highest / (float)tex.height);
                }

                points.Add(new Vector2(a, top));
                points.Add(new Vector2(d, top));
            }

            points.Add(new Vector2(right, b.min.y));

            for (int i = points.Count - 1; i > 0; i--)
            {
                if ((points[i] - points[i - 1]).sqrMagnitude < 1e-10f)
                {
                    points.RemoveAt(i);
                }
            }

            /*var c = go.AddComponent<PolygonCollider2D>();

            c.pathCount = 1;
            c.SetPath(0, points.ToArray());

            var material =
                new PhysicsMaterial2D("Summit smooth collision");

            material.friction = 0;
            material.bounciness = 0;

            c.sharedMaterial = material;*/
        }
    }

    void Spawn(string name, float x, float y)
    {
        var source = GameObject.Find(name);

        if (source == null)
            return;

        var enemy = Instantiate(
            source,
            new Vector3(x, y, -3),
            source.transform.rotation
        );

        enemy.name = "Summit " + name;

        var patrol = enemy.GetComponent<EnemyPatrol>();

        if (patrol != null)
            patrol.patrolDistance = 1.0f;
    }

    TMP_Text Label(
        Transform parent,
        string name,
        Vector2 pos,
        Vector2 size,
        float fontSize
    )
    {
        var go = new GameObject(
            name,
            typeof(RectTransform),
            typeof(TextMeshProUGUI)
        );

        go.transform.SetParent(parent, false);

        var rect = go.GetComponent<RectTransform>();

        rect.anchoredPosition = pos;
        rect.sizeDelta = size;

        var label = go.GetComponent<TextMeshProUGUI>();

        label.fontSize = fontSize;
        label.alignment = TextAlignmentOptions.Center;
        label.color = Color.white;
        label.raycastTarget = false;

        return label;
    }

    void Update()
    {
        if (cleared)
        {
            if (Keyboard.current != null &&
                Keyboard.current.enterKey.wasPressedThisFrame)
            {
                Time.timeScale = 1;

                SceneManager.LoadScene(
                    "TitleScene",
                    LoadSceneMode.Single
                );
            }

            return;
        }

        if (hp.IsGameOver)
        {
            prompt.gameObject.SetActive(false);
            return;
        }

        if (sending || Time.timeScale == 0)
            return;

        bool near =
    Vector2.Distance(
        player.transform.position,
        transform.position
    ) < 3.5f;

        prompt.gameObject.SetActive(near);

        if (near)
        {
            prompt.text = "Press E to send distress signal";
            prompt.color = Color.green;
            

            if (Keyboard.current != null &&
                Keyboard.current.eKey.wasPressedThisFrame)
            {
                StartCoroutine(Send());
            }
        }

        if (Keyboard.current != null &&
        Keyboard.current.eKey.wasPressedThisFrame)
    {
        Debug.Log("RescueSignal: E pressed");

        if (player != null)
        {
            Debug.Log("ReachedSummit: " + player.ReachedSummit);
            Debug.Log("Distance: " +
                Vector2.Distance(
                    player.transform.position,
                    transform.position
                ));
        }
        else
        {
            Debug.LogError("Player not found");
        }
    }

    }


    

    IEnumerator Send()
    {
        sending = true;

        for (float t = 0; t < 3; t += Time.deltaTime)
        {
            if (hp.IsGameOver ||
                Vector2.Distance(
                    player.transform.position,
                    transform.position
                ) > 3.5f)
            {
                sending = false;
                prompt.gameObject.SetActive(false);

                yield break;
            }

            prompt.text = "Transmitting... " +
                Mathf.FloorToInt(t / 3 * 100) + "%";
                prompt.color = Color.green;

            yield return null;
        }

        sending = false;
        cleared = true;

        prompt.gameObject.SetActive(false);
        panel.SetActive(true);

        Time.timeScale = 0;
    }
}
using UnityEngine;
using UnityEngine.UI;

// 상호작용 가능한 대상 위에 "[E] 이름" 말풍선을 띄움. UI를 코드로 직접 만들어서 씬 설정이 필요 없음
public class INTERACTHINT : MonoBehaviour
{
    static INTERACTHINT instance;

    public static INTERACTHINT Instance
    {
        get
        {
            if (instance == null) Create();
            return instance;
        }
    }

    // 만들어져 있을 때만 숨김 (괜히 새로 만들지 않음)
    public static void HideIfExists()
    {
        if (instance != null) instance.Hide();
    }

    static void Create()
    {
        GameObject go = new GameObject("INTERACTHINT", typeof(Canvas), typeof(CanvasScaler));
        DontDestroyOnLoad(go);
        instance = go.AddComponent<INTERACTHINT>();
        instance.Build(go);
    }

    Canvas canvas;
    RectTransform box;
    Text label;
    Transform target;
    Collider2D targetCollider;
    string shownText = "";

    void Build(GameObject go)
    {
        canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 120;

        CanvasScaler scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        // 말풍선 배경
        GameObject boxGo = new GameObject("BOX", typeof(RectTransform), typeof(Image));
        boxGo.transform.SetParent(go.transform, false);
        box = boxGo.GetComponent<RectTransform>();
        box.anchorMin = Vector2.zero;
        box.anchorMax = Vector2.zero;
        box.pivot = new Vector2(0.5f, 0f);          // 아래 가운데가 기준점: 대상 머리 위에 올라앉음

        Image bg = boxGo.GetComponent<Image>();
        bg.color = new Color(0f, 0f, 0f, 0.7f);
        bg.raycastTarget = false;

        // 글자
        GameObject textGo = new GameObject("TEXT", typeof(RectTransform), typeof(Text));
        textGo.transform.SetParent(boxGo.transform, false);
        label = textGo.GetComponent<Text>();
        label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        label.fontSize = 36;
        label.alignment = TextAnchor.MiddleCenter;
        label.color = Color.white;
        label.raycastTarget = false;
        label.horizontalOverflow = HorizontalWrapMode.Overflow;
        label.verticalOverflow = VerticalWrapMode.Overflow;

        RectTransform lrt = label.rectTransform;
        lrt.anchorMin = Vector2.zero;
        lrt.anchorMax = Vector2.one;
        lrt.offsetMin = Vector2.zero;
        lrt.offsetMax = Vector2.zero;

        boxGo.SetActive(false);
    }

    // 대상과 문구를 지정해서 표시. 같은 값으로 매 프레임 불러도 괜찮음
    public void Show(Transform t, string text)
    {
        if (t == null) { Hide(); return; }

        if (t != target)
        {
            target = t;
            targetCollider = t.GetComponentInChildren<Collider2D>();
        }

        if (!box.gameObject.activeSelf) box.gameObject.SetActive(true);

        if (text != shownText)
        {
            shownText = text;
            label.text = text;
            box.sizeDelta = new Vector2(label.preferredWidth + 48f, 64f);
        }
    }

    public void Hide()
    {
        target = null;
        targetCollider = null;
        shownText = "";
        if (box != null) box.gameObject.SetActive(false);
    }

    void LateUpdate()
    {
        if (!box.gameObject.activeSelf) return;
        if (target == null) { Hide(); return; }       // 대상이 사라졌으면 숨김

        Camera cam = Camera.main;
        if (cam == null) return;

        // 대상의 윗면 바로 위에 표시
        Vector3 world = target.position + Vector3.up * 1.2f;
        if (targetCollider != null)
        {
            Bounds b = targetCollider.bounds;
            world = new Vector3(b.center.x, b.max.y + 0.25f, target.position.z);
        }

        Vector3 sp = cam.WorldToScreenPoint(world);
        if (sp.z < 0f) return;

        float bob = Mathf.Sin(Time.unscaledTime * 4f) * 8f;     // 위아래로 살짝 흔들려 눈에 띔
        float scale = canvas.scaleFactor;
        float halfW = box.sizeDelta.x * 0.5f * scale;
        float height = box.sizeDelta.y * scale;

        // 화면 밖으로 나가지 않게
        float x = Mathf.Clamp(sp.x, halfW, Screen.width - halfW);
        float y = Mathf.Clamp(sp.y + bob, 0f, Screen.height - height);
        box.position = new Vector3(x, y, 0f);
    }
}
using UnityEngine;
using UnityEngine.UI;

// 튜토리얼 정산 화면: 진행 시간만 보여주고, 확인을 누르면 정원으로 이동. UI는 코드가 직접 만듦
public class TUTORIALRESULT : MonoBehaviour
{
    const string POPUPID = "TutorialResult";
    const string NEXTSCENE = "GARDEN";       // 확인 후 이동할 씬

    static readonly Color32 COLBG = new Color32(0xF0, 0xF0, 0xE6, 255);
    static readonly Color32 COLSOFT = new Color32(0xE0, 0xE2, 0xD5, 255);
    static readonly Color32 COLOLIVE = new Color32(0x6B, 0x76, 0x55, 255);
    static readonly Color32 COLTEXT = new Color32(0x4A, 0x55, 0x3A, 255);

    bool applied;
    float shownAt;

    // 튜토리얼 클리어 지점에서 호출
    public static void Show()
    {
        if (FindObjectOfType<TUTORIALRESULT>() != null) return;
        new GameObject("TUTORIALRESULT").AddComponent<TUTORIALRESULT>();
    }

    void Start()
    {
        shownAt = Time.unscaledTime;
        RUNTRACKER.EndRun();                                      // 진행 시간 확정
        BuildUI(RUNTRACKER.FormatTime());
        UIManager.Instance.SetPopupOpen(POPUPID, true, true);     // 게임 정지와 입력 잠금
    }

    void Update()
    {
        // Enter, Space로도 확인 (표시 직후 실수로 넘어가지 않게 잠깐 대기)
        if (applied || Time.unscaledTime - shownAt < 0.5f) return;
        if (MAPINPUT.ConfirmKey) OnConfirm();
    }

    void OnConfirm()
    {
        if (applied) return;
        applied = true;

        INVENTORY.ApplyRun();                      // 튜토리얼 중 주운 톱니바퀴, 아이템이 있으면 저장
        INVENTORY.Data.tutorialDone = true;        // 스테이지 선택의 튜토리얼 버튼에 (완료) 표시용
        INVENTORY.Save();

        GAMEDATA.IsTutorial = false;
        UIManager.Instance.LoadScene(NEXTSCENE);   // 정지를 풀고 씬 이동
    }

    // ---------- UI를 코드로 만들기 ----------
    void BuildUI(string time)
    {
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        GameObject canvasGo = new GameObject("CANVAS", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGo.transform.SetParent(transform, false);

        Canvas canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 180;

        CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        // 어두운 배경 (화면 전체)
        Image dim = Box("DIM", canvasGo.transform, new Color(0f, 0f, 0f, 0.7f), Vector2.zero, Vector2.zero, true);
        dim.rectTransform.anchorMin = Vector2.zero;
        dim.rectTransform.anchorMax = Vector2.one;
        dim.rectTransform.offsetMin = Vector2.zero;
        dim.rectTransform.offsetMax = Vector2.zero;

        // 창
        Transform w = Box("WINDOW", canvasGo.transform, COLBG, Vector2.zero, new Vector2(900f, 500f), true).transform;

        Label("TITLE", w, font, "튜토리얼 완료!", 56, TextAnchor.MiddleCenter, COLTEXT, new Vector2(0f, 150f), new Vector2(800f, 70f));
        Label("TIME", w, font, "진행 시간  " + time, 52, TextAnchor.MiddleCenter, COLTEXT, new Vector2(0f, 30f), new Vector2(800f, 70f));
        Box("DIVIDER", w, COLOLIVE, new Vector2(0f, -35f), new Vector2(700f, 3f), false);

        Image btnImg = Box("CONFIRM", w, COLSOFT, new Vector2(0f, -130f), new Vector2(300f, 90f), true);
        Button btn = btnImg.gameObject.AddComponent<Button>();
        btn.targetGraphic = btnImg;
        btn.onClick.AddListener(OnConfirm);
        Label("TEXT", btnImg.transform, font, "확인", 40, TextAnchor.MiddleCenter, COLTEXT, Vector2.zero, new Vector2(300f, 90f));
    }

    static RectTransform Rect(string name, Transform parent, Vector2 pos, Vector2 size)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        return rt;
    }

    static Image Box(string name, Transform parent, Color color, Vector2 pos, Vector2 size, bool raycast)
    {
        Image img = Rect(name, parent, pos, size).gameObject.AddComponent<Image>();
        img.color = color;
        img.raycastTarget = raycast;
        return img;
    }

    static Text Label(string name, Transform parent, Font font, string text, int size, TextAnchor align, Color color, Vector2 pos, Vector2 boxSize)
    {
        Text t = Rect(name, parent, pos, boxSize).gameObject.AddComponent<Text>();
        t.font = font;
        t.text = text;
        t.fontSize = size;
        t.alignment = align;
        t.color = color;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.raycastTarget = false;
        return t;
    }
}
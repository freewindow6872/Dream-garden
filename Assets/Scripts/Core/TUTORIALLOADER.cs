using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 스테이지 선택 화면의 튜토리얼 버튼
public class TUTORIALLOADER : MonoBehaviour
{
    public Button button;
    public Text label;

    [Tooltip("튜토리얼 씬 이름 (File > Build Settings에 등록되어 있어야 함)")]
    public string tutorialSceneName = "TUTORIAL";

    public string baseLabel = "튜토리얼";
    public string doneSuffix = " (완료)";

    void Awake()
    {
        if (button == null) button = GetComponent<Button>();
        if (label == null) label = GetComponentInChildren<Text>();
        if (button != null) button.onClick.AddListener(Go);
    }

    void OnEnable()
    {
        if (label != null)
            label.text = baseLabel + (INVENTORY.Data.tutorialDone ? doneSuffix : "");
    }

    public void Go()
    {
        if (!Application.CanStreamedLevelBeLoaded(tutorialSceneName))
        {
            Debug.LogWarning("[튜토리얼] '" + tutorialSceneName + "' 씬을 불러올 수 없습니다. 씬 이름과 Build Settings 등록을 확인하세요.");
            return;
        }

        // 튜토리얼은 스테이지 0-0으로 취급하고 장착은 없음
        GAMEDATA.Stage = 0;
        GAMEDATA.SubStage = 0;
        GAMEDATA.IsTutorial = true;
        System.Array.Clear(GAMEDATA.Plants, 0, GAMEDATA.Plants.Length);
        GAMEDATA.Animal = null;

        RUNTRACKER.StartRun();                 // 튜토리얼 진행 시간 측정 시작
        SceneManager.LoadScene(tutorialSceneName);
    }
}
using UnityEngine;

public class STAGECLEARTRIGGER : MonoBehaviour
{
    bool cleared;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (cleared) return;
        if (!other.CompareTag("Player")) return;
        cleared = true;

        if (GAMEDATA.IsTutorial) TUTORIALRESULT.Show();          // 튜토리얼: 보상과 진행 시간 정산
        //else UIManager.Instance.ShowStageResult();              
    }
}
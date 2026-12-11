using UnityEngine;

public class PLAYERINTERACTOR : MonoBehaviour
{
    [Tooltip("이 거리 안의 대상과 상호작용 가능")]
    public float range = 1.5f;

    INTERACTABLE current;
    readonly Collider2D[] hits = new Collider2D[16];

    void Update()
    {
        // 팝업(소지품, 교환, 정산 등)이 열려 있으면 상호작용 중지
        if (UIManager.Instance.IsAnyPopupOpen)
        {
            current = null;
            INTERACTHINT.HideIfExists();
            return;
        }

        current = FindNearest();

        if (current == null)
        {
            INTERACTHINT.HideIfExists();
            return;
        }

        // 가까운 대상 머리 위에 표시. 화분처럼 상태에 따라 바뀌는 문구도 매 프레임 갱신됨
        INTERACTHINT.Instance.Show(current.transform, "[E]  " + current.GetPrompt());

        if (GARDENINPUT.InteractPressed) current.Interact();
    }

    void OnDisable()
    {
        INTERACTHINT.HideIfExists();
    }

    INTERACTABLE FindNearest()
    {
        // 트리거 콜라이더도 포함해서 찾음
        ContactFilter2D filter = new ContactFilter2D();
        filter.NoFilter();
        filter.useTriggers = true;

        int count = Physics2D.OverlapCircle(transform.position, range, filter, hits);

        INTERACTABLE best = null;
        float bestDist = float.MaxValue;

        for (int i = 0; i < count; i++)
        {
            INTERACTABLE it = hits[i].GetComponentInParent<INTERACTABLE>();
            if (it == null || !it.enabled) continue;

            float d = Vector2.Distance(transform.position, it.transform.position);
            if (d < bestDist) { bestDist = d; best = it; }
        }
        return best;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}
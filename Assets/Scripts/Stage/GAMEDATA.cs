using UnityEngine;

public static class GAMEDATA
{
    public static int Stage = 1;
    public static int SubStage = 1;
    public static bool IsTutorial;                       // 튜토리얼 스테이지를 플레이 중인지

    public static ITEMDATA[] Plants = new ITEMDATA[3];   // 식물 슬롯 3개
    public static ITEMDATA Animal;                       // 동물 슬롯 1개

    public static void Select(int stage, int subStage)
    {
        Stage = stage;
        SubStage = subStage;
        IsTutorial = false;
        PlayerPrefs.SetInt("SelectedStage", stage);
        PlayerPrefs.SetInt("SelectedSubStage", subStage);
        PlayerPrefs.Save();
    }
}
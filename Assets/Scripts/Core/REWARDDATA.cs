using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "REWARD", menuName = "Game/Reward")]
public class REWARDDATA : ScriptableObject
{
    [Tooltip("보상으로 주는 톱니바퀴 개수")]
    [Min(0)] public int gears = 10;

    [Tooltip("보상으로 주는 아이템 (씨앗, 소모품처럼 개수가 쌓이는 아이템 권장)")]
    public List<REWARDITEM> items = new List<REWARDITEM>();
}

[System.Serializable]
public class REWARDITEM
{
    public ITEMDATA item;
    [Min(1)] public int amount = 1;
}
using System.Collections.Generic;
using UnityEngine;

public enum GameFlag
{
    None,
    FoundHorn,
    GotCane,
    GotChestKey,
    OpenedChest,
    UnicornJoined,
    TeddyJoined,
    DinoJoined,
    FoundTeaCup,
    FoundKettle,
    ActivatedLamp
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    private HashSet<GameFlag> flags = new HashSet<GameFlag>();

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void SetFlag(GameFlag flag)
    {
        flags.Add(flag);
    }

    public bool HasFlag(GameFlag flag)
    {
        return flags.Contains(flag);
    }
}
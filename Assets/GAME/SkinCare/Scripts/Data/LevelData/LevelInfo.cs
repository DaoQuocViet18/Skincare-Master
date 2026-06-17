using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class LevelInfo {
    [SerializeField] private int id;
    [SerializeField] private BackgroundData bg;
    [SerializeField] private VisualMainData vm;
    [SerializeField] private IssueBigData ib;

    public int LevelID => id;
    public BackgroundData Background => bg;
    public VisualMainData VisualMain => vm;
    public IssueBigData IssueBig => ib;
}

[Serializable]
public class IssueBigData {
    [SerializeField] private IssueBigInfo info;
    [SerializeField] private List<IssueSmall> issues;

    public IssueBigInfo Info => info;
    public List<IssueSmall> Issues => issues;
}

[Serializable]
public class IssueBigInfo {
    [SerializeField] private int id;
    [SerializeField] private Vector2 p;

    public int IssueBigID => id;
    public Vector2 Position => p;
}

[Serializable]
public class IssueSmall {
    [SerializeField] private int id;
    [SerializeField] private EIssueSmall eis;
    [SerializeField] private float t;
    [SerializeField] private PosSprite ps;
    [SerializeField] private List<SkinCareData> sc;
    [SerializeField] private BackgroundData bg;
    [SerializeField] private VisualMainData vm;

    public int IssueSmallID => id;
    public EIssueSmall Type => eis;
    public float TimeWait => t;
    public PosSprite PosSprite => ps;
    public List<SkinCareData> SkinCareData => sc;
    public BackgroundData Background => bg;
    public VisualMainData VisualMain => vm;
}

[Serializable]
public class PosSprite {
    [SerializeField] private int id;
    [SerializeField] private Vector2 p;

    public int SpriteID => id;
    public Vector2 Position => p;
}

[Serializable]
public class BackgroundData {
    [SerializeField] private int id;
    [SerializeField] private Vector2 p;

    public int BackgroundID => id;
    public Vector2 Position => p;
}

[Serializable]
public class VisualMainData {
    [SerializeField] private int id;
    [SerializeField] private Vector2 p;

    public int VisualMainID => id;
    public Vector2 Position => p;
}

[Serializable]
public class SkinCareData {
    [SerializeField] private int id;

    public int SkinCareID => id;
}

public enum EIssueSmall {
    lip
}
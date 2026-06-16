using System;
using UnityEngine;

public abstract class ASkinPart : MonoBehaviour {
    [SerializeField] protected bool isDone;

    public Action OnDone;

    public bool IsDone => isDone;

    private void OnEnable() {
        isDone = false;
    }
}

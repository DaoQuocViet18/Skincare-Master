using System;
using UnityEngine;

public abstract class ATool : MonoBehaviour, ITool {
    private bool canMove;
    public bool CanMove => canMove; 

    public void SetCanMove(bool canMove) {
        this.canMove = canMove;
    }

    public void Move(Vector2 pos) {
        if (!this.canMove)
            return;

        transform.position = pos;   

        OnMove();
    }

    protected abstract void OnMove();
}

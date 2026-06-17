using System.Collections.Generic;
using UnityEngine;

public abstract class ASkinCareTool : MonoBehaviour {
    [SerializeField] protected List<ATool> tools = new List<ATool>();

    public abstract void Init();

    public virtual void SetCanMoveAllTools(bool canMoveAllTools) {
        foreach (var tool in tools) {
            tool.SetCanMove(canMoveAllTools);
        }
    }
}

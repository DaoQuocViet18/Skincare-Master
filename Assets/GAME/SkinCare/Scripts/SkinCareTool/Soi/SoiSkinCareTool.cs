using UnityEngine;

public class SoiSkinCareTool : ASkinCareTool {

    private void Start() {
        Init();
    }

    public override void Init() {
        SetCanMoveAllTools(true);
    }
}

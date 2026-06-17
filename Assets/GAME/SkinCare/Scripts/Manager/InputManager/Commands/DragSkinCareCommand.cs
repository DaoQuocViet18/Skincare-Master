using UnityEngine;

public class DragSkinCareCommand : IInputCommand {
    private System.Func<ITool> getSkinCareTool;
    private ITool skinCareTool;

    public DragSkinCareCommand(System.Func<ITool> getSkinCareTool) {
        this.getSkinCareTool = getSkinCareTool;
    }

    public bool CanExecute() {
        if (!Input.GetMouseButton(0))
            return false;

        this.skinCareTool = this.getSkinCareTool();
        if (this.skinCareTool == null)
            return false;

        return true;
    }

    public void Execute() {
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = 0f;

        skinCareTool.Move(mousePosition);
    }
}

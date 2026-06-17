using System.Collections.Generic;
using System.Windows.Input;
using UnityEngine;
using UnityEngine.EventSystems;

public class InputManager : MonoBehaviour
{
    [SerializeField] private List<IInputCommand> commands = new List<IInputCommand>();

    private void Start() {
        commands.Add(new DragSkinCareCommand(GetSkinCareTool));
    }

    private void Update() {
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;

        foreach (var cmd in commands) {
            if (cmd.CanExecute()) {
                cmd.Execute();
                break;
            }
        }
    }

    private ITool GetSkinCareTool() {
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        Collider2D collider = Physics2D.OverlapPoint(mousePosition);

        if (collider == null)
            return null;

        return collider.GetComponent<ITool>();
    }
}

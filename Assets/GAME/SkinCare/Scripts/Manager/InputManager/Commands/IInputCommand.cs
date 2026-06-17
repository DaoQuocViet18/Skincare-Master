using UnityEngine;

public interface IInputCommand {
    bool CanExecute();

    void Execute();
}
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SkinCare;

public class SkinPartSoi : ASkinPart {
    [Header("References")]
    [SerializeField] private SoiEraser soiEraser;
    [SerializeField] private List<SoiObj> soiObjs = new();

    private void Start() {
        if (soiEraser != null) {
            soiEraser.InputInteract.OnOutInput += OnOutInput;
        }
    }

    private void OnDestroy() {
        if (soiEraser != null) {
            soiEraser.InputInteract.OnOutInput -= OnOutInput;
        }
    }

    private void OnOutInput() {
        if (isDone)
            return;

        if (CheckCompleted()) {
            CompletePart();
        }
    }

    private bool CheckCompleted() {
        if (soiObjs == null || soiObjs.Count == 0)
            return false;

        foreach (var soiObj in soiObjs) {
            if (soiObj == null)
                continue;

            if (soiObj.gameObject.activeSelf)
                return false;
        }

        return true;
    }

    private void CompletePart() {
        if (isDone)
            return;

        StartCoroutine(ICompletePart());
    }

    private IEnumerator ICompletePart() {
        isDone = true;

        if (soiEraser != null)
            soiEraser.gameObject.SetActive(false);

        Debug.Log($"{name} Completed");

        yield return new WaitForSeconds(1f);

        OnDone?.Invoke();
    }
}
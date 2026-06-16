using GVS.Core.Observer;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SkinCare {
    public enum TypeSkin {
        SkinScratchable,
        SkinRevealable
    }

    public class SkinPartSon : ASkinPart {
        [Header("References")]
        [SerializeField] private SkinEraser skinEraser;
        [SerializeField] private SkinScratchable skinScratchable;
        [SerializeField] private SkinRevealable skinRevealable;

        [Header("Settings")]
        [SerializeField] private List<GameObject> objCanInteractive = new();
        [SerializeField] private TypeSkin typeSkin;

        private void Start() {
            if (skinEraser != null) {
                skinEraser.SetObjCanInteractive(objCanInteractive);
                skinEraser.InputInteract.OnOutInput += OnOutInput;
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
            switch (typeSkin) {
                case TypeSkin.SkinScratchable:
                    if (skinScratchable != null && skinScratchable.ScratchPercent >= 0.9f) {
                        skinScratchable.ScratchAll();
                        return true;
                    }
                    return false;

                case TypeSkin.SkinRevealable:
                    if (skinRevealable != null && skinRevealable.RevealPercent >= 0.9f) {
                        skinRevealable.RevealAll();
                        return true;
                    }
                    return false;
                    
                default:
                    return false;
            }
        }

        private void CompletePart() {
            StartCoroutine(ICompletePart());
        }

        private IEnumerator ICompletePart() {
            isDone = true;
            skinEraser.gameObject.SetActive(false);

            Debug.Log($"{name} Completed");

            yield return new WaitForSeconds(1f);

            OnDone?.Invoke();
        }

    }
}
using UnityEngine;

[CreateAssetMenu(menuName = "GAME/Data/VisualIssueSmallManagerSO", fileName = "VisualIssueSmallManagerSO")]
public class VisualIssueSmallManagerSO : ScriptableObject {
    [SerializeField] private VisualIssueSmallSO[] issueSmallSOs;

    public int Count => issueSmallSOs == null ? 0 : issueSmallSOs.Length;

    public VisualIssueSmallSO GetSO(int index) {
        if (issueSmallSOs == null || issueSmallSOs.Length == 0)
            return null;

        index = Mathf.Clamp(index, 0, issueSmallSOs.Length - 1);

        return issueSmallSOs[index];
    }

    public IssueSmallSprite GetIssue(int issueId) {
        if (issueSmallSOs == null)
            return null;

        for (int i = 0; i < issueSmallSOs.Length; i++) {
            VisualIssueSmallSO so = issueSmallSOs[i];

            if (so == null)
                continue;

            IssueSmallSprite issue = so.GetById(issueId);

            if (issue != null)
                return issue;
        }

        return null;
    }

    public Sprite GetBefore(int issueId, int spriteIndex) {
        IssueSmallSprite issue = GetIssue(issueId);

        if (issue == null ||
            issue.BeforeSprites == null ||
            issue.BeforeSprites.Length == 0)
            return null;

        spriteIndex = Mathf.Clamp(
            spriteIndex,
            0,
            issue.BeforeSprites.Length - 1);

        return issue.BeforeSprites[spriteIndex];
    }

    public Sprite GetProgress(int issueId, int spriteIndex) {
        IssueSmallSprite issue = GetIssue(issueId);

        if (issue == null ||
            issue.ProgressSprites == null ||
            issue.ProgressSprites.Length == 0)
            return null;

        spriteIndex = Mathf.Clamp(
            spriteIndex,
            0,
            issue.ProgressSprites.Length - 1);

        return issue.ProgressSprites[spriteIndex];
    }

    public Sprite GetComplete(int issueId, int spriteIndex) {
        IssueSmallSprite issue = GetIssue(issueId);

        if (issue == null ||
            issue.CompleteSprites == null ||
            issue.CompleteSprites.Length == 0)
            return null;

        spriteIndex = Mathf.Clamp(
            spriteIndex,
            0,
            issue.CompleteSprites.Length - 1);

        return issue.CompleteSprites[spriteIndex];
    }

    public Sprite GetOverlay(int issueId, int spriteIndex) {
        IssueSmallSprite issue = GetIssue(issueId);

        if (issue == null ||
            issue.OverlaySprites == null ||
            issue.OverlaySprites.Length == 0)
            return null;

        spriteIndex = Mathf.Clamp(
            spriteIndex,
            0,
            issue.OverlaySprites.Length - 1);

        return issue.OverlaySprites[spriteIndex];
    }
}
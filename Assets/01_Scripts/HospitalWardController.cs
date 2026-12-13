using UnityEngine;

public class HospitalWardController : MonoBehaviour
{
    [SerializeField] private GameObject ward214Root;
    [SerializeField] private GameObject therapyWardRoot;

    private void Awake()
    {
        EnsureWard214Visible();
    }

    public void EnsureWard214Visible()
    {
        if (ward214Root != null)
            ward214Root.SetActive(true);

        if (therapyWardRoot != null && therapyWardRoot != ward214Root)
            therapyWardRoot.SetActive(false);
    }

    public void EnableWard214Investigation(string firstQuest)
    {
        EnsureWard214Visible();

        if (QuestManager.Instance != null)
            QuestManager.Instance.ShowQuest(firstQuest);
    }

    public void EnableTherapyWardPlaceholder()
    {
        EnsureWard214Visible();
    }
}

using UnityEngine;
using UnityEngine.UI;

public class OpenJournalButton : MonoBehaviour
{
    [SerializeField] private Animator journalAnimator;
    [SerializeField] private GameObject closeJournalButton;

    void Start()
    {
        GetComponent<Button>().onClick.AddListener(DoTheThing);
    }

    private void DoTheThing()
    {
        journalAnimator.SetTrigger("OpenJournal");
        closeJournalButton.SetActive(true);
        gameObject.SetActive(false);
    }
}

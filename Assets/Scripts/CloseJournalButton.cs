using UnityEngine;
using UnityEngine.UI;

public class CloseJournalButton : MonoBehaviour
{
    [SerializeField] private Animator journalAnimator;
    [SerializeField] private GameObject openJournalButton;

    void Start()
    {
        GetComponent<Button>().onClick.AddListener(DoTheThing);
    }

    private void DoTheThing()
    {
        journalAnimator.SetTrigger("CloseJournal");
        openJournalButton.SetActive(true);
        gameObject.SetActive(false);
    }
}

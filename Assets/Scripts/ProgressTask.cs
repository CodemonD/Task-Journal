using UnityEngine;
using UnityEngine.UI;

public class ProgressTask : MonoBehaviour
{
    [SerializeField] private TaskSO taskToProgress;
    void Start()
    {
        GetComponent<Button>().onClick.AddListener(DoTheTask);
    }

    private void DoTheTask()
    {
        Task task = TaskManager.Instance.tasksDict[taskToProgress.name];
        task.AddProgress(1);
    }
}

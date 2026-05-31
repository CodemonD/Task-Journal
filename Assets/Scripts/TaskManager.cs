using System.Collections.Generic;
using UnityEngine;

public class TaskManager : MonoBehaviour
{
    [SerializeField] private Transform _ResponsibilitiesTasks;
    [SerializeField] private Transform _PassengersTasks;
    [SerializeField] private GameObject _taskPrefab;
    public static TaskManager Instance { get; private set; }
    public Dictionary<string, Task> tasksDict = new Dictionary<string, Task>();

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AddTask(TaskSO taskSO)
    {
        if (tasksDict.ContainsKey(taskSO.name)) { return; }

        GameObject taskObj = Instantiate(_taskPrefab);

        if (taskSO.journalType == JournalType.Responsibilities) { taskObj.transform.SetParent(_ResponsibilitiesTasks); }
        if (taskSO.journalType == JournalType.Passengers) { taskObj.transform.SetParent(_PassengersTasks); }

        Task taskScript = taskObj.GetComponent<Task>();
        Debug.Log(taskScript);
        taskScript.InitializeTask(taskSO);
        tasksDict.Add(taskSO.name, taskScript);
        Debug.Log(tasksDict);
    }

    public void RemoveTask(TaskSO taskSO)
    {
        Destroy(tasksDict[taskSO.name].gameObject);
        tasksDict.Remove(taskSO.name);
    }
}

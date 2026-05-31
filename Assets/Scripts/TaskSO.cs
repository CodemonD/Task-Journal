using UnityEngine;

[CreateAssetMenu(fileName = "Task", menuName = "Scriptable Objects/TaskSO")]
public class TaskSO : ScriptableObject
{
    public string taskName;
    public string taskDescription;
    public bool isRepeatable;
    public int progressNeeded;
    public JournalType journalType;
}

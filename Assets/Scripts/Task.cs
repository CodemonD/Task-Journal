using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class Task : MonoBehaviour
{
    [SerializeField] private Transform _completionCheckboxChecked;
    [SerializeField] private Transform _completionCheckboxUnchecked;
    [SerializeField] private Slider _progressSlider;
    [SerializeField] private TextMeshProUGUI _description;
    [SerializeField] private Color _completedTaskTextColor;
    public int _progress;
    public UnityEvent onCompletion;

    private TaskSO _taskSO;
    
    public void InitializeTask(TaskSO taskSO)
    {
        _taskSO = taskSO;
        _description.text = _taskSO.taskDescription;

        if (_taskSO.progressNeeded > 1)
        {
            _progressSlider.gameObject.SetActive(true);
            _description.text += $" (0/{_taskSO.progressNeeded})";
        }
    }

    public void CompleteTask()
    {
        if (_taskSO.isRepeatable)
        {
            ResetTask();
            onCompletion?.Invoke();
            return;
        }

        _completionCheckboxUnchecked.gameObject.SetActive(false);
        _completionCheckboxChecked.gameObject.SetActive(true);

        _description.color = _completedTaskTextColor;

        onCompletion?.Invoke();
        StartCoroutine(DelayTaskRemove());
    }

    public void AddProgress(int progress)
    {
        _progress += progress;
        _description.text = _taskSO.progressNeeded > 1 ? _taskSO.taskDescription + $" ({_progress}/{_taskSO.progressNeeded})" : _description.text;

        _progressSlider.value = _progress;

        if (_progress >= _taskSO.progressNeeded)
        {
            CompleteTask();
        }
    }

    public void ResetTask()
    {
        if (_taskSO.progressNeeded > 1)
        {
            _description.text = _taskSO.taskDescription + $" (0/{_taskSO.progressNeeded})";
            _progressSlider.value = 0;
        }

        _progress = 0;

        _completionCheckboxUnchecked.gameObject.SetActive(true);
        _completionCheckboxChecked.gameObject.SetActive(false);

        _description.color = Color.white;
    }

    private IEnumerator DelayTaskRemove()
    {
        yield return new WaitForSeconds(2f);

        TaskManager.Instance.RemoveTask(_taskSO);
    }
}

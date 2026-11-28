using System.Collections;
using System.Collections.Generic;
// using Microsoft.Unity.VisualStudio.Editor;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class Objective : MonoBehaviour
{
    [SerializeField] Image checkmark;
    [SerializeField] Sprite completed;
    [SerializeField] Sprite notCompleted;
    [SerializeField] ObjectiveFunction objectiveMethod;

    public void Update()
    {
        try
        {
            var objectives = FindObjectOfType<ScenarioObjectives>();
            if (objectives == null || checkmark == null)
                return;
            checkmark.sprite = objectives.CheckObjective(objectiveMethod) ? completed : notCompleted;
        }
        catch (MissingReferenceException)
        {
            enabled = false;
        }
        catch (System.NullReferenceException)
        {
            enabled = false;
        }
    }
}

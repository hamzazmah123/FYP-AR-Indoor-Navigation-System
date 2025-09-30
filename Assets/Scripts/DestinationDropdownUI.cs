using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DestinationDropdownUI : MonoBehaviour
{
    [SerializeField] private TMP_Dropdown dropdown;
    [SerializeField] private NewIndoorNav indoorNav; // drag your NewIndoorNav here in Inspector

    private void Awake()
    {
        if (dropdown == null) dropdown = GetComponent<TMP_Dropdown>();
        dropdown.interactable = false; // disabled until targets arrive
    }
    

    private void OnEnable()
    {
        if (indoorNav != null)
            indoorNav.OnTargetsUpdated += HandleTargetsUpdated;
    }

    private void OnDisable()
    {
        if (indoorNav != null)
            indoorNav.OnTargetsUpdated -= HandleTargetsUpdated;
    }

    private void Start()
    {
        dropdown.onValueChanged.AddListener(OnDropdownChanged);

        // If targets already available (e.g., prefab already spawned)
        if (indoorNav != null && indoorNav.TargetCount > 0)
            HandleTargetsUpdated(indoorNav.GetTargetNames());
    }

    private void OnDestroy()
    {
        dropdown.onValueChanged.RemoveListener(OnDropdownChanged);
    }

    private void HandleTargetsUpdated(List<string> names)
    {
        dropdown.ClearOptions();
        if (names != null && names.Count > 0)
        {
            dropdown.AddOptions(names);
            dropdown.value = 0;
            dropdown.RefreshShownValue();
            dropdown.interactable = true;
            indoorNav.SetDestinationByIndex(0); // default to first
        }
        else
        {
            dropdown.interactable = false;
        }
    }

    private void OnDropdownChanged(int index)
    {
        if (indoorNav != null)
            indoorNav.SetDestinationByIndex(index);
    }
}

// using System.Collections.Generic;
// using System.Linq;
// using Unity.AI.Navigation;
// using UnityEngine;
// using UnityEngine.AI;
// using UnityEngine.XR.ARFoundation;

// public class NewIndoorNav : MonoBehaviour {
//     [SerializeField] private Transform player;
//     [SerializeField] private ARTrackedImageManager m_TrackedImageManager;
//     [SerializeField] private GameObject trackedImagePrefab;
//     [SerializeField] private LineRenderer line;

//     private List<NavigationTarget> navigationTargets = new List<NavigationTarget>();
//     private NavMeshSurface navMeshSurface;
//     private NavMeshPath navMeshPath;

//     private GameObject navigationBase;

//     private void Start() {
//         navMeshPath = new NavMeshPath();

//         // disable screen dimming
//         Screen.sleepTimeout = SleepTimeout.NeverSleep;
//     }

//     private void Update() {
//         if (navigationBase != null && navigationTargets.Count > 0 && navMeshSurface != null) {
//             //navMeshSurface.BuildNavMesh();
//             NavMesh.CalculatePath(player.position, navigationTargets[0].transform.position, NavMesh.AllAreas, navMeshPath);

//             if (navMeshPath.status == NavMeshPathStatus.PathComplete) {
//                 line.positionCount = navMeshPath.corners.Length;
//                 line.SetPositions(navMeshPath.corners);
//             } else {
//                 line.positionCount = 0;
//             }
//         }
//     }

//     private void OnEnable() => m_TrackedImageManager.trackablesChanged.AddListener(OnChanged);

//     private void OnDisable() => m_TrackedImageManager.trackablesChanged.RemoveListener(OnChanged);

//     private void OnChanged(ARTrackablesChangedEventArgs<ARTrackedImage> eventArgs) {
//         foreach (var newImage in eventArgs.added) {
//             navigationBase = GameObject.Instantiate(trackedImagePrefab);

//             navigationTargets.Clear();
//             navigationTargets = navigationBase.transform.GetComponentsInChildren<NavigationTarget>().ToList();
//             navMeshSurface = navigationBase.transform.GetComponentInChildren<NavMeshSurface>();
//         }

//         foreach (var updatedImage in eventArgs.updated) {
//             navigationBase.transform.SetPositionAndRotation(updatedImage.pose.position, Quaternion.Euler(0, updatedImage.pose.rotation.eulerAngles.y, 0));
//         }

//         foreach (var removedImage in eventArgs.removed) {
//         }
//     }
// }


using System;
using System.Collections.Generic;
using System.Linq;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.XR.ARFoundation;

public class NewIndoorNav : MonoBehaviour {
    [SerializeField] private Transform player;
    [SerializeField] private ARTrackedImageManager m_TrackedImageManager;
    [SerializeField] private GameObject trackedImagePrefab;
    [SerializeField] private LineRenderer line;

    private List<NavigationTarget> navigationTargets = new List<NavigationTarget>();
    private NavMeshSurface navMeshSurface;
    private NavMeshPath navMeshPath;
    private GameObject navigationBase;

    // >>> ADD: expose target selection + event for UI
    public event Action<List<string>> OnTargetsUpdated;
    private int selectedTargetIndex = 0;

    public int TargetCount => navigationTargets?.Count ?? 0;

    public List<string> GetTargetNames() =>
        navigationTargets.Select(t => t.gameObject.name).ToList();

    public void SetDestinationByIndex(int index) {
        if (navigationTargets == null || navigationTargets.Count == 0) return;
        selectedTargetIndex = Mathf.Clamp(index, 0, navigationTargets.Count - 1);
    }
    // <<< ADD

    private void Start() {
        navMeshPath = new NavMeshPath();
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
    }

    private void Update() {
        if (navigationBase != null && navigationTargets.Count > 0 && navMeshSurface != null && player != null) {
            // NavMesh.CalculatePath from player to currently selected target
            var targetPos = navigationTargets[selectedTargetIndex].transform.position;
            NavMesh.CalculatePath(player.position, targetPos, NavMesh.AllAreas, navMeshPath);

            if (navMeshPath.status == NavMeshPathStatus.PathComplete) {
                line.positionCount = navMeshPath.corners.Length;
                line.SetPositions(navMeshPath.corners);
            } else {
                line.positionCount = 0;
            }
        } else {
            line.positionCount = 0;
        }
    }

    private void OnEnable() => m_TrackedImageManager.trackablesChanged.AddListener(OnChanged);
    private void OnDisable() => m_TrackedImageManager.trackablesChanged.RemoveListener(OnChanged);

    private void OnChanged(ARTrackablesChangedEventArgs<ARTrackedImage> eventArgs) {
        foreach (var newImage in eventArgs.added) {
            navigationBase = GameObject.Instantiate(trackedImagePrefab);

            navigationTargets.Clear();
            navigationTargets = navigationBase.transform.GetComponentsInChildren<NavigationTarget>().ToList();
            navMeshSurface = navigationBase.transform.GetComponentInChildren<NavMeshSurface>();

            // >>> ADD: notify UI that targets are available
            selectedTargetIndex = 0;
            OnTargetsUpdated?.Invoke(GetTargetNames());
            // <<< ADD
        }

        foreach (var updatedImage in eventArgs.updated) {
            navigationBase.transform.SetPositionAndRotation(
                updatedImage.pose.position,
                Quaternion.Euler(0, updatedImage.pose.rotation.eulerAngles.y, 0));
        }

        foreach (var removedImage in eventArgs.removed) {
            // Optional: clear UI if you want
            // OnTargetsUpdated?.Invoke(new List<string>());
        }
    }
}









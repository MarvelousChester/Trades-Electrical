using Cinemachine;
using System.Collections.Generic;
using UnityEngine;
using VARLab.Navigation.PointClick;

namespace VARLab.TradesElectrical
{
    public class CameraController : MonoBehaviour
    {
        [SerializeField] private PointClickNavigation navHandler;
        [SerializeField] private ItemSelector itemSelector;
        [SerializeField] private Waypoint startingWaypoint;
        [SerializeField] private Transform defaultLookAtTarget;

        private const float DefaultZoomScale = 1f;
        private Waypoint currentWaypoint = null;
        private readonly Dictionary<Waypoint, CameraConfigPerWP> configMap = new();
        private CinemachineVirtualCamera povCamera;
        private CinemachineRecomposer recomposer;

        private void Awake()
        {
            Vector3 startingWpPos = startingWaypoint.transform.position;
            Vector3 playerPos =
                new(startingWpPos.x, navHandler.Player.transform.position.y, startingWpPos.z);
            navHandler.Player.transform.position = playerPos;

            povCamera = navHandler.PovCam;
            recomposer = povCamera.GetComponent<CinemachineRecomposer>();
        }

        private void OnEnable()
        {
            navHandler.WalkStarted.AddListener(OnWalkStart);
            itemSelector.ItemSelected += OnItemSelected;
            itemSelector.ToolbarClosed += ResetCamera;
        }

        private void OnDisable()
        {
            navHandler.WalkStarted.RemoveListener(OnWalkStart);
            itemSelector.ItemSelected -= OnItemSelected;
            itemSelector.ToolbarClosed -= ResetCamera;
        }

        public void OnItemSelected(ItemCollection selectedCollection)
        {
            PopulateConfigMap(selectedCollection);

            CameraConfigPerWP config;
            if (currentWaypoint != null)
            {
                config = configMap[currentWaypoint];
            }
            else
            {
                config = configMap[startingWaypoint];
            }
            navHandler.LookAt(config.lookAtTarget);
            recomposer.m_ZoomScale = config.zoomScale;
        }

        private void OnWalkStart(Waypoint destination)
        {
            currentWaypoint = destination;

            ItemCollection itemCollection = itemSelector.CurrentItemCollection;
            if (itemCollection == null)
            {
                navHandler.LookAtAfterWalking = null;
                return;
            }

            CameraConfigPerWP config = configMap[destination];
            if (config.waypoint == destination)
            {
                navHandler.LookAtAfterWalking = config.lookAtTarget;
                recomposer.m_ZoomScale = config.zoomScale;
            }
        }

        private void ResetCamera()
        {
            navHandler.LookAt(defaultLookAtTarget);
            recomposer.m_ZoomScale = DefaultZoomScale;
        }

        private void PopulateConfigMap(ItemCollection collection)
        {
            configMap.Clear();

            CameraConfigurations camConfigs = collection.GetComponent<CameraConfigurations>();
            foreach (CameraConfigPerWP config in camConfigs.CameraConfigList)
            {
                configMap.Add(config.waypoint, config);
            }
        }
    }
}

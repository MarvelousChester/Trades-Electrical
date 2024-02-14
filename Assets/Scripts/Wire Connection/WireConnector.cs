using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Splines;

namespace VARLab.DLX
{
    public class WireConnector : MonoBehaviour
    {
        [SerializeField]
        private Wire wireGenerator;

        [SerializeField]
        private Image wireButtonImage;

        public enum ConnectionState
        {
            Idle,
            ConnectionStarted,
            ConnectionFinished,
        }
        private ConnectionState wireConnectionState = ConnectionState.ConnectionFinished;
        
        private Color defaultButtonColor;
        private readonly Color highlightButtonColor = Color.yellow;
        
        private Wire wire = null;

        private void Update()
        {
            TrackMousePointerPosition();

            if (Input.GetMouseButtonDown(1))
            {
                if (wireConnectionState == ConnectionState.ConnectionStarted)
                {
                    wire.RemoveLastWirePoint();
                }
            }
        }

        private Wire CreateNewWire(Vector3 initialPos)
        {
            GameObject wireObj = Instantiate(wireGenerator.gameObject);
            wireObj.name = "Wire";
            wireObj.transform.position = initialPos;

            var meshFilter = wireObj.GetComponent<MeshFilter>();
            meshFilter.mesh = new Mesh();

           return wireObj.GetComponent<Wire>();
        }

        public void OnRunWireButtonClick()
        {
            if (wireConnectionState == ConnectionState.ConnectionFinished)
            {
                defaultButtonColor = wireButtonImage.color;
                wireConnectionState = ConnectionState.Idle;
                wireButtonImage.color = highlightButtonColor;
            }
            else if (wireConnectionState == ConnectionState.ConnectionStarted)
            {
                Destroy(wire.gameObject);
                wireConnectionState = ConnectionState.ConnectionFinished;
                wireButtonImage.color = defaultButtonColor;
            }
            else
            {
                wireConnectionState = ConnectionState.ConnectionFinished;
                wireButtonImage.color = defaultButtonColor;
            }
        }

        public void OnComponentClick(GameObject obj)
        {
            Debug.Log("Click on component " + obj.name);
            const float NewPointOffsetY = 0.2f;
            const float NewPointOffsetZ = 0.01f;

            Vector3 connectionPoint = obj.GetComponentInChildren<ConnectionPoint>().transform.position;

            if (wireConnectionState == ConnectionState.Idle)
            {
                wireConnectionState = ConnectionState.ConnectionStarted;

                var startPoint = connectionPoint;
                wire = CreateNewWire(startPoint);
                
                wire.AddWirePoint(startPoint, TangentMode.Linear);
                Vector3 newPoint = new(startPoint.x, startPoint.y - NewPointOffsetY, startPoint.z + NewPointOffsetZ);
                wire.AddWirePoint(newPoint);
            }
            else if (wireConnectionState == ConnectionState.ConnectionStarted)
            {
                wireConnectionState = ConnectionState.ConnectionFinished;
                wireButtonImage.color = defaultButtonColor;

                var endPoint = connectionPoint;
                Vector3 newPoint = new(endPoint.x, endPoint.y - NewPointOffsetY, endPoint.z);
                wire.AddWirePoint(newPoint);
                wire.AddWirePoint(endPoint, TangentMode.Linear);
            }
        }

        private void TrackMousePointerPosition()
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (!Physics.Raycast(ray, out RaycastHit hit))
            {
                return;
            }

            if (Input.GetMouseButtonDown(0))
            {
                if (wireConnectionState == ConnectionState.ConnectionStarted)
                {
                    if (hit.transform.gameObject.CompareTag("Stud"))
                    {
                        GetClickPointOnStud(hit, out Vector3 clickPosOnStud, out _);
                        wire.AddWirePoint(clickPosOnStud);
                    }
                }

                if (hit.transform.gameObject.CompareTag("Component"))
                {
                    OnComponentClick(hit.transform.gameObject);
                }
            }
        }

        private void GetClickPointOnStud(RaycastHit hit, out Vector3 clickPos, out Transform stud)
        {
            clickPos = Vector3.zero;
            stud = null;

            if (hit.transform.gameObject.CompareTag("Stud"))
            {
                Vector3 hitPos = hit.point;
                Vector3 studPos = hit.transform.position;
                Vector3 clickPoint = new(studPos.x, hitPos.y, studPos.z);

                ShowDebugAxisInEditor(clickPoint, hit.transform);
                clickPos = clickPoint;
                stud = hit.transform;
            }
        }

        private void ShowDebugAxisInEditor(Vector3 start, Transform dir)
        {
            Debug.DrawRay(start, dir.right, Color.red);
            Debug.DrawRay(start, dir.up, Color.green);
            Debug.DrawRay(start, dir.forward, Color.blue);
        }
    }
}

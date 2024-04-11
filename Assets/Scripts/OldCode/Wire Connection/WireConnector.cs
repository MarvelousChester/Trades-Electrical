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
            // TODO: Hack - Added to avoid forming weird shapes on initial connection points
            const float NewPointOffsetZ = 0.01f;
            const float ExtraConnectionPointOffset = 0.15f;

            Transform connectionPoint = obj.GetComponentInChildren<ConnectionPoint>().transform;
            Vector3 offset = connectionPoint.forward * ExtraConnectionPointOffset;

            if (wireConnectionState == ConnectionState.Idle)
            {
                wireConnectionState = ConnectionState.ConnectionStarted;

                var startPoint = connectionPoint.position;
                wire = CreateNewWire(startPoint);
                
                wire.AddWirePoint(startPoint, TangentMode.Linear);
                Vector3 newPoint = new(startPoint.x, startPoint.y, startPoint.z + NewPointOffsetZ);
                wire.AddWirePoint(newPoint + offset);
            }
            else if (wireConnectionState == ConnectionState.ConnectionStarted)
            {
                wireConnectionState = ConnectionState.ConnectionFinished;
                wireButtonImage.color = defaultButtonColor;

                var endPoint = connectionPoint.position;
                Vector3 newPoint = new(endPoint.x, endPoint.y, endPoint.z);
                wire.AddWirePoint(newPoint + offset);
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
                        GetClickPointOnStud(hit, out _);
                    }
                }

                if (hit.transform.gameObject.CompareTag("Component"))
                {
                    OnComponentClick(hit.transform.gameObject);
                }
            }
        }

        private void GetClickPointOnStud(RaycastHit hit, out Vector3 clickPos)
        {
            clickPos = Vector3.zero;

            if (hit.transform.gameObject.CompareTag("Stud"))
            {
                var currentStud = hit.transform;
                Vector3 hitPos = hit.point;
                Vector3 studPos = hit.transform.position;
                float posX, posY, posZ;
                // Stud's up is parrallel with world up
                if (Vector3.Dot(hit.transform.up, Vector3.up) == 1)
                {
                    posX = studPos.x;
                    posY = hitPos.y;
                }
                else
                {
                    posX = hitPos.x;
                    posY = studPos.y;
                }
                posZ = studPos.z;
                Vector3 clickPoint = new(posX, posY, posZ);

                // Adding a tiny variance to avoid forming weird shapes on connection points.
                // Also it makes the wire looks more natural.
                const float MaxOffsetVariance = 0.01f;
                const float WirePointShift = 0.03f;
                float wirePointOffset = Random.value % MaxOffsetVariance + WirePointShift;
                Vector3 offset = currentStud.forward * wirePointOffset;
                wire.AddWirePoint(clickPoint - offset);

                //ShowDebugAxisInEditor(clickPoint, hit.transform);
                clickPos = clickPoint;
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

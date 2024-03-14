using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

namespace VARLab.TradesElectrical
{
    public class MeasurementSystem : MonoBehaviour
    {
        [SerializeField]
        List<GameObject> measurementPoints, measurementPointStart;

        [SerializeField]
        List<string> measurementvalue;

        List<GameObject> lineRenderersObjs;

        [SerializeField]
        Material lineMaterial;

        bool isShowing;

        private void Start()
        {
            isShowing = false;
            lineRenderersObjs = new List<GameObject>();
            CreateMeasurements();
        }
        public void CreateMeasurements()
        {
            int counter = 0;
            foreach (GameObject obj  in measurementPoints)
            {
                GameObject point = Instantiate(new GameObject(), transform);
                lineRenderersObjs.Add(point);
                LineRenderer lineRenderer = point.AddComponent<LineRenderer>();
                lineRenderer.positionCount = 2;
                lineRenderer.SetPosition(0, measurementPointStart[counter].transform.position);
                lineRenderer.SetPosition(1, obj.transform.position);

                //Vector3 newPos = (obj.transform.position + measurementPointStart[counter].transform.position) / 3;
                GameObject textObj = Instantiate(new GameObject(), point.transform);
                TextMeshPro textbox = textObj.AddComponent<TextMeshPro>();
                textbox.text = measurementvalue[counter];
                textbox.fontSize = 0.4f;
                textbox.transform.forward = -transform.forward;
                textbox.alignment = TextAlignmentOptions.MidlineLeft;
                

                RectTransform rectTransform = textObj.GetComponent<RectTransform>();
                rectTransform.sizeDelta = new Vector2(0.2f, 0.05f);

                Vector3 newPos = (obj.transform.position + measurementPointStart[counter].transform.position) /2;

                if (obj.transform.position.x != measurementPointStart[counter].transform.position.x)
                {
                    newPos += transform.up * 0.08f; 
                }
                else
                {
                    newPos += transform.right * -0.25f;
                }
                rectTransform.position = newPos;
                

                //lineRenderersObjs.Add(textObj);
                lineRenderer.startWidth = 0.01f;
                lineRenderer.endWidth = 0.01f;
                lineRenderer.material = lineMaterial;
                counter++;
            }
            DisplayMeasurements(false);
        }

        public void DisplayMeasurements(bool show)
        {
            isShowing = show;
            foreach (GameObject obj in lineRenderersObjs)
            {
                obj.SetActive(show);
            }
        }
    }
}

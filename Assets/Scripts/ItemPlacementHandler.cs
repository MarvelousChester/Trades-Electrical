using UnityEngine;

namespace VARLab.DLX
{
    public class ItemPlacementHandler : MonoBehaviour
    {
        [SerializeField]
        private ItemFactory itemFactory;

        private const string LeftStudTag = "LeftOfStud";
        private const string RightStudTag = "RightOfStud";
        private Vector3 itemScale = new();
        private bool shouldFixOnStud = false;
        private Transform currentItem;

        private void Update()
        {
            if (Input.GetMouseButtonDown(0))
            {
                shouldFixOnStud = true;
            }

            if (Input.GetMouseButtonDown(1))
            {
                shouldFixOnStud = false;
            }

            if (currentItem == null) { return; }

            if (!shouldFixOnStud)
            {
                MoveComponentOnStud(currentItem);
            }
        }

        public void PlaceNewComponent()
        {
            currentItem = itemFactory.Item;
            itemScale = currentItem.localScale;
            shouldFixOnStud = false;
        }

        private void MoveComponentOnStud(Transform component)
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (!Physics.Raycast(ray, out RaycastHit hit)) { return; }

            if (hit.transform.gameObject.CompareTag(LeftStudTag))
            {
                component.transform.forward = hit.transform.right;
                component.transform.localScale = new Vector3(itemScale.x, itemScale.y, Mathf.Abs(itemScale.z));
            }
            else if (hit.transform.gameObject.CompareTag(RightStudTag))
            {
                component.transform.forward = -hit.transform.right;
                component.transform.localScale = new Vector3(itemScale.x, itemScale.y, -itemScale.z);
            }
            else { return; }

            float itemParentX = hit.transform.parent.position.x;
            float itemParentZ = hit.transform.parent.position.z;
            component.position = new Vector3(itemParentX, hit.point.y, itemParentZ);

            //Debug.DrawRay(hit.transform.position, hit.transform.right, Color.red);
            //Debug.DrawRay(hit.transform.position, hit.transform.up, Color.green);
            //Debug.DrawRay(hit.transform.position, hit.transform.forward, Color.blue);

            //if (Vector3.Dot(hit.transform.up, Vector3.up) == 1)
            //{
            //    Debug.Log("Hit up and world up are parallel");
            //}
            //else if (Vector3.Dot(hit.transform.up, Vector3.up) == 0)
            //{
            //    Debug.Log("Hit up and world up are orthogonal");
            //}
            //else
            //{
            //    Debug.Log("Hit up and world up are between orthogonal and parrlel");
            //}
        }
    }
}

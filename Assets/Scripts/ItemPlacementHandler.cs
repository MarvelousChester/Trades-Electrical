using UnityEngine;

namespace VARLab.DLX
{
    public class ItemPlacementHandler : MonoBehaviour
    {
        private const string LeftStudTag = "LeftOfStud";
        private const string RightStudTag = "RightOfStud";
        private Vector3 itemScale = new();
        private bool shouldFixOnStud = false;

        private void Start()
        {
            // This should be done by the component selection UI
            ItemFactory.Instance.SetItemType(ItemFactory.ItemType.GangBox);
            itemScale = ItemFactory.Instance.Item.transform.localScale;
        }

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

            if (ItemFactory.Instance.Item == null) { return; }

            if (!shouldFixOnStud)
            {
                MoveComponentOnStud(ItemFactory.Instance.Item);
            }
        }

        private void MoveComponentOnStud(Transform component)
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (!Physics.Raycast(ray, out RaycastHit hit)) { return; }

            if (hit.transform.gameObject.CompareTag(LeftStudTag))
            {
                component.transform.rotation = Quaternion.FromToRotation(new(hit.transform.position.x, 0f, 0f),
                    hit.transform.TransformDirection(Vector3.forward));
                component.transform.localScale = new Vector3(itemScale.x, itemScale.y, Mathf.Abs(itemScale.z));
            }
            else if (hit.transform.gameObject.CompareTag(RightStudTag))
            {
                component.transform.rotation = Quaternion.FromToRotation(new(hit.transform.position.x, 0f, 0f),
                    hit.transform.TransformDirection(Vector3.back));
                component.transform.localScale = new Vector3(itemScale.x, itemScale.y, itemScale.z * -1f);
            }
            else { return; }

            float itemParentX = hit.transform.parent.position.x;
            float itemParentZ = hit.transform.parent.position.z;
            component.position = new Vector3(itemParentX, hit.point.y, itemParentZ);
        }
    }
}

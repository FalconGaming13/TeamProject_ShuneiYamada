using UnityEngine;

/// <summary>
/// Snailの子にある矢印を、ワイヤー拘束中だけマウス方向に向ける
/// Snailの向きに応じて矢印の左右反転も補正
/// </summary>
public class SnailThrowGuide : MonoBehaviour
{
    [SerializeField] private GameObject arrowObject;
    private SnailCatchToWire snail;
    private Camera mainCamera;

    private void Start()
    {
        snail = GetComponent<SnailCatchToWire>();
        mainCamera = Camera.main;

        if (arrowObject != null)
            arrowObject.SetActive(false);
    }

    private void Update()
    {
        if (arrowObject == null || snail == null || mainCamera == null)
            return;

        bool isTied = snail.IsBeingHandled() && !snail.IsThrown();

        arrowObject.SetActive(isTied);

        if (isTied)
        {
            // マウス方向に回転
            Vector3 mouseWorld = mainCamera.ScreenToWorldPoint(Input.mousePosition);
            mouseWorld.z = 0f;

            Vector3 dir = (mouseWorld - transform.position).normalized;
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

            arrowObject.transform.rotation = Quaternion.Euler(0f, 0f, angle);

            // Snailの向きに応じて矢印の左右反転補正
            bool snailFacingRight = transform.localScale.x < 0f; // →向き
            Vector3 arrowScale = arrowObject.transform.localScale;
            arrowScale.x = snailFacingRight ? -Mathf.Abs(arrowScale.x) : Mathf.Abs(arrowScale.x);
            arrowObject.transform.localScale = arrowScale;
        }
    }
}

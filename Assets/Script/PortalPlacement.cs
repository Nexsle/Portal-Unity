using UnityEngine;
using UnityEngine.Rendering;

public class PortalPlacement : MonoBehaviour
{
    [SerializeField]
    private PortalPair portals;

    [SerializeField]
    private LayerMask layerMask;

    private CameraMovement cameraMovement;


    private void Awake()
    {
        cameraMovement = GetComponent<CameraMovement>();
    }


    private void Update()
    {
        if (Input.GetButtonDown("Fire1"))
        {
            PlacePortal(0, transform.position, transform.forward, 250.0f);
        }
        else if (Input.GetButtonDown("Fire2"))
        {
            PlacePortal(1, transform.position, transform.forward, 250.0f);
        }
    }

    private void PlacePortal(int portalId, Vector3 startPos, Vector3 direction, float distance)
    {
        RaycastHit hit;
        Physics.Raycast(startPos, direction, out hit, distance, layerMask);

        if(hit.collider != null)
        {
            var cameraRotation = cameraMovement.TargetRotation;
            var portalRight = cameraRotation * Vector3.right;

            //snaping to a square angle
            if (Mathf.Abs(portalRight.x) >= Mathf.Abs(portalRight.z))
            {
                portalRight = (portalRight.x >= 0) ? Vector3.right : -Vector3.right;
            }
            else
            {
                portalRight = (portalRight.z >= 0) ? Vector3.forward : -Vector3.forward;
            }

            var portalFoward = -hit.normal;
            var portalUp = -Vector3.Cross(portalRight, portalFoward); 

            var portalRotation = Quaternion.LookRotation(portalFoward, portalUp);

            bool wasPlaced = portals.Portals[portalId].PlacePortal(hit.collider, hit.point, portalRotation);

        }
    }
}

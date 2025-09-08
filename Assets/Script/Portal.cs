using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI.Table;

public class Portal : MonoBehaviour
{
    [SerializeField] private Portal otherPortal;

    [SerializeField] private Renderer outlineRenderer;
    [SerializeField] private Color portalColor;

    private bool isPlaced = true;

    [SerializeField]
    private Transform testTransform;

    private Material material;
    private new Renderer renderer;
    private Collider portalCollider;

    [SerializeField]
    private LayerMask placementMask;

    private List<PortalableObject> portalableObjects = new List<PortalableObject>();

    //wall that this portal is on
    private Collider wallCollider;

    private void Awake()
    {
        portalCollider = GetComponent<BoxCollider>();
        material = GetComponent<Renderer>().material;
        renderer = GetComponent<Renderer>();
    }

    private void Start()
    {
        setColor(portalColor);
    }

    public void setColor(Color colour)
    {
        material.SetColor("_Colour", colour);
        outlineRenderer.material.SetColor("_OutlineColour", colour);
    }

    public bool IsRendererVisible()
    {
        return renderer.isVisible;
    }

    public bool IsPlaced()
    {
        return isPlaced;
    }

    public Renderer GetRenderer()
    {
        return renderer;
    }

    private void Update()
    {
        renderer.enabled = otherPortal.IsPlaced();

        for(int i = 0;  i < portalableObjects.Count; i++)
        {
            //check if obj pass behind portal
            var objPos = transform.InverseTransformPoint(portalableObjects[i].transform.position);

            //portal face the wall so behind is postive
            if (objPos.z > 0)
            {
                portalableObjects[i].Warp();
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        var obj = other.GetComponent<PortalableObject>();
        if (obj != null)
        {
            portalableObjects.Add(obj);
            obj.InPortal(this, otherPortal, wallCollider);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        var obj = other.GetComponent<PortalableObject>();
        if (obj != null)
        {
            portalableObjects.Remove(obj);
            obj.ExitPortal(wallCollider);
        }
    }

    public bool PlacePortal(Collider wallcollider, Vector3 pos, Quaternion rotation)
    {
        //test the position first then apply the to the real portal
        testTransform.position = pos;
        testTransform.rotation = rotation;
        testTransform.position -= testTransform.forward * 0.001f;

        FixOverHang();
        FixIntersect();

        if(checkOverLap())
        {
            this.wallCollider = wallcollider;
            transform.position = testTransform.position;
            transform.rotation = testTransform.rotation;

            gameObject.SetActive(true);
            isPlaced = true;
            return true;
        }
        return false;
    }

    private void FixOverHang()
    {
        //testing if 4 edges is contacting the wall
        List<Vector3> testPoint = new List<Vector3>
        {
            new Vector3(-1.1f,  0.0f, 0.1f),
            new Vector3( 1.1f,  0.0f, 0.1f),
            new Vector3( 0.0f, -2.1f, 0.1f),
            new Vector3( 0.0f,  2.1f, 0.1f)
        };

        //point the direction to the middle of the portal
        List<Vector3> testDir = new List<Vector3>
        {
            Vector3.right,
            -Vector3.right,
            Vector3.up,
            -Vector3.up
        };

        //check for each edge
        for (int i = 0; i < 4; i++)
        {
            RaycastHit hit;
            Vector3 raycastPos = testTransform.TransformPoint(testPoint[i]);
            Vector3 raycastDir = testTransform.TransformDirection(testDir[i]);

            if(Physics.CheckSphere(raycastPos, 0.05f, placementMask))
            {
                //the edge is touching the wall
                continue;
            }
            else if(Physics.Raycast(raycastPos, raycastDir, out hit, 2.1f, placementMask))
            {
                var offset = hit.point - raycastPos;
                testTransform.Translate(offset, Space.World);
            }
        }
    }

    private void FixIntersect()
    {
        //points from the middle to the edges
        List<Vector3> testDir = new List<Vector3>
        {
            Vector3.right,
            -Vector3.right,
            Vector3.up,
            -Vector3.up
        };

        var testDists = new List<float> { 1.1f, 1.1f, 2.1f, 2.1f, };
        for(int i = 0; i < 4; i++)
        {
            RaycastHit hit;
            Vector3 raycastPos = testTransform.TransformPoint(0.0f, 0.0f, -0.1f);
            Vector3 raycastDir = testTransform.TransformDirection(testDir[i]);

            if(Physics.Raycast(raycastPos, raycastDir, out hit, testDists[i], placementMask))
            {
                var offset = (hit.point - raycastPos);
                var newOffset = -raycastDir * (testDists[i] - offset.magnitude);
                testTransform.Translate(newOffset, Space.World);
            }
        }
    }

    private bool checkOverLap()
    {
        Vector3 portalBoundingBox = new Vector3(0.9f, 1.9f, 0.05f);

        List<Vector3> checkPos = new List<Vector3>
        {
            //default pos
            testTransform.position + testTransform.TransformVector(new Vector3( 0.0f,  0.0f, -0.1f)),

            //all the corners
            testTransform.position + testTransform.TransformVector(new Vector3(-1.0f, -2.0f, -0.1f)),
            testTransform.position + testTransform.TransformVector(new Vector3(-1.0f,  2.0f, -0.1f)),
            testTransform.position + testTransform.TransformVector(new Vector3( 1.0f, -2.0f, -0.1f)),
            testTransform.position + testTransform.TransformVector(new Vector3( 1.0f,  2.0f, -0.1f)),

            testTransform.TransformVector(new Vector3(0.0f, 0.0f, 0.2f))
        };

        //create a box around the portal and make sure it doesnt collide with any walls
        Collider[] intersects = Physics.OverlapBox(checkPos[0], portalBoundingBox, testTransform.rotation, placementMask);

        if(intersects.Length > 1 )
        {
            //too many intersect
            return false;
        }
        else if(intersects.Length == 1)
        {
            if (intersects[0] != portalCollider)
            {
                //if this is not a portal
                return false;
            }
        }

        bool isOverLapping = true;

        //cehck for each corner
        for(int i = 1; i < checkPos.Count - 1; i++)
        {
            isOverLapping &= Physics.Linecast(checkPos[i], checkPos[i] + checkPos[checkPos.Count - 1], placementMask);
        }

        return isOverLapping;
    }
}

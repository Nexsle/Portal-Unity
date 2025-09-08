using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public class PortalableObject : MonoBehaviour
{
    private Portal inPortal;
    private Portal outPortal;

    //failsafe incase we are interacting with both portal at the same time
    private int inPortalCount = 0;

    private new Rigidbody rigidbody;
    private Collider objectCollider;

    private static readonly Quaternion halfTurn = Quaternion.Euler(0, 180.0f, 0);

    protected virtual void Awake()
    {
        //CREATE CLONE

        rigidbody = GetComponent<Rigidbody>();
        objectCollider = GetComponent<Collider>();
    }

    public virtual void Warp()
    {
        Transform inTransform = inPortal.transform;
        Transform outTransform = outPortal.transform;

        //update position
        Vector3 relativePos = inTransform.InverseTransformPoint(transform.position);
        relativePos = halfTurn * relativePos;
        transform.position = outTransform.TransformPoint(relativePos);

        //update rotation
        Quaternion relativeRot = Quaternion.Inverse(inTransform.rotation) * transform.rotation;
        relativeRot = halfTurn * relativeRot;
        transform.rotation = outTransform.rotation * relativeRot;

        //update velocity
        Vector3 relativeVel = inTransform.InverseTransformDirection(rigidbody.linearVelocity);
        relativeVel = halfTurn * relativeVel;
        rigidbody.linearVelocity = outTransform.TransformDirection(relativeVel);

        // Swap portal references.
        var tmp = inPortal;
        inPortal = outPortal;
        outPortal = tmp;
    }

    //TODO: ADD THE CLONE OBJECT
    //ADD CAMERA TELEPORT FUNCTION

    public void InPortal(Portal inPortal, Portal outPortal, Collider wallCollider)
    {
        this.inPortal = inPortal;
        this.outPortal = outPortal;

        Physics.IgnoreCollision(objectCollider, wallCollider);

        inPortalCount++;
    }

    public void ExitPortal(Collider wallCollider)
    {
        Physics.IgnoreCollision(objectCollider, wallCollider, false);

        inPortalCount--;

    }
}

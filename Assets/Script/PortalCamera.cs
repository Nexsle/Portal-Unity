using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using RenderPipeline = UnityEngine.Rendering.RenderPipelineManager;

public class PortalCamera : MonoBehaviour
{
    [SerializeField]
    private Portal[] portals = new Portal[2];

    [SerializeField]
    private Camera portalCamera;

    private RenderTexture tempTexture1;
    private RenderTexture tempTexture2;

    private Camera mainCamera;

    private void Awake()
    {
        mainCamera = GetComponent<Camera>();
        tempTexture1 = new RenderTexture(Screen.width, Screen.height, 24);
        tempTexture2 = new RenderTexture(Screen.width, Screen.height, 24);
    }

    private void Start()
    {
        portals[0].GetRenderer().material.mainTexture = tempTexture1;
        portals[1].GetRenderer().material.mainTexture = tempTexture2;
    }

    private void OnEnable()
    {
        RenderPipeline.beginCameraRendering += UpdateCamera;
    }

    private void OnDisable()
    {
        RenderPipeline.beginCameraRendering -= UpdateCamera;
    }

    private void UpdateCamera(ScriptableRenderContext SRC, Camera camera)
    {
        if(!portals[0].IsPlaced() || !portals[1].IsPlaced())
        {
            return;
        }

        if (portals[0].IsRendererVisible())
        {
            portalCamera.targetTexture = tempTexture1;
            RenderCamera(portals[0], portals[1], SRC);
        }

        if(portals[1].IsRendererVisible())
        {
            portalCamera.targetTexture = tempTexture2;
            RenderCamera(portals[1], portals[0], SRC);
        }


    }

    private void RenderCamera(Portal inPortal, Portal outPortal, ScriptableRenderContext SRC)
    {
        Transform inTransform = inPortal.transform;
        Transform outTransform = outPortal.transform;
        Transform cameraTranform = portalCamera.transform;

        cameraTranform.position = transform.position;
        cameraTranform.rotation = transform.rotation;

        Quaternion halfTurn = Quaternion.Euler(0f, 180.0f, 0f);

        //Postion the camera behind the portal
        Vector3 relativePos = inTransform.InverseTransformPoint(cameraTranform.position);
        relativePos = halfTurn * relativePos;
        cameraTranform.position = outTransform.TransformPoint(relativePos);

        //rotate the camera to look through the portal
        Quaternion relativeRot = Quaternion.Inverse(inTransform.rotation) * cameraTranform.rotation;
        relativeRot = halfTurn * relativeRot;
        cameraTranform.rotation = outTransform.rotation * relativeRot;

        //oblique projection
        Plane p = new Plane(-outTransform.forward, outTransform.position);
        Vector4 clipPlaneWorldSpace = new Vector4(p.normal.x, p.normal.y, p.normal.z, p.distance);
        Vector4 clipPlaneCameraSpace =
            Matrix4x4.Transpose(Matrix4x4.Inverse(portalCamera.worldToCameraMatrix)) * clipPlaneWorldSpace;

        var newMatrix = mainCamera.CalculateObliqueMatrix(clipPlaneCameraSpace);
        portalCamera.projectionMatrix = newMatrix;

        UniversalRenderPipeline.RenderSingleCamera(SRC, portalCamera);
    }
}

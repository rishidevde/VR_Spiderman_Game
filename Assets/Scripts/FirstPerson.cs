using UnityEngine;
using DG.Tweening;

public class FirstPerson : MonoBehaviour
{
    [Header("References")]
    public Transform orientation;
    public Transform camHolder;

    private Camera cachedCamera;

    private void Awake()
    {
        cachedCamera = GetComponent<Camera>();
        if (cachedCamera == null)
            cachedCamera = GetComponentInChildren<Camera>(true);

        if (camHolder == null)
            camHolder = transform;

        if (orientation == null)
        {
            PlayerMovement movement = GetComponentInParent<PlayerMovement>();
            if (movement != null)
                orientation = movement.orientation != null ? movement.orientation : movement.transform;
            else
                orientation = transform;
        }
    }

    private void Start()
    {
        // VR-only: no cursor or mouse setup
    }

    private void Update()
    {
        // VR-only: headset drives the camera
    }

    public void DoFov(float endValue)
    {
        // VR-only: do not force FOV changes in headset mode
    }

    public void DoTilt(float zTilt)
    {
        if (camHolder == null)
            return;

        camHolder.DOKill(false);
        camHolder.DOLocalRotate(new Vector3(0f, 0f, zTilt), 0.25f).SetTarget(camHolder);
    }

    private void OnDisable()
    {
        KillTweens();
    }

    private void OnDestroy()
    {
        KillTweens();
    }

    private void KillTweens()
    {
        if (cachedCamera != null)
            DOTween.Kill(cachedCamera);

        if (camHolder != null)
            DOTween.Kill(camHolder);
    }
}
using UnityEngine;
using Unity.Cinemachine;
using UnityEngine.UI;
using System.Threading;
using TMPro;
using System.Collections;

public class CameraController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private CinemachineCamera cinemachineCamera;
    [SerializeField] private CinemachineImpulseSource impulseSource;
    [SerializeField] private CinemachineBasicMultiChannelPerlin cameraNoise;
    [SerializeField] private TylerTasticScore tylerTasticScore;
    [SerializeField] private timer timer;
    [SerializeField] private GameObject playerUI;

    [Header("Camera Rumble")]
    [SerializeField] private float rumblePerLevel = 0.1f;
    [SerializeField] private float rumbleSmoothSpeed = 5f;

    [Header("Camera Zoom")]
    [SerializeField] private float baseZoom = 5f;
    [SerializeField] private float zoomPerLevel = 1.5f;
    [SerializeField] private float zoomSpeed = 3f;

    [Header("Final Camera")]
    [SerializeField] private Transform finalCameraTarget;
    [SerializeField] private Image finalTylerTasticScore;
    [SerializeField] private TextMeshProUGUI finalTime;
    [SerializeField] private float timeForScore;
    [SerializeField] private float timeForTime;
    [SerializeField] private float timeForButtons;
    [SerializeField] private GameObject buttons;

    private bool floorCleared = false;
    private float finalCameraZoom;
    private Transform cameraTransitionTarget;
    private Transform originalFollowTarget;

    private void Awake()
    {
        if (cinemachineCamera == null)
            cinemachineCamera = GetComponent<CinemachineCamera>();

        if (cameraNoise == null && cinemachineCamera != null)
        {
            cameraNoise = cinemachineCamera.GetComponent<CinemachineBasicMultiChannelPerlin>();
        }
    }

    private void Update()
    {
        UpdateCameraZoom();
        UpdateCameraRumble();
    }

    private void UpdateCameraZoom()
    {
        if (cinemachineCamera == null || playerMovement == null)
            return;

        float targetZoom;

        if (floorCleared)
        {
            targetZoom = finalCameraZoom;

            if (cameraTransitionTarget != null &&
                finalCameraTarget != null)
            {
                cameraTransitionTarget.position = Vector3.Lerp(cameraTransitionTarget.position, finalCameraTarget.position, Time.deltaTime * zoomSpeed);
            }
        }
        else
        {
            targetZoom = baseZoom + playerMovement.CurrentMaxSpeed * zoomPerLevel;
        }

        cinemachineCamera.Lens.OrthographicSize = Mathf.Lerp(cinemachineCamera.Lens.OrthographicSize, targetZoom, zoomSpeed * Time.deltaTime);
    }

    private void UpdateCameraRumble()
    {
        if (cameraNoise == null || playerMovement == null)
            return;

        float targetRumble = playerMovement.CurrentMaxSpeed * rumblePerLevel;

        cameraNoise.AmplitudeGain = Mathf.Lerp(cameraNoise.AmplitudeGain, targetRumble, rumbleSmoothSpeed * Time.deltaTime);
    }

    public void TriggerCameraShake(float intensity)
    {
        if (impulseSource != null)
            impulseSource.GenerateImpulse(intensity);
    }

    public void TriggerCameraShake(float intensity, Vector2 direction)
    {
        if (impulseSource != null)
        {
            impulseSource.GenerateImpulseWithVelocity(direction.normalized * intensity);
        }
    }

    public void FloorClear(float finalCameraPosition)
    {
        if (floorCleared || cinemachineCamera == null)
            return;

        floorCleared = true;
        finalCameraZoom = finalCameraPosition;

        originalFollowTarget = cinemachineCamera.Follow;

        if (finalCameraTarget != null && playerMovement != null)
        {
            cameraTransitionTarget = new GameObject("CameraTransitionTarget").transform;
            cameraTransitionTarget.position = originalFollowTarget != null ? originalFollowTarget.position : playerMovement.transform.position;
            cameraTransitionTarget.rotation = originalFollowTarget != null ? originalFollowTarget.rotation : playerMovement.transform.rotation;
            cinemachineCamera.Follow = cameraTransitionTarget;
        }

        finalTylerTasticScore.sprite = tylerTasticScore.GetStyleSprite();
        StartCoroutine(ShowScore());
        StartCoroutine(ShowTime());
        StartCoroutine(ShowButtons());
        finalTime.text = timer.GetCurrentTime();
        playerUI.SetActive(false);
    }

    IEnumerator ShowScore()
    {
        yield return new WaitForSeconds(timeForScore);
        finalTylerTasticScore.gameObject.SetActive(true);
    }

    IEnumerator ShowTime()
    {
        yield return new WaitForSeconds(timeForTime);
        finalTime.gameObject.SetActive(true);
    }

    IEnumerator ShowButtons()
    {
        yield return new WaitForSeconds(timeForButtons);
        buttons.gameObject.SetActive(true);
    }

    private void OnDestroy()
    {
        if (cameraTransitionTarget != null)
        {
            if (cinemachineCamera != null &&
                cinemachineCamera.Follow == cameraTransitionTarget)
            {
                cinemachineCamera.Follow = originalFollowTarget;
            }

            Destroy(cameraTransitionTarget.gameObject);
        }
    }
}
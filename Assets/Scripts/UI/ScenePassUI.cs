using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.VFX;
using UnityEngine.Video;

public class ScenePassUI : MonoBehaviour
{

    [Header("Animation Settings")]
    [SerializeField] private float borderMoveSpeed = 1000f;
    private Coroutine borderCoroutine;

    [Header("Screen Borders")]
    [SerializeField] private Image borderTop;
    [SerializeField] private Image borderBottom;

    [Header("Closed Position")]
    [SerializeField] private RectTransform closedBorderTopPos;
    [SerializeField] private RectTransform closedBorderBottomPos;

    [Header("Teleport Effect")]
    [SerializeField] private VideoPlayer teleportVideoPlayer;
    [SerializeField] private RawImage teleportEffectImage;
    
    [SerializeField] private float borderClosedWaitingTime;

    // Events
    public static event Action<Teleporter> OnTeleportCompleted;

    // Teleporter
    private Teleporter currentTeleporter;

    // Default Position
    private Vector2 defaultTopBorderPos;
    private Vector2 defaultBottomBorderPos;

    void Awake()
    {
        defaultTopBorderPos = borderTop.rectTransform.anchoredPosition;
        defaultBottomBorderPos = borderBottom.rectTransform.anchoredPosition;

        teleportEffectImage.gameObject.SetActive(false);

        teleportVideoPlayer.playOnAwake = false;
        teleportVideoPlayer.waitForFirstFrame = true;
        teleportVideoPlayer.sendFrameReadyEvents = true;

        teleportVideoPlayer.Prepare();
    }

    private void OnEnable()
    {
        Teleporter.OnScreenBorderChanged += PlayTeleportRituelFunct;
        teleportVideoPlayer.frameReady += OnVideoFrameReady;
        teleportVideoPlayer.loopPointReached += OnVideoFinished;
    }

    private void OnDisable()
    {
        Teleporter.OnScreenBorderChanged -= PlayTeleportRituelFunct;
        teleportVideoPlayer.frameReady -= OnVideoFrameReady;
        teleportVideoPlayer.loopPointReached -= OnVideoFinished;
    }

    #region ----- Functions -----

    private void SetCurrentTeleporter(Teleporter selectedTeleporter)
    {
        currentTeleporter = selectedTeleporter;
    }

    /*--------------------------------------------------*/

    private void PlayTeleportRituelFunct(Teleporter selectedTeleporter)
    {
        SetCurrentTeleporter(selectedTeleporter);
        StartCoroutine(PlayTeleportRituel(borderClosedWaitingTime));
    }

    /*--------------------------------------------------*/

    IEnumerator PlayTeleportRituel(float waitingTime)
    {
        if (borderCoroutine != null)
            StopCoroutine(borderCoroutine);

        yield return new WaitForSeconds(waitingTime);

        StartCoroutine(CloseBorders());

        yield return new WaitForSeconds(1.5f);

        PlayTeleportVideo();
    }

    /*---------------------------------------------------*/

    private void PlayTeleportVideo()
    {
        teleportEffectImage.gameObject.SetActive(true);
        StartCoroutine(PrepareAndPlayVideo());
        StartCoroutine(FadeIn(teleportEffectImage));
    }

    /*---------------------------------------------------*/

    IEnumerator FadeOut(RawImage img)
    {
        for (float t = 1; t > 0; t -= Time.deltaTime)
        {
            Color c = img.color;
            c.a = t;
            img.color = c;
            yield return null;
        }

        img.gameObject.SetActive(false);
    }

    /*---------------------------------------------------*/

    IEnumerator FadeIn(RawImage img)
    {
        for (float t = 0; t < 1; t += Time.deltaTime)
        {
            Color c = img.color;
            c.a = t;
            img.color = c;
            yield return null;
        }
    }

    /*---------------------------------------------------*/

    private void OnVideoFinished(VideoPlayer vp)
    {
        StartCoroutine(FadeOut(teleportEffectImage));
        StartCoroutine(OpenBorders());
        OnTeleportCompleted?.Invoke(currentTeleporter);
    }

    /*---------------------------------------------------*/

    private IEnumerator PrepareAndPlayVideo()
    {
        if (!teleportVideoPlayer.isPrepared)
            yield return new WaitUntil(() => teleportVideoPlayer.isPrepared);

        teleportVideoPlayer.Stop();
        teleportVideoPlayer.frame = 0;

        teleportVideoPlayer.frameReady -= OnVideoFrameReady;
        teleportVideoPlayer.frameReady += OnVideoFrameReady;

        teleportVideoPlayer.Play();
    }

    /*---------------------------------------------------*/

    private void OnVideoFrameReady(VideoPlayer source, long frameIdx)
    {
        if (frameIdx >= 0)
        {
            teleportEffectImage.gameObject.SetActive(true);

            source.frameReady -= OnVideoFrameReady;
        }
    }

    /*---------------------------------------------------*/

    private IEnumerator CloseBorders()
    {
        Vector2 targetTop = closedBorderTopPos.anchoredPosition;
        Vector2 targetBottom = closedBorderBottomPos.anchoredPosition;

        while (
            Vector2.Distance(borderTop.rectTransform.anchoredPosition, targetTop) > 0.1f ||
            Vector2.Distance(borderBottom.rectTransform.anchoredPosition, targetBottom) > 0.1f)
        {
            borderTop.rectTransform.anchoredPosition = Vector2.MoveTowards(
                borderTop.rectTransform.anchoredPosition,
                targetTop,
                borderMoveSpeed * Time.deltaTime
            );

            borderBottom.rectTransform.anchoredPosition = Vector2.MoveTowards(
                borderBottom.rectTransform.anchoredPosition,
                targetBottom,
                borderMoveSpeed * Time.deltaTime
            );

            yield return null;
        }
    }

    /*---------------------------------------------------*/

    private IEnumerator OpenBorders()
    {
        Vector2 targetTop = defaultTopBorderPos;
        Vector2 targetBottom = defaultBottomBorderPos;

        while (
            Vector2.Distance(borderTop.rectTransform.anchoredPosition, targetTop) > 0.1f ||
            Vector2.Distance(borderBottom.rectTransform.anchoredPosition, targetBottom) > 0.1f)
        {
            borderTop.rectTransform.anchoredPosition = Vector2.MoveTowards(
                borderTop.rectTransform.anchoredPosition,
                targetTop,
                borderMoveSpeed * Time.deltaTime
            );

            borderBottom.rectTransform.anchoredPosition = Vector2.MoveTowards(
                borderBottom.rectTransform.anchoredPosition,
                targetBottom,
                borderMoveSpeed * Time.deltaTime
            );

            yield return null;
        }
    }

    #endregion
}

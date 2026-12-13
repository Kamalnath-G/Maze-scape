using UnityEngine;

public class Timer : MonoBehaviour
{
    private const float GAME_DURATION_SECONDS = 60f * 5f; // 10 minutes in seconds

    public Transform clockMinuteHandTransform;
    public Transform clockSecondsHandTransform;

    private float currentTime = 0f;

    private void Awake()
    {
        clockMinuteHandTransform = transform.Find("MinuteHand");
        clockSecondsHandTransform = transform.Find("SecondsHand");
    }

    private void Update()
    {
        if(!GameManager.Instance.isGameOver)
        {
            currentTime += Time.deltaTime;

            if (currentTime >= GAME_DURATION_SECONDS)
            {
                EndGame();
                return;
            }

            float timeNormalized = currentTime / GAME_DURATION_SECONDS;

            float rotationDegreesPerMinute = 360f;

            clockMinuteHandTransform.eulerAngles = new Vector3(0, 0, -timeNormalized * rotationDegreesPerMinute);

            float minutesPerGame = 24f;
            clockSecondsHandTransform.eulerAngles = new Vector3(0, 0, -timeNormalized * rotationDegreesPerMinute * minutesPerGame);
        }
    }

    private void EndGame()
    {
        GameManager.Instance.gameOverWindow.SetActive(true);
        GameManager.Instance.isGameOver = true;
        GameManager.Instance.isMenuActive = true;
    }
}

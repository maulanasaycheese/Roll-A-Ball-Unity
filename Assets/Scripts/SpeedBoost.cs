using UnityEngine;

public class SpeedBoost : MonoBehaviour
{
    [SerializeField] private float boostDuration = 5f;
    [SerializeField] private float speedMultiplier = 1.8f;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerController player = other.GetComponent<PlayerController>();
        if (player != null)
            player.ActivateSpeedBoost(boostDuration, speedMultiplier);

        Destroy(gameObject);
    }

    private void Update()
    {
        transform.Rotate(45f * Time.deltaTime, 100f * Time.deltaTime, 0f);
    }
}

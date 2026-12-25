using UnityEngine;

public class EvilDoor : MonoBehaviour
{
    public enum DoorType { Normal, SlowFlee, QuickJump, Teleport }
    public DoorType myDoorType = DoorType.Normal;

    public Transform player;
    public float triggerDistance = 3f;
    public float moveSpeed = 2f;

    private Vector3 initialPosition;
    private bool hasTriggered = false;

    void Start()
    {
        initialPosition = transform.position;
    }

    void Update()
    {
        if (player == null || hasTriggered) return;

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (distanceToPlayer < triggerDistance)
        {
            switch (myDoorType)
            {
                case DoorType.SlowFlee:
                    transform.Translate(Vector3.right * moveSpeed * Time.deltaTime);
                    break;

                case DoorType.QuickJump:
                    transform.position = initialPosition + new Vector3(0, 3f, 0);
                    hasTriggered = true;
                    break;

                case DoorType.Teleport:
                    transform.position = initialPosition + new Vector3(5f, 0, 0);
                    hasTriggered = true;
                    break;

                case DoorType.Normal:
                    break;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.CompleteLevel();
            }
        }
    }
}
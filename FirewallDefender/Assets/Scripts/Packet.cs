using UnityEngine;

public class Packet : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 2f;

    [Header("Type")]
    public bool isVirus = false;

    [Header("Destroy settings")]
    public float destroyY = -6f;

    private void Update()
    {
        transform.Translate(Vector3.down * speed * Time.deltaTime);

        if (transform.position.y < destroyY)
        {
            HandleReachBottom();
        }
    }

    private void OnMouseDown()
    {
        if (GameController.Instance != null)
        {
            GameController.Instance.OnPacketClicked(this);
        }

        Destroy(gameObject);
    }

    private void HandleReachBottom()
    {
        if (isVirus && GameController.Instance != null)
        {
            GameController.Instance.OnVirusReachedServer(this);
        }

        Destroy(gameObject);
    }
}
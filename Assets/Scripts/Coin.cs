using UnityEngine;

public class Coin : MonoBehaviour
{
    public int value = 1000;
    public float fallSpeed = 3f;
    public float destroyY = -2f;
    public float rotateSpeed = 120f;

    private bool collected = false;

    void Update()
    {
        transform.position +=
            Vector3.down * fallSpeed * Time.deltaTime;

        transform.Rotate(
            Vector3.up * rotateSpeed * Time.deltaTime,
            Space.World
        );

        if (transform.position.y < destroyY)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (collected) return;

        if (other.CompareTag("Player"))
        {
            collected = true;

            if (Director.Instance != null)
            {
                Director.Instance.AddMoney(value);
            }

            Debug.Log("Collected: " + value);

            Destroy(gameObject);
        }
    }
}
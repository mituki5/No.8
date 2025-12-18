using UnityEngine;

public class Wall : MonoBehaviour
{
    Renderer rend;
    GameColor wallGameColor;

    void Awake()
    {
        rend = GetComponent<Renderer>();
    }

    public void SetColor(GameColor gc)
    {
        wallGameColor = gc;
        rend.material.color = GameManager.Instance.GetUnityColor(gc);
    }

    public void SetRandomColorExcept(GameColor except)
    {
        SetColor(GameManager.Instance.GetRandomGameColorExcept(except));
    }

    void Update()
    {
        transform.Translate(Vector3.back * GameManager.Instance.wallSpeed * Time.deltaTime);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (wallGameColor == GameManager.Instance.correctGameColor)
        {
            GameManager.Instance.OnCorrect();
            FindObjectOfType<WallSpawner>().SpawnNextSet();
            Destroy(gameObject);
        }
        else
        {
            GameManager.Instance.GameOver();
        }
    }
}

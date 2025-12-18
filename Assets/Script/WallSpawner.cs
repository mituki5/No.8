using UnityEngine;

public class WallSpawner : MonoBehaviour
{
    public GameObject wallPrefab;

    const float WALL_HEIGHT = 50f;
    const float WALL_Y = WALL_HEIGHT / 2f;   // = 25
    const float SPAWN_Z_START = 120f;
    const float SET_DISTANCE = 60f;          // ï«Z=4Ç»ÇÃÇ≈ó]óTÇéùÇΩÇπÇÈ

    float nextZ;

    readonly float[] laneX = { -37f, 0f, 37f };

    void Start()
    {
        nextZ = SPAWN_Z_START;
        SpawnSet();
    }

    public void SpawnNextSet()
    {
        SpawnSet();
    }

    void SpawnSet()
    {
        int correctLane = Random.Range(0, 3);

        for (int i = 0; i < 3; i++)
        {
            Vector3 pos = new Vector3(
                laneX[i],
                WALL_Y,
                nextZ
            );

            GameObject wall = Instantiate(wallPrefab, pos, Quaternion.identity);
            Wall w = wall.GetComponent<Wall>();

            if (i == correctLane)
                w.SetColor(GameManager.Instance.correctGameColor);
            else
                w.SetRandomColorExcept(GameManager.Instance.correctGameColor);
        }

        nextZ += SET_DISTANCE;
    }
}

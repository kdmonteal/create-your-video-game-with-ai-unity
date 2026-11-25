using UnityEngine;

public class FruitSpawner : MonoBehaviour
{
    [SerializeField] GameObject fruitPrefab;
    [SerializeField] float interval = 1f;    // seconds between fruits
    [SerializeField] float rangeX = 2.2f;    // half the width where they appear

    float timer;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= interval)
        {
            timer = 0f;
            Vector3 pos = transform.position;
            pos.x = Random.Range(-rangeX, rangeX);
            Instantiate(fruitPrefab, pos, Quaternion.identity);
        }
    }
}

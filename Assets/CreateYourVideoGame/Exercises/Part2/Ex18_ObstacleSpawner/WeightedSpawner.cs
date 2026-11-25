using UnityEngine;

public class WeightedSpawner : MonoBehaviour
{
    [System.Serializable]
    public class Entry { public GameObject prefab; public int weight = 1; }

    [SerializeField] Entry[] entries;
    [SerializeField] AnimationCurve intervalOverTime =
        AnimationCurve.Linear(0f, 1.2f, 60f, 0.4f);
    [SerializeField] float rangeX = 2.2f;
    [SerializeField] int maxRepeats = 3;

    float matchTime, timer;
    int last = -1, repeats;

    void Update()
    {
        matchTime += Time.deltaTime;
        timer += Time.deltaTime;

        if (timer >= intervalOverTime.Evaluate(matchTime))
        {
            timer = 0f;
            int i = Pick();
            Vector3 pos = transform.position;
            pos.x = Random.Range(-rangeX, rangeX);
            Instantiate(entries[i].prefab, pos, Quaternion.identity);
        }
    }

    int Pick()
    {
        int i;
        do
        {
            int total = 0;
            foreach (var e in entries) total += e.weight;

            int roll = Random.Range(0, total); // 0..total-1
            i = 0;
            while (roll >= entries[i].weight)
            {
                roll -= entries[i].weight;
                i++;
            }
        } while (i == last && repeats >= maxRepeats
                 && entries.Length > 1);

        repeats = (i == last) ? repeats + 1 : 1;
        last = i;
        return i;
    }
}

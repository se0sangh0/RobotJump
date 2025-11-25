using UnityEngine;

public class BombMaker : MonoBehaviour
{
    public GameObject bmPrefab;
    private readonly float _interval = 1.0f;
    private float _delta = 0;

    // Update is called once per frame
    private void Update()
    {
        _delta += Time.deltaTime;
        if (!(_delta > _interval)) return;
        _delta = 0;
        var bomb= Instantiate(bmPrefab);
        var x = Random.Range(-8, 9);
        bomb.transform.position = new Vector3(x, 6, 0);
    }
}

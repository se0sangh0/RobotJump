using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class hpController : MonoBehaviour
{
    GameObject hp;
    void Start()
    {
        hp=GameObject.Find("HP");
    }

    public void HpControl()
    {
        hp.GetComponent<Image>().fillAmount -= 0.1f;
        if(hp.GetComponent<Image>().fillAmount<=0)
            SceneManager.LoadScene("GameOverScene");
    }

}

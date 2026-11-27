using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get { return _instance; } }
    private static GameManager _instance;


    private void Awake()
    {
        CheckisAlone();
    }








    private void CheckisAlone()
    {
        //Checks this is the only game manager and sorts it
        if (_instance != null && _instance != this)
            {
                Destroy(gameObject);     
            }
        else
            {
                _instance = this;
                DontDestroyOnLoad(gameObject);
            }
    }

}

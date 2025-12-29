using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // 定义一个静态的GameManager实例
    public static GameManager instance;

    private string sectionName;

    private string sceneName; //场景名称
  
    //public GameObject prefabPlayer;

    //private GameObject gameObjectPlayer;

    private bool isOkSectionOne = false;
   
    private bool isOkSectionTwo = false;
   
    //player相关信息
    private float playerHitDamage = 0;  //切换场景时，记录在上一个场景中的hitDamage值
    //private int pIndex;                 //选的哪个角色

    void Awake()
    {
        Screen.SetResolution(1600, 900, false);

        // 如果实例不存在，则设置为当前实例
        if (instance == null)
        {
            instance = this;
            // 使对象不被销毁
            DontDestroyOnLoad(gameObject);
        }
        // 如果已经存在实例，则销毁当前重复的实例
        else if (instance != this)
        {
            Destroy(gameObject);
        }

        // 注册场景加载完成的事件
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    // 注销事件，避免内存泄露
    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // 当场景加载完成时，这个函数会被调用
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log("OnSceneLoaded");
    }

    private void Update()
    {
        sceneName = SceneManager.GetActiveScene().name;
        switch (sceneName)
        {
            case "SceneSection1":
                if (!isOkSectionOne)
                {
                    isOkSectionOne = true;
                    sectionOneLoad(1);
                    //Debug.Log("GameManager " + sceneName);
                }
                break;
            case "SceneSection2":
                if (!isOkSectionTwo)
                {
                    isOkSectionTwo = true;
                    sectionTwoLoad(1);
                    //Debug.Log("GameManager " + sceneName);
                }
                break;
        }
    }

    public void init()
    {
        isOkSectionOne = false;

        //清空对象池
        ObjectPool.Instance.init();
    }

    public void nextSection(string name)
    {
        //gameObjectPlayer.GetComponent<Player>().setUnmatched(10, true);

        sectionName = name;
        Invoke("nextSectionInvoke", 5);
    }

    private void nextSectionInvoke()
    {
        //清空对象池
        ObjectPool.Instance.init();

        SceneManager.LoadScene(sectionName, LoadSceneMode.Single);
    }

    public float getPlayerHitDamage()
    {
        return playerHitDamage;
    }

    public void setPlayerHitDamage(float hitDamage)
    {
        playerHitDamage = hitDamage;
    }

    //public int getPIndex()
    //{
    //    return pIndex;
    //}

    //public void setPIndex(int pIndexIn)
    //{
    //    pIndex = pIndexIn;
    //}

    //加载第一关第index部分的敌人
    private void sectionOneLoad(int index)
    {
     
    }

    //加载第二关第index部分的敌人
    private void sectionTwoLoad(int index)
    {

    }

    //第一关的boss开始
    public void sectionOneBossBegin()
    {
      
    }

}
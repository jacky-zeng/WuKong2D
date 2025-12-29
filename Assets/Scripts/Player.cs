using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    #region 变量定义
    protected bool isDisableAction = false; //是否禁用用户操作
    //private bool isSection2End = false;

    private int horizontal = 0;
    private int vertical = 0;

    public float moveSpeed = 10f;
    protected float cameraMoveSpeed = 8.5f;
    protected float cameraMoveSpeedAuto = 15f;
    private bool isOnGround = false;
    public float timeRate = 0.3f;

    private AudioSource audioSource;

    [Header("Dash参数")]
    public float dashTime;         //冲锋时长
    private float dashTimeLeft;    //冲锋剩余时间
    private float lastDash = -10f; //上一次dash时间点
    public float dashCoolDown;
    public float dashSpeed;
    public bool isDashing = false;

    private bool clickDash = false; //玩家按了闪避
    private float dashFillTime = 0;

    //相机移动方向 -1向左 0静止 1向右
    //private int cameraDirectionMove = 0;

    //无敌时间
    private float unmatchedSecond = 1;
    protected bool isUnmatched = false;
    protected bool isDie = false;
    private bool isEnd = false;

    private SpriteRenderer spriteRenderer;
    protected Animator animator;

    protected Rigidbody2D rigiBody;

    protected bool isRun = false;              //是否正在移动

    //攻击
    public GameObject attackObj;
    //public GameObject jumpAttackObj;

    /***攻击相关***/
    //普通攻击
    public bool isNormalAttack = false;       //是否正在攻击
    public int normalAttackStep = 0;          //在哪一个攻击连招
    private float attackMaxDuringTime = 0.8f;  //攻击持续最大时间
    private float attackDuringTime = 0;        //攻击已持续时间

    private bool isCircleAttack = false;      //是否正在转动金箍棒

    public bool isDrink = false;              //是否在喝

    //立棍攻击
    public bool isLiGun = false;              //是否正在立棍

    public bool isJump = false;       //是否在跳跃

    //放血攻击
    protected bool isAttackCircle = false;

    private float attackDirectionMaxDuringTime = 0.5f;  //攻击持续最大时间 （方向）
    private float attackDirectionDuringTime = 0;        //攻击已持续时间（方向）

    public bool isLiGunGetDown = false;  //是否是从立棍下来

    //跳跃攻击
    private bool isJumpAttack = false;
    public float jumpForce = 36f;

    //起飞（可以连招）攻击
    //private int attackFlyStep = 0;
    private bool isAttackFly = false;
    private float flyForce = 18f;
    //private float attackFlyDuringTime = 0;         //已持续时间
    //private float attackFlyMaxDuringTime = 1.8f;   //在该时间段内，按了 sd+攻击  才能触发起飞攻击


    [Header("受到了几次伤害")]
    public float hitDamage = 0;
    [Header("总血量")]
    public float maxBlood = 10;

    //是否受到攻击
    protected bool isHit = false;           //受到普通攻击
    protected bool isHitHeavy = false;      //受到重攻击
    protected bool isHitJump = false;       //受到跳跃攻击
    //血条
    private Image bloodBar;
    //闪避CD
    private Image sharkBar;

    //相机
    private Transform transformCamera;
    private float transformCameraY;
    private float transformCameraZ = -10;

    protected string sceneName;

    private bool isCameraActionEnd = false; //是否运镜结束

    private bool isCameraMove = true;

    public float animationDuration = 30f; // 动画持续时间

    //private GameObject manPlayer;

    #endregion

    #region 初始化
    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        rigiBody = GetComponent<Rigidbody2D>();

        sceneName = SceneManager.GetActiveScene().name;

        transformCamera = Camera.main.transform;
        transformCameraY = transformCamera.position.y;

        // 获取重力加速度
        //Vector3 gravity = Physics.gravity;
        // 设置重力加速度
        Physics2D.gravity = new Vector2(0, -60);
    }

    void Start()
    {
        init();

        switch (sceneName)
        {
            case "SceneSection1":
                MusicManager.instance.playAudio("Audios/Background/section1Begin", true);
                //血条改变
                bloodBar.fillAmount = (maxBlood - hitDamage) / maxBlood;
                transformCamera.position = new Vector3(3, transformCamera.position.y, transformCameraZ);
                break;
                //case "SceneSection2":
                //    //MusicManager.instance.playAudio("Audios/Background/section2Bg", true);
                //    hitDamage = GameManager.instance.getPlayerHitDamage();
                //    //血条改变
                //    bloodBar.fillAmount = (maxBlood - hitDamage) / maxBlood;
                //    transformCamera.position = new Vector3(-5.5f, transformCamera.position.y, transformCameraZ);
                //    break;
        }
    }

    private void init()
    {
        bloodBar = GameObject.Find("Canvas").transform.Find("PlayerHeath")
           .transform.Find("PlayerHealthBg").transform.Find("bloodBar").GetComponent<Image>();

        if (sceneName == "test")
        {
            return;
        }


        sharkBar = GameObject.Find("Canvas").transform.Find("PlayerHeath").transform.Find("sharkBar").GetComponent<Image>();
    }

    #endregion

    #region 帧
    private void LateUpdate()
    {
        if (isCameraActionEnd)
        {
            /**相机x轴跟随角色**/
            Vector3 currentPosition = transformCamera.position;
            float posX = transform.position.x;
            float posY = transformCameraY;

            //控制相机在一定范围内
            if (sceneName == "SceneSection1")
            {
                if (transform.position.x <= 0)
                {
                    posX = 0;
                }
                else if (transform.position.x >= 60)
                {
                    posX = 60f;
                }
            }
            //else if (sceneName == "SceneSection2")
            //{

            //}

            /**相机x轴跟随角色（偏移相机中心点一定距离，镜头才跟随）**/
            Vector3 targetPosition = new Vector3(posX, posY, transformCameraZ);
            //if (sceneName == "SceneSection1")
            //{
            //    isCameraMove = true;
            //}
            //else
            //{
            if (posX <= currentPosition.x - 7 || posX >= currentPosition.x + 5)
            {
                isCameraMove = true;
            }
            else if (Mathf.Abs(currentPosition.x - targetPosition.x) <= 0.5f) //说明基本移动到位
            {
                isCameraMove = false;
            }
            //}


            if (isCameraMove)
            {
                // 计算移动的方向和距离
                Vector2 directionToTarget = (targetPosition - currentPosition).normalized;
                Vector2 moveDirection = directionToTarget * cameraMoveSpeed * Time.deltaTime;
                transformCamera.position = Vector3.MoveTowards(transformCamera.position, targetPosition, moveDirection.magnitude);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (hitDamage >= maxBlood) //死亡
        {
            die();
        }

        if (!isCameraActionEnd)
        {
            Vector2 currentPosition = transformCamera.position;
            switch (sceneName)
            {
                case "SceneSection1":
                    /**相机移动**/
                    //if (currentPosition.y <= 14.9)
                    //{
                    //    //结束过场动画
                    isCameraActionEnd = true;
                    //    transformCameraY = 14.8f;
                    //    MusicManager.instance.playAudio("Audios/Background/bg", true);
                    //}
                    //else
                    //{
                    //    Vector3 targetPosition = new Vector3(3, 14.8f, transformCameraZ);

                    //    //// 计算移动的方向和距离
                    //    Vector2 directionToTarget = (targetPosition - currentPosition).normalized;
                    //    Vector2 moveDirection = directionToTarget * cameraMoveSpeedAuto * Time.deltaTime;
                    //    transformCamera.position = Vector2.MoveTowards(transformCamera.position, targetPosition, moveDirection.magnitude);
                    //}
                    break;
                    //case "SceneSection2":
                    //    isCameraActionEnd = true;
                    //    break;
            }
        }
        else
        {
            switch (sceneName)
            {
                case "SceneSection1":
                    //bool isSectionOneEnemyAllDied1 = false;// GameManager.instance.isSectionOneEnemyAllDied(1);
                    ////if (isSectionOneEnemyAllDied1 && !GameObject.Find("Go").GetComponent<Go>().getIsOn())
                    ////{
                    ////    GameObject.Find("Go").GetComponent<Go>().begin();
                    ////}

                    //float playerPosX = transform.position.x;
                    //if (playerPosX >= 66 && isSectionOneEnemyAllDied1)
                    //{
                    //    //保存一下当前player的hitDamage（为了进入下一个场景时，player的hitDamage不变）
                    //    GameManager.instance.setPlayerHitDamage(hitDamage);
                    //    //清空对象池
                    //    ObjectPool.Instance.init();
                    //    //加载场景2
                    //    SceneManager.LoadScene("SceneSection1_2", LoadSceneMode.Single);
                    //}
                    break;
                    //case "SceneSection2":
                    //    if (!isDisableAction && transform.position.x >= 66 && false)
                    //    {
                    //        isDisableAction = true;
                    //        GameObject.Find("wallEnd").GetComponent<BoxCollider>().enabled = false;
                    //        GameObject.Find("groundEnd").GetComponent<BoxCollider>().enabled = false;

                    //        jump();
                    //        jumpAttack();

                    //        Invoke("beginSection2", 1f);
                    //    }
                    //    break;
            }

            if (clickDash)
            {
                dashFillTime += Time.deltaTime;
                if (dashFillTime <= dashCoolDown)
                {
                    sharkBar.fillAmount = dashFillTime / dashCoolDown;
                }
                else
                {
                    clickDash = false;
                    dashFillTime = 0;
                }
            }
            //血条改变
            bloodBar.fillAmount = (maxBlood - hitDamage) / maxBlood;
            //bloodBar.fillAmount = Mathf.Lerp(bloodBar.fillAmount, (maxBlood - hitDamage) / maxBlood, hitDamage * Time.deltaTime);
            //Debug.Log("hitDamage=" + hitDamage + "maxBlood=" + maxBlood + " rs="+ (maxBlood - hitDamage) / maxBlood);
            if (isDie)
            {
                //已死亡
                if ((Input.GetKey(KeyCode.J) || Input.GetKey(KeyCode.K)))
                {
                    //恢复player
                    transform.position = new Vector2(transform.position.x, transform.position.y + 10);
                    hitDamage = 0;
                    GameManager.instance.setPlayerHitDamage(0);
                    bloodBar.fillAmount = 1;
                    isDie = false;

                    //重生后 设置3秒无敌
                    setUnmatched(3);
                }
            }
            else
            {
                if (!isEnd)
                {
                    if (isUnmatched)
                    {
                        unmatchedSecond -= Time.deltaTime;
                        if (unmatchedSecond <= 0)
                        {
                            //Log("无敌已过" + Time.deltaTime);
                            isUnmatched = false;

                            //恢复不透明
                            Color currentColor = GetComponent<SpriteRenderer>().material.color;
                            GetComponent<SpriteRenderer>().material.color = new Color(currentColor.r, currentColor.g, currentColor.b, 1);
                        }
                    }

                    //使玩家不会被击飞很远
                    //if (Mathf.Abs(rigiBody.velocity.x) >= 2 * moveSpeed)
                    //{
                    //    rigiBody.velocity = new Vector2(rigiBody.velocity.x / Mathf.Abs(rigiBody.velocity.x) * moveSpeed * 1.2f, rigiBody.velocity.y);
                    //}

                    action();
                }
            }
        }
    }

    private void FixedUpdate()
    {
        Dash();
    }
    #endregion

    ////加载第2关第2部分
    //private void beginSection2()
    //{
    //    //保存一下当前player的hitDamage（为了进入下一个场景时，player的hitDamage不变）
    //    GameManager.instance.setPlayerHitDamage(hitDamage);
    //    //清空对象池
    //    ObjectPool.Instance.init();
    //    //加载场景2
    //    SceneManager.LoadScene("SceneSection2", LoadSceneMode.Single);
    //}

    #region 动作
    private void action()
    {
        if (isDisableAction) //被电击时，无法操作
        {
            return;
        }
        //计算出horizontal和vertical
        if (Input.GetKey(KeyCode.W))
        {
            vertical = 1;
        }
        else if (Input.GetKey(KeyCode.S))
        {
            vertical = -1;
        }
        else
        {
            vertical = 0;
        }

        if (Input.GetKey(KeyCode.D))
        {
            horizontal = 1;
        }
        else if (Input.GetKey(KeyCode.A))
        {
            horizontal = -1;
        }
        else
        {
            horizontal = 0;
        }

        bool isAttackButtonDown = Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.J);
        bool isButtonAttackCircle = isAttackButtonDown && Input.GetKey(KeyCode.K);
        //if ((isButtonAttackCircle || isAttackCircle) && (hitDamage + 2) < maxBlood)
        //{
        //attackCircle();
        //}
        //else
        if (isOnGround == true && isHitHeavy == false && isHitJump == false) //在地面上
        {
            attackDirectionDuringTime += Time.deltaTime;
            if (attackDirectionDuringTime > 3) //防止越加越大
            {
                attackDirectionDuringTime = 0;
            }

            if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.K))   //跳跃
            {
                jump();
            }
            else if (!isJump)
            {
                if (!isLiGun && normalAttackStep < 2 && Input.GetKeyDown(KeyCode.W))  //不在跳跃状态 不在最后一击 按了向上
                {
                    liGun();
                }
                else if (isAttackButtonDown)  //普通攻击：不在跳跃状态 按了攻击键
                {
                    normalAttack();
                }
                else if (Input.GetKeyDown(KeyCode.I))
                {
                    circleAttack();
                }
                else if (Input.GetKeyDown(KeyCode.L))
                {
                    if (Time.time >= (lastDash + dashCoolDown))
                    {
                        //可以执行dash
                        ReadyToDash();
                    }
                }else if(Input.GetKeyDown(KeyCode.H))
                {
                    drink();
                }
                else  //移动
                {
                    move();
                }
            }
        }
        else //在空中
        {
            if (isAttackButtonDown) //空中攻击
            {
                Log("在空中攻击", true);
                if (isJump)  //空中攻击
                {
                    normalAttack(true);
                }
            }
            //else if (Input.GetKeyDown(KeyCode.L))
            //{
            //    if (Time.time >= (lastDash + dashCoolDown))
            //    {
            //        //可以执行dash
            //        ReadyToDash();
            //    }
            //}
            //else
            //{
            //    jumpMove();
            //}
        }
    }

    //private void jumpAttack()
    //{
    //    isJumpAttack = true;
    //    ////使攻击的武器朝向和player保持一致
    //    //jumpAttackObj.transform.localEulerAngles = new Vector2(0, spriteRenderer.flipX ? 180 : 0);

    //    //animator.SetBool("isJumpAttack", true);
    //    ////给角色一个瞬间当前朝向的力
    //    //rigiBody.AddForce(new Vector2(spriteRenderer.flipX ? -6 : 6, 0), ForceMode2D.Impulse);
    //}

    ////在空中时，也能间断施加力
    //private void jumpMove()
    //{
    //    if (isAttackFly)
    //    {
    //        return;
    //    }
    //    if (timeRate >= 1.2f)
    //    {
    //        int extTimes = 1;
    //        if (!spriteRenderer.flipX && horizontal > 0)
    //        {
    //            extTimes = 1;
    //        }
    //        else if (spriteRenderer.flipX && horizontal < 0)
    //        {
    //            extTimes = 1;
    //        }
    //        else
    //        {
    //            extTimes = 3;
    //        }
    //        rigiBody.AddForce(new Vector2(horizontal * extTimes * 100f, 0));
    //        timeRate = 0;
    //    }
    //    else
    //    {
    //        timeRate += Time.deltaTime;
    //    }
    //}

    private void ReadyToDash()
    {
        isDashing = true;

        //闪避动画
        animator.SetTrigger("triggerSan");

        animator.GetComponent<Player>().playAudio("sanBi");

        dashTimeLeft = dashTime;

        lastDash = Time.time;

        sharkBar.fillAmount = 1;
    }

    private void Dash()
    {
        if (isDashing)
        {
            clickDash = true;
            //冲锋时，无敌帧
            setUnmatched(dashTime);

            int direct = spriteRenderer.flipX ? -1 : 1;
            if (dashTimeLeft > 0)
            {
                //if (rigiBody.velocity.y > 0 && !isOnGround)
                //{
                //    rigiBody.velocity = new Vector2(dashSpeed * direct, jumpForce);//在空中Dash向上
                //}
                rigiBody.velocity = new Vector2(dashSpeed * direct, 0);//地面Dash

                dashTimeLeft -= Time.deltaTime;

                ShadowPool.instance.GetFormPool();
            }
            if (dashTimeLeft <= 0)
            {
                isDashing = false;
                //if (!isOnGround)
                //{
                //    //目的为了在空中结束 Dash 的时候可以接一个小跳跃。根据自己需要随意删减调整
                //    rigiBody.velocity = new Vector2(dashSpeed * direct, jumpForce);
                //}
            }
        }
    }

    private void drink()
    {
        if(!isDrink)
        {
            isDrink = true;

            //“喝”动画
            animator.SetTrigger("triggerDrink");
        }
    }

    private void move()
    {
        //stopAttack();
        //stopJumpAttack();

        //根据horizontal和vertical，使用动画
        //animator.SetFloat("horizontal", horizontal);
        //animator.SetFloat("vertical", vertical);

        if (isJump || isCircleAttack)
        {
            return;
        }

        if (horizontal != 0 /*|| vertical != 0*/) //在 水平 移动
        {
            //角色朝向
            if (horizontal != 0 && !isNormalAttack) //攻击时，不可随意改变角色朝向
            {
                spriteRenderer.flipX = (horizontal > 0 ? false : true);
            }
            //获取和设置刚体的线性速度
            rigiBody.velocity = new Vector2(horizontal * (isNormalAttack ? moveSpeed / 10 : moveSpeed), 0);

            if (!isRun)
            {
                isRun = true;
                animator.SetBool("isRun", isRun);
            }
        }
        else
        {
            rigiBody.velocity = Vector2.zero;

            if (isRun)
            {
                isRun = false;
                animator.SetBool("isRun", isRun);
            }
        }
    }

    //立棍
    private void liGun()
    {
        isLiGun = true;
        animator.SetBool("isLiGun", isLiGun);
    }

    //普通攻击 空中攻击
    private void normalAttack(bool isJumping = false)
    {
        //Debug.Log("进入普通攻击");
        //stopRunAndStand();

        //使攻击的武器朝向和player保持一致
        //attackObj.transform.localScale = new Vector2(spriteRenderer.flipX ? -1 : 1, 1);

        attackObj.transform.localEulerAngles = new Vector2(0, spriteRenderer.flipX ? 180 : 0);

        isNormalAttack = true;
        if (isJumping)
        {
            normalAttackStep = 3;
        }
        else
        {
            //attackDuringTime = 0;
            ++normalAttackStep;
            if (normalAttackStep > 3)
            {
                normalAttackStep = 3;
            }
        }

        animator.SetBool("isNormalAttack", isNormalAttack);
        animator.SetInteger("normalAttackStep", normalAttackStep);

        //为了使攻击时不可随意改变攻击方向
        if (!isJumping && attackDirectionDuringTime >= attackDirectionMaxDuringTime)  //间隔时间attackDirectionMaxDuringTime下，可改变player攻击的方向
        {
            attackDirectionDuringTime = 0;
            //改变player攻击的方向,使用户和地面只有水平方向的速度,并且使速度/4
            if (horizontal != 0)
            {
                spriteRenderer.flipX = (horizontal > 0 ? false : true);
                //Debug.Log("改变player攻击的方向 horizontal = " + horizontal);
            }
            rigiBody.velocity = new Vector2(horizontal * moveSpeed / 4, 0);
        }
    }

    //转金箍棒
    private void circleAttack()
    {
        isCircleAttack = true;
        attackObj.transform.localEulerAngles = new Vector2(0, spriteRenderer.flipX ? 180 : 0);

        animator.SetTrigger("triggerCircleAttack");
    }

    public void setIsCircleAttackFalse()
    {
        isCircleAttack = false;
    }

    public void setLiGunGetDown(bool isOk = true)
    {
        isLiGunGetDown = isOk;
        //给角色一个瞬间向前的力
        //rigiBody.AddForce(new Vector2(horizontal * jumpForce, 0), ForceMode2D.Impulse);
    }

    public void liGunGetDownAttack()
    {
        StartCoroutine(liGunGetDownAttackAction());
    }

    public void liGunGetDownAnimationEvent()
    {
        Debug.Log((isLiGunGetDown?"true":"false") + "直接下来111111");
        if (isLiGunGetDown)
        {
            isLiGunGetDown = false;
            //玩家向前移动一点
            if (spriteRenderer.flipX)
            {
                transform.position = new Vector2(transform.position.x - 4.5f, transform.position.y);
            }
            else
            {
                transform.position = new Vector2(transform.position.x + 4.5f, transform.position.y);
            }
        }
    }

    public void liGunGetDownAttackAnimationEvent()
    {
        Debug.Log((isLiGunGetDown?"true":"false") + "攻击下来22222");
        if (isLiGunGetDown)
        {
            isLiGunGetDown = false;
            //玩家向前移动一点
            if (spriteRenderer.flipX)
            {
                transform.position = new Vector2(transform.position.x - 5.5f, transform.position.y);
            }
            else
            {
                transform.position = new Vector2(transform.position.x + 5.5f, transform.position.y);
            }
        }
    }

    IEnumerator liGunGetDownAttackAction()
    {
        //Debug.Log("协程开始");
        yield return new WaitForSeconds(0.2f); // 等待(秒)
        //玩家向前移动一点
        if (spriteRenderer.flipX)
        {
            transform.position = new Vector2(transform.position.x - 4.5f, transform.position.y);
        }
        else
        {
            transform.position = new Vector2(transform.position.x + 4.5f, transform.position.y);
        }
    }

    private void jump()
    {
        if (!isJump)
        {
            stopNormalAttack();

            float addHigh = 0.5f;
            if (isLiGun)
            {
                addHigh = 6.5f;
                stopLiGun();
                //spriteRenderer.sprite = Resources.Load<Sprite>("Images/Player/jump/jump");
            }

            //玩家向上移动一点，便于起跳
            transform.position = new Vector2(transform.position.x, transform.position.y + addHigh);
            //给角色一个瞬间向上的力
            rigiBody.AddForce(new Vector2(horizontal * jumpForce / 4, jumpForce * 1.2f), ForceMode2D.Impulse);
            //跳跃动画
            isJump = true;
            animator.SetBool("isJump", isJump);
            animator.SetTrigger("triggerJump");
        }

        //todo 在空中也能施加力
    }

    protected void stopAttackCircle()
    {
        if (isAttackCircle)
        {
            isAttackCircle = false;
            animator.SetBool("isAttackCircle", isAttackCircle);
        }
    }

    private void stopRunAndStand()
    {
        if (isRun)
        {
            isRun = false;
            animator.SetBool("isRun", isRun);
        }
    }

    protected void stopLiGun()
    {
        if (isLiGun)
        {
            isLiGun = false;
            animator.SetBool("isLiGun", isLiGun);
        }
    }

    //停止普通攻击
    protected void stopNormalAttack()
    {
        if (isNormalAttack)
        {
            isNormalAttack = false;
            animator.SetBool("isNormalAttack", isNormalAttack);
            normalAttackStep = 0;
            animator.SetInteger("normalAttackStep", normalAttackStep);
        }
    }

    protected void stopJumpAttack()
    {
        if (isJumpAttack)
        {
            isJumpAttack = false;
            animator.SetBool("isJumpAttack", false);
        }
    }

    protected void stopJump()
    {
        if (isJump)
        {
            isJump = false;
            animator.SetBool("isJump", isJump);
        }
    }
    #endregion

    #region 碰撞
    //接触到
    protected void OnCollisionEnter2D(Collision2D collision)
    {
        if (isOnGround == false && collision.transform.tag == "Ground")
        {
            isOnGround = true;

            stopJump();

            //不是立棍下来的
            animator.GetComponent<Player>().setLiGunGetDown(false);
            //stopAttackFly();
            Log("进入地面Ground OnCollisionEnter", true);
        }
    }

    //待在里面
    protected void OnCollisionStay2D(Collision2D collision)
    {
        if (isOnGround == false && collision.transform.tag == "Ground")
        {
            isOnGround = true;

            //stopJumpAttack();
            //stopAttackFly();
            Log("待在地面Ground OnCollisionStay", true);
        }
    }

    //离开地面
    protected void OnCollisionExit2D(Collision2D collision)
    {
        if (isOnGround == true && collision.transform.tag == "Ground")
        {
            isOnGround = false;
            Log("离开地面 Ground OnCollisionExit", true);
        }
    }
    #endregion

    //设置无敌
    public void setUnmatched(float sec, bool isDotSetTransparent = false)
    {
        isUnmatched = true;
        unmatchedSecond = sec;

        if (!isDotSetTransparent)  //过关时只是无敌，不会变透明
        {
            //变透明一点
            Color currentColor = GetComponent<SpriteRenderer>().material.color;
            GetComponent<SpriteRenderer>().material.color = new Color(currentColor.r, currentColor.g, currentColor.b, 0.8f);
        }
    }

    public void playAudio(string fileName)
    {
        string namePath = "";
        if (fileName.StartsWith("Audios/"))
        {
            namePath = fileName;
        }
        else
        {
            namePath = "Audios/Player/" + fileName;
        }

        AudioClip clip = Resources.Load<AudioClip>(namePath);

        audioSource.clip = clip;
        audioSource.Play();
    }

    #region 日志
    public void Log(string str, bool isMustLog = false)
    {
        if (isMustLog)
        {
            Debug.Log(str);
        }
        else
        {
            //Debug.Log(str);
        }
    }
    #endregion


    //trigger碰撞
    private void OnTriggerEnter2D(Collider2D collision)
    {
        OnTriggerEnterOrStay2D(collision, "Enter");
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        OnTriggerEnterOrStay2D(collision, "Stay");
    }

    //trigger碰撞
    protected void OnTriggerEnterOrStay2D(Collider2D collision, string type)
    {
        if (!isDie && !isUnmatched)
        {
            if (collision.gameObject.name == "EnemyAttack") //受到敌人攻击
            {
                bool directionHit = collision.transform.parent.position.x > transform.position.x ? true : false;
                if (collision.transform.parent.gameObject.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName("attackHeavy"))
                {
                    //Log("Heavy hitDamage=" + hitDamage + "受到伤害EnemyAttack" + collision.transform.parent.position.x + "|" + transform.position.x, true);

                    hitHeavy(directionHit);
                }
                else if (collision.transform.parent.gameObject.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName("jumpAttack"))
                {
                    hitJump(directionHit);
                }
                if (collision.transform.parent.gameObject.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName("attackElectric"))
                {
                    hitElectric();
                }
                else
                {
                    //Log("Normal hitDamage=" + hitDamage + "受到伤害EnemyAttack" + collision.transform.parent.position.x + "|" + transform.position.x, true);

                    hit(directionHit);
                }
            }
            else if (collision.gameObject.name.StartsWith("ToolGangKnife")) //  受到闸刀攻击
            {
                bool directionHit = collision.transform.position.x > transform.position.x ? true : false;
                hitHeavy(directionHit);
            }
        }
    }

    //受到普通伤害
    public void hit(bool directionHit)
    {
        //hit2Style();

        if (!isHit && !isAttackCircle)
        {
            isHit = true;
            ++hitDamage;
            playAudio("Audios/Tool/manHit1");
            rigiBody.AddForce(new Vector2(directionHit ? -10 : 10, 0), ForceMode2D.Impulse);
            animator.SetTrigger("triggerHit");
            Invoke("animatorHitEndEvent", 2.5f);
        }
    }

    //受到重击伤害
    public void hitHeavy(bool directionHit)
    {
        if (!isHitHeavy && !isAttackCircle)
        {
            isHitHeavy = true;
            hitDamage += 2;
            playAudio("Audios/Tool/manHit1");
            rigiBody.AddForce(new Vector2(directionHit ? -15 : 15, 15), ForceMode2D.Impulse);
            animator.SetTrigger("triggerHitHeavy");
            Invoke("animatorHitHeavyEndEvent", 2.5f);
        }
    }

    //受到电击伤害
    public void hitElectric()
    {
        if (!isDisableAction)
        {
            isDisableAction = true;
            ++hitDamage;
            playAudio("Audios/Tool/manHit1");
            setUnmatched(1.5f, true); //被电时，无敌1.5秒
            animator.SetTrigger("triggerHitE");
            Invoke("animatorHitElectricEndEvent", 1f);
        }
    }

    //受到跳起来的下砸伤害
    public void hitJump(bool directionHit)
    {
        if (!isHitJump && !isAttackCircle)
        {
            isHitJump = true;
            hitDamage += 3;
            playAudio("Audios/Tool/manHit1");
            rigiBody.AddForce(new Vector2(directionHit ? -15 : 15, 20), ForceMode2D.Impulse);
            animator.SetTrigger("triggerHitHeavy");
            Invoke("animatorHitHeavyEndEvent", 2.5f);
        }
    }

    //hit动画事件 受击结束后
    private void animatorHitEndEvent()
    {
        isHit = false;

        ////静止
        //rigi.velocity = new Vector2(0, 0);
        ////摆正
        //transform.rotation = Quaternion.Euler(0, 0, 0);
    }

    //hitHeavy动画事件 受击结束后
    private void animatorHitHeavyEndEvent()
    {
        isHitHeavy = false;
        isHitJump = false;

        ////静止
        //rigi.velocity = new Vector2(0, 0);
        ////摆正
        //transform.rotation = Quaternion.Euler(0, 0, 0);
    }

    private void animatorHitElectricEndEvent()
    {
        isDisableAction = false;
    }

    private void die()
    {
        if (!isDie)
        {
            isDie = true;

            //慢放
            Time.timeScale = 0.3f;

            animator.SetBool("isDie", true);

            playAudio("Audios/Tool/manHit");
        }
    }

    //播放完死亡动画后，调用该方法
    public void animatorDieEvent()
    {
        Time.timeScale = 1;

        animator.SetBool("isDie", false);
    }
}
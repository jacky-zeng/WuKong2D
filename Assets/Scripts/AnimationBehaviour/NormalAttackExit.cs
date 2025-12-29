using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NormalAttackExit : StateMachineBehaviour
{
    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        //每一个动作，播放不同的攻击音效
        if (stateInfo.IsName("normalAttack1"))
        {
            animator.GetComponent<Player>().playAudio("attackHu");
        }
        else if (stateInfo.IsName("normalAttack2"))
        {
            animator.GetComponent<Player>().playAudio("attackHe");
        }
        else if (stateInfo.IsName("normalAttack3") || stateInfo.IsName("attackJump"))
        {
            animator.GetComponent<Player>().playAudio("lastAttack");
        }
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    //override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    
    //}

    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    //动画退出时，执行
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (stateInfo.IsName("liGun_1"))
        {
            // animator.GetComponent<Player>().liGunGetDownAttack();
            animator.GetComponent<Player>().setLiGunGetDown();

            Debug.Log("从立棍下来攻击");

            //todo 如果没攻击 直接下来，也得往前站。。。
        }
        else if (stateInfo.IsName("normalAttack3"))
        {
            //已经结束最后一击了
            animator.GetComponent<Player>().setLiGunGetDown(false);
        }

        //播放完整度大于0.95 且处于动画过渡状态，就认为用户没有按攻击键了
        if (stateInfo.normalizedTime >= 0.95f && !animator.IsInTransition(layerIndex))
        {
            animator.GetComponent<Player>().isNormalAttack = false;
            animator.GetComponent<Player>().normalAttackStep = 0;

            animator.SetBool("isNormalAttack", false);
            animator.SetInteger("normalAttackStep", 0);

            Debug.Log(stateInfo.normalizedTime + "退出普通攻击动画" + stateInfo.fullPathHash.ToString());
        }
        else
        {
            // if(animator.GetNextAnimatorStateInfo(layerIndex).IsName("normalAttack3"))
            // {

            // }
            //
            animator.SetInteger("normalAttackStep", --animator.GetComponent<Player>().normalAttackStep);

            //Debug.Log(stateInfo.normalizedTime + "--> 进入了下一个攻击动画" + stateInfo.fullPathHash.ToString());
        }
        //Debug.Log(animator.GetNextAnimatorStateInfo(layerIndex).IsName("Exit") ? "Exit" : "noExit");
    }

    // OnStateMove is called right after Animator.OnAnimatorMove()
    //override public void OnStateMove(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    // Implement code that processes and affects root motion
    //}

    // OnStateIK is called right after Animator.OnAnimatorIK()
    //override public void OnStateIK(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    // Implement code that sets up animation IK (inverse kinematics)
    //}
}

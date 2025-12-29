using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LiGunExit : StateMachineBehaviour
{
    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    //override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    
    //}

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    //override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    
    //}

    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    //动画退出时，执行
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        //如果没攻击 直接下来，也得往前站
        animator.GetComponent<Player>().setLiGunGetDown();

        if (stateInfo.IsName("liGun_1"))
        {
            animator.GetComponent<Player>().isLiGun = false;
            animator.SetBool("isLiGun", false);

            Debug.Log("从立棍下来----");
        }

        if (stateInfo.normalizedTime >= 0.95f && !animator.IsInTransition(layerIndex))
        {
            //播放完整度大于0.95 且处于动画过渡状态 (自动退出)
            animator.GetComponent<Player>().isLiGun = false;

            animator.SetBool("isLiGun", false);

            Debug.Log(stateInfo.normalizedTime + "退出立棍动画" + stateInfo.fullPathHash.ToString());
        }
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

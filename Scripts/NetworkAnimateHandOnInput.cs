/* ============================================================================
 * NetworkAnimateHandOnInput.cs
 * 所在项目：面向盲人与低视力（BLV）观众的包容性 VR 艺术展览
 *           （Unity + Netcode for GameObjects）
 *
 * 这个脚本是干嘛的：
 *   把玩家真实的手部动作实时映射为虚拟手模型的手势动画，
 *   并且只让“这只手的主人”去驱动它（联网角色专用版 AnimateHandOnInput）。
 *   它继承 NetworkBehaviour，需挂在带 NetworkObject 的角色/手部上。
 *
 *   每帧 Update() 中，仅当 IsOwner 为真（该角色属于本机玩家）时才执行：
 *   - pinchAnimationAction：读取“捏合”（拇指与食指合拢）的模拟输入值，
 *     写入 Animator 的 "Trigger" 参数，驱动食指/拇指的捏合手型；
 *   - gripAnimationAction：读取“抓握”（整只手握拳）的模拟输入值，
 *     写入 Animator 的 "Grip" 参数，驱动四指收拢的握拳手型。
 *   其他观众的机器上 IsOwner 为假，不会执行这段输入逻辑；他们看到的手势
 *   来自 NetworkAnimatorClient 同步过来的动画状态。这样每个人只控制自己的手，
 *   又能在 VR 里看到同伴的手势。
 *
 * 对应论文：
 *   第 4 节：原型基于 Unity + Oculus Quest 3，通过手柄/手部输入交互；
 *   论文发现非语言社交线索（如指向、手势）对 BLV 访客与同伴的共同观展很重要，
 *   手部动画的联网同步正是让这些线索在多人展览中可见的基础。
 *
 * 备注（仅提醒，未改动原代码逻辑）：
 *   当前代码里 gripValue 实际读取的也是 pinchAnimationAction.action，
 *   与上面的 triggerValue 用了同一个输入源，gripAnimationAction 字段并未被使用。
 *   若本意是分别读取“捏合”和“抓握”两个动作，这里的输入源可能写错了。
 * ========================================================================== */
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Netcode;


public class NetworkAnimateHandOnInput : NetworkBehaviour
{
    public InputActionProperty pinchAnimationAction;
    public InputActionProperty gripAnimationAction;
    public Animator handAnimator;

    void Update()
    {
        if(IsOwner)
            {

            float triggerValue = pinchAnimationAction.action.ReadValue<float>();
            handAnimator.SetFloat("Trigger", triggerValue);

            float gripValue = pinchAnimationAction.action.ReadValue<float>();
            handAnimator.SetFloat("Grip", gripValue);


        }
    }

}

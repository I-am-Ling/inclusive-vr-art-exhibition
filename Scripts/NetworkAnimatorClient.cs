/* ============================================================================
 * NetworkAnimatorClient.cs
 * 所在项目：面向盲人与低视力（BLV）观众的包容性 VR 艺术展览
 *           （Unity + Netcode for GameObjects）
 *
 * 这个脚本是干嘛的：
 *   让角色身上的 Animator 动画由角色所属客户端驱动并同步给其他人的组件
 *   （客户端权威的动画同步）。它继承 Netcode 的 NetworkAnimator，
 *   只重写了一个方法：OnIsServerAuthoritative() 返回 false。
 *
 *   - 返回 true（Netcode 默认）：由服务器负责驱动/裁决动画状态。
 *   - 返回 false（本脚本）：动画状态以拥有该角色的客户端为准，
 *     本机做出动作后 Animator 立刻变化，再由 NetworkAnimator 的同步机制
 *     把状态转发给其他观众，服务器不再另行裁决。
 *
 *   为什么需要它：本项目里每位观众的手势和肢体动画，都是自己的 Quest 3
 *   根据本地传感器实时产生的（例如手部的捏合、抓握，见
 *   NetworkAnimateHandOnInput.cs）。由客户端权威可以避免
 *   “本地已经动了、画面却要等服务器确认”的迟滞感。
 *
 *   用法：挂在需要同步动作的角色或手部模型上，替代默认的 NetworkAnimator。
 *
 * 对应论文：
 *   论文指出 BLV 访客在观展时很需要同伴的指向、手势等非语言社交线索；
 *   同步动画让同伴能看到对方虚拟手部的比划与姿态，支撑共同观展与讨论。
 *   论文也说明，这类社交功能在原型中只做了基础实现，作为引出参与者反馈的
 *   技术探针。
 * ========================================================================== */
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode.Components;


public class NetworkAnimatorClient : NetworkAnimator
{
    protected override bool OnIsServerAuthoritative()
    {
        return false;
    }
}

/* ============================================================================
 * NetworkTransformClient.cs
 * 所在项目：面向盲人与低视力（BLV）观众的包容性 VR 艺术展览
 *           （Unity + Netcode for GameObjects）
 *
 * 这个脚本是干嘛的：
 *   让虚拟角色的“位置 / 朝向 / 缩放”由角色自己的客户端说了算的同步组件
 *   （客户端权威，client-authoritative）。它继承 Netcode 自带的
 *   NetworkTransform，只重写了一个方法：OnIsServerAuthoritative() 返回 false。
 *
 *   - 返回 true（Netcode 默认）：服务器权威。客户端上报输入，由服务器计算并
 *     广播最终位姿，其他玩家看到的是服务器裁决后的结果，延迟相对更高。
 *   - 返回 false（本脚本）：拥有该角色的客户端直接用本地追踪数据
 *     （如 Oculus Quest 3 头显与手柄的 6DoF 位姿）更新角色，
 *     NetworkTransform 再把最新位姿自动同步给其他观众。
 *
 *   用法：挂在角色（Avatar）上，替代默认的 NetworkTransform。
 *   效果：每位参与者看到的同伴身体与手部位置，都实时、顺滑地跟随对方
 *   真实的头部和手部动作。
 *
 * 对应论文：
 *   第 4 节：展览在 Unity3D 中开发并部署于 Oculus Quest 3，依靠同步多人系统
 *   让访客与同伴“同处”一个展厅；指向、注视等非语言社交线索的传递，
 *   都依赖角色姿态的实时同步。
 * ========================================================================== */
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode.Components;

public class NetworkTransformClient : NetworkTransform

{
    protected override bool OnIsServerAuthoritative()
    {
        return false;
    }

}

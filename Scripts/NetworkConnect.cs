/* ============================================================================
 * NetworkConnect.cs
 * 所在项目：面向盲人与低视力（BLV）观众的包容性 VR 艺术展览
 *           （Unity + Netcode for GameObjects）
 *
 * 这个脚本是干嘛的：
 *   多人联机展览的“连接开关”。它通常挂在联机界面的按钮或场景管理器上，
 *   由界面调用 Create() 或 Join()，让每一位观众进入同一个虚拟展厅。
 *
 *   - Create() → NetworkManager.Singleton.StartHost()
 *       以“主机（Host）”身份启动会话：本机既是服务器，也是一位参与者。
 *       通常由第一位进入展览的观众调用（如带领同伴的健视者或工作人员）。
 *   - Join()   → NetworkManager.Singleton.StartClient()
 *       以“客户端（Client）”身份加入主机已经创建好的会话，
 *       成为同一场展览里的另一位观众。
 *
 * 对应论文：
 *   第 4 节 “Social features”：展览用 Netcode 实现了同步多人系统，
 *   让 BLV 访客与健视同伴能同时进入同一个 VR 展览、结伴观展。
 * ========================================================================== */
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;


public class NetworkConnect : MonoBehaviour
{
    public void Create()
    {
        NetworkManager.Singleton.StartHost();

    }

    public void Join()
    {
        NetworkManager.Singleton.StartClient();
    }
}


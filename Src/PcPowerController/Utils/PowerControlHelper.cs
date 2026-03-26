using System;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace PcPowerController.Utils
{
    /// <summary>
    /// 네트워크를 통해 시뮬레이터 노드의 전원을 제어하는 헬퍼 클래스입니다.
    /// </summary>
    public static class PowerControlHelper
    {
        /// <summary>
        /// 매직 패킷을 브로드캐스트하여 대상 노드의 전원을 켭니다.
        /// </summary>
        /// <param name="macAddress">대상 노드의 MAC 주소</param>
        public static void ExecuteWakeOnLan(string macAddress)
        {
            try
            {
                string cleanMacAddress = macAddress.Replace(":", "").Replace("-", "");
                if (cleanMacAddress.Length != 12) return;

                byte[] macBytes = Enumerable.Range(0, cleanMacAddress.Length)
                    .Where(index => index % 2 == 0)
                    .Select(index => Convert.ToByte(cleanMacAddress.Substring(index, 2), 16))
                    .ToArray();

                byte[] magicPacket = new byte[17 * 6];
                for (int index = 0; index < 6; index++) magicPacket[index] = 0xFF;
                for (int index = 1; index <= 16; index++) Buffer.BlockCopy(macBytes, 0, magicPacket, index * 6, 6);

                using (UdpClient udpClient = new UdpClient())
                {
                    udpClient.Connect(IPAddress.Broadcast, 9);
                    udpClient.Send(magicPacket, magicPacket.Length);
                }
            }
            catch (Exception)
            {
                // 로깅 시스템 확장 시 로그 기록
            }
        }

        /// <summary>
        /// UDP 패킷을 전송하여 에이전트를 통해 대상 노드를 종료합니다.
        /// </summary>
        /// <param name="ipAddress">대상 노드의 IP 주소</param>
        /// <param name="targetPort">수신 에이전트의 포트 번호</param>
        /// <param name="commandString">에이전트 인증용 암호문</param>
        public static void ExecuteRemoteShutdown(string ipAddress, int targetPort, string commandString)
        {
            try
            {
                using (UdpClient udpClient = new UdpClient())
                {
                    byte[] commandBytes = Encoding.UTF8.GetBytes(commandString);
                    udpClient.Send(commandBytes, commandBytes.Length, ipAddress, targetPort);
                }
            }
            catch (Exception exception)
            {
                System.Windows.Forms.MessageBox.Show($"{ipAddress} 전송 실패\n{exception.Message}");
            }
        }
    }
}
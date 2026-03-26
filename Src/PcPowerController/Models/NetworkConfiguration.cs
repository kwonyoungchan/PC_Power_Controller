using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;

namespace PcPowerController.Models
{
    /// <summary>
    /// 개별 시뮬레이터 노드의 네트워크 정보를 정의하는 클래스입니다.
    /// </summary>
    public class SimulatorNode
    {
        public string NodeName { get; set; }
        public string IpAddress { get; set; }
        public string MacAddress { get; set; }
    }

    /// <summary>
    /// 네트워크 통신 및 제어 대상 노드 목록을 관리하는 설정 클래스입니다.
    /// </summary>
    [XmlRoot("NetworkConfiguration")]
    public class NetworkConfiguration
    {
        public int AgentPort { get; set; } = 9999;
        public string AgentCommand { get; set; } = "AH1S_NODE_SHUTDOWN_EXECUTE";

        [XmlArray("SimulatorNodes")]
        [XmlArrayItem("SimulatorNode")]
        public List<SimulatorNode> SimulatorNodes { get; set; } = new List<SimulatorNode>();

        /// <summary>
        /// 지정된 경로에서 XML 설정 파일을 로드합니다.
        /// </summary>
        /// <param name="filePath">설정 파일의 절대 또는 상대 경로</param>
        /// <returns>역직렬화된 NetworkConfiguration 객체</returns>
        public static NetworkConfiguration LoadConfiguration(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"설정 파일을 찾을 수 없습니다: {filePath}");
            }

            XmlSerializer xmlSerializer = new XmlSerializer(typeof(NetworkConfiguration));
            using (StreamReader streamReader = new StreamReader(filePath))
            {
                return (NetworkConfiguration)xmlSerializer.Deserialize(streamReader);
            }
        }
    }
}
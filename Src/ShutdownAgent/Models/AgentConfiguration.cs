using System.IO;
using System.Xml.Serialization;

namespace ShutdownAgent.Models
{
    /// <summary>
    /// 수신 에이전트의 포트 및 검증 암호문을 관리하는 설정 클래스입니다.
    /// </summary>
    [XmlRoot("AgentConfiguration")]
    public class AgentConfiguration
    {
        public int AgentPort { get; set; } = 9999;
        public string CommandString { get; set; } = "AH1S_NODE_SHUTDOWN_EXECUTE";

        /// <summary>
        /// 지정된 경로에서 에이전트 설정 파일을 로드하거나 기본값을 생성합니다.
        /// </summary>
        /// <param name="filePath">설정 파일의 경로</param>
        /// <returns>생성되거나 로드된 AgentConfiguration 객체</returns>
        public static AgentConfiguration LoadConfiguration(string filePath)
        {
            if (!File.Exists(filePath))
            {
                AgentConfiguration defaultConfiguration = new AgentConfiguration();
                defaultConfiguration.SaveConfiguration(filePath);
                return defaultConfiguration;
            }

            XmlSerializer xmlSerializer = new XmlSerializer(typeof(AgentConfiguration));
            using (StreamReader streamReader = new StreamReader(filePath))
            {
                return (AgentConfiguration)xmlSerializer.Deserialize(streamReader);
            }
        }

        /// <summary>
        /// 현재 객체의 상태를 지정된 경로에 XML로 저장합니다.
        /// </summary>
        /// <param name="filePath">저장할 파일 경로</param>
        private void SaveConfiguration(string filePath)
        {
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(AgentConfiguration));
            using (StreamWriter streamWriter = new StreamWriter(filePath))
            {
                xmlSerializer.Serialize(streamWriter, this);
            }
        }
    }
}
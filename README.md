![.NET Framework](https://img.shields.io/badge/.NET-4.8.1-blue.svg)
![Platform](https://img.shields.io/badge/Platform-x64-lightgrey.svg)
![License](https://img.shields.io/badge/License-MIT-green.svg)

# Simulator Power Controller

다수의 시뮬레이터 노드(PC) 전원을 중앙에서 일괄/개별 제어하고, 네트워크 상태를 실시간으로 모니터링하기 위한 통합 관리 솔루션입니다. 비동기 Ping 테스트와 UDP Agent 통신을 통해 통신 성능을 최적화하고 UI 프리징을 방지하도록 설계되었습니다.

## 📂 Project Overview

```text
SimulatorPowerController/
├── Src/
│   ├── PcPowerController/                 # 메인 제어 프로그램 (WinForms)
│   └── AH1S_ShutdownAgent/                # 클라이언트 수신 에이전트 (Console/Hidden)
├── Docs/
│   ├── ConfigSamples/                     # 설정 파일 샘플
│   │   ├── NetworkConfig.xml
│   │   └── AgentConfig.xml
│   └── Wake On LAN 설정/                  # OS 설정 자동화 스크립트
│       └── Enable_WOL_OS.bat
├── Include/                               # 공통 헤더 및 라이브러리 (필요 시 확장)
├── Resources/                             # 아이콘, 이미지 등 전역 리소스
├── Tests/                                 # 단위 테스트 코드
└── Bin/                                   # 컴파일 산출물 및 런타임 Config
```

## 🔄 Architecture Flow

네트워크 병목 및 권한 문제를 방지하기 위해 WOL 매직 패킷과 경량화된 Custom UDP Agent 구조를 채택했습니다.

```mermaid
sequenceDiagram
    participant UI as Main Controller (UI)
    participant XML as NetworkConfig.xml
    participant Node as Simulator Node (Client)
    participant Agent as Shutdown Agent (Client)

    UI->>XML: Load Node List & Agent Config
    loop Status Monitoring (Every 5s)
        UI->>Node: ICMP Ping (Timeout: 1s)
        Node-->>UI: Ping Reply (Update Online/Offline)
    end
    
    rect rgb(200, 220, 240)
    Note over UI, Node: Power ON Sequence
    UI->>Node: UDP Broadcast (Port 9) [Magic Packet]
    end
    
    rect rgb(240, 200, 200)
    Note over UI, Agent: Power OFF Sequence
    UI->>Agent: UDP Unicast (Port 9999) ["AH1S_NODE_SHUTDOWN_EXECUTE"]
    Agent->>Agent: Validate Command String
    Agent->>Node: Process.Start("shutdown", "-s -f -t 0")
    end
```

## 🔌 API & Protocol Spec

| 기능 구분 | 통신 프로토콜 | 포트 | 페이로드 / 식별자 | 설명 |
| :--- | :--- | :--- | :--- | :--- |
| **전원 ON** | UDP Broadcast | 9 | `6Bytes 0xFF` + `MAC * 16` | 대상 노드의 매직 패킷 수신 |
| **상태 확인** | ICMP | - | Echo Request | 비동기 병렬 Ping 테스트 |
| **전원 OFF** | UDP Unicast | `XML 설정` | `XML 설정 (CommandString)` | 에이전트 암호문 검증 및 로컬 종료 |

## ⚙️ Configuration (XML)

본 프로젝트는 하드코딩을 지양하며, 실행 파일과 동일한 경로(`Bin/`)에 위치한 XML 파일을 통해 설정값을 동적으로 로드합니다. (샘플 원본은 `Docs/ConfigSamples/` 참조)

**1. Main Controller (`NetworkConfig.xml`)**
```xml
<?xml version="1.0" encoding="utf-8"?>
<NetworkConfiguration>
  <AgentPort>9999</AgentPort>
  <AgentCommand>AH1S_NODE_SHUTDOWN_EXECUTE</AgentCommand>
  <SimulatorNodes>
    <SimulatorNode>
      <NodeName>AH1S_Sim_Node_01</NodeName>
      <IpAddress>192.168.1.101</IpAddress>
      <MacAddress>AA:BB:CC:DD:EE:01</MacAddress>
    </SimulatorNode>
    </SimulatorNodes>
</NetworkConfiguration>
```

**2. Client Agent (`AgentConfig.xml`)**
```xml
<?xml version="1.0" encoding="utf-8"?>
<AgentConfiguration>
  <AgentPort>9999</AgentPort>
  <CommandString>AH1S_NODE_SHUTDOWN_EXECUTE</CommandString>
</AgentConfiguration>
```

## 🚀 Setup & Installation

1. **클라이언트 PC 설정 (WOL 및 방화벽)**
   - 메인보드 BIOS 환경설정에서 `Wake On LAN` 기능을 수동으로 활성화합니다.
   - `Docs/Wake On LAN 설정/Enable_WOL_OS.bat` 파일을 클라이언트 PC로 복사한 후 **관리자 권한**으로 실행하여 OS 단의 전원 옵션 및 매직 패킷 수신을 허용합니다.
   
2. **에이전트 배포**
   - `Bin/`에 빌드된 `AH1S_ShutdownAgent.exe` 및 `AgentConfig.xml`을 클라이언트 PC의 시작프로그램 경로(`shell:startup`)에 배치합니다.
   - 에이전트 통신을 위한 인바운드 방화벽(UDP 9999)을 개방합니다.

## 📝 Git Commit Convention

본 프로젝트는 원활한 버전 관리와 협업을 위해 아래의 Conventional Commits 규칙을 엄격히 따릅니다.

* `[Feat]` : 새로운 기능 추가
* `[Fix]` : 버그 수정
* `[Refactor]` : 코드 리팩토링 (기능 변화 없음)
* `[Docs]` : 문서 수정 (README, 주석, 설계서 등)
* `[Test]` : 테스트 코드 추가 및 리팩토링
* `[Chore]` : 빌드 업무 수정, 패키지 매니저 설정 등
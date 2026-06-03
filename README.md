# WorldBox Bridge

![version](https://img.shields.io/badge/version-0.1.0-blue)
![license](https://img.shields.io/badge/license-MIT-green)
[![repo](https://img.shields.io/badge/GitHub-jsabnor%2FWorldBoxBridge-181717?logo=github)](https://github.com/jsabnor/WorldBoxBridge)

<p align="center">
  <img src="worldbox-bridge/icon.png" alt="WorldBox Bridge" width="512" />
</p>

🔌 HTTP bridge to connect [**WorldBox - God Simulator**](https://store.steampowered.com/app/1206560/WorldBox__God_Simulator/) with external tools (CLI, AI, scripts). Exposes a full REST API on `localhost:18888` to control the game programmatically.

---

## 🌍 Language | Idioma | Langue | Sprache | Lingua

| Language | Document |
|---|---|
| English | [📄 README_en.md](README_en.md) |
| Español | [📄 README_es.md](README_es.md) |
| Français | [📄 README_fr.md](README_fr.md) |
| Deutsch | [📄 README_de.md](README_de.md) |
| Italiano | [📄 README_it.md](README_it.md) |

---

## ⚡ Quick Start

```bash
# Check game status
python wbcli.py status

# Spawn units
python wbcli.py spawn human 5 -x 100 -y 100

# Control time
python wbcli.py time fast

# Use god powers
python wbcli.py power meteorite 128 128

# Modify terrain
python wbcli.py terrain forest 100 100 --brush 3
```

---

## 🤖 AI Integration

Works with all major AI providers:

| Provider | Guide |
|---|---|
| **OpenCode** | Built-in skill |
| **OpenAI** (Custom GPTs) | [AI_INTEGRATION_en.md](AI_INTEGRATION_en.md) |
| **GitHub Copilot** | [AI_INTEGRATION_en.md](AI_INTEGRATION_en.md) |
| **Claude** (MCP) | [AI_INTEGRATION_en.md](AI_INTEGRATION_en.md) |
| **Cursor AI / Windsurf** | [AI_INTEGRATION_en.md](AI_INTEGRATION_en.md) |

📖 Full AI guide in 5 languages: [AI_INTEGRATION.md](AI_INTEGRATION.md)

---

## 📦 Install

Download the latest release from [Releases](https://github.com/jsabnor/WorldBoxBridge/releases), extract, and copy to your mods folder.

See the language-specific README for full documentation.

## 📄 License

MIT

# WorldBox Bridge

[![version](https://img.shields.io/badge/version-0.1.0-blue)](https://github.com/j0s3m4/WorldBoxBridge/releases)
[![license](https://img.shields.io/badge/license-MIT-green)](LICENSE)

HTTP bridge to connect [WorldBox - God Simulator](https://store.steampowered.com/app/1206560/WorldBox__God_Simulator/) with external tools (CLI, AI, scripts). Exposes a full REST API on `localhost:18888` to control the game programmatically.

---

## Language | Idioma | Langue | Sprache | Lingua

| Language | Document |
|---|---|
| English | [README_en.md](README_en.md) |
| Español | [README_es.md](README_es.md) |
| Français | [README_fr.md](README_fr.md) |
| Deutsch | [README_de.md](README_de.md) |
| Italiano | [README_it.md](README_it.md) |

---

## Quick Start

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

See the language-specific README for full documentation.

## License

MIT

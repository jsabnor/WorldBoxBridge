# WorldBox Bridge - FR

> 🌍 Également disponible en : [EN](README_en.md) · [ES](README_es.md) · [DE](README_de.md) · [IT](README_it.md)

Pont HTTP pour connecter **WorldBox - God Simulator** à des outils externes (CLI, IA, scripts). Expose une API REST complète sur `localhost:18888` pour contrôler le jeu : créer des civilisations, utiliser les pouvoirs divins, modifier le terrain, contrôler le temps, gérer les traits et déclarer des guerres.

---

## 📋 Table des matières

- [📋 Prérequis](#prérequis)
- [📦 Installation](#installation)
  - [1. Activer le mode expérimental](#1-activer-le-mode-expérimental)
  - [2. Installer NeoModLoader](#2-installer-neomodloader)
  - [3. Installer WorldBox Bridge](#3-installer-worldbox-bridge)
  - [4. Vérifier l'installation](#4-vérifier-linstallation)
  - [5. Compiler depuis le code source (développement)](#5-compiler-depuis-le-code-source-développement)
- [⌨️ Utilisation de la CLI](#utilisation-de-la-cli)
  - [📊 État du Monde](#état-du-monde)
  - [👥 Unités](#unités)
  - [🏰 Civilisations](#civilisations)
  - [🧬 Traits](#traits)
  - [⚡ Pouvoirs Divins](#pouvoirs-divins)
  - [🏔️ Terrain](#terrain)
  - [⏱️ Contrôle du Temps](#contrôle-du-temps)
  - [💾 Sauvegarder/Charger](#sauvegardercharger)
  - [⚔️ Guerre](#guerre)
  - [🗺️ Info des Tuiles](#info-des-tuiles)
- [🌐 API REST](#api-rest)
  - [📡 Exemples avec curl](#exemples-avec-curl)
- [⚡ Pouvoirs Divins Disponibles](#pouvoirs-divins-disponibles)
- [🧬 Traits Disponibles](#traits-disponibles)
- [🗺️ Types de Terrain](#types-de-terrain)
- [🏗️ Architecture du Projet](#architecture-du-projet)
- [🔄 Flux des Requêtes](#flux-des-requêtes)
- [🔧 Dépannage](#dépannage)
- [⚠️ Limitations Connues](#limitations-connues)
- [🤖 Intégration IA](#intégration-ia)
- [📄 Licence](#licence)

---

## 📋 Prérequis

| Composant | Détail |
|---|---|
| **WorldBox** | Installé via Steam, mode expérimental activé |
| **NeoModLoader** | v1.2.0+ dans `worldbox_Data/StreamingAssets/mods/` |
| **Python 3** | Pour la CLI (`wbcli.py`) |
| **.NET Framework 4.8 Dev Pack** | Pour compiler le mod |

---

## 📦 Installation

### 1. Activer le mode expérimental

1. Ouvrez WorldBox
2. Allez dans **Settings**
3. Cliquez sur l'icône ☰ (coin supérieur droit) **11 fois d'affilée** jusqu'à ce que la section "Experimental" apparaisse
4. Activez **Experimental Mode → ON**
5. Fermez et rouvrez le jeu

### 2. Installer NeoModLoader

Téléchargez `NeoModLoader.dll` depuis le [GitHub officiel](https://github.com/WorldBoxOpenMods/ModLoader/releases) et placez-le dans :

```
C:\Program Files (x86)\Steam\steamapps\common\worldbox\worldbox_Data\StreamingAssets\mods\
```

### 3. Installer WorldBox Bridge

**Option A — Télécharger la Release (recommandé, sans compilation) :**

1. Allez sur [Releases](https://github.com/jsabnor/WorldBoxBridge/releases)
2. Téléchargez `WorldBoxBridge_v0.1.0.zip`
3. Extrayez le zip. Il contient un dossier `WorldBoxBridge/` avec :
   - `WorldBoxBridge.dll`
   - `mod.json`
   - `icon.png`
4. Copiez le dossier `WorldBoxBridge/` dans :
   ```
   C:\Program Files (x86)\Steam\steamapps\common\worldbox\worldbox_Data\StreamingAssets\mods\
   ```

**Option B — Compiler depuis le code source (développeurs) :**

Voir [Compiler depuis le code source](#5-compiler-depuis-le-code-source-développement) ci-dessous.

Structure finale :

```
mods/
├── NeoModLoader.dll
└── WorldBoxBridge/
    ├── WorldBoxBridge.dll
    ├── mod.json
    └── icon.png
```

### 4. Vérifier l'installation

Ouvrez WorldBox. Dans le journal (`Player.log`), vous devriez voir :

```
[NML]: [WorldBox Bridge]: WorldBox Bridge starting...
[NML]: [Bridge] WorldBox Bridge HTTP server started on http://localhost:18888
```

### 5. Compiler depuis le code source (développement)

```powershell
# Prérequis : .NET 8 SDK + .NET Framework 4.8 Developer Pack
$env:Path = "C:\Program Files\dotnet;$env:Path"
dotnet build worldbox-bridge\WorldBoxBridge.csproj

# Copier dans le dossier des mods
Copy-Item worldbox-bridge\bin\Debug\net48\WorldBoxBridge.dll `
    "C:\Program Files (x86)\Steam\steamapps\common\worldbox\worldbox_Data\StreamingAssets\mods\WorldBoxBridge\"
```

---

## ⌨️ Utilisation de la CLI

```bash
python wbcli.py <commande> [options]
```

### 📊 État du Monde

```bash
python wbcli.py status
```

**Champs de réponse :** taille du monde, année, unités totales, royaumes, échelle de temps, pause, population par race.

### 👥 Unités

```bash
# Lister toutes les unités (limite 100)
python wbcli.py units

# Filtrer par race
python wbcli.py units --race elf

# Filtrer par royaume
python wbcli.py units --kingdom "Moria"

# Limiter les résultats
python wbcli.py units --limit 50
```

**Champs par unité :** id, race, royaume, position (x,y), santé, âge, traits.

### 🏰 Civilisations

```bash
# Créer une civilisation
python wbcli.py civ human -n 10 -x 60 -y 60
python wbcli.py civ elf -n 10 -x 180 -y 60 --name "Forêt Éternelle"
python wbcli.py civ orc -n 10 -x 60 -y 180 --name "Horde"
python wbcli.py civ dwarf -n 10 -x 180 -y 180
```

**Races disponibles :** `human`, `elf`, `orc`, `dwarf`

### Unités individuelles

```bash
# Créer des unités
python wbcli.py spawn human 5 -x 100 -y 100

# Tuer des unités
python wbcli.py kill --all
python wbcli.py kill --race orc
python wbcli.py kill --kingdom "Moria"
```

### 🧬 Traits

```bash
# Ajouter un trait
python wbcli.py trait 1 immortal
python wbcli.py trait 2 genius

# Retirer un trait
python wbcli.py trait 3 slow --remove
```

### ⚡ Pouvoirs Divins

```bash
# Catastrophes
python wbcli.py power meteorite 128 128
python wbcli.py power atomic_bomb 128 128
python wbcli.py power volcano 100 200
python wbcli.py power tornado 100 100
python wbcli.py power earthquake 128 128

# Effets globaux
python wbcli.py power rain
python wbcli.py power blessing
python wbcli.py power plague
```

### 🏔️ Terrain

```bash
python wbcli.py terrain forest 100 100 --brush 5
python wbcli.py terrain mountain 150 150
python wbcli.py terrain water 200 50 --brush 10
python wbcli.py terrain desert 50 200
python wbcli.py terrain lava 128 128
```

### ⏱️ Contrôle du Temps

```bash
python wbcli.py time pause         # Pause
python wbcli.py time slow          # Lent (0.1x)
python wbcli.py time normal        # Normal (1x)
python wbcli.py time fast          # Rapide (~3x)
python wbcli.py time veryfast      # Très rapide (~5x)
python wbcli.py time sonic         # Max (~10x)
python wbcli.py time 2.5           # Vitesse numérique
```

### 💾 Sauvegarder/Charger

```bash
# Sauvegarder avec horodatage
python wbcli.py save

# Sauvegarder avec nom personnalisé
python wbcli.py save mon_monde

# Charger une partie
python wbcli.py load mon_monde

# Lister les sauvegardes
python wbcli.py saves
```

### ⚔️ Guerre

```bash
# Déclarer une guerre entre royaumes
python wbcli.py war "Moria" "Horde"
python wbcli.py war "Elvendon" "Khazar" -t war
```

### 🗺️ Info des Tuiles

```bash
# Une seule tuile
python wbcli.py tile 100 100

# Zone 5x5
python wbcli.py tile 100 100 -w 5 -H 5
```

---

## 🌐 API REST

Tous les endpoints sur `http://localhost:18888/api/`. Réponses en JSON.

| Endpoint | Méthode | Body | Description |
|---|---|---|---|
| `/status` | GET | — | État complet du monde |
| `/unit/spawn` | POST | `{race, x?, y?, count?}` | Créer des unités |
| `/unit/kill` | POST | `{all? / race? / kingdom?}` | Tuer des unités |
| `/civ/spawn` | POST | `{race, count?, x?, y?, name?}` | Créer une civilisation |
| `/terrain` | POST | `{type, x, y, brush?}` | Modifier le terrain |
| `/power` | POST | `{power, x?, y?}` | Utiliser un pouvoir divin |
| `/time` | POST | `{speed}` | Contrôler la vitesse |
| `/world/save` | POST | `{name?}` | Sauvegarder le monde |
| `/world/load` | POST | `{name}` | Charger le monde |
| `/world/list` | GET | — | Lister les sauvegardes |
| `/map/tile` | GET | `{x, y, w?, h?}` | Info des tuiles |
| `/units/list` | GET | `{race?, kingdom?, limit?}` | Lister les unités |
| `/actor/trait/add` | POST | `{id, trait}` | Ajouter un trait |
| `/actor/trait/remove` | POST | `{id, trait}` | Retirer un trait |
| `/war/start` | POST | `{kingdom1, kingdom2, type?}` | Déclarer une guerre |

### 📡 Exemples avec curl

```bash
# État du monde
curl http://localhost:18888/api/status

# Créer 5 humains à la position (100,100)
curl -X POST http://localhost:18888/api/unit/spawn \
  -H "Content-Type: application/json" \
  -d '{"race":"human","x":100,"y":100,"count":5}'

# Vitesse rapide
curl -X POST http://localhost:18888/api/time \
  -H "Content-Type: application/json" \
  -d '{"speed":"fast"}'

# Utiliser un pouvoir divin
curl -X POST http://localhost:18888/api/power \
  -H "Content-Type: application/json" \
  -d '{"power":"meteorite","x":128,"y":128}'

# Déclarer une guerre
curl -X POST http://localhost:18888/api/war/start \
  -H "Content-Type: application/json" \
  -d '{"kingdom1":"Moria","kingdom2":"Horde"}'

# Sauvegarder le monde
curl -X POST http://localhost:18888/api/world/save \
  -H "Content-Type: application/json" \
  -d '{"name":"ma_sauvegarde"}'
```

---

## ⚡ Pouvoirs Divins Disponibles

### Créatures
`human`, `elf`, `orc`, `dwarf`, `demon`, `cold_one`, `necromancer`, `druid`, `evil_mage`, `white_mage`, `bandit`, `snowman`, `zombie`, `skeleton`, `dragon`, `UFO`, `fairy`, `greg`, `alien`, `ghost`, `crabzilla`

### Animaux
`civ_cat`, `civ_dog`, `civ_fox`, `civ_wolf`, `civ_bear`, `civ_sheep`, `civ_cow`, `civ_rhino`, `civ_rat`, `civ_monkey`, `civ_rabbit`, `civ_chicken`, `civ_goat`, `civ_penguin`, `civ_turtle`, `civ_crocodile`, `civ_snake`, `civ_frog`, `civ_piranha`, `civ_scorpion`, `civ_crab`, `sheep`, `fox`, `wolf`, `bear`, `dog`, `cat`, `rabbit`, `chicken`, `cow`, `rat`, `butterfly`, `bee`, `grasshopper`, `fly`, `beetle`, `ant_blue`, `ant_green`, `ant_black`, `ant_red`, `worm`, `lemon_snail`

### Catastrophes
`meteorite`, `earthquake`, `tornado`, `volcano`, `lightning`, `fire`, `acid`, `lava`, `plague`, `rain`, `blood_rain`, `cloud_rain`, `cloud_fire`, `cloud_acid`, `cloud_lightning`, `cloud_magic`

### Bombes
`bomb`, `grenade`, `napalm_bomb`, `atomic_bomb`, `antimatter_bomb`, `czar_bomba`, `crab_bomb`, `landmine`, `tnt`, `tnt_timed`, `water_bomb`, `fireworks`

### Effets
`blessing`, `curse`, `shield`, `divine_light`, `inspiration`, `madness`, `sleep`, `coffee`, `zombie_infection`, `mush_spores`, `powerup`, `grey_goo`, `conway`, `finger`, `life_eraser`, `heatray`, `god_finger`, `infinity_coin`, `vortex`, `magnet`

---

## 🧬 Traits Disponibles

### Physiques
`miracle_born`, `regeneration`, `blessed`, `immortal`, `giant`, `strong`, `tough`, `fast`, `slow`, `weightless`, `hard_skin`, `crippled`, `fat`, `skinny`, `attractive`, `ugly`

### Mentaux
`genius`, `wise`, `psychopath`, `paranoid`, `ambitious`, `content`, `peaceful`, `honest`, `greedy`, `lustful`, `deceitful`, `savage`, `barbarian`, `lucky`, `unlucky`, `mad`

### Surnaturels
`immortal`, `miracle_born`, `regeneration`, `blessed`, `cursed`, `fireproof`, `acid_proof`, `venomous`, `poison_immunity`, `eagle_eyed`, `night_child`, `light_lamp`, `glowing`, `long_liver`, `boosted_vitality`, `super_health`

### Professions
`miner`, `warrior`, `farmer`, `fisherman`, `hunter`, `gatherer`, `craftsman`, `merchant`, `sailor`, `leader`

### États
`infected`, `zombie`, `mush`, `plague`, `sleepy`, `energized`, `drunk`, `inspired`, `depressed`, `angry`, `scared`, `burning`, `frozen`, `poisoned`, `bleeding`, `stunned`

---

## 🗺️ Types de Terrain

| Alias | Type réel | Description |
|---|---|---|
| `mountain`, `hill` | `HILL` | Montagne/colline |
| `forest` | `FOREST` | Forêt |
| `water`, `ocean`, `deep` | `DEEP_WATER` | Océan profond |
| `shallow`, `shallow_water` | `SHALLOW_WATER` | Eau peu profonde |
| `sand`, `desert` | `SAND` | Sable/désert |
| `plains`, `grass`, `soil`, `ground` | `GRASS` | Plaine/sol |
| `snow`, `ice` | `SNOW` | Neige/glace |
| `lava`, `volcano` | `LAVA` | Lave/volcan |

---

## 🏗️ Architecture du Projet

```
GenesisIA/
├── worldbox-bridge/                    # Mod C# (.NET Framework 4.8)
│   ├── WorldBoxBridge.csproj           # Fichier projet
│   ├── mod.json                        # Métadonnées du mod
│   ├── icon.png                        # Icône du mod
│   ├── BridgeMod.cs                    # Point d'entrée (BasicMod<BridgeMod>)
│   ├── BridgeHttpServer.cs             # Serveur HTTP + routeur
│   ├── MainThreadInvoker.cs            # File d'attente pour Unity main thread
│   ├── GameAPI.cs                      # Wrapper de l'API du jeu (réflexion)
│   └── Commands/
│       ├── WorldCommands.cs            # status, save, load, unités, tuiles
│       ├── SpawnCommands.cs            # spawn, kill
│       ├── CivCommands.cs              # création de civilisations
│       ├── PowerCommands.cs            # pouvoirs divins
│       ├── TerrainCommands.cs          # modification du terrain
│       ├── TimeCommands.cs             # contrôle du temps/vitesse
│       ├── ModifyCommands.cs           # gestion des traits (ajouter/retirer)
│       └── WarCommands.cs              # déclaration de guerres
├── wbcli.py                            # CLI en Python
└── README.md
```

---

## 🔄 Flux des Requêtes

```
CLI / curl / IA
      │
      ▼
HTTP POST http://localhost:18888/api/civ/spawn
      │
      ▼
BridgeHttpServer.RouteRequest()
      │
      ▼
MainThreadInvoker.Invoke(() => CivCommands.SpawnCiv(body))
      │                  ▲
      ▼ (file)          │ (résultat)
BridgeMod.Update()  ─────┘
      │
      ▼
CivCommands.SpawnCiv() → GameAPI.SpawnUnit() → loopWithBrush()
```

1. **BridgeMod** se charge au démarrage du jeu. Crée un `BridgeHttpServer` sur `localhost:18888`.
2. **BridgeHttpServer** écoute les requêtes HTTP sur un thread séparé.
3. Chaque requête est mise en file dans **MainThreadInvoker** car Unity n'accepte les appels que depuis le thread principal.
4. **BridgeMod.Update()** (appelé à chaque frame par Unity) traite la file d'attente.
5. **GameAPI** utilise la réflexion pour accéder à l'API interne du jeu (`Assembly-CSharp-Publicized.dll`).
6. Le spawn utilise `MapBox.loopWithBrush()` avec les `GodPower.click_action` du jeu.

---

## 🔧 Dépannage

### Le bridge ne répond pas
1. Assurez-vous que le mode expérimental est activé
2. Redémarrez complètement le jeu
3. Vérifiez que le journal affiche `"HTTP server started on http://localhost:18888"`

### Le spawn renvoie 0 unités créées
- Comportement normal. Les unités sont créées mais le compteur est imprécis.
- Vérifiez avec `python wbcli.py status` ou `python wbcli.py units --limit 5`.

### Les royaumes n'apparaissent pas (`totalKingdoms: 0`)
- Les unités ont besoin de temps pour se regrouper et former des villes.
- Accélérez le temps : `python wbcli.py time sonic`, attendez 10-30s, puis `python wbcli.py status`.
- Note : l'API peut ne pas détecter les royaumes même s'ils apparaissent dans le jeu (problème connu).

### Le temps n'avance pas (`year: 0`)
- L'année se met à jour tous les 12 mois de simulation.
- Vérifiez que le jeu n'est pas en pause : `python wbcli.py time normal`.
- Le compteur d'années peut afficher 0 même si la simulation tourne (problème d'affichage).

### Erreur de connexion
- WorldBox n'est pas en cours d'exécution, ou
- Le mod ne s'est pas chargé (vérifiez `Player.log` dans `%USERPROFILE%\AppData\LocalLow\mkarpenko\WorldBox\`), ou
- Le port 18888 est bloqué par le pare-feu

### Erreur de compilation
- Nécessite .NET Framework 4.8 Developer Pack.
- NML doit avoir généré `Assembly-CSharp-Publicized.dll` (exécutez le jeu au moins une fois avec NML).

---

## ⚠️ Limitations Connues

- Le compteur `unitsCreated` peut être inexact
- La vitesse `sonic` peut ne pas s'appliquer correctement
- La modification du terrain (`SetTile`) n'est pas entièrement fonctionnelle
- La suppression d'unités n'est pas vérifiée à 100%
- La santé (HP) des unités affiche 0 dans la CLI
- Les royaumes sont détectés par nom ; les royaumes sans nom n'apparaissent pas
- Sauvegarder/Charger peut retourner Internal Server Error (problème de thread principal Unity)
- La détection des royaumes via l'API peut échouer même s'ils sont visibles dans le jeu

---

## 🤖 Intégration IA

> ⚠️ **Important :** WorldBox Bridge s'exécute localement sur votre PC (`localhost:18888`). Il n'est **pas accessible depuis Internet.** Les fournisseurs d'IA doivent s'exécuter sur la même machine.

WorldBox Bridge fonctionne avec ces outils IA locaux :

| Fournisseur | Configuration Locale |
|---|---|
| **OpenCode** | `.opencode/skills/worldbox-bridge/SKILL.md` — Skill intégré |
| **OpenAI** | VS Code + script Python (utilise votre clé API OpenAI locale) |
| **GitHub Copilot** | `.github/copilot-instructions.md` — Copilot dans VS Code |
| **Claude** | `mcp-server/worldbox_bridge.py` — Serveur MCP (local) |
| **Cursor AI** | `.cursorrules` — Règles Cursor |
| **Windsurf** | `.windsurfrules` — Règles Windsurf |
| **Continue.dev** | `~/.continue/config.json` — Commandes personnalisées |
| **VS Code** | `.vscode/tasks.json` — Raccourcis de tâches |

📖 **Guides d'intégration étape par étape en 5 langues :**

| Langue | Guide |
|---|---|
| 🇬🇧 English | [AI_INTEGRATION_en.md](AI_INTEGRATION_en.md) |
| 🇪🇸 Español | [AI_INTEGRATION_es.md](AI_INTEGRATION_es.md) |
| 🇫🇷 Français | [AI_INTEGRATION_fr.md](AI_INTEGRATION_fr.md) |
| 🇩🇪 Deutsch | [AI_INTEGRATION_de.md](AI_INTEGRATION_de.md) |
| 🇮🇹 Italiano | [AI_INTEGRATION_it.md](AI_INTEGRATION_it.md) |

> 🌍 Sélecteur de langue : [AI_INTEGRATION.md](AI_INTEGRATION.md)

### Prompt IA rapide
```
Vous contrôlez WorldBox via wbcli.py (localhost:18888). Commandes : status, spawn, civ, kill, time, power, terrain, trait, war, save, load, units, tile.
Carte : 256x256. Races : human, elf, orc, dwarf. Vérifiez le terrain avant d'apparaître. Accélérez le temps pour former des royaumes.
Exécutez : python wbcli.py <commande>
```

---

## 📄 Licence

MIT

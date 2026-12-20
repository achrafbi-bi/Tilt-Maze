# Tilt Maze

Jeu de labyrinthe en 3D réalisé avec **Unity 6** : on incline le plateau pour guider une balle jusqu'à l'arrivée, sans tomber dans les trous. Trois niveaux, un temps et un meilleur temps par niveau, un menu pause, et une prise en charge du clavier et de la manette.

Projet 3 du cours (Tilt Maze) · Auteurs : **Adam Nakrimy** et **Achraf Bibi** (groupe de 2) · Décembre 2026

\---

## Installation

1. Installer **Unity Hub** et l'éditeur **Unity 6.3 LTS (6000.3.26f1)**.
2. Cloner le dépôt :

```
   git clone https://github.com/achrafbi-bi/Tilt-Maze.git
   ```

3. Dans Unity Hub : **Add > Add project from disk** et choisir le dossier cloné.
4. Ouvrir la scène `Assets/Scenes/Menu.unity` et appuyer sur **Play**.

Ordre des scènes dans le build : `Menu`, `Level 1`, `Level 2`, `Level 3`.

\---

## Contrôles

|Action|Clavier|Manette|
|-|-|-|
|Incliner le plateau|**W A S D** ou **flèches**|**Stick gauche**|
|Pause / reprendre|**Échap**|**Start**|
|Menus|Souris|Souris|

Le clavier et la manette utilisent les mêmes actions (Input System) et peuvent être combinés : l'inclinaison reste limitée à **±15°**.

Dans le menu pause, un curseur règle l'inclinaison.

\---

## Comment jouer

1. Dans le menu, cliquer sur **Jouer**. **Quitter** ferme le jeu. **Effacer les records** remet les meilleurs temps à zéro.
2. Incliner le plateau pour faire rouler la balle vers l'arrivée.
3. Éviter les **trous** : si la balle tombe, elle revient au **dernier checkpoint** franchi (ou au départ s'il n'y en a pas).
4. Arriver au bout : le temps du niveau s'affiche. S'il est plus court que le précédent, il devient le **meilleur temps**.
5. Cliquer sur **Niveau suivant**. Après le niveau 3, un écran de fin s'affiche.

Les meilleurs temps de chaque niveau sont visibles sur l'écran du menu et sont **conservés après la fermeture du jeu**.

Les trois niveaux sont générés par `MazeBuilder` à partir d'une graine (`seed`) : **13**, **29** et **47**. Les niveaux sont donc toujours identiques d'une partie à l'autre.

\---

## Fonctionnalités

* Plateau cinématique incliné avec `MoveRotation` dans `FixedUpdate`, limité à ±15°.
* Balle en détection de collision continue, avec un matériau rebondissant à faible friction.
* Déclencheur sous chaque trou, retour au dernier checkpoint.
* Temps par niveau, meilleur temps par niveau (`PlayerPrefs`, une clé par niveau : `TiltMaze.BestTime.Level{n}`).
* Un seul `GameManager` (`DontDestroyOnLoad`).
* Menu pause : `Time.timeScale = 0`, Reprendre, Recommencer, Quitter.
* Clavier et manette sur les mêmes actions.
* **Journal CSV des séances** et **résumé de fin de niveau** (nombre de chutes, etc.) : ajout personnel, non demandé par la fiche.

### Journal CSV

À la fin de chaque niveau, une ligne est ajoutée à un fichier CSV (9 colonnes, dont la `seed`, avec le roulis moyen à deux décimales). Le fichier se trouve dans le dossier de données de l'application (`Application.persistentDataPath`, fichier `tiltmaze\_sessions\_v2…`). Son chemin exact est affiché dans la Console Unity à la fin d'un niveau.

\---

## Organisation du projet

```
Assets/
  Scenes/       Menu, Level 1, Level 2, Level 3
  Scripts/
    Board/      plateau, inclinaison, balle, trous, respawn
    Flow/Core/  règles du jeu en C# pur (temps, records, checkpoints, CSV)
    Shared/     événements (GameEvents) et utilitaires
    UI/         menu pause, écran de fin, HUD
  prefabs/      Canvas, GameManager, LevelFlow
  Controls/     actions d'entrée (GameControls)
  UI/           image de fond du menu
```

Principes suivis : un script, un travail ; règles en C# pur testables sans Play ; événements via `GameEvents` plutôt que des recherches dans la scène à chaque image ; références vérifiées dans `Awake` avec une erreur claire si un champ est vide.

\---

## Tests

Les sept points de test de la fiche, joués depuis la scène `Menu`, plus un test supplémentaire sur les références vides.

|N°|Point de test|Résultat|Remarque|
|-|-|-|-|
|1|L'inclinaison ne dépasse jamais ±15° (clavier et manette ensemble)|✔|La Console affiche `BoardRig: max tilt observed = 15.00 degrees` en quittant Play.|
|2|La balle ne traverse pas les murs à pleine vitesse|✔|Joué à 30 et à 144 images par seconde (`FrameRateTester`, touches 1 et 2).|
|3|Retour au dernier checkpoint, pas au premier|✔|Joué au niveau 3, qui a deux checkpoints.|
|4|Niveaux dans l'ordre, écran de fin au dernier|✔|Niveau 1, 2, 3 avec « Niveau suivant » ; le message de fin apparaît au niveau 3.|
|5|Un seul `GameManager` après 1, 2, 3, 1|✔|Un seul objet dans `DontDestroyOnLoad`.|
|6|La pause fige la balle et le chrono|✔|Échap, Reprendre, Recommencer et Quitter répondent.|
|7|Le meilleur temps ne change que s'il est plus court, et il est conservé après un redémarrage|✔|Vérifié en arrêtant puis en relançant Play.|
|9|Un champ vide produit une erreur claire (échec bruyant)|✔|Champ **Tilt Input** de `BoardRig` vidé : une erreur explicite apparaît dans la Console.|

\---

## Bogues connus et limites

Aucun bogue bloquant n'a été trouvé pendant les tests. Limites connues :

* `MazeBuilder` est long (environ 600 lignes) et fait plusieurs travaux (génération du labyrinthe, murs, balle, caméra, glace). Il devrait être découpé en plusieurs scripts.
* Les tests automatiques ont été retirés : les règles en C# pur sont testables, mais aucun test automatique n'est fourni.
* Les scènes `Niveaux`, `SampleScene` et `Sandbox\_B` sont des restes de travail : elles ne font pas partie du build et n'influencent pas le jeu.
* Le jeu a été testé sous Windows dans l'éditeur Unity ; aucun build exécutable n'est fourni dans le dépôt.

\---

## Crédits

* Moteur : Unity 6, packages Input System et TextMesh Pro.
* Image de fond du menu : créée pour ce projet avec l'aide de Claude (Anthropic).


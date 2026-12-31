# 🍳 Kitchen Chaos

A fast-paced single-player cooking game made in Unity 6. Orders come in, you chop, fry, plate and deliver. Get as many recipes out as you can before the clock runs out.

![Gameplay: making and delivering a MEGABurger](docs/images/gameplay.gif)

<sub>Clip plays at 2x speed.</sub>

## Screenshots

| Main menu | Chopping |
|---|---|
| ![Main menu](docs/images/mainmenu.png) | ![Chopping a tomato](docs/images/cutting.png) |

| Delivery | Patty about to burn |
|---|---|
| ![Successful delivery](docs/images/delivery.png) | ![Burn warning on the stove](docs/images/burnwarning.png) |

## How to play

1. Read the order list in the top left.
2. Take ingredients from the containers. Chop vegetables and cheese on a cutting board.
3. Fry patties on a stove. Take them off in time, or they burn.
4. Collect everything on a plate, then bring it to the delivery counter (the one with the moving arrow).

A round lasts two minutes. Unwanted items go in the trash.

| Action | Keyboard | Gamepad |
|---|---|---|
| Move | W A S D | Left stick |
| Interact: pick up, drop, deliver | E | A |
| Alternate: chop | F | X |
| Pause | Escape | Start |

All keyboard bindings and the gamepad buttons can be changed in **Pause > Options**. Bindings and volume are saved.

## Recipes

| Recipe | Ingredients |
|---|---|
| Burger | Bread, cooked patty |
| Cheeseburger | Bread, cooked patty, cheese slices |
| Salad | Cabbage slices, tomato slices |
| MEGABurger | Bread, cooked patty, cheese, cabbage and tomato slices |

## Run it from source

1. Clone the repository.
2. Open the folder in Unity Hub with **Unity 6000.3.11f1**.
3. Open `Assets/Scenes/MainMenuScene.unity` and press Play.

To make a build, use **File > Build Profiles > Windows > Build**. The scene list is already set up.

## Project structure

```
Assets/
├── Scenes/                 MainMenuScene, GameScene, LoadingScene
└── _Assets/
    ├── Scripts/            Gameplay and UI code
    ├── Prefabs/            Counters and kitchen objects
    ├── PrefabsVisuals/     Meshes and visuals used by the prefabs
    ├── Scriptable Objects/ Ingredients, cutting, frying and burning recipes, orders
    ├── Shaders/            Delivery counter arrow
    └── Sounds/             Music and sound effects
```

Every counter extends `BaseCounter`. Ingredients and recipes are ScriptableObjects, so a new order only needs a `RecipeSO` asset added to `_RecipeList`.

**Built with:** Unity 6, URP, C#, Input System, Cinemachine, TextMeshPro

## Credits

Developed by **Harsh Kumar Gupta**, following the [Kitchen Chaos course](https://youtu.be/AmGSEH7QcDg) by [Code Monkey](https://unitycodemonkey.com/kitchenchaoscourse.php). Models, textures, music and sound effects come from the course assets.

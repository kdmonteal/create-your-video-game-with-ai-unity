# Create Your Video Game with AI in Unity · Exercise project

Unity project that goes with the book **"Create Your Video Game with AI in Unity: 50 Hands-On Exercises"** by Kelly Daniella Marín.

Here you'll find the book's scripts ready to play: each exercise with code has its own scene, which you play by pressing Play and which tells you on screen what to do and what to watch.

🌐 Author's website: [https://www.kdmonteal.studio](https://www.kdmonteal.studio)

---

## What you need

- **Unity 6** (the project was created with version 6000.3). Install it from Unity Hub. If you have another version of Unity 6, Unity Hub will ask whether you want to open the project with it: accept.
- About 2 GB of free space. The first time, Unity takes several minutes to import the project.

## How to download it

**Easy option (no Git):**

1. At the top of this page, press the green **Code** button and choose **Download ZIP**.
2. Unzip the file into a folder that's easy to find, for example `Documents/Unity`.

**With Git:**

```
git clone https://github.com/kdmonteal/create-your-video-game-with-ai-unity.git
```

## How to open it

1. Open **Unity Hub** and press **Add › Add project from disk**.
2. Choose the folder you unzipped (the one that contains `Assets`, `Packages` and `ProjectSettings`).
3. Click the project to open it and wait for it to finish importing.

## How to use it

When the project opens, the **Book exercises** window appears. If you don't see it, open it from the **Book › Book exercises** menu (or with `Cmd/Ctrl + Shift + E`).

1. Choose the book's part in the tabs at the top.
2. Find the exercise and press **▶ Play**. Its scene opens and Play mode starts.
3. Look at the **Game** view: the panel at the top tells you what to do and what to watch. The messages the code writes to the Console also appear at the bottom, on the same screen.
4. Press **Script** to open the exercise's code and compare it with the book.
5. To stop the game, press the ▶ button at the top of the editor again.

Shortcuts inside each scene: **R** restarts the scene and **H** hides or shows the panel.

> **Tip:** in the Game view, choose a portrait resolution (for example, *1080x1920 Portrait*) to see the game as it looks on a phone.

## What's in each folder

```
Assets/CreateYourVideoGame/
├── Exercises/
│   ├── Part1/   Ex02_SpinningSquare, Ex05_MinimalCSharp, Ex10_CatchTheFruit…
│   ├── Part2/   Ex11 to Ex20: touch, physics, score, time, lives…
│   ├── Part3/   Ex24 to Ex29: animation, juice, particles, audio, UI
│   ├── Part4/   Ex34 to Ex38: levels, menus, saving, shop, achievements
│   └── Part5/   Ex41 to Ex45: optimization, ads and analytics
└── Common/
    ├── Sprites/  Voxel sprites used in the scenes
    ├── Scripts/  Instructions panel and demo buttons
    └── Editor/   The "Book exercises" window and the scene builder
```

Each exercise folder contains **the scripts exactly as they appear in the book** and its scene (`ExXX.unity`). The scripts that start with `Demo` and the `ExercisePanel` are not part of the book: they only add buttons and instructions so you can try each exercise.

### Exercises without a scene

Some exercises aren't done with code but in the editor, with your AI assistant or outside Unity (for example, 1, 3, 21 or 47). The **Book exercises** window tells you where each one is done.

### Ads (exercises 43 and 44)

The `AdManager` and `AdPacing` scripts need the Google Mobile Ads SDK. So the project compiles without it, they are disabled. When you install the SDK following exercise 43, add the `ADMOB` symbol in *Project Settings › Player › Scripting Define Symbols*. The ad unit IDs in the code are Google's public **test** IDs: replace them with your own only when you publish.

## If something doesn't work

- **Red errors the first time you open it:** wait for Unity to finish importing and resolving packages. If they persist, close and reopen the project.
- **Touch doesn't respond:** the project uses the new **Input System**. Check that *Project Settings › Player › Active Input Handling* says *Input System Package (New)* or *Both*.
- **I broke a scene:** use **Book › Maintenance › Rebuild scenes** to create them again.
- **I want to start over with saving (exercises 36 to 38):** in the exercise 36 scene, press *Delete save*.

## License

- **Code** (`.cs` files): MIT license. Use it, change it and make the most of it in your own games.
- **Voxel sprites** (`Assets/CreateYourVideoGame/Common/Sprites`): © kdmonteal.studio. You can use them to practice with the book; to use them in a published game, write to me.

---

Made with care for my students and readers. If you create something with this project, share it on Instagram or YouTube with **@kdmonteal.studio**.

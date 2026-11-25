// List of the book's 50 exercises, with the folder of their scene (if they have one)
// and the instructions that appear on screen while you play.
public class Exercise
{
    public int number;
    public string title, folder, instructions, scripts;
    public Exercise(int n, string t, string f, string i, string s)
    { number = n; title = t; folder = f; instructions = i; scripts = s; }
    public bool HasScene => !string.IsNullOrEmpty(folder);
    public int Part => (number - 1) / 10 + 1;
}

public static class ExerciseCatalog
{
    public const string Root = "Assets/CreateYourVideoGame";

    public static readonly string[] Parts =
    {
        "Part 1 · Your AI Studio", "Part 2 · Mechanics That Feel Good",
        "Part 3 · Art, Sound and Juice", "Part 4 · Your Complete Game", "Part 5 · Publish and Monetize"
    };

    public static readonly Exercise[] All =
    {
        new Exercise(1, "Install Unity and create your first project", "", "Done in Unity Hub: install Unity 6 and create a 2D project.", ""),
        new Exercise(2, "Your first prompt: a spinning square", "Part1/Ex02_SpinningSquare", "Press Play: the square spins on its own. While the game runs, select \"Square\" in the Hierarchy and change Speed in the Inspector. Try a negative number too.", "Spinner.cs"),
        new Exercise(3, "Explore the editor like a pro", "", "Done by exploring the editor: Scene, Game, Hierarchy, Project, Inspector and Console.", ""),
        new Exercise(4, "GameObjects and components", "Part1/Ex04_GameObjectsAndComponents", "The fruit has a Rigidbody 2D: gravity makes it fall and its Circle Collider 2D stops it on the floor. Select it and check its components in the Inspector. Uncheck the Rigidbody 2D and press Play again: it no longer falls.", ""),
        new Exercise(5, "Minimal C# so you don't depend on AI", "Part1/Ex05_MinimalCSharp", "Press Space: each time it adds 10 points and writes them to the Console. At 50, the arepa turns green and the counter stops.", "Counter.cs"),
        new Exercise(6, "Read and understand the code the AI gives you", "", "Practice with any script in this project (for example, the one from exercise 5).", ""),
        new Exercise(7, "Debug with AI", "", "Practice with the errors that show up in your Console.", ""),
        new Exercise(8, "The perfect prompt for Unity", "", "Done in your AI assistant.", ""),
        new Exercise(9, "Prefabs that create themselves", "Part1/Ex09_SelfSpawningPrefabs", "The spawner creates a fruit every second at a random position. The ones that fall off the bottom destroy themselves: watch them appear and disappear in the Hierarchy.", "FruitSpawner.cs, FruitBounds.cs"),
        new Exercise(10, "Mini challenge: catch the fruit", "Part1/Ex10_CatchTheFruit", "Hold down the click (or your finger) and move sideways: the basket follows the pointer. Each fruit you catch adds a point in the Console.", "Basket.cs (and FruitSpawner.cs)"),
        new Exercise(11, "Move a character with your finger", "Part2/Ex11_MoveWithYourFinger", "Drag anywhere on the screen: the basket moves as much as your finger, without jumping to where you touch. Compare it with the basket from exercise 10.", "RelativeDrag.cs"),
        new Exercise(12, "Swipe and throw", "Part2/Ex12_SwipeAndThrow", "Swipe up quickly and let go to throw the puck at the targets. A short tap doesn't throw it. Press R to try again.", "Launcher.cs"),
        new Exercise(13, "2D physics without fear", "Part2/Ex13_Physics2D", "Tap the screen or press Space to jump. Every jump has the same height because the script resets the vertical velocity before each jump.", "Jump.cs"),
        new Exercise(14, "Collisions and triggers", "Part2/Ex14_CollisionsAndTriggers", "Tap to throw the ball up. When it lands, the Console shows the force of the impact and warns you if it was a hard hit. When it passes through the apple (a trigger) another message appears.", "Impact.cs (and Jump.cs)"),
        new Exercise(15, "Score system", "Part2/Ex15_ScoreSystem", "Tap the screen or press Space to add 10 points. The text updates by itself because it listens to ScoreManager's OnChanged event.", "ScoreManager.cs, ScoreText.cs"),
        new Exercise(16, "Timer and countdown", "Part2/Ex16_TimerAndCountdown", "First a 3-second countdown and then the match timer (20 seconds). When it reaches zero the OnFinished event fires. Change Match Duration in the Inspector.", "GameTimer.cs"),
        new Exercise(17, "Flip at just the right moment", "Part2/Ex17_FlipAtTheRightMoment", "The arepa cooks: it goes from raw to golden and then burns. Tap the screen or press Space to flip it at just the right moment (at 3 seconds). The rating appears in the Console.", "ArepaCooking.cs"),
        new Exercise(18, "Obstacle spawner", "Part2/Ex18_ObstacleSpawner", "Three fruits fall with different weights (70, 25 and 5): the golden one almost never appears and there are never more than three identical ones in a row. Over time they fall faster, following the Interval Over Time curve.", "WeightedSpawner.cs"),
        new Exercise(19, "Lives and game over", "Part2/Ex19_LivesAndGameOver", "Use the buttons to go through the states: start, lose lives, pause and resume. With 0 lives you reach Game Over. Watch timeScale: it is 0 while paused.", "GameManager.cs"),
        new Exercise(20, "Mini challenge: sort by color", "Part2/Ex20_SortByColor", "Drag each fruit to its crate: apples to the red one, bananas to the yellow one and watermelons to the green one. If you get it wrong, the fruit goes back to its place. Each correct one adds a point.", "DraggableFruit.cs, Crate.cs"),
        new Exercise(21, "Define the visual style with AI", "", "Done with your AI assistant and a style guide.", ""),
        new Exercise(22, "AI-generated sprites and how to clean them up", "", "Done with an image AI and an image editor.", ""),
        new Exercise(23, "AI 3D models for your game", "", "Done with a 3D model AI and Blender.", ""),
        new Exercise(24, "2D animation", "Part3/Ex24_Animation2D", "Tap the screen or press Space to play the flip. With the arepa selected, open Window > Animation > Animator to see the states and the \"Flip\" trigger.", "ArepaAnimator.cs"),
        new Exercise(25, "Juice: squash and stretch", "Part3/Ex25_SquashAndStretch", "Tap the screen or press Space: the arepa squashes and stretches. Change Intensity and Duration in the Inspector, or edit the Shape curve, and compare how it feels.", "Bounce.cs"),
        new Exercise(26, "Particles that celebrate", "Part3/Ex26_Particles", "Tap the screen or press Space to launch sparks. Each burst is a prefab that destroys itself when it finishes (Stop Action = Destroy): watch it in the Hierarchy.", "Effects.cs"),
        new Exercise(27, "Camera shake and slow motion", "Part3/Ex27_ShakeAndSlowMotion", "Compare the two buttons. The perfect hit adds a very short pause (hit stop) before the shake: that pause is what makes a hit feel strong.", "ImpactFX.cs"),
        new Exercise(28, "Music and sound effects", "Part3/Ex28_MusicAndSoundEffects", "The button plays a sound effect with a slightly different pitch each time. For the music and effects volumes, create an Audio Mixer as in exercise 28 and assign it in AudioManager.", "AudioManager.cs"),
        new Exercise(29, "Fonts and UI that looks professional", "Part3/Ex29_SafeArea", "The blue panel fits the safe area. Open Window > General > Device Simulator, choose a phone with a notch and rotate it: the panel avoids the camera and the rounded corners.", "SafeAreaFitter.cs"),
        new Exercise(30, "Mini challenge: polish your mini game", "", "Apply the juice from exercises 24 to 29 to your own mini game.", ""),
        new Exercise(31, "One-page design document with AI", "", "Done with your AI assistant.", ""),
        new Exercise(32, "Prototype the core loop in one hour", "", "Use the scenes from exercises 10, 17 or 20 as a base.", ""),
        new Exercise(33, "Difficulty curve", "", "Done in a spreadsheet.", ""),
        new Exercise(34, "Levels with ScriptableObjects", "Part4/Ex34_LevelsWithScriptableObjects", "Each level is a file (ScriptableObject) in this exercise's Levels folder. Advance to the next level and watch the data change. Select a level in the Project window to edit it.", "LevelData.cs, LevelManager.cs"),
        new Exercise(35, "Main menu and pause", "Part4/Ex35_MenuAndPause", "Press Play: the screen fades to black, loads the Game scene and fades back in. Navigation survives the scene change: find it in the Hierarchy under DontDestroyOnLoad.", "Navigation.cs"),
        new Exercise(36, "Save progress", "Part4/Ex36_SaveProgress", "Change the coins or the high score, press Save and exit Play mode. When you press Play again, the data is still there: it is read from the save.json file.", "SaveManager.cs"),
        new Exercise(37, "Coins and a simple shop", "Part4/Ex37_CoinsAndShop", "Get coins with the test cheat, buy arepas and equip them: the color changes. Purchases are saved, so they are still there the next time you press Play.", "Shop.cs, ShopItem.cs"),
        new Exercise(38, "Achievements and high scores", "Part4/Ex38_AchievementsAndHighScores", "Press \"Perfect arepa\" three times in a row to unlock the first achievement. A failed arepa resets the streak. Each achievement unlocks only once and stays saved.", "AchievementManager.cs"),
        new Exercise(39, "Playtesting with AI as an analyst", "", "Done with people who test your game.", ""),
        new Exercise(40, "Your complete game", "", "Put the pieces from exercises 31 to 39 together in your game.", ""),
        new Exercise(41, "Optimize for mobile", "Part5/Ex41_OptimizeWithPool", "The fruits are not destroyed: when they leave the screen they go back to the pool and are reused. Notice that the total number of fruits created stops growing.", "PooledSpawner.cs, PooledFruit.cs"),
        new Exercise(42, "Build for Android", "", "Done in File > Build Profiles with your Android phone connected.", ""),
        new Exercise(43, "Ads with AdMob", "", "Needs the AdMob SDK: the scripts are in Part5/Ex43_44_Ads.", ""),
        new Exercise(44, "Ads without ruining the experience", "", "See Part5/Ex43_44_Ads (AdPacing.cs).", ""),
        new Exercise(45, "Basic analytics", "Part5/Ex45_Analytics", "Each button sends an analytics event. In the editor the events are written to the Console; on the phone they would go to the service you choose.", "AnalyticsEvents.cs"),
        new Exercise(46, "Icon and screenshots with AI", "", "Done with an image AI.", ""),
        new Exercise(47, "A Play Store listing that converts", "", "Done in Google Play Console.", ""),
        new Exercise(48, "Privacy policy and rating", "", "Done outside Unity.", ""),
        new Exercise(49, "Closed test and launch", "", "Done in Google Play Console.", ""),
        new Exercise(50, "After launch", "", "Start your second game with the scripts in this project.", ""),
    };

    // Path of the exercise's main scene
    public static string Scene(Exercise e)
    {
        if (!e.HasScene) return null;
        string name = e.number == 35 ? "Menu" : $"Ex{e.number:00}";
        return $"{Root}/Exercises/{e.folder}/{name}.unity";
    }
}

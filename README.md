# FFX-2: New Dawn
A [Fahrenheit](https://github.com/fahrenheit-crew/fahrenheit) based, gameplay overhaul mod for FFX-2.

# Features

- Turn Based battle system, with a large rework of the MP system.
- Battle UI changes: Commands that have their recovery time reduced, or consume HP instead of MP are highlighted in a different colour.
  
  Some enemies have an Overdrive style gauge to telegraph when their big moves are incoming.
- Dressphere Overhaul: stats and ability changes, plus 2 new dresspheres, with the possibility of a 3rd.
- Monster Overhaul: Monsters and bosses have altered stats and some have changes to their AI.
- Items, Garment Grids, Accessories and auto-abilities have also been reworked.
- Damage formula rework: the magnitude of Stat up/down status effects have been reduced.
- QoL fixes: easier access to the Ruin Depths in the Chocobo Ranch and Level 5 Experiment boss.

# Prerequisites

Download and install [Fahrenheit](https://github.com/fahrenheit-crew/fahrenheit).

Download the [VBF Browser](https://www.nexusmods.com/finalfantasy12/mods/3) as you will need to extract your own game files for patching.

Download and install the [FFX-2 Turn Based](https://github.com/jmcx532/FFX-2-TurnBased) mod.

# Installation - from a release

This mod requires some data files to be patched to function correctly.

1. Download a release zip from the 'Releases' page. In Fahrenheit's mod manager, under 'Mods', select 'Install Mod' and select the mod .zip you just downloaded.
2. Navigate to `YOUR_STEAM_LIBRARY\FINAL FANTASY FFX&FFX-2 HD Remaster\fahrenheit\mods\NewDawn\Required File Patches\`.
3. Using the [VBF Browser](https://www.nexusmods.com/finalfantasy12/mods/3),  extract the `ffx_ps2` folder from `YOUR_STEAM_LIBRARY\FINAL FANTASY FFX&FFX-2 HD Remaster\data\FFX2_Data.vbf`, and place it into `PlaceYourFilesHere`.
4. Run `PatchFiles.bat` which will patch your files and will create the required `efl` folder inside the mod's main `NewDawn` folder alongside the mod's DLL, manifest etc.
5. You should now be able to launch the game and play! If you have confirmed the mod is working, it is recommended to delete the `Required File Patches` folder to free up disk space.

# Installation - building from source

# Installation when building from source

This mod requires some data files to be patched to function correctly.

1. Clone this repository.
2. Download the [VBF Browser](https://www.nexusmods.com/finalfantasy12/mods/3) and extract the `ffx_ps2` folder from `YOUR_STEAM_LIBRARY\FINAL FANTASY FFX&FFX-2 HD Remaster\data\FFX2_Data.vbf` to a location of your choosing. 
3. Copy the extracted `ffx_ps2` folder into `Required File Patches\PlaceYourFilesHere`
4. Now run `PatchFiles.bat` which will apply the patches to your files. This should have created an `efl` folder containing the patched game files inside the `NewDawn` folder, alongside the project and solution files.
6. You can now open the solution and build it. You can copy the build result to `YOUR_STEAM_LIBRARY\FINAL FANTASY FFX&FFX-2 HD Remaster\fahrenheit\mods\NewDaen` 

# Credits
[Fahrenheit](https://github.com/fahrenheit-crew/fahrenheit) - The Fahrenheit crew

[VBF Browser](https://www.nexusmods.com/finalfantasy12/mods/3) - Vaan, Topher and FFGriever

[xDelta3](https://github.com/jmacd/xdelta-gpl) - Joshua MacDonald


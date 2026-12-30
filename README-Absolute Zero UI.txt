ABSOLUTE ZERO UI 1.0
====================
The new BlackICE menu and screens, as a mod of its own, on top of BlackICE 16.0.3 and Black Ice: Absolute Zero 1.0.
It was called "Black'd Ice UI" up to version 1.6.
It changes no file of BlackICE or Absolute Zero. Everything it needs is in the "Absolute Zero UI" folder.

INSTALL
1. Have BlackICE 16.0.3 and Absolute Zero installed as usual.
2. If you had Black'd Ice UI, delete   tfh\mod\BlackdIceUI\   and   tfh\mod\BlackdIce UI.mod   (or BlackdIceUI.mod).
   Unpack this zip into   Hearts of Iron 3\tfh\mod
   You should then have   tfh\mod\Absolute Zero UI.mod   and   tfh\mod\Absolute Zero UI\
3. Start the OpenHOI3 launcher that came with BlackICE 16.0.3.
   Tick "Black Ice: Absolute Zero" and "Absolute Zero UI". BlackICE is ticked by itself. Press Play.
   Leave "Play on the launcher's own engine, even where a mod names another" UNTICKED.
The first start takes longer, because the game prepares the map.

HOW IT PICKS THE RIGHT ENGINE
The new screens need the engine in Absolute Zero UI\engine; the ones of BlackICE and Absolute Zero can't show them. All three have the
same version name, openhoi3-1.1.2, and the launcher takes the first one in its list. That is this mod's, because of the name
"Absolute Zero UI.mod": don't rename that file.
With the "launcher's own engine" box ticked it takes BlackICE's engine instead, and you get a broken mix of old and new screens.
Right engine: big stencil letters, a BICE tab at the top. Wrong engine: tabs with F1 to F6 in front and a gold W button.

MULTIPLAYER
Because the version name is the same, the game may not notice that another player has a different engine.
Everyone in a game should use the same mods with the same boxes ticked.

WHEN YOU UPDATE ABSOLUTE ZERO
Delete only   Absolute Zero\   and   Absolute Zero.mod.   Keep   Absolute Zero UI\   and   Absolute Zero UI.mod.

PLAYING WITHOUT IT
Untick "Absolute Zero UI" in the launcher. Absolute Zero alone is exactly as before.

SAVED GAMES
With the UI on, the game keeps its saves and settings in a folder of their own:
   Documents\Paradox Interactive\Hearts of Iron III\BlackICE 16.0.3_BlackdIce_BlackdIceUI
It is the same folder as with Black'd Ice UI, so your settings and saves are still there.
Saves from your normal game are in the folder without "_BlackdIceUI". Copy, don't move, a save over if you want to try it.

REMOVE
Delete tfh\mod\Absolute Zero UI and tfh\mod\Absolute Zero UI.mod.

NEW IN 1.6 (needs Black'd Ice 6.36 for the popup texts)
- Intelligence screen: Their state has the same height for every country, eight productions at 1440 lines with UI Scale 75%; Research fills the rest and scrolls.
- Combat width is shown as a whole number, without decimals, in the battle window and the unit panel.
- A general whose division is surrounded and destroyed now dies 70% of the time instead of always; otherwise they survive and can take another command.
- A popup that pauses the game, and a log line, for each province where units of yours are encircled, and for each where you encircle enemy units, with how many. Ports make no difference.
- The general and encirclement popups have OK and Go to buttons side by side; Go to moves the map to the province. The general popups name the battle.
- A third button at the top right of a report popup closes every popup in the pile at once. Events, which need an answer, and popups set aside by themselves stay.

FROM ABSOLUTE ZERO, IN THE NEW LOOK
- Industry II page, and the four doctrine pages laid out for Absolute Zero's own technologies
- Naval base, air base and industry buttons on the production screen
- Building levels up to 20
- Heavy Armor Practical and Industry Practical in their sections of the Skills page, with their own icons (new in 1.2)
- Absolute Zero's keys: 1 to 0 for map modes, Page Up and Page Down for speed

WHERE IT COMES FROM
Screens and art: BlackICE pull request 43 (github.com/oumajgad/BlackICE/pull/43).
Engine: OpenHOI3 pull request 23, commit cc097813 (github.com/Dsafe1/OpenHOI3/pull/23), plus Absolute Zero UI\engine\source\black-dice.patch.
Both by cutegirlsenjoyer and both unfinished when this was made (26 December 2026). This is not an official OpenHOI3 or BlackICE release.
OpenHOI3 is under the GPL version 3; the text is in Absolute Zero UI\engine\source, the other licences in engine\OpenHOI3_licences.

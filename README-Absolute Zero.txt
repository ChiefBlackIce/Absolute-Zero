Black Ice: Absolute Zero 1.0
A submod for BlackICE 16.0.4, with its own AI scripts and its own patched engine
By Chief

Needs: BlackICE 16.0.4, installed in Hearts of Iron 3/tfh/mod as "BlackICE 16.0.4". Everything else is in this download.

Install
1. Install BlackICE 16.0.4 with its own installer.
2. If you have an older version (6.36 or older), delete the BlackdIce folder and BlackdIce.mod in
   Hearts of Iron 3/tfh/mod/ first. Do the same with the older UI: the BlackdIceUI folder and "BlackdIce UI.mod".
3. Unzip this into Hearts of Iron 3/tfh/mod/, so that "Absolute Zero.mod" and the "Absolute Zero" folder sit next to
   "BlackICE 16.0.4". Don't rename them.
4. Open the OpenHOI3 launcher that comes with BlackICE, tick "Black Ice: Absolute Zero" and press Play.
   Leave "Play on the launcher's own engine, even where a mod names another" unticked.
   The first load is slow because the map is new. Start a new game: the starting armies and provinces changed.

The engine
The "Absolute Zero/engine" folder holds OpenHOI3 1.1.3 with our engine patches already in it. Nothing has to be copied anywhere.
It adds the gold marks for building levels 11 to 20, building and province names on the Espionage screen, a 70% chance
that a general dies with a surrounded and destroyed division, and popups when units are encircled.
- The launcher uses this engine by itself when the submod is ticked. If the "launcher's own engine" box is ticked, it uses
  BlackICE's engine: the submod still plays, but without those additions. No file of BlackICE is changed.
- Saves and settings are in the folder "Absolute Zero" in your Documents.
- In multiplayer every player must have the same version with the same boxes ticked. The engine has the same version name
  as BlackICE's (openhoi3-1.1.3), so the game may not notice a difference.
- Absolute Zero UI is not updated for this version yet. The Absolute Zero UI 1.0 download does not work with it.
This is a modified, unofficial build. OpenHOI3 is free software under the GNU GPL version 3. The licence and the changes
are in "Absolute Zero/engine/source". Original source: https://github.com/Dsafe1/OpenHOI3 (tag v1.1.3)

New in 6.36
- A general whose division is surrounded and destroyed now dies 70% of the time instead of always; otherwise they survive and can take another command.
- A popup that pauses the game, and a log line, for each province where units of yours are encircled, and for each where you encircle enemy units, with how many. Ports make no difference.
- The computer-played USA no longer has the second Great Depression modifier (60% less IC until December 7, 1941), so its industry grows before the war.
- The general and encirclement popups have OK and Go to buttons side by side; Go to moves the map to the province. The general popups name the battle.

New in 6.35
- Defines: transports cost 1 IC and escorts 2 IC a day again (Chief's values), to fit orders of one ship.
- Technologies: Pre-War (riveted) Armour Construction now needs steel production 1, industry tech 1 and steel electro welding 1 (Chief's edit).
- Starting techs: France, Italy, Japan, Poland, Czechoslovakia, Austria, Belgium, Denmark, Hungary and both Spains start with steel electro welding 1; Poland, Hungary and both Spains also with steel production 1.
- Unit names: every unit name or type that ended in Regiment, Battalion or Brigade (or a short form of them) now ends in Rgt., Bn. or Bde., and in Rgts., Bns. or Bdes. when it names several. Needs a new game.

New in 6.34
- Defines: common/defines.lua is now BlackICE 16.0.3's own, except 29 settings that keep Chief's values: spy detection,
  tech decay and cap, nuke unity impact, convoy size and path length, landing penalty, dig-in, supply lack, dissent,
  supply pool days, 12 brigades per division, leader impact, combat movement, officer losses, carrier duty limit,
  strategic bombing penalty, air combat bonuses, air ranks and combat tactics.
- BlackICE's corps, army and army group unit limits (4) are removed, so OpenHOI3's own limit of 5 applies.

New in 6.33
- The launcher now starts the submod on its own patched engine, so no .bat and no separate patch are needed.

New in 6.32
- Names: every brigade of Panzergrenadier-Division 'Kurmark', the division and its event title now have 'Kurmark' in quotes.

New in 6.31
- Names: "1. SS-Reiter Abteilung" and "2. SS-Reiter Abteilung"; 'Kurmark' is in quotes in the two Kurmark regiments.

New in 6.30
- Armies: brigades named after several units, such as "Schtz.-Rgt. 20/41", are now separate brigades with their own names. Artillery, support,
  engineers, anti-tank, anti-air and ordinary tank destroyers stay combined. Parts of one Soviet regiment (I., II.) also stay together.
- All other extra brigades that older versions had added are gone: the "(2)" and "(3)" copies and the copies without a name.
- Events and decisions that check for or remove brigades now name each separate regiment, so they work with the new armies.
- Division size techs (infantry, airborne, marine, mountain, mobile, armor, SS and Guards; increase and decrease) have one level and no unit effects.
- Replaces 6.29. Needs a new game.

New in 6.28
- New German motorized artillery regiments are now named "1. Artillerie-Regiment (Mot.)", "2. Artillerie-Regiment (Mot.)" and so on.

New in 6.27
- New German motorized artillery regiments are named "Artillerie-Regiment 1 (Mot.)", "Artillerie-Regiment 2 (Mot.)" and so on.

New in 6.26
- Every country starts with Normal Conscription (conscription_law_two). Military Service Length is back to Six Months Draft where it was missing. Needs a new game.

New in 6.25
- New motorized artillery regiments are named after the normal artillery, with "(Mot.)" added, instead of the medium one.
- Motorized artillery upgrades only to self-propelled artillery, and medium artillery no longer upgrades to it.

New in 6.24
- Motorized artillery (regular and SS) now has the stats, terrain modifiers, tech bonuses and gun levels of the normal
  artillery regiment, not the medium one. It keeps its motorized speed, costs 2 IC more, and the SS one takes 10 days longer.
- It also shows the normal artillery's pictures and gun names. Needs a new game.

New in 6.23
- The motorized artillery counters (regular and SS) no longer have the vertical line on the left.

New in 6.21
- Rocket and nuclear skills fade more slowly as you research. Each level of a rocket tech in the secret weapons folder slows
  the fading of Rocket Science by 5%, each early nuclear tech that of Nuclear Physics, and each bomb design, fuse and atom bomb tech that
  of Nuclear Bomb Making. At 20 levels a skill stops fading.

New in 6.20
- Country history files (history/countries) updated to Chief's own edited versions. Needs a new game.

New in 6.18
- 54 artillery brigades in the 1936 armored, motorized, semi-motorized, fast and western cavalry divisions are now
  motorized, so those divisions move faster. Needs a new game.

New in 6.17
- The patched engine is included, with its own start file.

New in 6.16
- Heavy assault guns are faster, and SS artillery, anti-tank and anti-air units move exactly as fast as the regular ones.
- Lend-lease armor, light armor recon and self-propelled heavy AA are faster too.

New in 6.15
- The Reoccupation of the Rhineland event changes infrastructure as in the original Black'd Ice, with BlackICE's resources.

New in 6.14
- Faster tanks, vehicles and headquarters: new base speeds and engine, motorization and armor tech gains for land units.
- Tanks and mechanized and motorized infantry are no longer slowed on plains, and infantry and medium artillery are
  slowed less there.
- The armor size techs no longer change speed.
- Armies already in a saved game may keep some old speeds, so a new game is best.

New in 6.13
- The medium artillery is now "Artillery Rgt. (Medium)", and the SS one "SS-Artillerie Rgt. (Mittel)", so techs no
  longer list it under the same name as the light artillery.
- Special Ops (Grand Battle Plan) listed the elite light infantry battalion twice; now once, with the same effect.

New in 6.12
- All minister and general photos are now in the download. "Copy my photos.bat" is gone, and no other mod folder is needed.

New in 6.11
- Made for BlackICE 16.0.3 and OpenHOI3 1.1.2.
- Fixed a script error that stopped three of BlackICE's daily calculations: the IC, research and supply figures shown
  to the player, the countdown of IC days spent on event units, and the record of which ministers are in office.

To remove it, delete "Absolute Zero.mod" and the "Absolute Zero" folder. Nothing in BlackICE is changed.

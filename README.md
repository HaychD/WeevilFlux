# WeevilFlux

Is a multitool (& last tool) created by myself for an online multiplayer virtual world MMO game called BinWeevils, before it unfortunately shutdown in January of 2021.

**DOES NOT WORK ON BWR (BIN WEEVILS REWRITTEN)**

# Objective

This multitool allowed players to do numerous of things. You first had to login to an existing account in order to use the rest of the tool as the functions can only work if that's the case. The next section didn't have much as development stopped, but the functions within it are still pretty cool. Near the end of Bin Weevils, yet another way to add yourself was found by my friend Jjs and myself. Bin Weevils used to handle buddy requests via packets sent to/from their SmartFoxServers. Luckily enough, the functionality still existed in Bin Weevils' code. So what we had to do in order to get this to work, was to send the buddy request packet to yourself, and then accept it via Bin Weevils' WebSocket servers. Other things you could do in this section is collect daily xp/mulch mushroom rewards & that's it.

The next section allowed players to enter a WeevilDef (what creates the weevil object) and able to preview it in the app size, or in full screen. This is where yet another amazing exploit that was found near Bin Weevils end. It allowed you to be able to apply ANY super antenna/leg without being a Bin Tycoon Member + not losing any amount of mulch. This was able to be done due to Bin Weevils having a command on their WebSocket servers which used to be used for their mobile apps. It allowed the players to change their weevil looks via the apps however, they never actually checked if there were any super antenna/legs or if the player was even a Bin Tycoon.

Next section allowed players to view their garden stats without having to actually be logged into the game. The games plant grown percentage checker etc was converted from AS to C# for this tool to be able to determine whether or not your plants were ready to be harvested. If so, there's a functionality in this section that goes through and harvests each plant for you, or uses the daily harvest all tool.

This final section was really a simple quickly put together one. It was a basic WeevilInfo tool except being able to also view the weevil object due to there being a built-in SWF viewer in which was created to call a function to view the weevil from the WeevilDef (made by my friend Jjs) just like in the second section of the multitool.

# Tool Sections

- Login
- MiscMenu
- DefMenu
- GardenMenu
- WInfoMenu

# Pros

- Has discord presence
- Can preview weevil defs
- Has full preview mode
- Its fun
- Get super antenna and legs without tycoon
- No loss of mulch
- Im just coming up with reasons at this point

# Cons

- Assets look weird but was cba to make it look pretty
- Its patched now considering game is gone
- Once again just coming up with reasons... it was a sick tool tbh

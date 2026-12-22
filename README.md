RetoAutoTips

Simple EXILED plugin for SCP: Secret Laboratory made by Reto Virtual.
Automatically broadcasts configurable server tips, reminders, and Discord links at the top of the screen during active rounds without interfering with HUD hints.

What it does

• Automatic Timed Broadcasts – Sends out custom tips every few minutes during the round.
• Sequential or Random Order – Choose whether tips play in order or get picked randomly.
• Fully Configurable – Edit the header, broadcast duration, interval, and tip messages directly in your EXILED config.

How to install

1. Grab RetoAutoTips.dll from the Releases tab.
2. Drop it into your EXILED/Plugins folder.
3. Restart your server.

Config

yaml
reto_auto_tips:
  is_enabled: true
  debug: false
  interval_seconds: 180
  broadcast_duration: 8
  random_order: false
  header: '<b><color=#FFFFFF>R</color><color=#E62E2D>V</color> <color=#FFD700>[ RETO VIRTUAL - TIP ]</color></b>'
  messages:
  - '<color=#CCCCCC>Want a custom nickname? Press</color> <b>ESC -> Settings -> Server</b> <color=#CCCCCC>to change it!</color>'
  - '<color=#CCCCCC>Join the Reto Virtual Discord community:</color> <color=#5865F2><b>https://discord.gg/MXEe79T7HY</b></color>'
  - '<color=#CCCCCC>Tip: You don''t need to hold your keycard in hand to open doors, lockers, or generators!</color>'
  - '<color=#CCCCCC>Found a bug or have a suggestion? Contact</color> <b>BillyDman</b> <color=#CCCCCC>on our Discord!</color>'
Använd koden med försiktighet.

Bugs / Suggestions

If something breaks or you have an idea for the plugin, hop into our Discord and ping BillyDman:
https://discord.gg/MXEe79T7HY

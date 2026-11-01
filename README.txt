ASCII Screensaver (Omarchy style) - for Windows 10 and 11
==========================================================

The words الله ﷻ and محمد ﷺ in block characters, each played in with one of 36 animations
(matrix rain, lightning, fireworks, decrypt...) and a new colour scheme every time.
No extra software needed: it uses the .NET that is built into Windows. About 50 KB.

INSTALL
  1. Copy this whole folder to the PC.
  2. Right-click install.cmd > Run as administrator.
     (Plain double-click also works, but then it won't appear in Windows' Screen saver list.)
  It starts after 1 minute 28 seconds without mouse or keyboard.

FILES
  AsciiSaver.scr    the screensaver
  screensaver.txt   the art: pieces separated by a line holding only %%
  settings.txt      which animations, colours, timing (see the comments inside)
  After installing, the copies in %LOCALAPPDATA%\AsciiSaver are the ones used; edit those to change it.

CHANGE THE WAIT TIME
  Windows' "Change screen saver" window (whole minutes), or:
  powershell -ExecutionPolicy Bypass -File install.ps1 -Seconds 300

REMOVE
  Right-click uninstall.cmd > Run as administrator.

NOTES
  - Like any screensaver, it doesn't start while a video, game or presentation keeps the screen awake.
  - Any key, click or mouse movement ends it. With several screens, the main one shows it and the others go black.
  - Problems are written to %TEMP%\AsciiSaver-error.log; each start and stop to %TEMP%\AsciiSaver-start.log.

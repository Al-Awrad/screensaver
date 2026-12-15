Windows screensavers | Allah and Muhammad
==========================================

Both screensavers display الله ﷻ and محمد ﷺ.

Noor uses Arabic font outlines, 37 effects, 8 palettes and 6 background
designs. It uses up to seven installed typefaces and falls back to Segoe UI.
Each display uses its own resolution. The layout adjusts for portrait,
standard and ultrawide screens. No particular physical monitor size is needed.

AsciiSaver is the original Omarchy-style block art saver with 36 enabled
animations. It uses the primary display and blanks secondary displays.

Install on Windows 10 or 11
---------------------------
Extract the entire ZIP. Double-click install.cmd to install both for the
current user. Windows runs one at a time. Noor starts after 88 idle seconds
by default. To include both in the Windows Screen Saver list, run install.cmd
as administrator. This also copies both .scr files to Windows System32.

To change the active saver or timeout, run from this folder in Command Prompt

    install.cmd -Select AsciiSaver -Seconds 300
    install.cmd -Select Noor -Seconds 88

Reinstalling preserves existing ASCII text and preferences. Edit
screensaver.txt and settings.txt in %LOCALAPPDATA%\AsciiSaver.
Noor installs to %LOCALAPPDATA%\Al-Awrad\Noor.

Preview
-------
Right-click either .scr and choose Test. Move the mouse or press a key
to exit full screen. For a windowed Noor preview, choose Configure and
use Left and Right to change scenes. Esc closes the preview.

Remove
------
Run uninstall.cmd to remove both. Use administrator privileges if installed
that way. ASCII text and preferences are kept. An unrelated active saver
is left selected.

Build Noor from source (optional, in Command Prompt)
---------------------------------------------------
%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe /unsafe /optimize /target:winexe /out:Noor.scr Noor.cs

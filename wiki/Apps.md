# Apps

EDX Days runs as an app as well as on the website. The app is the same game, working offline, in its own window. Every release has a build for each system: download from the **[latest release](https://github.com/Edx-X11/EDX-Days/releases/latest)**.

| System | Download |
|---|---|
| Windows 10 and 11 | `EDX-Days-<version>-windows-x64-setup.exe` (installer), `.msi`, or `-portable.zip` (no install) |
| Windows 7 and 8 | `EDX-Days-<version>-terminal-windows-7-x64.exe` (or `-x86` for 32-bit): the terminal edition |
| macOS (Intel and Apple Silicon) | `EDX-Days-<version>-macos-universal.dmg` |
| Linux, any distro | `.AppImage` (make it executable and run it) or `-linux-x86_64.tar.gz` |
| Debian, Ubuntu, Mint | `.deb` |
| Fedora, openSUSE | `.rpm` |
| Flatpak | `.flatpak`: `flatpak install --user <file>` |
| Snap | `.snap`: `sudo snap install --dangerous <file>` |
| Terminal (any system) | `-terminal-linux-x86_64`, `-terminal-macos-arm64`, `-terminal-macos-intel`, or `pip install` the wheel |

**First run**

- **Windows**: SmartScreen may say "Windows protected your PC" because the app isn't code-signed. Click **More info**, then **Run anyway**.
- **macOS**: the app isn't notarised by Apple. The first time, right-click it, choose **Open**, then **Open** again.
- **Linux**: the app needs WebKitGTK 4.1, which most desktops already have. The Flatpak and Snap bring their own.

Every file's SHA-256 is listed in `SHA256SUMS-apps.txt` on the release.

## How they're made

The desktop apps wrap the website with [Tauri](https://tauri.app/), using the system's own web view, so each one is only a few MB. The terminal editions are the Python game packed into one file. The Windows 7 build uses Python 3.8, the last version that runs there. When a new version reaches `main`, the **Apps** workflow builds them all and attaches them to the release, so nothing is done by hand.

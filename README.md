# WuMgr
## Overview
WuMgr (Update Manager for Windows) is a tool to manage updates of Microsoft products on the Windows operating system.
It uses the ["Windows Update Agent API"](https://docs.microsoft.com/en-us/windows/win32/wua_sdk/portal-client) to identify as well as download and install missing updates.
It allows the user fine control of updates on modern (Windows 10) operating system versions, comparable to what windows 7 and 8.1 offered.

<img width="1504" height="1122" alt="image" src="https://github.com/user-attachments/assets/03be2d2b-9a7e-4632-8bbb-a81165da9b54" />

<img width="1329" height="987" alt="image" src="https://github.com/user-attachments/assets/c834e431-682b-458c-b41c-1c11c716450c" />



## [1.2] - 2026-12-07
### Added
- Dark mode, automatic follows windows settings (in windows 10+). For when necessary a small toggle checkbox is there.
- Tooltips for all controls (English only for now)

### Fixed
- High DPI: the DpiAwareness setting added in 1.1 never worked.

### Changed
- Requires .NET Framework 4.8 (was 4.6.1 and was not getting great results at 4K 150%) - hence the extra zip for windows 7 to insall the certificate, in case they are airgapped. 


This tool is inspired by the [Windows Update Mini Tool (WUMT)](https://www.majorgeeks.com/files/details/windows_update_minitool.html), however in comparison to WUMT it is written in pure .NET instead of C/C++, and it is open source. 

Here are my official donation options:
* ETH: `0xBf08c3c47C5175015cEF4E32fB2315c9111F5305`
* LTC: `LTqXK1UEri1FCv7fNn9bcFhsrh78SaNdSM`
* BTC: `18tQgfoog4VyespgskpNiaNFMTdcm6j5Gd`

And if you preffer more legit payment methods, here is [my pateron page](https://www.patreon.com/DavidXanatos): https://www.patreon.com/DavidXanatos

Icons provided by: 
* Icons8-com (http://icons8.com/)

###
### IF THE SCRIPT REFUSES TO EXECUTE RUN THIS COMMAND AS ADMINISTRATOR:
### Set-ExecutionPolicy -ExecutionPolicy RemoteSigned
###
#region | prerequisits
Clear-Host
# check if script was run as administrator
if (-not ([Security.Principal.WindowsPrincipal] [Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole] "Administrator")) {
    Write-Output "Please run this script as administrator."
    exit
}
# check if zenon has been installed
$zenonSrc = "C:\Program Files\COPA-DATA\zenon Software Platform 12\Engineering\Zenrt32.exe"
if (-not ($zenonSrc)) {
    Write-Output "Please install the zenon software before running this script."
    exit
}
# get device type
$deviceType = 0
while (($deviceType -lt 1) -or ($deviceType -gt 3)) {
    $deviceType = Read-Host "What device are you installing on? (1 = HMI | 2 = Tablet | 3 = Other)"
}
#endregion
#region | data & information collection
# list components
Write-Output "Zenon Shortcut (Default)"
Write-Output "Optimate Fonts (Default)"
Write-Output "Adobe Reader X (Default)"
Write-Output "Jones Power Plan (Default)"
Write-Output "Desktop Background (Default)"
Write-Output "VNC Viewer (Optional) (Default)"
Write-Output "WinDirStat (Optional) (Default)"
Write-Output "Angry IP Scanner (Optional) (Default)"
Write-Output "Wireshark (Optional) (Default)"
#
# check what the user wants to install
$installAll = Read-Host "Install all default parts? (Y/N) (Default = Y)"
if ([string]::IsNullOrEmpty($installAll)) { $installAll = "Y" }
if ($installAll.ToUpper() -eq "N") {
    $zenonShort = Read-Host "Create Zenon Shortcut? (Y/N) (Default = Y)"
    $fontInstall = Read-Host "Install Fonts? (Y/N) (Default = Y)"
    $adobeInstall = Read-Host "Install Adobe Reader X? (Y/N) (Default = Y)"
    $powerPlan = Read-Host "Import Jones Power Plan? (Y/N) (Default = Y)"
    $vncInstall = Read-Host "Install VNC Viewer? (Y/N) (Default = Y) (Optional)"
    $windirInstall = Read-Host "Install WinDirStat? (Y/N) (Default = Y) (Optional)"
    $scannerInstall = Read-Host "Install Angry IP Scanner? (Y/N) (Default = Y) (Optional)"
    $wiresharkInstall = Read-Host "Install Wireshark? (Y/N) (Default = Y) (Optional)"
}
#
# check if any response is null
if ([string]::IsNullOrEmpty($zenonShort)) { $zenonShort = "Y" }
if ([string]::IsNullOrEmpty($fontInstall)) { $fontInstall = "Y" }
if ([string]::IsNullOrEmpty($adobeInstall)) { $adobeInstall = "Y" }
if ([string]::IsNullOrEmpty($powerPlan)) { $powerPlan = "Y" }
if ([string]::IsNullOrEmpty($vncInstall)) { $vncInstall = "Y" }
if ([string]::IsNullOrEmpty($windirInstall)) { $windirInstall = "Y" }
if ([string]::IsNullOrEmpty($scannerInstall)) { $scannerInstall = "Y" }
if ([string]::IsNullOrEmpty($wiresharkInstall)) { $wiresharkInstall = "Y" }
#
# list default installer names
if ($adobeInstall -eq "Y") { Write-Output "AdbeRdr1001_en_US.exe"}
if ($vncInstall -eq "Y") { Write-Output "UltraVNC_1_3_81_X64_Setup.exe"}
if ($windirInstall -eq "Y") { Write-Output "windirstat1_1_2_setup.exe" }
if ($scannerInstall -eq "Y") { Write-Output "ipscan-3.9.1-setup.exe" }
if ($wiresharkInstall -eq "Y") { Write-Output "Wireshark-4.2.6-x64.exe" }
#
# check if installers have been renamed
$check = Read-Host "Are any installers renamed from the above defaults? (Y/N) (Default = N)"
if ([string]::IsNullOrEmpty($check)) { $check = "N" }
if ($check -eq "Y") {
    if ($adobeInstall -eq "Y") { $adobeName = Read-Host "What is the name of the Adobe Reader X installer? (Enter 'N' if unchanged)" }
    if ($vncInstall -eq "Y") { $vncName = Read-Host "What is the name of the VNC Viewer installer? (Enter 'N' if unchanged)" }
    if ($windirInstall -eq "Y") { $windirName = Read-Host "What is the name of the WinDirStat installer? (Enter 'N' if unchanged)" }
    if ($scannerInstall -eq "Y") { $scannerName = Read-Host "What is the name of the Angry IP Scanner installer? (Enter 'N' if unchanged)" }
    if ($wiresharkInstall -eq "Y") { $wiresharkName = Read-Host "What is the name of the Wireshark installer? (Enter 'N' if unchanged)" }
}
#
# check if installer names are null or not renamed
if ([string]::IsNullOrEmpty($adobeName)) { $adobeName = "AdbeRdr1001_en_US.exe" }
elseif ($adobeName.ToUpper() -ne "N") { $adobeName = "AdbeRdr1001_en_US.exe" }
if ([string]::IsNullOrEmpty($vncName)) { $vncName = "UltraVNC_1_3_81_X64_Setup.exe" }
elseif ($vncName.ToUpper() -ne "N") { $vncName = "UltraVNC_1_3_81_X64_Setup.exe" }
if ([string]::IsNullOrEmpty($windirName)) { $windirName = "windirstat1_1_2_setup.exe" }
elseif ($windirName.ToUpper() -ne "N") { $windirName = "windirstat1_1_2_setup.exe" }
if ([string]::IsNullOrEmpty($scannerName)) { $scannerName = "ipscan-3.9.1-setup.exe" }
elseif ($scannerName.ToUpper() -ne "N") { $scannerName = "ipscan-3.9.1-setup.exe" }
if ([string]::IsNullOrEmpty($wiresharkName)) { $wiresharkName = "Wireshark-4.2.6-x64.exe" }
elseif ($wiresharkName.ToUpper() -ne "N") { $wiresharkName = "Wireshark-4.2.6-x64.exe" }
#
# check where files are located (removable drive, one location, or spread out)
$check = $false
while ($check -eq $false) {
    $whereFiles = Read-Host "Are all files on a removable USB drive? (Y/N) (Default = Y) (E = Exit)"
    if ([string]::IsNullOrEmpty($whereFiles)) { $whereFiles = "Y" }
    if ($whereFiles.ToUpper() -eq "E") { exit }
    elseif ($whereFiles.ToUpper() -eq "Y") {
        $listDrives = Get-Volume | Select-Object -Property DriveLetter, DriveType |
        Where-Object {$_.DriveLetter -ne $null -and $_.DriveType -eq "Removable"}
        if ($null -ne $listDrives) {
            if (Test-Path $listDrives[0].DriveLetter) {
                Write-Host "Removable media found."
                $usbDrive = $listDrives[0].DriveLetter
                $fontPath = $usbDrive
                $planPath = $usbDrive
                $adobePath = $usbDrive
                $vncPath = $usbDrive
                $bgPath = $usbDrive
                $windirPath = $usbDrive
                $scannerPath = $usbDrive
                $wiresharkPath = $usbDrive
                $check = $true
            }
        } else {
            Write-Warning -Message "Removable media not found."
        }
    } else {
        $whereFiles = Read-Host "Are all files located in one area? (Y/N) (Default = Y)"
        if ([string]::IsNullOrEmpty($whereFiles)) { $whereFiles = "Y" }
        if ($whereFiles.ToUpper() -eq "Y") {
            $whereFiles = $null
            $whereFiles = Read-Host "What is the path of the folder containing all install files?"
            if ($null -ne $whereFiles) {
                if (Test-Path $whereFiles) {
                    $fontPath = $whereFiles
                    $planPath = $whereFiles
                    $adobePath = $whereFiles
                    $vncPath = $whereFiles
                    $bgPath = $whereFiles
                    $windirPath = $whereFiles
                    $scannerPath = $whereFiles
                    $wiresharkPath = $whereFiles
                    $check = $true
                } else {
                    Write-Warning -Message "Please specify a valid path."
                }
            } else {
                Write-Warning -Message "Please specify a valid path."
            }
        } else {
            Write-Warning -Message "Please place all files in one folder."
        }
    }
}
#
# get username & check if correct
$username = $Env:UserName
$isUserRight = Read-Host "Is $username the correct user? (Y/N) (Default = Y)"
if ([string]::IsNullOrEmpty($isUserRight)) { $isUserRight = "Y" }
if ($isUserRight.ToUpper() -eq "Y") {
    Write-Output "Continuing Execution..."
} else {
    $username = Read-Host "What is the name of the user account folder? (C:\Users)"
}
#
# check wallpapers
if ($deviceType -ne 3) { # 3 = other
    if ($deviceType -eq 1) { # 1 = hmi
        $bgName = "logo_RA-JONES_hmi.png"
    } elseif ($deviceType -eq 2) { # 2 = tablet
        $bgName = "logo_RA-JONES_tablet.png"
    }
    Write-Output $bgName
    $backgrounds = Read-Host "Is the name of the background image correct? (Y/N) (Default = Y)"
    if ([string]::IsNullOrEmpty($backgrounds)) { $backgrounds = "Y" }
    if ($backgrounds.ToUpper() -ne "Y") {
        $bgName = Read-Host "What is the name of the background image? (HMI = 1920x1080 | Tablet = 1920x1200)"
    }
    $bgFullSrc = Get-ChildItem -Path $bgPath -Filter $bgName -Recurse -ErrorAction SilentlyContinue | Select-Object -ExpandProperty FullName
    $bgFinalPath = "C:\Users\$username\Pictures\background.png"
    Copy-Item -Path $bgFullSrc -Destination $bgFinalPath
}
#endregion
#region | install fonts
if ($fontInstall.ToUpper() -eq "Y") {
    Write-Output "Installing fonts. This may take a moment..."
    if (Test-Path $fontPath) {
        $fontList = Get-ChildItem -Path $fontPath -Recurse -Force -ErrorAction SilentlyContinue -File -Filter *.ttf
        if ($fontList) {
            $reg = "HKLM:\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Fonts"
            foreach ($font in $fontList) {
                $fontName = [System.IO.Path]::GetFileNameWithoutExtension($font)
                if (-not (Test-Path "C:\Windows\Fonts\$fontName.ttf")) {
                    Write-Output "Installing $fontName..."
                    Copy-Item $font.FullName -Destination ("C:\Windows\Fonts\$fontName.ttf")
                    New-Item -Path $reg -Name "$fontName (TrueType)" -Value $fontName -Force
                } else {
                    Write-Output "$fontName has already been installed."
                }
            }
        } else {
        Write-Warning -Message "Fonts not found. Install fonts manually or provide a valid file path."
        }
    } else {
        Write-Warning -Message "Fonts not found. Install fonts manually or provide a valid file path."
    }
}
#endregion
#region | change windows firewall settings (allow pings)
Write-Output "Configuring firewall rules..."
$rules = Get-NetFirewallRule
$icmpRules = $rules | Where-Object { $_.DisplayName -like "*Echo Request - ICMP*" }
$icmpRules | ForEach-Object {
    Write-Output $_.DisplayName
    Enable-NetFirewallRule -DisplayName $_.DisplayName | Out-Null
}
#endregion
#region | import power plan
if ($powerPlan.ToUpper() -eq "Y") {
    Write-Output "Importing custom power plan..."
    $planPath = Get-ChildItem -Path $planPath -Recurse -Force -ErrorAction SilentlyContinue -File -Filter *.pow
    if ($planPath.Count -ne 0) {
        $planPath = $planPath[0].FullName
        $planGuid = (powercfg /import $planPath) -replace ".*:\s+([a-fA-F0-9\-]+).*", '$1'
        powercfg /setactive $planGuid
    } else {
        Write-Warning -Message "Power plan Not Found."
    }
}
#endregion
#region | install applications (function)
function appInstall {param ($progInstall, $progInstallPath, $progPath, $progName, $description)
    if ($progInstall.ToUpper() -eq "Y") {
        if (-not (Test-Path $progInstallPath)) {
            Write-Output "Launching $description Installer. Follow the prompts on the installer window until it closes."
            $progFullPath = Get-ChildItem -Path $progPath -Filter $progName -Recurse -ErrorAction SilentlyContinue | Select-Object -ExpandProperty FullName
            Start-Process $progFullPath -Wait
        } else {
            Write-Warning -Message "$description is already installed. Continuing Execution..."
        }
    }
}
#endregion
#region | install applications (actions)
if ($adobeInstall -eq "Y") {$adobeInstallPath = "C:\Program Files (x86)\Adobe\Reader 10.0\Reader\AcroRd32.exe" }
if ($vncInstall -eq "Y") {$vncInstallPath = "C:\Program Files\uvnc bvba\UltraVNC\vncviewer.exe" }
if ($windirInstall -eq "Y") {$windirInstallPath = "C:\Program Files (x86)\WinDirStat\windirstat.exe" }
if ($scannerInstall -eq "Y") {$scannerInstallPath = "C:\Program Files\Angry IP Scanner\ipscan.exe" }
if ($wiresharkInstall -eq "Y") {$wiresharkInstallPath = "C:\Program Files\Wireshark\Wireshark.exe" }
#
# send to function
if ($adobeInstall -eq "Y") { appInstall $adobeInstall $adobeInstallPath $adobePath $adobeName "Adobe Reader" }
if ($vncInstall -eq "Y") { appInstall $vncInstall $vncInstallPath $vncPath $vncName "VNC Viewer" }
if ($windirInstall -eq "Y") { appInstall $windirInstall $windirInstallPath $windirPath $windirName "WinDirStat" }
if ($scannerInstall -eq "Y") { appInstall $scannerInstall $scannerInstallPath $scannerPath $scannerName "Angry IP Scanner" }
if ($wiresharkInstall -eq "Y") { appInstall $wiresharkInstall $wiresharkInstallPath $wiresharkPath $wiresharkName "Wireshark" }
#endregion
#region | create shortcuts (function)
function createShort { param($shortDst, $shortSrc)
    if (-not (Test-Path $shortDst -PathType leaf)) {
        $WshShell = New-Object -comObject ("WScript.Shell")
        $Shortcut = $WshShell.CreateShortcut($shortDst)
        $Shortcut.TargetPath = $shortSrc
        $Shortcut.Save()
        # check if shortcut was created
        if (Test-Path $shortDst -PathType leaf) {
            Write-Output "Shortcut Created Successfully."
        } else {
            Write-Warning -Message "SHORTCUT CREATION FAILED."
        }
    } else {
        Write-Warning -Message "Shortcut already exists. Continuing execution..."
    }
}
function pinTaskbar { param ( $ShortcutPath )
    $shell = New-Object -ComObject Shell.Application
    $folder = $shell.Namespace((Get-Item $ShortcutPath).DirectoryName)
    $item = $folder.ParseName((Get-Item $ShortcutPath).Name)
    $item.InvokeVerb("taskbarpin")
    Write-Output "Taskbar Updated"
}
#endregion
#region | create shortcuts (actions)
# clear destinations of junk
$taskbarPath = "C:\Users\$username\AppData\Roaming\Microsoft\Internet Explorer\Quick Launch\User Pinned\TaskBar"
$localDesktopPath = "C:\Users\$username\Desktop\"
$globalDesktopPath = "C:\Users\Public\Desktop"
$startupPath = "C:\Users\$username\AppData\Roaming\Microsoft\Windows\Start Menu\Programs\Startup"
Get-ChildItem -Path $taskbarPath -File | Where-Object { $_.Name -ne 'desktop.ini' } | Remove-Item
Get-ChildItem -Path $localDesktopPath -File | Where-Object { $_.Name -ne 'desktop.ini' } | Remove-Item
Get-ChildItem -Path $globalDesktopPath -File | Where-Object { $_.Name -ne 'desktop.ini' } | Remove-Item
Get-ChildItem -Path $startupPath -File | Where-Object { $_.Name -ne 'desktop.ini' } | Remove-Item
#
# create shortcuts
if ($zenonShort.ToUpper() -eq "Y") {
    $zenonDst = "C:\Users\$username\AppData\Roaming\Microsoft\Windows\Start Menu\Programs\Startup\Zenrt32.lnk"
    createShort $zenonDst $zenonSrc
}
createShort "C:\Users\$username\Desktop\Optimate.lnk" $zenonSrc
#
# taskbar configuration
$srcList = @(
    "C:\Windows\explorer.exe",
    "C:\Windows\System32\Taskmgr.exe",
    "C:\Windows\System32\cmd.exe"
    $zenonSrc
)
foreach ($item in $srcList) {
    $path = $taskbarPath + "\" +  [System.IO.Path]::GetFileNameWithoutExtension($item) + ".lnk"
    createShort $path $item
    pinTaskbar $path
}
Stop-Process -Name explorer -Force
Start-Process explorer
#endregion
#region | registry edit (functions)
function regedit_dword { param ( $path, $name, $value, $description)
    if (-not (Test-Path -Path $path)) { New-Item -Path $path -Force | Out-Null }
    if ($null -ne (Get-ItemProperty -Path $path -Name $name -ErrorAction SilentlyContinue)) {
        Write-Output "$description updated."
        Set-ItemProperty -Path $path -Name $name -Type DWORD -Value $value -Force | Out-Null
    } else {
        Write-Output "$description created."
        New-ItemProperty -Path $path -Name $name -PropertyType DWORD -Value $value | Out-Null
    }
}
function regedit_string { param ( $path, $name, $value, $description)
    if (-not (Test-Path -Path $path)) { New-Item -Path $path -Force | Out-Null }
    if ($null -ne (Get-ItemProperty -Path $path -Name $name -ErrorAction SilentlyContinue)) {
        Write-Output "$description updated."
        Set-ItemProperty -Path $path -Name $name -Type String -Value $value -Force
    } else {
        Write-Output "$description created."
        New-ItemProperty -Path $path -Name $name -PropertyType String -Value $value
    }
}
#endregion
#region | edit registry settings
# regedit(path, name, type, value, description)
if ($deviceType -ne 3) {
    Get-AppxPackage *WebExperience* | Remove-AppxPackage
    regedit_dword "HKCU:\SOFTWARE\Microsoft\Windows\CurrentVersion\Themes\Personalize" "AppsUseLightTheme" 0 "Dark Mode" # set dark mode because light mode is evil
    regedit_dword "HKCU:\SOFTWARE\Microsoft\Windows\CurrentVersion\Themes\Personalize" "SystemUsesLightTheme" 0 "Dark mode" # set dark mode because light mode is evil
    regedit_dword "HKCU:\SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\Explorer" "NoWinKeys" 1 "Windows Key" # disable windows key
    regedit_dword "HKCU:\SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\Explorer" "NoDriveTypeAutoRun" 255 "Disable Auto-Play" # disable auto-play for all devices
    regedit_dword "HKCU:\SOFTWARE\Microsoft\Windows\CurrentVersion\Search" "SearchboxTaskbarMode" 1 "Taskbar Search Icon" # set taskbar search to icon
    regedit_dword "HKCU:\SOFTWARE\Microsoft\Windows\CurrentVersion\ContentDeliveryManager" "RotatingLockScreenOverlayEnabled" 0 "Lock Screen Apps" # disable lock screen apps
    regedit_dword "HKCU:\SOFTWARE\Microsoft\Windows\CurrentVersion\ContentDeliveryManager" "RotatingLockScreenEnabled" 0 "Lock Screen Apps" # disable lock screen apps
    regedit_dword "HKCU:\SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\Accent" "AccentColor" 0xFF000000 "Accent Color" # set windows accent color
    regedit_dword "HKCU:\SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\Accent" "AccentColorMenu" 0xFF000000 "Accent Color Menu" # set windows accent color menu
    regedit_dword "HKCU:\SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\Accent" "StartColorMenu" 0xFF000000 "Start Color Menu" # set windows start color menu
    regedit_dword "HKCU:\SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\Advanced" "Hidden" 1 "Show Hidden Files" # make hidden files visible
    regedit_dword "HKCU:\SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\Advanced" "HideFileExt" 0 "Hide File Extensions" # make file extensions visible
    regedit_dword "HKCU:\SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\Advanced" "ShowCortanaButton" 0 "Hide Cortana Button" # hide cortana
    regedit_dword "HKCU:\SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\Advanced" "DontPrettyPath" 1 "Show Full File Path" # show full file path in explorer
    regedit_dword "HKCU:\SOFTWARE\Microsoft\Windows\CurrentVersion\PushNotifications" "ToastEnabled" 0 "Toast Notifications"
    regedit_dword "HKLM:\SOFTWARE\Microsoft\PolicyManager\default\LockDown\AllowEdgeSwipe" "value" 0 "Edge Swipe" # disable edge swipe
    regedit_dword "HKCU:\SOFTWARE\Policies\Microsoft\Windows\Explorer" "DisableNotificationCenter" 1 "Notification Center"
    regedit_dword "HKCU:\SOFTWARE\Microsoft\Windows\CurrentVersion\Authentication\LogonUI" "ShowTabletKeyboard" 1 "Disable On Screen Keyboard" # disable osk
    regedit_dword "HKCU:\Control Panel\Desktop" "TouchGestureSetting" 0 "Multi-Touch Gestures" # disable multi-touch gestures
    regedit_string "HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\PersonalizationCSP" "LockScreenImagePath" $bgFinalPath "Lock Screen" # same as above for lock screen
    regedit_string "HKCU:\Control Panel\Desktop" "wallpaper" $bgFinalPath "Background" # set background to rajones logo
    #
    # tablet specific registries
    if ($deviceType -eq 2) {
        regedit_dword "HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\AutoRotation" "Enable" 0 "Auto Rotation" # disable auto rotate
        regedit_dword "HKCU:\SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\Advanced" "TaskbarAl" 0 "Taskbar Left Align" # send taskbar back to where it should be
        regedit_dword "HKCU:\SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\Advanced" "TaskbarMn" 0 "Remove Taskbar Chat Icon" # destroy chat icon
        Write-Output "Tablet specific registry modification completed. Continuing..."
    }
    #
    # disable all startup apps that don't match the whitelist
    $blacklist = @(
        "PSPath",
        "PSParentPath",
        "PSChildName",
        "PSDrive",
        "PSProvider"
    )
    $whitelist = @(
        "COPA-DATA MQTTClientSystray",
        "COPA-DATA SysService",
        "SecurityHealth",
        "Zenrt32.lnk",
        "CodeMeter Control Center.lnk",
        "TcSysUI",
        "BacklightApp"
    )
    $registries = @(
        "HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run",
        "HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run32",
        "HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\StartupFolder",
        "HKCU:\SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run",
        "HKCU:\SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run32",
        "HKCU:\SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\StartupFolder"
    )
    foreach ($registry in $registries) {
        if (-not (Test-Path -Path $registry)) { New-Item -Path $registry -Force | Out-Null }
        if ($null -ne (Test-Path $registry)) {
            $keys = Get-ItemProperty -Path $registry
            foreach ($key in $keys.PSObject.Properties.Name) {
                if ($key -notin $blacklist) {
                    if ($key -in $whitelist) {
                        Set-ItemProperty -Path $registry -Name $key -Type Binary -Value 0x02 -Force | Out-Null
                    } else {
                        Set-ItemProperty -Path $registry -Name $key -Type Binary -Value 0x03 -Force | Out-Null
                    }
                    Write-Output "$key updated."
                }
            }
        }
    }
    rundll32.exe user32.dll, UpdatePerUserSystemParameters
    $close = Read-Host "Registry edits finished. Exit? (Y/N) (Default = N)"
    if ([string]::IsNullOrEmpty($close)) { $close = "N" }
    if ($close.ToUpper() -eq "Y") { exit }
}
#endregion
#region | set computer identification
if ($deviceType -ne 3) {
    $oldName = $env:COMPUTERNAME
    $newName = Read-Host "What is the machine serial number?"
    switch ($deviceType) {
        0 { $suffix = "-PERF" }
        1 { $suffix = "-HMI" }
        2 { $suffix = "-TABLET" }
    }
    $tmp = $newName.ToUpper()
    if ($tmp.StartsWith("S")) { $newName = $newName + $suffix }
    else { $newName = "S" + $newName + $suffix }
    Write-Warning -Message "OLD NAME: $oldName"
    Write-Warning -Message "NEW NAME: $newName"
    $continue = Read-Host "Continue? (Y/N) (Default = Y)"
    if ([string]::IsNullOrEmpty($continue)) { $continue = "Y" }
    if ($continue.ToUpper() -eq "Y") {
        net config server /srvcomment:$oldName
        Rename-Computer $newName
    } else { Write-Warning -Message "DEVICE RENAME CANCELLED" }
}
#endregion
#region | set static ip for hmi or tablet
if ($deviceType -ne 3) {
    $adapter = Get-NetIPAddress -AddressFamily IPv4
    $adapter = $adapter | Where-Object { $_.InterfaceAlias -ne "Loopback Pseudo-Interface 1" }
    $adapter = $adapter | Where-Object { $_.AddressState -eq "Preferred" }
    $alias = $adapter.InterfaceAlias
    if (($deviceType -eq 1) -or ($deviceType -eq 2)) {
        if ($deviceType -eq 1) { $ipv4 = "192.168.1.241" }
        else { $ipv4 = "192.168.1.240" }
        New-NetIPAddress -AddressFamily "IPv4" -IPAddress $ipv4 -PrefixLength 24 -InterfaceAlias $alias
    } else {
        Write-Warning -Message "Invalid device type. Skipping static IP assignment."
    }
} else {
    Write-Output "Skipping static IP assignment..."
}
#endregion
#region | set locale settings
Set-Culture en-US
Set-WinSystemLocale en-US
Set-WinUILanguageOverride en-US
Set-WinUserLanguageList en-US
Set-WinHomeLocation -GeoId 244
Set-TimeZone -Id "Eastern Standard Time"
#endregion
#region | end
# reboot & exit
$reboot = Read-Host "Script Completed. Reboot Now?"
if ($reboot.ToUpper() -eq "Y") { Restart-Computer }
exit
#endregion

# DISABLE STICKY KEYS
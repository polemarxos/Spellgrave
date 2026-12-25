#!/bin/bash
# Installs the emulator build, taps through it like a player, then lets it play by itself.
P=com.polemarxos.spellgrave; A=$P/com.unity3d.player.UnityPlayerGameActivity; F=/sdcard/Android/data/$P/files; mkdir -p emu; a() { timeout 60 adb "$@"; }
a shell wm size 720x1600; a shell wm density 320; a shell settings put system accelerometer_rotation 0; a shell settings put system user_rotation 1; a logcat -G 8M; a shell cmd overlay enable com.android.internal.systemui.navbar.gestural; sleep 75; a logcat -c
a install -r "$(find build/Android -name '*.apk' | head -1)" || exit 1
s() { a exec-out screencap -p > emu/$1.png; a logcat -d > emu/taps.txt; }
a shell am start -W -n $A > emu/start.txt; sleep 50; s t1_menu
a shell input tap 1323 45; sleep 5; s t2_account; a shell input swipe 2 360 500 360 120; sleep 2; a shell input swipe 2 360 500 360 120; sleep 4; s t3_back; a shell input keyevent 4; sleep 4; s t3b_back
a shell input tap 1440 612; sleep 8; s t4_play; a shell input swipe 250 500 340 500 5000 & sleep 4; s t5_stick; wait %1
a shell input tap 1534 56; sleep 4; s t6_pause; a shell input keyevent 3; sleep 5; s t7_home; a shell am start -n $A; sleep 8; s t8_again
a shell dumpsys meminfo $P > emu/memory.txt; a shell dumpsys package $P | grep -iE "versionName|versionCode|permission" > emu/package.txt; a shell am force-stop $P; a shell pm clear $P; a logcat -c
a shell "am start -n $A -e unity '-autotest phone -phone -shots app -cloud boardgamesagk.duckdns.org'"
for i in $(seq 1 60); do sleep 10; a logcat -d > emu/selftest.txt; a shell ls $F/autotest.log >/dev/null 2>&1 && break; a shell pidof $P >/dev/null || { echo "the game is not running"; break; }; done
a pull $F emu/files; exit 0

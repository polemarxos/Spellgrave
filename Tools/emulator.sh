#!/bin/bash
# Installs the emulator build, lets it play by itself, then taps through it like a player.
P=com.polemarxos.spellgrave; A=$P/com.unity3d.player.UnityPlayerGameActivity; F=/sdcard/Android/data/$P/files; mkdir -p emu
adb shell wm size 720x1600; adb shell wm density 320; adb shell settings put system accelerometer_rotation 0; adb shell settings put system user_rotation 1; adb logcat -G 8M; adb logcat -c
adb install -r "$(find build/Android -name '*.apk' | head -1)" || exit 1
adb shell "am start -n $A -e unity '-autotest phone -phone -shots app -cloud boardgamesagk.duckdns.org'"
for i in $(seq 1 90); do sleep 10; adb shell ls $F/autotest.log >/dev/null 2>&1 && break; adb shell pidof $P >/dev/null || { echo "the game is not running"; break; }; done
adb logcat -d > emu/selftest.txt; adb pull $F emu/files; adb exec-out screencap -p > emu/after.png; adb shell am force-stop $P; adb shell pm clear $P; adb logcat -c
s() { adb exec-out screencap -p > emu/$1.png; }
adb shell am start -W -n $A > emu/start.txt; sleep 45; s t1_menu
adb shell input tap 1240 40; sleep 4; s t2_account; adb shell input keyevent 4; sleep 3; s t3_back
adb shell input tap 1440 610; sleep 6; s t4_play; adb shell input swipe 250 500 340 500 4000 & sleep 3; s t5_stick; wait
adb shell input tap 1500 50; sleep 3; s t6_pause; adb shell input keyevent 3; sleep 4; s t7_home; adb shell am start -n $A; sleep 6; s t8_again
adb logcat -d > emu/taps.txt; adb shell dumpsys meminfo $P > emu/memory.txt; adb shell dumpsys package $P | grep -iE "versionName|versionCode|permission" > emu/package.txt; exit 0

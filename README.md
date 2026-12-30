# Bind in Container

Bind meds and other items in your secure container that you can normally bind in just your rig or pockets.

## Install
SPT 4.1.x and 5.0.x. Each SPT version has its own zip, the 5.0 one ends in `-spt5`.

Extract the mod's zip into your SPT folder. If playing on Fika, the raid host needs this mod; if you are using Headless then you MUST install it on your headless client too. I haven't tried it with Fika on 5.0 yet.

## Building
Put your SPT 5.0 folder in `spt-path.txt` and your 4.1 folder in `spt41-path.txt`, then run `build.ps1`. It builds both versions and puts the zips in `dist`. `-Spt 5.0` or `-Spt 4.1` builds just one, and `-Install` copies it into that SPT folder.

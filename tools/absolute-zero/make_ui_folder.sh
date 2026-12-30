#!/bin/bash
# Makes the download "Absolute Zero UI" from this branch: every game file that the branch changes against the original BlackICE
# (your master), in a folder of its own, with its .mod file and readme beside it. Run it in Git Bash, from anywhere in the repository:
#
#     bash tools/absolute-zero/make_ui_folder.sh
#
# It writes a new folder "absolute-zero-ui-download" beside the repository, or the folder you name after the command. It never deletes or
# overwrites anything: where the folder is there already, it stops. The engine is not in it: put your built one into "Absolute Zero UI/engine".
set -e -o pipefail
cd "$(git rev-parse --show-toplevel)"
out=${1:-../absolute-zero-ui-download}
if [ -e "$out" ]; then
	echo "$out is there already. Move it away or name another folder."
	exit 1
fi
base=$(git merge-base HEAD "${MASTER:-origin/master}")
mkdir -p "$out/Absolute Zero UI"
git diff --name-only -z --diff-filter=d "$base" -- battleplans common decisions events gfx history interface localisation map music script sound technologies units \
	| tar -c --null -T - | tar -x -C "$out/Absolute Zero UI"
cp "Absolute Zero UI.mod" "README-Absolute Zero UI.txt" "$out/"
echo "$(find "$out/Absolute Zero UI" -type f | wc -l) files in $out. Now put the engine into \"Absolute Zero UI/engine\"."

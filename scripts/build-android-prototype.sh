#!/bin/sh
set -eu

script_dir=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
repository_root=$(dirname "$script_dir")
unity_project="$repository_root/unity"
project_version=$(sed -n 's/^m_EditorVersion: //p' "$unity_project/ProjectSettings/ProjectVersion.txt")
default_editor="/Applications/Unity/Hub/Editor/$project_version/Unity.app/Contents/MacOS/Unity"
unity_editor=${UNITY_EDITOR_PATH:-$default_editor}
log_path="$unity_project/Logs/build-android.log"

if [ ! -x "$unity_editor" ]; then
  echo "Unity $project_version was not found at $unity_editor." >&2
  echo "Set UNITY_EDITOR_PATH to the Unity executable and try again." >&2
  exit 1
fi

mkdir -p "$unity_project/Logs"

if ! "$unity_editor" \
  -batchmode \
  -nographics \
  -projectPath "$unity_project" \
  -executeMethod SwipeStack.Editor.PrototypeSceneSetup.BuildAndroidPrototype \
  -quit \
  -logFile "$log_path"; then
  tail -n 200 "$log_path" >&2
  exit 1
fi

if ! grep -q "SWIPE_STACK_ANDROID_BUILD_PASSED" "$log_path"; then
  echo "Unity exited without the expected Android build marker." >&2
  tail -n 200 "$log_path" >&2
  exit 1
fi

echo "Unity Android prototype build passed with $project_version."

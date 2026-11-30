#!/usr/bin/env bash
# Kompiliert das Projekt im Batchmode und führt optional das Szenen-Setup aus.
#   Tools/unity-batch.sh            -> nur öffnen/kompilieren, Log nach Logs/batch.log
#   Tools/unity-batch.sh setup      -> zusätzlich "Friendslop/Setup Basis-Szene" ausführen
# Voraussetzung: Unity 6000.3.29f1 über Unity Hub installiert und lizenziert, Editor mit diesem Projekt NICHT offen.
set -euo pipefail
cd "$(dirname "$0")/.."
VERSION="$(sed -n 's/^m_EditorVersion: //p' ProjectSettings/ProjectVersion.txt)"
UNITY="/Applications/Unity/Hub/Editor/${VERSION}/Unity.app/Contents/MacOS/Unity"
[ -x "$UNITY" ] || { echo "Unity $VERSION nicht gefunden: $UNITY"; exit 1; }
mkdir -p Logs
ARGS=(-batchmode -nographics -projectPath "$PWD" -logFile Logs/batch.log)
if [ "${1:-}" = "setup" ]; then
  ARGS+=(-executeMethod Friendslop.EditorTools.ProjectSetup.RunBatch)
else
  ARGS+=(-quit)
fi
set +e
"$UNITY" "${ARGS[@]}"
CODE=$?
set -e
echo "Unity Exit-Code: $CODE"
if grep -E "error CS[0-9]+" Logs/batch.log; then
  echo "❌ Compile-Fehler (siehe oben / Logs/batch.log)"; exit 1
fi
[ $CODE -eq 0 ] && echo "✅ Kompiliert ohne Fehler." || { echo "⚠️  Unity meldet Fehler – Logs/batch.log prüfen."; exit $CODE; }

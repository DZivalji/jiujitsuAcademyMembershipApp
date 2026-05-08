#!/bin/sh
set -eu

cd /workspace/frontend

echo "Installing frontend dependencies..."
npm ci

echo "Starting frontend dev server on 0.0.0.0:3000..."
exec npm run dev -- --hostname 0.0.0.0 --port 3000

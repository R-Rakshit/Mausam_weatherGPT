@echo off
rem Opens Mausam in its own app-style window (no tabs/address bar) using Edge. No build needed.
start "" msedge --app="file:///%~dp0www/index.html" --autoplay-policy=no-user-gesture-required

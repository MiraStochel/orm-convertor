@echo off
rem Makes the attempts of this folder.
"%~dp0bin\win-x64\attempt.exe" make "%~dp0." --producer model --producers "%~dp0." --site outside %*

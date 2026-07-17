@echo off
cd /d "d:\小程序+小游戏\sandbox-micro-world\sandbox-micro-world"
set GIT_EDITOR=true
git rebase --continue
if %errorlevel% neq 0 (
    echo rebase --continue failed, trying --skip
    git rebase --skip
)
git push -u origin main
pause

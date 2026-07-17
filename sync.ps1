# 同步脚本 - 完成 rebase 并推送到远程
$env:GIT_EDITOR="true"
git rebase --continue
if ($LASTEXITCODE -ne 0) {
    Write-Host "rebase --continue 失败，尝试 --skip"
    git rebase --skip
}
git push -u origin main

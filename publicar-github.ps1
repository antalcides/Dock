# Publica Xerife Dock en GitHub: código y README; el instalador y la versión portátil
# (unos 150 MB cada uno, por encima del límite de 100 MB por archivo) se publican en Releases.
# Uso: ejecuta compilar.bat y después .\publicar-github.ps1 -Repo xerife-dock
param([string]$Repo = "xerife-dock", [string]$Versao = "1.2.0")
$ErrorActionPreference = "Continue"   # gh escribe avisos en stderr; PowerShell 5.1 los trataría como errores
Set-Location $PSScriptRoot

gh auth status | Out-Null
$login = gh api user --jq .login
$id = gh api user --jq .id
"Cuenta: $login"

if (-not (Test-Path ".git")) { git init -b main | Out-Null }
git config user.name "Xerife Tech"
git config user.email "$id+$login@users.noreply.github.com"   # e-mail privado do GitHub (o seu e-mail não fica público)
git add -A
$msg = @"
Xerife Dock $Versao

Dock, barra superior, Launchpad, Spotlight, Centro de control, notificaciones,
widgets y mucho más al estilo de macOS para Windows 10 y 11. Código completo,
fondos de pantalla 4K e imágenes en el README.

"@
git diff --cached --quiet
if ($LASTEXITCODE -ne 0) { git commit -q -m $msg }

$existe = gh repo view "$login/$Repo" --json name 2>$null
if (-not $existe) {
    gh repo create "$login/$Repo" --public --source . --remote origin --description "Dale a Windows 10 y 11 el aspecto de los Mac actuales: Dock, barra superior, Launchpad, Spotlight, notificaciones y widgets. Gratis y en español. Creado por Xerife Tech." --homepage "https://www.youtube.com/@xerifetech"
} elseif (-not (git remote 2>$null | Select-String origin)) {
    git remote add origin "https://github.com/$login/$Repo.git"
}
git push -u origin main

gh repo edit "$login/$Repo" --add-topic windows --add-topic macos --add-topic dock --add-topic wpf --add-topic csharp --add-topic launchpad --add-topic customization --add-topic espanol

$notas = @"
## Xerife Dock $Versao

**Descargas:**
- **XerifeDock-Instalador.exe:** se instala solo para tu usuario y ofrece la opción de iniciar con Windows.
- **XerifeDock-Portatil.zip:** descomprímelo y abre ``XerifeDock.exe``.

Ambos incluyen 44 fondos de pantalla 4K y .NET Framework 4.8 oficial de Microsoft (solo necesario en versiones antiguas de Windows 10).

**Novedades (macOS Sequoia y Tahoe):**
- Notificaciones en banners y Centro de notificaciones con avisos de otras aplicaciones.
- Modos de concentración.
- Centro de control y barra superior personalizables, con Bluetooth, grabación de pantalla, temporizador y actividades en directo.
- Estilos de iconos (oscuro, transparente y tintado), carpetas de colores con símbolos e iconos al estilo Mac para las carpetas de Windows.
- Acoplamiento de ventanas al arrastrar y Launchpad por categorías.
- Spotlight con filtros y códigos breves.
- Fondos de pantalla por horario, salvapantallas con reloj grande y menú del escritorio al estilo Finder.

Si Windows muestra «Windows protegió tu PC», pulsa **Más información › Ejecutar de todas formas** (el programa no tiene una firma digital de pago).

Creado por **Xerife Tech** · https://www.youtube.com/@xerifetech
"@
$tag = "v$Versao"
gh release view $tag --repo "$login/$Repo" 2>$null | Out-Null
if ($LASTEXITCODE -eq 0) { gh release upload $tag "bin\XerifeDock-Instalador.exe" "bin\XerifeDock-Portatil.zip" --repo "$login/$Repo" --clobber }
else { gh release create $tag "bin\XerifeDock-Instalador.exe" "bin\XerifeDock-Portatil.zip" --repo "$login/$Repo" --title "Xerife Dock $Versao" --notes $notas --latest }

"LISTO: https://github.com/$login/$Repo"
"PUBLICACIÓN: https://github.com/$login/$Repo/releases/tag/$tag"

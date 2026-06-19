# clean_pg.ps1 - Script para limpieza profunda de PostgreSQL

Write-Host "Iniciando limpieza profunda de PostgreSQL..." -ForegroundColor Cyan

# 1. Detener procesos
Write-Host "1. Deteniendo procesos de PostgreSQL y pgAdmin..."
Stop-Process -Name "postgres" -Force -ErrorAction SilentlyContinue
Stop-Process -Name "pgadmin4" -Force -ErrorAction SilentlyContinue
Stop-Process -Name "edb-postgres" -Force -ErrorAction SilentlyContinue

# 2. Detener y eliminar servicios
Write-Host "2. Eliminando servicios de Windows..."
$services = Get-Service -Name *postgre* -ErrorAction SilentlyContinue
foreach ($svc in $services) {
    Stop-Service -Name $svc.Name -Force -ErrorAction SilentlyContinue
    sc.exe delete $svc.Name
    Write-Host "Servicio eliminado: $($svc.Name)"
}

# 3. Eliminar usuario de Windows 'postgres'
Write-Host "3. Eliminando usuario 'postgres' de Windows..."
net user postgres /delete 2>$null

# 4. Eliminar carpetas de instalación y datos
Write-Host "4. Eliminando archivos y carpetas..."
$paths = @(
    "C:\Program Files\PostgreSQL",
    "C:\Program Files (x86)\PostgreSQL",
    "$env:APPDATA\postgresql",
    "$env:LOCALAPPDATA\pgadmin"
)

foreach ($path in $paths) {
    if (Test-Path $path) {
        Remove-Item -Path $path -Recurse -Force -ErrorAction SilentlyContinue
        Write-Host "Eliminado: $path"
    }
}

# 5. Eliminar claves de registro
Write-Host "5. Limpiando el registro de Windows..."
$regPaths = @(
    "HKLM:\SOFTWARE\PostgreSQL",
    "HKLM:\SOFTWARE\EnterpriseDB"
)

foreach ($reg in $regPaths) {
    if (Test-Path $reg) {
        Remove-Item -Path $reg -Recurse -Force -ErrorAction SilentlyContinue
        Write-Host "Clave de registro eliminada: $reg"
    }
}

Write-Host "==============================================" -ForegroundColor Green
Write-Host "Limpieza completada. Ya puedes instalar PostgreSQL desde cero." -ForegroundColor Green
Write-Host "Presiona cualquier tecla para salir..."
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")

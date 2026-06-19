# clean_pg_agresivo.ps1

Write-Host "Iniciando borrado absoluto de PostgreSQL (Nivel Agresivo)..." -ForegroundColor Red

# 1. Matar tareas forzosamente
Write-Host "Matando procesos..."
taskkill /F /IM postgres.exe /T 2>$null
taskkill /F /IM pgadmin4.exe /T 2>$null
taskkill /F /IM pg_ctl.exe /T 2>$null
taskkill /F /IM edb-postgres.exe /T 2>$null

# 2. Borrar servicios desde el Registro directamente (Esto fuerza la eliminación)
Write-Host "Borrando servicios del Registro de Windows..."
$services = "postgresql-x64-17", "postgresql-x64-18", "pgagent-pg17"

foreach ($svc in $services) {
    # Intentar eliminar por sc normal primero
    sc.exe delete $svc 2>$null
    
    # Borrar del registro para desaparecerlos si están atascados
    $regPath = "HKLM:\SYSTEM\CurrentControlSet\Services\$svc"
    if (Test-Path $regPath) {
        Remove-Item -Path $regPath -Recurse -Force -ErrorAction SilentlyContinue
        Write-Host "Eliminado rastro del servicio en registro: $svc"
    }
}

# 3. Eliminar todo rastro de EnterpriseDB y PostgreSQL
Write-Host "Limpiando variables de entorno y carpetas..."
$paths = @(
    "C:\Program Files\PostgreSQL",
    "C:\Program Files (x86)\PostgreSQL",
    "C:\ProgramData\Microsoft\Windows\Start Menu\Programs\PostgreSQL*",
    "$env:APPDATA\postgresql",
    "$env:LOCALAPPDATA\pgadmin"
)

foreach ($path in $paths) {
    if (Test-Path $path) {
        Remove-Item -Path $path -Recurse -Force -ErrorAction SilentlyContinue
    }
}

Remove-Item -Path "HKLM:\SOFTWARE\PostgreSQL" -Recurse -Force -ErrorAction SilentlyContinue
Remove-Item -Path "HKLM:\SOFTWARE\EnterpriseDB" -Recurse -Force -ErrorAction SilentlyContinue

Write-Host "=================================================" -ForegroundColor Yellow
Write-Host "COMPLETADO. Por favor, CIERRA la ventana de Servicios (services.msc)" -ForegroundColor Yellow
Write-Host "si la tienes abierta, ya que eso bloquea el borrado." -ForegroundColor Yellow
Write-Host "=================================================" -ForegroundColor Yellow
Write-Host "Presiona cualquier tecla para salir..."
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")

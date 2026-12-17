STREAK GUNZ LAUNCHER — PROTOTIPO INICIAL

Tecnología: C# / WPF / .NET 8 para Windows.

ESTADO ACTUAL
- Interfaz inicial con los recursos gráficos suministrados.
- Navegación visual HOME / WEBSITE / DISCORD / OPTIONS.
- Selector de Gunz.exe y guardado local de la ruta.
- Botón PLAY que ejecuta Gunz.exe con /fromlauncher.
- Botones de minimizar y cerrar.
- Panel de noticias de ejemplo.

PENDIENTE ANTES DE PRODUCCIÓN
- Integrar el protocolo real del actualizador. El patch.xml recibido enumera archivos, tamaños y checksums, pero no especifica por sí solo la URL base de descarga, algoritmo exacto de checksum ni reglas de actualización.
- Verificar el endpoint real y cómo se descargan los archivos del servidor.
- Confirmar URL oficial de Discord.
- Implementar comprobación real de estado del servidor y feed de noticias.
- Implementar idiomas y configuración avanzada.

COMPILAR
1. Instalar Visual Studio 2022 con la carga de trabajo “Desarrollo de escritorio de .NET”.
2. Abrir STREAK_GUNZ_Launcher.csproj.
3. Seleccionar configuración Release y compilar.
4. Para publicar un ejecutable autocontenido x86, usar:
   dotnet publish -c Release -r win-x86 --self-contained true

NOTA
Este es un primer proyecto fuente para revisar la interfaz y probar la ejecución del cliente. No incluye todavía un actualizador operativo; no debe reemplazar el launcher actual en producción.

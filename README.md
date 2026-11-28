# Clase13

Proyecto para Unity 6000.3.10f1 con Built-in Render Pipeline. Package Manager instala Unity IAP 5.1.0, Mobile Notifications 2.4.2 y Unity UI a partir de `Packages/manifest.json`.

## Compras de prueba

Abrí `Assets/Escenas/Clase13.unity`, elegí una vista **9:16** en Game y pulsá **Play**. Cuando aparezca «Fake Store lista», comprá 100 monedas y aceptá el diálogo de prueba. El contador sube de a 100 por cada compra. Al confirmar «Quitar anuncios», el estado cambia y el botón queda deshabilitado. Ambos valores se guardan localmente y se mantienen al volver a iniciar la escena.

## Notificaciones locales

Instalá el módulo de compilación del dispositivo desde Unity Hub. Desde **File → Build Profiles**, elegí Android o iOS y ejecutá la aplicación en un dispositivo. Pulsá **Solicitar permiso**, aceptá y programá el aviso. En Android, mandá la aplicación a segundo plano para buscar el aviso en la bandeja del sistema. El aviso se solicita para dentro de 10 segundos y el sistema puede demorar la entrega. Para comprobar la cancelación, volvé a programar y pulsá **Cancelar notificación** antes de que venza el plazo.

## Generación por CLI

Con el proyecto cerrado en Unity, ejecutá desde su carpeta raíz:

```zsh
UNITY=/Applications/Unity/Hub/Editor/6000.3.10f1/Unity.app/Contents/MacOS/Unity
"$UNITY" -batchmode -projectPath "$PWD" \
  -executeMethod PrepararClase13.Verificar -quit -logFile /tmp/clase13-verificar.log
```

`PrepararClase13.Generar` reconstruye la escena y guarda la configuración de compilación. También está disponible en **Clase13 → Generar escena**. Al regenerar se reemplaza la escena guardada.

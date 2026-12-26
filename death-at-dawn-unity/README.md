# Death at Dawn — Prototipo Unity en la nube

Proyecto mínimo jugable: escena nocturna con niebla, personaje cápsula con CharacterController,
cámara tercera persona (mitad derecha de pantalla / botón derecho), joystick mitad izquierda,
generador reparable (acercarse + E o 3 dedos), muros/palet/árboles, luz de luna y generador.
El mundo se construye por código en `Assets/Scripts/Bootstrap.cs` para no depender de assets.

## Vía recomendada: Unity Build Automation (sin PC, sin .ulf)
1. Andres crea cuenta gratuita en unity.com (Personal, sin tarjeta) con su correo. No compartir contraseña en chat.
2. En Unity Dashboard crea organización/proyecto y conecta este repositorio (GitHub) o sube el proyecto a Unity Version Control.
3. Build Automation > crear target Android, Unity 6000.0.23f1, build method `BuildScript.BuildAndroid`.
4. Ejecutar build y descargar el APK. Minutos gratis mensuales incluidos; no activar pago sin su aprobación.

## Vía alternativa: GitHub Actions + GameCI
1. Subir esta carpeta a un repo GitHub de Andres.
2. Actions > "Acquire Unity activation file" > Run workflow; descargar artefacto .alf.
3. En license.unity3d.com/manual iniciar sesión y subir .alf; si ofrece Personal, descargar .ulf.
4. Repo Settings > Secrets and variables > Actions: crear UNITY_LICENSE (contenido .ulf),
   UNITY_EMAIL y UNITY_PASSWORD (los escribe Andres directo en GitHub, nunca en chat).
5. Actions > "Build Android APK" > Run workflow; descargar artefacto APK e instalar en ZTE Axon 70.

## Bloqueo conocido
Licencias Personal nuevas de Unity 6 pueden no generar .ulf portable ni permitir activación offline
(solo Enterprise/Industry según reportes 2026), por lo que GameCI en runners alojados puede fallar
en activación. Por eso la vía principal es Unity Build Automation, donde Unity activa en sus máquinas.

## Android
Package: com.markmetalabs.deathatdawnunity (distinto al Godot para instalar junto).
Min SDK 24. APK (no AAB) para instalación directa de prototipo.

## Herramientas recomendadas (2026-12-25)
- Assets CC0: Poly Haven (props realistas/PBR/HDRI), ambientCG (PBR), KayKit (kits móviles atlas pequeño), Quaternius/Kenney (estilizado), Mixamo (animación humanoide, cuenta gratuita), Sonniss GDC (SFX royalty-free), Freesound solo CC0.
- Godot: GLB, ETC2/ASTC, mipmaps, MultiMesh, LOD, Phantom Camera/Terrain3D si se necesitan.
- Unity: URP móvil render scale 0.8, ASTC 6x6, SRP Batcher, Profiler/Profile Analyzer/Frame Debugger en ZTE real, Addressables, pooling.

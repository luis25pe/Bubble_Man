# 🫧 Bubble Man

Un juego de tipo **Endless Runner** desarrollado en Unity como proyecto integrador escolar.

## 🎮 Descripción

Bubble Man es un juego en el que controlas a un personaje que corre automáticamente y debe esquivar obstáculos saltando o agachándose. Al chocar con un obstáculo el personaje muere y se desintegra en burbujas.

## 🕹️ Controles

| Tecla | Acción |
|-------|--------|
| `Espacio` | Saltar |
| `↓ Flecha abajo` | Agacharse |

## ✨ Características

- Movimiento automático del personaje
- Piso infinito con tiles reciclados
- Animaciones de correr, saltar, agacharse y muerte
- Cámara que sigue al jugador
- Sistema de colisión con obstáculos
- Efecto de partículas al morir

## 🛠️ Tecnologías

- **Motor:** Unity 2022.3.62f3
- **Lenguaje:** C#
- **Modelado 3D:** Blender
- **Control de versiones:** Git / GitHub

## 📁 Estructura del proyecto

```
Assets/
├── Materials/        # Materiales del juego
├── Obstacles/        # Modelos de obstáculos
├── PowerUps/         # Modelos de power-ups
├── Scenes/           # Escenas de Unity
└── Scripts/
    ├── PlayerController.cs    # Movimiento y animaciones del jugador
    ├── FloorCycler.cs         # Reciclado del piso infinito
    ├── CameraFollow.cs        # Seguimiento de cámara
    └── ObstacleHandler.cs     # Detección de colisiones y muerte
```

## 🚀 Cómo abrir el proyecto

1. Clona el repositorio:
   ```bash
   git clone https://github.com/luis25pe/Bubble_Man.git
   ```
2. Abre **Unity Hub**
3. Clic en **Add → Add project from disk**
4. Selecciona la carpeta del proyecto
5. Abre con **Unity 2022.3.x**

## 👥 Equipo

| Usuario | Rol |
|---------|-----|
| Luis Angel Peña Escamilla | Creador de modelos |

| José Ángel Malo Martinez | Desarrollo |

## 📄 Licencia

Proyecto académico — Universidad Autónoma del Estado de Hidalgo (UAEH)

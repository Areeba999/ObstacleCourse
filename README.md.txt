

# 3D Maze with Animated Obstacles (Week 2)

Unity version: 6000.6.9f1 (Unity 6), URP
Scene: Assets/Scenes/Maze
Starter Assets package: Starter Assets: First & Third Person (Unity Technologies)

Controls: W A S D move, mouse look, Shift run, Space jump

How to open: Open the folder in Unity Hub, open Assets/Scenes/Maze, press Play, walk from START (green) to FINISH (red).

Scripts (Assets/Scripts):
- ScalingObstacle: cube grows and shrinks. Fields: minScale, maxScale, scaleSpeed, animationEnabled.
- MovingObstacle: cube moves between pointA and pointB. Fields: pointA, pointB, moveSpeed, movementEnabled.
- RotatingObstacle: object rotates around an axis. Fields: rotationAxis, rotationSpeed, rotationEnabled.

Each script is used on two objects with different Inspector settings.
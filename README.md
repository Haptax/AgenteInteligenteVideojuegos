# 🤖 Técnicas Avanzadas de IA - Unity ML-Agents

Este proyecto implementa un **agente inteligente** en Unity utilizando **Aprendizaje por Refuerzo (RL)** con **ML-Agents Toolkit**.  
El agente aprende a **navegar en un entorno 3D evitando obstáculos** y alcanzando un objetivo mediante un sistema de **recompensas y penalizaciones**.

---

## 📌 Características
- Entrenamiento con **Proximal Policy Optimization (PPO)**.
- Uso de **Unity ML-Agents 0.30.0** y **PyTorch**.
- Monitoreo del entrenamiento con **TensorBoard**.
- Entorno 3D con obstáculos dinámicos y objetivo final.
- Script personalizado en C# para el comportamiento del agente.

---

## ⚙️ Requisitos

### Software
- [Unity 2021+](https://unity.com/)
- [Miniconda](https://docs.conda.io/en/latest/miniconda.html)
- Python 3.9

### Librerías necesarias
```bash
conda create -n mlagents38 python=3.9
conda activate mlagents38
pip install mlagents==0.30.0
pip install protobuf==3.20.3
pip install torch torchvision torchaudio --index-url https://download.pytorch.org/whl/cpu
```
## 🛠️ Configuración del Proyecto en Unity

1. Crear un nuevo proyecto en Unity.  
2. Instalar el paquete **ML-Agents** desde *Package Manager*.  
3. Añadir un objeto `Cube` como agente:  
   - Componente `Rigidbody` (con restricciones en Y, rotaciones X y Z).  
   - Script `ObstacleAvoidanceAgent.cs`.  
   - `Behavior Parameters` configurados:  
     - **Behavior Name:** `AgentObstacleAvoidance`  
     - **Vector Observation:** `Space Size = 20`  
     - **Continuous Actions:** `2` (movimiento y rotación)  
   - `Decision Requester` con `Decision Period = 9`.  
4. Añadir obstáculos y objetivo (con `Rigidbody` marcado como *Is Kinematic*).  
## 🚀 Entrenamiento del Agente

Ejecutar en la terminal (desde el entorno conda):

```bash
mlagents-learn ML_Agent/config.yaml --run-id=Lab2_ObstacleAvoidance
```
Usar --force en caso de reentrenamiento para sobrescribir datos previos.
## Monitorear con TensorBoard:
```bash
tensorboard --logdir results
```

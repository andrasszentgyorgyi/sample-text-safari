# 🦁 Sample Text's Safari Game

A 3D park management tycoon game developed in Unity by a four-person team. Step into the shoes of a park owner and build a thriving safari ecosystem while managing finances, protecting your wildlife, and keeping visitors entertained.

## 🛠️ Tech Stack & Development
* **Engine:** Unity 3D
* **Language:** C#
* **Assets:** Open-source 3D asset packs
* **Context:** Collaborative Academic Project (Team of 4)

### 🧠 Technical Highlights
Developing this simulation required solving several complex gameplay programming challenges:
* **Dynamic Road Building:** Implemented logic for players to construct functional, interconnected road networks for vehicles.
* **AI Pathfinding & Behavior:** Engineered autonomous behavior trees for vehicles navigating the park, as well as complex logic for Rangers hunting poachers and predators hunting prey.
* **Systems Management:** Built scalable background systems to handle economic balance, animal reproduction, and progressive difficulty checks.

---

## 🎮 Gameplay Overview

Your primary goal is to sustain a profitable and balanced park over a set number of consecutive months. You must balance the population of carnivores and herbivores, manage visitor satisfaction, and defend your park from poachers.

### 🏆 Win Conditions & Difficulty
At the end of each month, your park is evaluated against your chosen difficulty tier:

| Requirement | Easy | Medium | Hard |
| :--- | :--- | :--- | :--- |
| **Consecutive Months to Win** | 3 | 6 | 12 |
| **Minimum Visitors** | 4 | 15 | 20 |
| **Minimum Herbivores** | 1 | 4 | 6 |
| **Minimum Carnivores** | 1 | 3 | 4 |
| **Minimum Bank Balance** | $10 | $750 | $1,000 |

*(Tip: You can increase the game timescale by 2x or 4x to speed up the simulation!)*

---

## ✨ Core Features & Mechanics

### 🦒 Ecosystem Management (Animals & Terrain)
* **Herbivores (Alpacas & Horses):** Roam in herds and require regular access to plants and water lakes.
* **Carnivores (Foxes & Wolves):** Highly attractive to visitors, but will hunt your herbivores when hungry. 
* **Reproduction:** Happy, well-fed, and hydrated animals will automatically reproduce, naturally growing your park's value.
* **Environment:** Players must strategically place grass, bushes, trees, and lakes to sustain the wildlife.

### 🚙 Infrastructure & Staff
* **Roads:** Build and connect the park entrance to the exit. Strategic road placement is vital so visitors see as many animals as possible.
* **Jeeps:** The primary source of income. Each jeep carries 4 visitors and automatically departs when full, provided a valid road network exists.
* **Rangers:** Essential staff that actively hunt detected poachers and can be ordered to hunt carnivores for sale. They require a monthly salary and will quit if unpaid.

### 📷 Security & Surveillance
Defend your park against poachers using a multi-tiered camera system:
* **Observation Towers:** Stationary line-of-sight defense.
* **Surveillance Balloons:** Slow-moving aerial patrols that can stay airborne indefinitely.
* **Drones & Stations:** Fast aerial patrols. Each station supports two drones, which must periodically return to recharge.

### 💰 Economy
Almost all objects, including animals, can be sold to balance the budget. Selling carnivores requires a Ranger to successfully hunt them down first.

---

## 📸 Gameplay Gallery

![image](./Images/mainMenu.png)

![image](./Images/start.png)

![image](./Images/gameplay.png)

![image](./Images/shop.png)


# unity-sim
multi-agent sim running on Unity for RobotX

## Layout

```
sim/                  Unity project (open this folder in Unity Hub)
src/ros_tcp_endpoint  ROS side of the connection (git submodule)
```

## 1. Requirements

- Ubuntu with ROS 2 
- Git with submodule support
- About 15 GB of free disk for Unity


## 2. Clone

```bash
git clone --recurse-submodules git@github.com:uf-mil/unity-sim.git
cd unity-sim
```

## 3. Install Unity
**a. Install Unity Hub.** Download `UnityHubSetup-amd64.deb` from Unity's website, then:

```bash
sudo apt install ./UnityHubSetup-amd64.deb
```

Start it with `unityhub` or from the app menu.

**b. Sign in and get a license.** In Unity Hub, sign in with a Unity account, then activate a free Personal one.

**c. Install the right editor version.** Open `sim/ProjectSettings/ProjectVersion.txt` and get the same version. 
In Unity Hub: **Installs > Install Editor**. If the version is not listed, open the **Archive** tab, click **download archive**, and pick it there.
No extra modules for now.

**d. Open the project.** In Unity Hub: **Projects > Add > Add project from disk**, choose the `sim/` folder, and open it.
The first open takes several minutes. The ROS TCP Connector package installs by itself from `Packages/manifest.json`.
You should see a **Robotics** menu at the top once it finishes.

## 4. Build the endpoint

```bash
cd unity-sim
source /opt/ros/<distro>/setup.bash     
colcon build --packages-select ros_tcp_endpoint
```


## 5. Run


**Terminal 1: Zenoh** (leave running)

```bash
ros2 run rmw_zenoh_cpp rmw_zenohd 
```

**Terminal 2: endpoint** (leave running)

```bash
cd unity-sim
source install/setup.bash
ros2 run ros_tcp_endpoint default_server_endpoint --ros-args -p ROS_IP:=0.0.0.0
```

**Unity:** open a scene that has an empty object with the `Test_SimClock` component, then press Play.
In **Robotics > ROS Settings** the protocol is ROS2, IP `127.0.0.1`, port `10000`.

**Terminal 3: check**

```bash
source install/setup.bash
ros2 topic echo /clock
```

Install the following packages through the Unity editor: 
- UnitySensors 
- UnitySensorsROS
https://github.com/Field-Robotics-Japan/UnitySensors/tree/master


## Notes 

- Test scripts live in `sim/Assets/Test/` and are prefixed `Test_`. Real vehicle code goes elsewhere.
- Next steps in sim/Assets/core`: 
    - ~~Shared sim clock (Only one for the scene)~~
    - shared sensor code 
    - ~~ Add water ~~
- Next steps in sim/Assets/vehicles/sub`: 
    - Test vehicles with thrusters with pub/sub should transmit data 
    - ~~ sub import mesh from gazebo sim ~~
    - ~~Bouyancy V1 ~~
    - Bouyancy Tuning 
- Next steps in sim/Assets/vehicles/drone`: 
    - ardupilot sitl integration 
- Next steps in sim/Assets/vehicles/boat`: 
    - might need to make mesh for boat (starting from scratch)
- Next steps in sim/Assets/env`: 
    - ~~ water ~~
    - lighting 
- Next steps in sim/Assets/scenes`: 
    - combined mutli-vehicle scene 
- topic namespace should be seperate.
- each person should keep their own personal test scense and only one person edits the scenes/ at a time because merge conflicts bad :(



This step by step tutorial describles how to get Unity3D up and running with SRS.

*Please note that vehicle-tools sends the World Euler Angles, you have to convert then to the Vehicle Euler Angles for the motion platform move correct. Feel free to change the code and submit an improved version.*

Open Unity Hub and create a new project:

![image](uploads/bd7b912e100fe937f7c26620f063da9c/image.png)


Define the project name and location:

![image](uploads/7f78bbd2ab28d0f0eb55e3d8f9aa9e52/image.png)

Download the vehicle tools package:

https://github.com/Unity-Technologies/VehicleTools

Install it using the package manager:
![image](uploads/032bff13cccc39c6dfbf9ab60ec9c555/image.png)

Once the download completes, click on import:

![image](uploads/43320947cb34e1cce87f6885d51ceafa/image.png)

Click on install/upgrade to install the dependencies:

![image](uploads/9fe96001f0318639360d93ccd1719022/image.png)

And finally click on import:

![image](uploads/0cffe1bb483ae21f1076f2b03a981c2f/image.png)

Click on File -> Open Scene:

![image](uploads/efcfb72255c47ae622836a66082102c7/image.png)

And then select Scene:

![image](uploads/5a929dfb0480fbeb2c42178459d4540b/image.png)

And TestTrack:

![image](uploads/ecf1cc83791cc601b074beaf2d5d7e68/image.png)

Copy the files 
[SimRacingStudio.cs](../api/Unity3D/SimRacingStudio.cs)
[Telemetry.cs](../api/Unity3D/Telemetry.cs)

To <Unity Project Folder>\Assets\Scripts:

The files shold appear in the Project Window -> Assets -> Scripts

![image](uploads/9bd865bacbbfe864db4c2b72690b9689/image.png)

In the hierachy window, select Family Car:

![image](uploads/2a77a0e9c2264951cd33afcaaf2d751f/image.png)

In the Inspector Window Click on Add Component:

![image](uploads/ffc927a0364bd3171fd6dfafc4a780a9/image.png)

Select the Scripts -> Sim Racing Studio
and Scripts -> Telemetry

It will show up like this:

![image](uploads/9986208b50fa486cd30e8fc2e328197f/image.png)

Time to race, click on the button Play
The game will start running, you can control the car using the keyboard arrows.

![image](uploads/97bb91ac5e0c07e1ef72c4ca2173a3a2/image.png)

Open the SRS App, and then go to Setup -> Telemetry
Enable the Capture Telemetry

You will start seeing telemetry values in the table.
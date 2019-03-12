# srsapi
This respository contains a set of examples on how to interact with the Sim Racing Studio (http://www.simracingstudio.com) API and lowlevel API (lla) using C# or Python 3.

## What are the requirements to run the example
Sim Racing Studio App >=34 (Download it from https://www.simracingstudio.com/download)

## What is the difference between the API and Lowlevel API?
The API allows you to control the fans using the wind direction parameter, it's very useful for simulation of vehicles, everytime the user turn to left or right, the developer can just change the direction of the wind from -1 left or 0 center or 1 right. In this mode the app automatically learns the max speed and adjusts the power as needed.

The lowlevel api allows the developer set the power of each fan individually from 0 to 100%.

## What the api example does?
It opens a socket and broadcasts the telemetry packets to the simracingstudio app
The speed goes from 0 to 200 and from 200 to 0, the wind starts in 0 moves all the way to right, and then all the way to left.

## What the lowlevel api (lla) example does?
This example opens a socket and broadcasts the telemetry packets to the simracingstudio app
The fan power goes from 0 to 100 and from 100 to 0, and reverse in each side.

## How to run using C#?
* Using Visual Studio
* Create a new console application
* Replace the default Program.cs by the Program.cs from this repository
* Build and Execute

## How to run using Python:
* Download and install python 3
* Clone this repository
* Open the a command window and point to the location where the repository has been cloned
* Execute the follow command: python main.py

## API Definition
| Field | C Type | Description | Expected Value |
| --- | --- | --- | --- | 
| api_mode | char*3 | API Header packet | constant: api | 
| version | uint8 | API version packet | 101 |
| speed | float | Wind Speed | 0 to 400 does not matter if km/h, m/s or mph, app is smart to learn automatically | 
| wind_direction | float | Wind Direction for curving | -1 (100% left) to 1 (100% right) |
| rpm | c_float | Engine Current RPM | 0 to 32000 |
| max_rpm | c_float | Engine Max RPM for SLI | 0 to 32000 |
| gear | int8 | Vehicle/Plane Gear | -1 = revere 0=Neutral 1 to 9=gears |

## Lowlevel API Definition
| Field | C Type | Description | Expected Value |
| --- | --- | --- | --- | 
| api_mode | char*3 | API Header packet | constant: lla | 
| version | uint8 | API version packet | 101 |
| left_fan_power | float | Power in % left fan % | 0 to 100 | 
| right_fan_power | float | Power in % of right fan | 0 to 100 |
| rpm | c_float | Engine Current RPM | 0 to 32000 |
| max_rpm | c_float | Engine Max RPM for SLI | 0 to 32000 |
| gear | int8 | Vehicle/Plane Gear | -1 = revere 0=Neutral 1 to 9=gears |


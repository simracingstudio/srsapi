# srsapi
This is an example how to interact with the Sim Racing Studio UDP API (http://www.simracingstudio.com) using C# or Python 3.

## What are the requirements to run the example
Sim Racing Studio App >=34 (Download it from https://www.simracingstudio.com/download)

## What this example does?
This example opens a socket and broadcasts the telemetry packets to the simracingstudio app
The speed goes from 0 to 200 and from 200 to 0, the wind starts in 0 moves all the way to right, and then all the way to left.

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
| speed | float | Wind Speed % | 0 to 100 | 
| wind_direction | int8 | Wind Direction for curving | -1 (100% left) to 1 (100% right) |
| rpm | c_float | Engine Current RPM | 0 to 32000 |
| max_rpm | c_float | Engine Max RPM for SLI | 0 to 32000 |
| gear | int8 | Vehicle/Plane Gear | -1 = revere 0=Neutral 1 to 9=gears |


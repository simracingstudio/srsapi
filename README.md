# srsapi
This is an example how to interact with the Sim Racing Studio UDP API (http://www.simracingstudio.com) using Python 3.

## What are the requirements to run the example
Sim Racing Studio App >=32 (Download it from https://www.simracingstudio.com/download)
Python >=3.6

## What this example does?
This example opens a socket and broadcasts the telemetry packets to the simracingstudio app
The telemetry comes from a csv file called telemetry.csv, the app keeps reloading the file in an infinity loop.

## How to run?
Download and install python 3
Clone this repository
Open the a command window and point to the repository
Execute the follow command: python main.py

## API Definition
| Field | C Type | Description | Expected Value |
| --- | --- | --- | --- | 
| srs | char*3 | API Header packet | srs | 
| version | uint8 | API version packet | 100 |
| speed | float | Wind Speed % | 0 to 100 | 
| wind_direction | int8 | Wind Direction for curving | -1 (100% left) to 1 (100% right) |
| rpm | c_float | Engine Current RPM | 0 to 32000 |
| max_rpm | c_float | Engine Max RPM for SLI | 0 to 32000 |
| gear | int8 | Vehicle/Plane Gear | -1 = revere 0=Neutral 1 to 9=gears |


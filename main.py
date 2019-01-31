"""
Sim Racing Studio API.

Copyright (c) 2019 STUDIO SIMULATEUR DE COURSE INC.

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
"""

import socket
from ctypes import *
import csv

# definition of the constants
SRS_COMPUTER_IP = 'localhost'  # to broadcast to all computers in the network use ""
SRS_COMPUTER_PORT = 33001  # this port can be changed on the config.ini of srs app
PACKET_HEADER = str.encode('srs')  # constant to identify the package
API_VERSION = 100  # constant of the current version of the api


# defition of the Telemetry Class
class TelemetryPacket(Structure):
    _fields_ = [("srs", c_char * 3),  # "srs" constant to identify packet
                ("version", c_uint),  # version value = 100
                ("speed", c_float),  # float
                ("wind_direction", c_float),  # float -1 (100% left) to 1 (100% right)
                ("rpm", c_float),  # float
                ("max_rpm", c_float),  # float
                ("gear", c_int)]  # -1 = revere 0=Neutral 1 to 9=gears]


def main():
    # Instance a socket in broadcast mode
    sock = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
    sock.setsockopt(socket.SOL_SOCKET, socket.SO_REUSEADDR, 1)
    sock.setsockopt(socket.SOL_SOCKET, socket.SO_BROADCAST, 1)

    # Connect the socket to the port where the server is listening
    client_address = (SRS_COMPUTER_IP, SRS_COMPUTER_PORT)
    print('connecting to ', SRS_COMPUTER_IP, ' on port ', SRS_COMPUTER_PORT)

    # It will reload the file until user kills the process
    while True:
        # load the telemetry.csv
        with open('telemetry.csv') as csv_file:
            csv_reader = csv.reader(csv_file, delimiter=',')
            is_header = True
            # loop in all records
            for row in csv_reader:
                if is_header:  # skip the header row
                    is_header = False
                    pass
                else:
                    # convert csv records to variables
                    speed = float(row[0])
                    wind_direction = float(row[1])
                    rpm = float(row[2])
                    max_rpm = float(row[3])
                    gear = int(row[4])

                    # instance the packet
                    packet = TelemetryPacket(PACKET_HEADER, API_VERSION, speed, wind_direction, rpm, max_rpm, gear)
                    print('sending... ', packet.srs, packet.version, packet.speed, packet.wind_direction)
                    # send data to the srs app
                    sock.sendto(packet, client_address)

if __name__ == '__main__':
    main()

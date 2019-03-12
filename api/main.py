"""
Sim Racing Studio API.
"""
import socket
from ctypes import *
import time

# definition of the constants
SRS_COMPUTER_IP = 'localhost'  # to broadcast to all computers in the network use ""
SRS_COMPUTER_PORT = 33001  # this port can be changed on the config.ini of srs app
PACKET_HEADER = str.encode('api')  # constant to identify the package
API_VERSION = 101  # constant of the current version of the api

# defition of the Telemetry Class
class TelemetryPacket(Structure):
    _fields_ = [("api_mode", c_char * 3),  # "srs" constant to identify packet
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

    #define variables
    max_rpm = 8000
    speed = 0
    wind_direction = 0
    rpm = 0
    gear = 0

    # define increments
    speed_increment = 0.2
    wind_increment = 0.01

    while True:
        # when speed hits 200 starts decreasing the speed
        if speed > 200:
            speed = 200
            speed_increment = -0.2

        # when speed hits 0, starts acceleration again
        if speed < 0:
            speed = 0
            speed_increment = 0.2

        #when direction hits max to right, move wind to left
        if wind_direction > 1:
            wind_direction = 1
            wind_increment = -0.01

        #when direction hits max to left, move wind to right
        if wind_direction < -1:
            wind_direction = -1
            wind_increment = 0.01

        # reset the rpm
        if rpm > max_rpm:
            rpm = 0

        # reset gear to 0
        if gear > 9:
            gear = 0

        # instance the packet
        packet = TelemetryPacket(PACKET_HEADER, API_VERSION, speed, wind_direction, rpm, max_rpm, gear)

        # print what it will be send
        print('sending... ', packet.srs, packet.version, packet.speed, packet.wind_direction)

        # send data to the srs app
        sock.sendto(packet, client_address)

        # increment variables
        gear = gear + 1
        rpm = rpm + 50
        speed = speed + speed_increment
        wind_direction = wind_direction + wind_increment

        # slowdown a bit to be able to see the values that are being sent
        time.sleep(1/30)

if __name__ == '__main__':
    main()

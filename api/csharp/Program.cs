using System;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Threading;

namespace csharp_api
{

    [StructLayout(LayoutKind.Sequential)]
    public struct telemetryPacket
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
        public char[] apiMode;
        public uint version;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 50)]
        public char[] game;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 50)]
        public char[] vehicleName;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 50)]
        public char[] location;
        public float speed;
        public float rpm;
        public float maxRpm;
        public int gear;
        public float pitch;
        public float roll;
        public float yaw;    
        public float lateralVelocity;    
        public float lateralAcceleration;    
        public float verticalAcceleration;    
        public float longitudinalAcceleration;    
        public float suspensionTravelFrontLeft;    
        public float suspensionTravelFrontRight;    
        public float suspensionTravelRearLeft;    
        public float suspensionTravelRearRight;     
        public uint wheelTerrainFrontLeft;
        public uint wheelTerrainFrontRight;
        public uint wheelTerrainRearLeft;
        public uint wheelTerrainRearRight;

        public telemetryPacket(char[] papiMode, uint pversion, char[] pgame, char[] pvehicleName, char[] plocation, float pspeed, float prpm, float pmaxRpm, int pgear, float ppitch, float proll, float pyaw, float plateralVelocity, float plateralAcceleration, float pverticalAcceleration, float plongitudinalAcceleration, float psuspensionTravelFrontLeft, float psuspensionTravelFrontRight, float psuspensionTravelRearLeft, float psuspensionTravelRearRight, uint pwheelTerrainFrontLeft, uint pwheelTerrainFrontRight, uint pwheelTerrainRearLeft, uint pwheelTerrainRearRight)
        {
            apiMode = pmode;
            version = pversion;
            game = pgame;
            vehicleName = pvehicleName;
            location = plocation;
            speed = pspeed;
            rpm = prpm;
            maxRpm = pmaxRpm;
            gear = pgear;
            pitch = ppitch;
            roll = proll;
            yaw = pyaw;
            lateralVelocity = plateralVelocity;
            lateralAcceleration = plateralAcceleration;
            verticalAcceleration = pverticalAcceleration;
            longitudinalAcceleration = plongitudinalAcceleration;
            suspensionTravelFrontLeft = psuspensionTravelFrontLeft;
            suspensionTravelFrontRight = psuspensionTravelFrontRight;
            suspensionTravelRearLeft = psuspensionTravelRearLeft;
            suspensionTravelRearRight = psuspensionTravelRearRight;
            wheelTerrainFrontLeft = pwheelTerrainFrontLeft;
            wheelTerrainFrontRight = pwheelTerrainFrontRight;
            wheelTerrainRearLeft = pwheelTerrainRearLeft;
            wheelTerrainRearRight = pwheelTerrainRearRight;
        }
    }



    class Program
    {
        
        static void Main(string[] args)
        {

            string SRS_COMPUTER_IP = "localhost";  //to broadcast to all computers in the network use ""
            int SRS_COMPUTER_PORT = 33001;  //this port can be changed on the config.ini of srs app
            char[] PACKET_HEADER = "api".ToCharArray();  //constant to identify the package
            char[] game = "Project Cars 2".ToCharArray();  //constant to identify the package
            char[] vehicle = "Lamborghini Huracan".ToCharArray();  //constant to identify the package
            char[] location = "Circuit Gilles-Villeneuve".ToCharArray();  //constant to identify the package

            uint API_VERSION = 102;  //constant of the current version of the api
        
            UdpClient udpClient = new UdpClient();

            // define variables
            float maxRpm = 8000;
            double speed = 0;
            float rpm = 0;
            int gear = 0;


            // define increments
            double speedIncrement = 0.2;

            while (true)
            {
                // when speed hits 200 starts decreasing the speed
                if (speed > 200) {
                    speed = 200;
                    speedIncrement = -0.2;
                }
                
                // when speed hits 0, starts acceleration again
                if (speed < 0) {
                    speed = 0;
                    speedIncrement = 0.2;
                }

                // reset the rpm
                if (rpm > maxRpm) rpm = 0;

                // reset gear to 0
                if (gear > 9) gear = 0;
                
                telemetryPacket tp = new telemetryPacket(PACKET_HEADER, API_VERSION, game, vehicle, location, (float)speed, rpm, maxRpm, gear, 0, 0, 0, 0, 0, 0, 0,  0, 0, 0, 0, 0, 0, 0, 0);

                int size = Marshal.SizeOf(tp);
                byte[] packet = new byte[size];

                IntPtr ptr = Marshal.AllocHGlobal(size);
                Marshal.StructureToPtr(tp, ptr, true);
                Marshal.Copy(ptr, packet, 0, size);

                udpClient.Send(packet, packet.Length, SRS_COMPUTER_IP, SRS_COMPUTER_PORT);


                System.Console.WriteLine("sending... " + string.Join("", tp.srs) + " " + tp.version + " " + tp.rpm + " " + tp.speed + " " + tp.windDirection);

                // increment variables
                gear = gear + 1;
                rpm = rpm + 50;
                speed = speed + speedIncrement;

                Thread.Sleep(30);

            }
        }
    }
}

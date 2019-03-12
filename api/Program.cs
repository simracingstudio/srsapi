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
        public char[] api_mode;
        public uint version;
        public float speed;
        public float windDirection;
        public float rpm;
        public float maxRpm;
        public int gear;

        public telemetryPacket(char[] pmode, uint pversion, float pspeed, float pwindDirection, float prpm, float pmaxRpm, int pgear)
        {
            mode = pmode;
            version = pversion;
            speed = pspeed;
            windDirection = pwindDirection;
            rpm = prpm;
            maxRpm = pmaxRpm;
            gear = pgear;
        }
    }


    class Program
    {
        
        static void Main(string[] args)
        {

            string SRS_COMPUTER_IP = "localhost";  //to broadcast to all computers in the network use ""
            int SRS_COMPUTER_PORT = 33001;  //this port can be changed on the config.ini of srs app
            char[] PACKET_HEADER = "api".ToCharArray();  //constant to identify the package
            uint API_VERSION = 101;  //constant of the current version of the api
        
            UdpClient udpClient = new UdpClient();

            // define variables
            float maxRpm = 8000;
            double speed = 0;
            double windDirection = 0;
            float rpm = 0;
            int gear = 0;


            // define increments
            double speedIncrement = 0.2;
            double windIncrement = 0.01;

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

                //when direction hits max to right, move wind to left
                if (windDirection > 1) {
                    windDirection = 1;
                    windIncrement = -0.01;
                }

                // when direction hits max to left, move wind to right
                if (windDirection < -1) {
                    windDirection = -1;
                    windIncrement = 0.01;
                }

                // reset the rpm
                if (rpm > maxRpm) rpm = 0;

                // reset gear to 0
                if (gear > 9) gear = 0;
                
                telemetryPacket tp = new telemetryPacket(PACKET_HEADER, API_VERSION, (float)speed, (float)windDirection, rpm, maxRpm, gear);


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
                windDirection = windDirection + windIncrement;

                Thread.Sleep(30);

            }
        }
    }
}

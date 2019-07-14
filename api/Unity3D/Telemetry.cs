using UnityEngine;

public class Main : MonoBehaviour
{

    char[] apiMode = "api".ToCharArray();  //constant to identify the package
    char[] game = "Project Cars 2".ToCharArray();  //constant to identify the package
    char[] vehicle = "Lamborghini Huracan".ToCharArray();  //constant to identify the package
    char[] location = "Circuit Gilles-Villeneuve".ToCharArray();  //constant to identify the package

    uint apiVersion = 102;  //constant of the current version of the api


    // Update is called once per frame
    void Update()
    {
        SimRacingStudio.SimRacingStudio_SendTelemetry(apiMode, apiVersion, game, vehicle, location, Random.RandomRange(0,100), Random.RandomRange(0, 8000), 8000, Random.RandomRange(-1, 9), Random.RandomRange(-2, 2), Random.RandomRange(0, 10), Random.RandomRange(0, 10), Random.RandomRange(0, 10), Random.RandomRange(-10, 10), Random.RandomRange(-10, 10), Random.RandomRange(-10, 10), Random.RandomRange(-10, 10), Random.RandomRange(0, 2), Random.RandomRange(0, 2), Random.RandomRange(0, 2), Random.RandomRange(0, 2));
    }
}
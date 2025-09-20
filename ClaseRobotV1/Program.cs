using System;
using System.Security.Cryptography;

namespace RobotV1;

public class RobotV1 {

    public void PrepararDesayuno() {

        Console.WriteLine("1. Calentando agua para el cafe...");

        Thread.Sleep(3000);// simular tiempo de espera
        Console.WriteLine("2. Colando el cafe...");
        Thread.Sleep(4000);
        Console.WriteLine("3. Tostando el pan...");
        Thread.Sleep(2000);
        Console.WriteLine("Desayuno Listo y frio");

    }

}       
class Program
{
    static void Main(string[] args)
    {
        RobotV1 robot = new RobotV1();
        robot.PrepararDesayuno();
    }
}

public class Program
{
    public static void Main()
    {
        IComponente ram = new Producto("Memoria RAM", 80m);
        IComponente cpu = new Producto("CPU", 220m);
        IComponente mouse = new Producto("Mouse", 25m);
        IComponente keyboard = new Producto("Teclado inalámbrico", 15m);
        IComponente cableHdmi = new Producto("Cable HDMI", 40m);

        Box pcBox = new Box("PC Box");
        Box peripherals = new Box("Periféricos");
        Box mainOrder = new Box("Caja Principal");

        pcBox.Add(ram);
        pcBox.Add(cpu);

        peripherals.Add(mouse);
        peripherals.Add(keyboard);

        mainOrder.Add(pcBox);
        mainOrder.Add(peripherals);
        mainOrder.Add(cableHdmi);

        Console.WriteLine("Cálculo de cajas individuales");
        Console.WriteLine($"Total de PC: {pcBox.CalculatePrice()}");
        Console.WriteLine($"Total de periféricos: {peripherals.CalculatePrice()}");

        Console.WriteLine("\nCálculo de caja principal");
        Console.WriteLine($"Total de caja principal: {mainOrder.CalculatePrice()}");

        Console.WriteLine("\nContenido:");
        mainOrder.Display();
    }
}

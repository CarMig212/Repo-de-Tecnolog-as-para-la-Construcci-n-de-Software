public class App {
    public static void main(String[] args) {
        Caja caja = new Caja();

        MetodoPago tarjeta = new Tarjeta("1234567890987654321");
        MetodoPago paypal = new PayPal ("usuario@gmail.com");
        MetodoPago contado = new Contado(true);

        caja.cobrar(pago, 500);
        caja.cobrar(pago, 1000);
        caja.cobrar(pago, 1500);
    }
}

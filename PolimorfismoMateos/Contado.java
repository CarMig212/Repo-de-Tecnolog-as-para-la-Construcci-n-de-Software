public class Contado implements MetodoPago {

    boolean EstadoBilletes;

    public Contado(boolean EstadoBilletes) {
        this.EstadoBilletes =

    }
    
    @Override 
    public boolean validar() {
        if (EstadoBilletes == true) {
            return true
        } else {
            return false;
        }

        @Override
        public void pagar(double monto){
            System.out.println("Billete en buen estado y pago correcto");
        }
    }
}

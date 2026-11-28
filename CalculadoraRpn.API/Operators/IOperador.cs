namespace CalculadoraRpn.API.Operators
{
    
     
    
    public interface IOperador
    {
        //Símbolo con el que se escribe el operador en la expresión 
        string Simbolo { get; }

        //Nombre legible del operador (Suma, Resta, etc).
        string Nombre { get; }

        //Aplica la operación
        decimal Calcular(decimal izquierdo, decimal derecho);

        
        string ObtenerDescripcion();
    }
}

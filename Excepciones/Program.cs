

using Excepciones.Classs;

//Usando patron Result para manejar errores sin lanzar excepciones
Result<int> Divide(int numerator,int denominator)
{
    if (denominator == 0)
    {
        return Result<int>.Failure("El denominador no puede ser menor o igual a cero.");
    }

   return Result<int>.Sucess(numerator / denominator);
}

var result = Divide(10, 0);

if (result.IsSucess)
{
    Console.WriteLine($"El resultado de la división es: {result.Value}");
}
else
{
    Console.WriteLine($"Error: {result.Error}");
}




try 
{
    //System.DivideByZeroException

    //var a = 0;

    //var b = 5 / a; // Esto lanzará una excepción de división por cero


    FileInfo file = null;
    file.ToString();
}
catch (DivideByZeroException ex)
{
    Console.WriteLine($"No se puede dividir por cero.{ex.Message}");
}
catch (NullReferenceException ex)
{
    Console.WriteLine($"Se ha producido una referencia nula.{ex.Message}");
}
catch (Exception ex)
{
    Console.WriteLine($"Se ha producido un error: {ex.Message}");
}
finally
{
    Console.WriteLine("Este bloque se ejecutará siempre, independientemente de si se lanzó una excepción o no.");
}

int edad = 0;

if(edad > 0)
{
    //Si el fallo viene de afuera es decir es el input dato que no cumple
    //throw new ArgumentException("La edad no puede ser menor o igual a cero.");

    //No se usa es la padre de todas es general
    //throw new Exception("La edad no puede ser menor o igual a cero.");


    //Dato valido pero objeto no esta en condiciones cambiar la edad de un readonly
    //throw new InvalidOperationException("La edad no puede ser menor o igual a cero.");
}

namespace BibliotecaVirtual.Application.Common;

public class ResultadoOperacion<T>
{
    public bool Exitoso { get; private set; }
    public string? Error { get; private set; }
    public T? Dato { get; private set; }

    public static ResultadoOperacion<T> Ok(T dato) => new() { Exitoso = true, Dato = dato };
    public static ResultadoOperacion<T> Fallo(string error) => new() { Exitoso = false, Error = error };
}

public class ResultadoOperacion
{
    public bool Exitoso { get; private set; }
    public string? Error { get; private set; }

    public static ResultadoOperacion Ok() => new() { Exitoso = true };
    public static ResultadoOperacion Fallo(string error) => new() { Exitoso = false, Error = error };
}
